namespace Yoyo.Elevator.Redirects;

/// <summary>The site's redirects (see <see cref="Redirect"/>), kept in the database and cached on each server.</summary>
public interface IRedirectService
{
	/// <summary>Every redirect, oldest first, the order regular expressions are tried in.</summary>
	IReadOnlyList<Redirect> GetAll();

	/// <summary>
	/// Adds the redirect, or saves it over the one with its key, setting its dates. Throws an <see cref="ArgumentException"/>,
	/// whose message says what to fix, when it's missing its original URL or target, or another redirect has its original URL.
	/// </summary>
	Redirect Save(Redirect redirect);

	/// <summary>Saves the redirects as <see cref="Save(Redirect)"/> does, all of them or, when one can't be saved, none.</summary>
	IReadOnlyList<Redirect> Save(IEnumerable<Redirect> redirects);

	/// <summary>Deletes the redirects with the keys, all at once, ignoring keys without one.</summary>
	void Delete(IEnumerable<Guid> keys);

	/// <summary>
	/// The URL to redirect a request for the path and query string to, and whether it's permanent, or null when no
	/// redirect matches, or its page or media item has no URL (e.g. it's unpublished or deleted). The path is as it is in the
	/// request's URL, encoded (<c>/caf%C3%A9</c>), and so is the URL to redirect to.
	/// </summary>
	(string Url, bool Permanent)? Find(string path, string? query);
}
