using Umbraco.Cms.Core.Models;

namespace ElevatorSite.Core.Cards;

/// <summary>
/// What the _Card partial shows: a heading that links to the URL, and optionally an image, a description, a date and
/// tags. <see cref="CardExtensions.ToCard"/> makes one from a page.
/// </summary>
public sealed record Card(string Heading, string Url)
{
	/// <summary>The element the heading is rendered as, e.g. <c>h3</c> or <c>p</c>. In a <see cref="CardListViewModel"/>, the list's.</summary>
	public string HeadingElement { get; init; } = "h2";

	public MediaWithCrops? Image { get; init; }

	public string? Description { get; init; }

	public DateTime? Date { get; init; }

	public IReadOnlyList<string> Tags { get; init; } = [];
}
