using ElevatorSite.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;
using Yoyo.Elevator.Extensions;

namespace ElevatorSite.Core.Cards;

public static class CardExtensions
{
	/// <summary>
	/// A page as a card, from its Listing tab: its Listing heading (or name), Listing summary and Listing image, linking
	/// to it, with an Article Page's date and tags.
	/// </summary>
	public static Card ToCard(this IPublishedContent page)
	{
		var listing = page as IListingComposition;
		var article = page as ArticlePage;

		return new Card(listing?.ListingHeading.IsNotEmpty() == true ? listing.ListingHeading : page.Name, page.Url())
		{
			Description = listing?.ListingSummary.IsNotEmpty() == true ? listing.ListingSummary : null,
			Image = listing?.ListingImage,
			Date = article?.Date is { } date && date != default ? date : null,
			Tags = [.. article?.Tags?.OfType<Tag>().Select(tag => tag.Name) ?? []],
		};
	}
}
