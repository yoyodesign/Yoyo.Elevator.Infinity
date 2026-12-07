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

	public Redirect Save(Redirect redirect)
	{
		redirect = redirect with
		{
			OriginalUrl = redirect.OriginalUrl.Trim(),
			TargetKey = redirect.TargetType == RedirectTargetType.Url ? null : redirect.TargetKey,
			TargetUrl = redirect.TargetType == RedirectTargetType.Url ? redirect.TargetUrl?.Trim() : null,
		};
		if (Problem(redirect, GetAll()) is { } problem)
		{
			throw new ArgumentException(problem);
		}

		var now = time.GetUtcNow().UtcDateTime;
		using var scope = scopeProvider.CreateScope();
		var existing = scope.Database.SingleOrDefaultById<RedirectDto>(redirect.Key);
		var saved = redirect with { CreateDate = existing is null ? now : DateTime.SpecifyKind(existing.CreateDate, DateTimeKind.Utc), UpdateDate = now };

		if (existing is null)
		{
			scope.Database.Insert(RedirectDto.From(saved));
		}
		else
		{
			scope.Database.Update(RedirectDto.From(saved));
		}

		scope.Complete();
		cache = null;
		return saved;
	}

	public void Delete(Guid key)
	{
		using var scope = scopeProvider.CreateScope();
		scope.Database.Delete<RedirectDto>(key);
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

		return (url, redirect.Permanent);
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
