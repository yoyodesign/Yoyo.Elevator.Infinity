namespace ElevatorSite.Core.Cards;

/// <summary>
/// What the _CardList partial shows: a grid of cards, all with their headings rendered as the same element. That's an
/// <c>h2</c> by default, so a list under a component's <c>h2</c> heading would use <c>h3</c>, and one that shouldn't add
/// headings to the page <c>p</c>.
/// </summary>
public sealed record CardListViewModel(IReadOnlyList<Card> Cards, string HeadingElement = "h2");
