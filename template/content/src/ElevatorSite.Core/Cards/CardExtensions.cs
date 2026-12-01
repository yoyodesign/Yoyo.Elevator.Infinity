using ElevatorSite.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;
using Yoyo.Elevator.Extensions;

namespace ElevatorSite.Core.Cards;

public static class CardExtensions
{
	/// <summary>
	/// A page as a card, from its Listing tab: its Listing heading (or an Article Page's title, or its name), Listing
	/// summary and Listing image, linking to it, with an Article Page's date and tags.
	/// </summary>
	public static Card ToCard(this IPublishedContent page)
	{
		var listing = page as IListingComposition;
		var article = page as ArticlePage;

		var heading = listing?.ListingHeading.IsNotEmpty() == true ? listing.ListingHeading : article?.Title ?? page.Name;

		return new Card(heading, page.Url())
		{
			Description = listing?.ListingSummary.IsNotEmpty() == true ? listing.ListingSummary : null,
			Image = listing?.ListingImage,
			Date = article?.Date is { } date && date != default ? date : null,
			Tags = [.. article?.Tags?.OfType<Tag>().Select(tag => tag.Name) ?? []],
		};
	}
}
