using System.Text;
using System.Text.RegularExpressions;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Infrastructure.Scoping;

namespace Yoyo.Elevator.Redirects;

/// <summary>
/// Keeps the redirects in the database (see <see cref="RedirectsMigrationPlan"/>), and all of them in memory, read again
/// after a change. The cache is this server's, so on a load-balanced site another server only sees a change when it
/// restarts.
/// </summary>
internal sealed class RedirectService(IScopeProvider scopeProvider, IUmbracoContextFactory umbracoContextFactory, IPublishedUrlProvider urlProvider, TimeProvider time) : IRedirectService
{
	private volatile Cached? cache;

	public IReadOnlyList<Redirect> GetAll() => Cache().All;

	public Redirect Save(Redirect redirect) => Save([redirect])[0];

	public IReadOnlyList<Redirect> Save(IEnumerable<Redirect> redirects)
	{
		List<Redirect> saving = [.. redirects.Select(redirect => redirect with
		{
			OriginalUrl = redirect.OriginalUrl.Trim(),
			TargetKey = redirect.TargetType == RedirectTargetType.Url ? null : redirect.TargetKey,
			TargetUrl = redirect.TargetType == RedirectTargetType.Url ? redirect.TargetUrl?.Trim() : null,
		})];
		List<Redirect> after = [.. GetAll().Where(existing => !saving.Any(redirect => redirect.Key == existing.Key)), .. saving];
		if (saving.Select(redirect => Problem(redirect, after)).FirstOrDefault(problem => problem is not null) is { } problem)
		{
			throw new ArgumentException(problem);
		}

		var now = time.GetUtcNow().UtcDateTime;
		using var scope = scopeProvider.CreateScope();
		List<Redirect> saved = [];
		foreach (var redirect in saving)
		{
			var existing = scope.Database.SingleOrDefaultById<RedirectDto>(redirect.Key);
			var dated = redirect with { CreateDate = existing is null ? now : DateTime.SpecifyKind(existing.CreateDate, DateTimeKind.Utc), UpdateDate = now };
			if (existing is null)
			{
				scope.Database.Insert(RedirectDto.From(dated));
			}
			else
			{
				scope.Database.Update(RedirectDto.From(dated));
			}

			saved.Add(dated);
		}

		scope.Complete();
		cache = null;
		return saved;
	}

	public void Delete(IEnumerable<Guid> keys)
	{
		using var scope = scopeProvider.CreateScope();
		foreach (var key in keys)
		{
			scope.Database.Delete<RedirectDto>(key);
		}

		scope.Complete();
		cache = null;
	}

	public (string Url, bool Permanent)? Find(string path, string? query)
	{
		if (Cache().Table.Find(path, query) is not { } match)
		{
			return null;
		}

		var redirect = match.Redirect;

		// Umbraco's URLs need its context, which a request it doesn't route, such as for a file, hasn't got.
		using var context = redirect.TargetType == RedirectTargetType.Url ? null : umbracoContextFactory.EnsureUmbracoContext();
		var url = redirect.TargetType switch
		{
			RedirectTargetType.Content when redirect.TargetKey is { } key => urlProvider.GetUrl(key),
			RedirectTargetType.Media when redirect.TargetKey is { } key => urlProvider.GetMediaUrl(key),
			_ => match.TargetUrl,
		};

		// Umbraco's URL for something without one.
		if (string.IsNullOrWhiteSpace(url) || url == "#")
		{
			return null;
		}

		if (!redirect.ExcludeQueryString && query?.TrimStart('?') is { Length: > 0 } passed)
		{
			url += (url.Contains('?') ? "&" : "?") + passed;
		}

		return (Encode(url), redirect.Permanent);
	}

	/// <summary>
	/// The URL with its spaces and anything that isn't ASCII encoded, for a <c>Location</c> header, where the web server fails
	/// a request with anything but ASCII. What's encoded already stays as it is.
	/// </summary>
	private static string Encode(string url)
	{
		var encoded = new StringBuilder(url.Length);
		foreach (var rune in url.EnumerateRunes())
		{
			encoded.Append(rune.Value is > ' ' and < 0x7F ? rune.ToString() : Uri.EscapeDataString(rune.ToString()));
		}

		return encoded.ToString();
	}

	/// <summary>What's wrong with the redirect, for an editor to fix, or null when it can be saved beside the others.</summary>
	internal static string? Problem(Redirect redirect, IEnumerable<Redirect> others)
	{
		if (string.IsNullOrWhiteSpace(redirect.OriginalUrl))
		{
			return "Enter the original URL.";
		}

		if (redirect.IsRegex)
		{
			try
			{
				_ = new Regex(redirect.OriginalUrl);
			}
			catch (ArgumentException)
			{
				return $"The original URL {redirect.OriginalUrl} isn't a valid regular expression.";
			}
		}
		else if (others.FirstOrDefault(other => other.Key != redirect.Key && !other.IsRegex && other.MatchQueryString == redirect.MatchQueryString
			&& Same(other.OriginalUrl, redirect.OriginalUrl, redirect.MatchQueryString)) is { } duplicate)
		{
			return $"There's already a redirect from {duplicate.OriginalUrl}.";
		}

		return redirect.TargetType switch
		{
			RedirectTargetType.Url when string.IsNullOrWhiteSpace(redirect.TargetUrl) => "Enter the URL to redirect to.",
			RedirectTargetType.Url when !redirect.TargetUrl.StartsWith('/') && !(Uri.TryCreate(redirect.TargetUrl, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https") =>
				$"The URL to redirect to, {redirect.TargetUrl}, should start with / or https://.",
			RedirectTargetType.Content when redirect.TargetKey is null => "Pick the page to redirect to.",
			RedirectTargetType.Media when redirect.TargetKey is null => "Pick the media item to redirect to.",
			_ => null,
		};

		static bool Same(string a, string b, bool withQuery) =>
			RedirectTable.Split(a) is var (pathA, queryA) && RedirectTable.Split(b) is var (pathB, queryB)
			&& string.Equals(pathA, pathB, StringComparison.OrdinalIgnoreCase)
			&& (!withQuery || string.Equals(queryA, queryB, StringComparison.OrdinalIgnoreCase));
	}

	/// <summary>
	/// Whether two redirects are from the same original URL, whatever their settings: the same regular expression, or the
	/// same path and query string, without case or a trailing slash.
	/// </summary>
	internal static bool SameOriginalUrl(Redirect a, Redirect b) =>
		a.IsRegex == b.IsRegex && string.Equals(Normalized(a), Normalized(b), a.IsRegex ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase);

	private static string Normalized(Redirect redirect) =>
		redirect.IsRegex ? redirect.OriginalUrl.Trim() : RedirectTable.Split(redirect.OriginalUrl) is var (path, query) ? $"{path}?{query}" : "";

	private Cached Cache()
	{
		if (cache is { } cached)
		{
			return cached;
		}

		using var scope = scopeProvider.CreateScope(autoComplete: true);
		IReadOnlyList<Redirect> all = [.. scope.Database.Fetch<RedirectDto>().Select(dto => dto.ToRedirect()).OrderBy(redirect => redirect.CreateDate)];
		var loaded = new Cached(all, new RedirectTable(all));
		cache = loaded;
		return loaded;
	}

	private sealed record Cached(IReadOnlyList<Redirect> All, RedirectTable Table);
}
