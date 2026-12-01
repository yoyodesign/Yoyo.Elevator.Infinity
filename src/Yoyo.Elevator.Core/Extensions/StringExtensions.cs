using System.Diagnostics.CodeAnalysis;

namespace Yoyo.Elevator.Extensions;

public static class StringExtensions
{
	/// <summary>
	/// Returns <c>true</c> if the string is <c>null</c>, empty or only white space.
	/// </summary>
	public static bool IsEmpty([NotNullWhen(false)] this string? s) => string.IsNullOrWhiteSpace(s);

	/// <summary>
	/// Returns <c>true</c> if the string contains at least one non-white-space character.
	/// </summary>
	public static bool IsNotEmpty([NotNullWhen(true)] this string? s) => !s.IsEmpty();

	/// <summary>
	/// Returns the string, or <paramref name="that"/> when it's <c>null</c>, empty or only white space.
	/// </summary>
	/// <example><code>var title = ArticleTitle.Or(Name);</code></example>
	[return: NotNullIfNotNull(nameof(that))]
	public static string? Or(this string? s, string? that) => s.IsNotEmpty() ? s : that;
}
