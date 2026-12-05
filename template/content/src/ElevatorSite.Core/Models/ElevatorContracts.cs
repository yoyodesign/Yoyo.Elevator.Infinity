using Yoyo.Elevator.Errors;
using Yoyo.Elevator.Media;
using Yoyo.Elevator.Schema;
using Yoyo.Elevator.Scripts;
using Yoyo.Elevator.Search;
using Yoyo.Elevator.Seo;

namespace ElevatorSite.Core.Models;

// How this site's models plug into Yoyo.Elevator.Core. Each line gives a generated model one of Core's interfaces, whose
// members it already has by name, so Core's features (registered by its own composers) can read the site's content.
// Renaming one of those properties breaks the build here, rather than a feature quietly at runtime.

/// <summary>
/// The Errors tab's Not found page and Error page, for Core's error pages, the SEO tab, for its metadata, and the logo and
/// social links, for the home page's Organization structured data.
/// </summary>
public partial class Settings : IErrorSettings, ISeoSettings, IOrganizationSettings;

/// <summary>Never shown to search engines.</summary>
public partial class ErrorPage : IErrorPage;

/// <summary>Its title, date and authors, for its metadata and Article structured data.</summary>
public partial class ArticlePage : IArticlePage;

/// <summary>Lists articles, so its WebPage structured data is a CollectionPage.</summary>
public partial class ArticleListingPage : ICollectionPage;

/// <summary>The SEO tab, on every page type with it.</summary>
public partial interface ISeoComposition : ISeoPage;

/// <summary>The Listing tab, for description and sharing image fallbacks.</summary>
public partial interface IListingComposition : IListingPage;

/// <summary>The Alternative text, for the sharing image.</summary>
public partial interface IMediaDetailsComposition : IMediaDetails;

/// <summary>A script on a page's Scripts tab.</summary>
public partial class Script : IScript;

/// <summary>The Scripts tab, on every page type with it.</summary>
public partial interface IScriptsComposition : IScriptsPage;

/// <summary>Its results per page, for Core's site search; never shown to search engines.</summary>
public partial class SearchPage : ISearchPage;
