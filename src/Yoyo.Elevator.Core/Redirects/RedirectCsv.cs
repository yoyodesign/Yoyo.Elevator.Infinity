using System.Text;
using Microsoft.VisualBasic.FileIO;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Web;
using Yoyo.Elevator.Extensions;
using Yoyo.Elevator.Seo;

namespace Yoyo.Elevator.Redirects;

/// <summary>
/// The redirects as CSV, to move them between environments or import a spreadsheet of old URLs. A page or media item is
/// written as its URL, or its UDI when it hasn't got one, and a URL on this site that's a page or media item, or its UDI,
/// is read back as it.
/// </summary>
public sealed class RedirectCsv(
	IRedirectService redirects,
	IUmbracoContextFactory umbracoContextFactory,
	IPublishedUrlProvider urlProvider,
	IDocumentUrlService documentUrls,
	IMediaService media)
{
	private const string OriginalUrl = "Original URL";
	private const string RedirectTo = "Redirect to";
	private static readonly string[] Flags = ["Regular expression", "Match the query string", "Exclude the query string"];

	/// <summary>Every redirect, oldest first, the order regular expressions are tried in, with a header row.</summary>
	public string Export()
	{
		using var context = umbracoContextFactory.EnsureUmbracoContext();
		var csv = new StringBuilder().AppendLine(Row([OriginalUrl, RedirectTo, .. Flags, "Type"]));
		foreach (var redirect in redirects.GetAll())
		{
			csv.AppendLine(Row([redirect.OriginalUrl, Target(redirect), YesNo(redirect.IsRegex), YesNo(redirect.MatchQueryString), YesNo(redirect.ExcludeQueryString), redirect.Permanent ? "301" : "302"]));
		}

		return csv.ToString();
	}

	/// <summary>
	/// The export's file name: the Site name of <paramref name="site"/>'s home page, if it has one, and the date and time, e.g.
	/// "Acme redirects 2026-12-07 17-24-55.csv", with hyphens since a file name can't have colons.
	/// </summary>
	public string FileName(Uri site)
	{
		using var context = umbracoContextFactory.EnsureUmbracoContext();
		var home = documentUrls.GetDocumentKeyByUri(site, false) is { } key ? context.UmbracoContext.Content?.GetById(key) : null;
		var name = $"{home?.GetSettings<ISeoSettings>()?.SiteName} redirects {DateTime.Now:yyyy-MM-dd HH-mm-ss}.csv".Trim();
		return string.Concat(name.Split(Path.GetInvalidFileNameChars()));
	}

	/// <summary>
	/// Adds the CSV's redirects, or updates the ones from the same original URLs, whose columns are found by their headers,
	/// with only Original URL and Redirect to needed. When a row can't be imported, nothing is, and the problems say why, by
	/// line. A dry run saves nothing, to show what an import would do. Relative URLs are on <paramref name="site"/>.
	/// </summary>
	public RedirectImport Import(TextReader reader, Uri site, bool dryRun)
	{
		using var parser = new TextFieldParser(reader) { HasFieldsEnclosedInQuotes = true, TrimWhiteSpace = true };
		parser.SetDelimiters(",");
		var header = parser.ReadFields() ?? [];
		int Column(string name) => Array.FindIndex(header, field => field.Equals(name, StringComparison.OrdinalIgnoreCase));
		if (Column(OriginalUrl) < 0 || Column(RedirectTo) < 0)
		{
			return new([], [$"The CSV needs an \"{OriginalUrl}\" column and a \"{RedirectTo}\" column."]);
		}

		using var context = umbracoContextFactory.EnsureUmbracoContext();
		var existing = redirects.GetAll();
		List<RedirectImportRow> rows = [];
		List<string> problems = [];
		while (!parser.EndOfData)
		{
			var line = parser.LineNumber;
			string[] fields;
			try
			{
				fields = parser.ReadFields() ?? [];
			}
			catch (MalformedLineException)
			{
				problems.Add($"Line {line}: a quoted value isn't closed.");
				continue;
			}

			string Field(string name) => Column(name) is var index && index >= 0 && index < fields.Length ? fields[index] : "";
			if (fields.All(string.IsNullOrWhiteSpace))
			{
				continue;
			}

			bool Flag(string name)
			{
				var value = Field(name).ToLowerInvariant();
				if (value is not ("" or "no" or "false" or "0" or "yes" or "true" or "1"))
				{
					problems.Add($"Line {line}: \"{name}\" should be Yes or No, not {Field(name)}.");
				}

				return value is "yes" or "true" or "1";
			}

			var flags = Flags.Select(Flag).ToArray();
			var permanent = Field("Type") is "" or "301";
			if (!permanent && Field("Type") != "302")
			{
				problems.Add($"Line {line}: \"Type\" should be 301 or 302, not {Field("Type")}.");
			}

			var target = Field(RedirectTo);
			var (targetType, targetKey) = Resolve(target, site);
			var redirect = new Redirect
			{
				OriginalUrl = Field(OriginalUrl),
				IsRegex = flags[0],
				MatchQueryString = flags[1],
				ExcludeQueryString = flags[2],
				TargetType = targetType,
				TargetKey = targetKey,
				TargetUrl = targetType == RedirectTargetType.Url ? target : null,
				Permanent = permanent,
			};

			if (rows.Any(other => RedirectService.SameOriginalUrl(other.Redirect, redirect)))
			{
				problems.Add($"Line {line}: {redirect.OriginalUrl} is on an earlier line too.");
				continue;
			}

			var current = existing.FirstOrDefault(other => RedirectService.SameOriginalUrl(other, redirect));
			redirect = redirect with { Key = current?.Key ?? redirect.Key, CreateDate = current?.CreateDate ?? default, UpdateDate = current?.UpdateDate ?? default };
			if (RedirectService.Problem(redirect, [.. existing.Where(other => other.Key != redirect.Key), .. rows.Select(row => row.Redirect)]) is { } problem)
			{
				problems.Add($"Line {line}: {problem}");
			}

			rows.Add(new(line, current is null ? RedirectImportAction.Add : current == redirect ? RedirectImportAction.None : RedirectImportAction.Update, redirect, current));
		}

		if (problems.Count > 0)
		{
			return new([], problems);
		}

		if (!dryRun)
		{
			redirects.Save(rows.Where(row => row.Action != RedirectImportAction.None).Select(row => row.Redirect));
		}

		return new(rows, []);
	}

	/// <summary>The CSV row of the values, quoting the ones with a comma, quote or line break.</summary>
	internal static string Row(IEnumerable<string> values) =>
		string.Join(",", values.Select(value => value.IndexOfAny([',', '"', '\r', '\n']) >= 0 ? $"\"{value.Replace("\"", "\"\"")}\"" : value));

	private static string YesNo(bool value) => value ? "Yes" : "No";

	private string Target(Redirect redirect)
	{
		var url = redirect.TargetType switch
		{
			RedirectTargetType.Content when redirect.TargetKey is { } key => urlProvider.GetUrl(key),
			RedirectTargetType.Media when redirect.TargetKey is { } key => urlProvider.GetMediaUrl(key),
			_ => redirect.TargetUrl,
		};

		// A page or media item without a URL, e.g. an unpublished one, is its UDI, which imports as it.
		return redirect.TargetKey is { } target && (string.IsNullOrWhiteSpace(url) || url == "#")
			? Udi.Create(redirect.TargetType == RedirectTargetType.Media ? Constants.UdiEntityType.Media : Constants.UdiEntityType.Document, target).ToString()
			: url ?? "";
	}

	/// <summary>The page or media item a URL on the site, or a UDI, is, or else a URL.</summary>
	private (RedirectTargetType Type, Guid? Key) Resolve(string url, Uri site)
	{
		if (UdiParser.TryParse(url, out GuidUdi? udi))
		{
			return udi.EntityType switch
			{
				Constants.UdiEntityType.Document => (RedirectTargetType.Content, udi.Guid),
				Constants.UdiEntityType.Media => (RedirectTargetType.Media, udi.Guid),
				_ => (RedirectTargetType.Url, null),
			};
		}

		// Another site's URL could look like one of this site's paths, so only this site's are looked up, and only without a
		// query string or fragment, which a page or media item's URL would lose.
		if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(site, url, out var uri) || !string.Equals(uri.Host, site.Host, StringComparison.OrdinalIgnoreCase)
			|| uri.Query.Length > 0 || uri.Fragment.Length > 0)
		{
			return (RedirectTargetType.Url, null);
		}

		if (media.GetMediaByPath(uri.AbsolutePath) is { } item)
		{
			return (RedirectTargetType.Media, item.Key);
		}

		return documentUrls.GetDocumentKeyByUri(uri, false) is { } key ? (RedirectTargetType.Content, key) : (RedirectTargetType.Url, null);
	}
}

/// <summary>What importing a CSV did, or would do: each row's redirect and what happens to it, or else the problems, by line.</summary>
public sealed record RedirectImport(IReadOnlyList<RedirectImportRow> Rows, IReadOnlyList<string> Problems);

/// <summary>
/// A CSV row's redirect, and whether it's added, updates the one from the same original URL, or is the same as it, and that
/// one, the current redirect, if there is one.
/// </summary>
public sealed record RedirectImportRow(long Line, RedirectImportAction Action, Redirect Redirect, Redirect? Current);

/// <summary>What importing a CSV row does.</summary>
public enum RedirectImportAction
{
	Add,
	Update,
	None,
}
