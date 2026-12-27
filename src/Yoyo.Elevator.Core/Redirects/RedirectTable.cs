using System.Text.RegularExpressions;

namespace Yoyo.Elevator.Redirects;

/// <summary>A redirect that matched a request, with its URL target's groups filled in, e.g. <c>/news/$1</c> as <c>/news/launch</c>.</summary>
internal sealed record RedirectMatch(Redirect Redirect, string? TargetUrl);

/// <summary>
/// The redirects, ready to match requests: an original URL that's a path is looked up, with the query string first when it
/// matches query strings, then the regular expressions are tried in order.
/// </summary>
internal sealed class RedirectTable
{
	private readonly Dictionary<string, Redirect> withQuery = new(StringComparer.OrdinalIgnoreCase);
	private readonly Dictionary<string, Redirect> withoutQuery = new(StringComparer.OrdinalIgnoreCase);
	private readonly List<(Regex Pattern, Redirect Redirect)> patterns = [];

	public RedirectTable(IEnumerable<Redirect> redirects)
	{
		foreach (var redirect in redirects)
		{
			if (redirect.IsRegex)
			{
				try
				{
					patterns.Add((new Regex(redirect.OriginalUrl, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100)), redirect));
				}
				catch (ArgumentException)
				{
					// An invalid pattern matches nothing.
				}
			}
			else
			{
				var (path, query) = Split(redirect.OriginalUrl);
				(redirect.MatchQueryString ? withQuery : withoutQuery).TryAdd(redirect.MatchQueryString ? $"{path}?{query}" : path, redirect);
			}
		}
	}

	/// <summary>
	/// The first redirect for the request's path, encoded as it is in the URL, and query string (with or without its
	/// <c>?</c>), or null. A regular expression can match the path as it is or decoded, so it can be written either way. The
	/// decoded one keeps <c>%</c>, <c>?</c> and <c>#</c> encoded, since they'd change what the target's URL means in a group.
	/// </summary>
	public RedirectMatch? Find(string path, string? query)
	{
		var encoded = NormalizePath(path);
		path = NormalizePath(Uri.UnescapeDataString(path));
		var readable = path.Replace("%", "%25").Replace("?", "%3F").Replace("#", "%23");
		query = query?.TrimStart('?') ?? "";

		if (withQuery.TryGetValue($"{path}?{query}", out var redirect) || withoutQuery.TryGetValue(path, out redirect))
		{
			return new(redirect, redirect.TargetUrl);
		}

		foreach (var (pattern, candidate) in patterns)
		{
			try
			{
				var suffix = candidate.MatchQueryString && query.Length > 0 ? $"?{query}" : "";
				var match = pattern.Match(encoded + suffix);
				if (!match.Success && readable != encoded)
				{
					match = pattern.Match(readable + suffix);
				}

				if (match.Success)
				{
					return new(candidate, candidate.TargetUrl is { } url ? match.Result(url) : null);
				}
			}
			catch (RegexMatchTimeoutException)
			{
				// Too slow to match is no match.
			}
		}

		return null;
	}

	/// <summary>
	/// A URL's path and query string, the path with a leading slash and without a trailing one, decoded, so
	/// <c>https://example.com/Old%20Page/?id=1</c> is <c>/Old Page</c> and <c>id=1</c>.
	/// </summary>
	internal static (string Path, string Query) Split(string url)
	{
		url = url.Trim();
		if (Uri.TryCreate(url, UriKind.Absolute, out var absolute) && absolute.Scheme is "http" or "https")
		{
			url = absolute.PathAndQuery;
		}

		var queryStart = url.IndexOf('?');
		return queryStart < 0
			? (NormalizePath(Uri.UnescapeDataString(url)), "")
			: (NormalizePath(Uri.UnescapeDataString(url[..queryStart])), url[(queryStart + 1)..]);
	}

	private static string NormalizePath(string path) => "/" + path.Trim('/');
}
