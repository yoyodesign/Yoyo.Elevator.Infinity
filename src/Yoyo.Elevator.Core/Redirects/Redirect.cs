namespace Yoyo.Elevator.Redirects;

/// <summary>
/// A redirect from an original URL that isn't a page, e.g. a page of the site before a migration, to a page, a media item or
/// any other URL. See <see cref="IRedirectService"/>.
/// </summary>
public sealed record Redirect
{
	public Guid Key { get; init; } = Guid.NewGuid();

	/// <summary>
	/// The site-relative path, e.g. <c>/old-page</c>, matched without case and with or without a trailing slash, on every
	/// site, encoded or not (<c>/caf%C3%A9</c> or <c>/café</c>). With <see cref="IsRegex"/>, a regular expression the path
	/// (without its trailing slash) is matched against, e.g. <c>^/old-news/(.*)$</c>.
	/// </summary>
	public required string OriginalUrl { get; init; }

	/// <summary>Whether <see cref="OriginalUrl"/> is a regular expression, whose groups a <see cref="TargetUrl"/> can use, e.g. <c>/news/$1</c>.</summary>
	public bool IsRegex { get; init; }

	/// <summary>
	/// Whether the query string is part of the original URL, so <c>/page?id=1</c> and <c>/page?id=2</c> are different URLs.
	/// Otherwise it's ignored.
	/// </summary>
	public bool MatchQueryString { get; init; }

	/// <summary>Whether to leave the request's query string off the target's URL. Otherwise it's added, e.g. to keep UTM parameters.</summary>
	public bool ExcludeQueryString { get; init; }

	/// <summary>Whether it redirects to a page, a media item or a URL.</summary>
	public RedirectTargetType TargetType { get; init; }

	/// <summary>The page or media item, for a <see cref="TargetType"/> of <see cref="RedirectTargetType.Content"/> or <see cref="RedirectTargetType.Media"/>.</summary>
	public Guid? TargetKey { get; init; }

	/// <summary>The URL, for a <see cref="TargetType"/> of <see cref="RedirectTargetType.Url"/>: site-relative, or absolute for another site.</summary>
	public string? TargetUrl { get; init; }

	/// <summary>A permanent redirect (301), or else a temporary one (302).</summary>
	public bool Permanent { get; init; } = true;

	public DateTime CreateDate { get; init; }

	public DateTime UpdateDate { get; init; }
}

/// <summary>What a <see cref="Redirect"/> goes to.</summary>
public enum RedirectTargetType
{
	Url,
	Content,
	Media,
}
