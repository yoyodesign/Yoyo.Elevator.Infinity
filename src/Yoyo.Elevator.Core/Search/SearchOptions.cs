namespace Yoyo.Elevator.Search;

/// <summary>
/// Site search's settings, set in a composer: <c>builder.Services.Configure&lt;SearchOptions&gt;(options =&gt; ...)</c>.
/// </summary>
public class SearchOptions
{
	/// <summary>The filters visitors can narrow their results with, one at a time, in this order. None by default.</summary>
	public List<SearchFilter> Filters { get; } = [];
}

/// <summary>
/// A filter for search results: only pages of these document types (by alias), picked with <c>?type=</c> and the key.
/// The label is a dictionary item's key, or the label itself when there's no such dictionary item.
/// </summary>
public sealed record SearchFilter(string Key, string Label, IReadOnlyCollection<string> ContentTypes);
