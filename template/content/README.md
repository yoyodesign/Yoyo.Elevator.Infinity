# ElevatorSite

An Umbraco 17 website built by Yoyo on **Elevator**, Yoyo's starting point for Umbraco sites. Shared code comes from the `Yoyo.Elevator.Core` package; everything specific to this site lives in this repo.

## Projects

| Project | What it is |
|---|---|
| `src/ElevatorSite.Web` | The Umbraco website: `Program.cs`, configuration, views and the Umbraco Deploy schema files. It's kept as close to a stock `dotnet new umbraco` project as possible, so Umbraco upgrades stay simple |
| `src/ElevatorSite.Core` | This site's own C#: composers, services, and the ModelsBuilder models in `Models/Generated` (regenerated automatically as you change document types locally). `Models/ElevatorContracts.cs` plugs the models into Yoyo.Elevator.Core (see [Core features](#core-features)) |
| `src/ElevatorSite.UI` | The front end: TypeScript and Tailwind CSS, built with Vite and served at `/assets/`. See [Front end](#front-end) |

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js](https://nodejs.org) (current LTS or newer), for the front end. `dotnet build` and `dotnet run` run npm for you.

Every package comes from nuget.org (`nuget.config`), so there's nothing to sign in to.

### Run the site

```powershell
npm run web
```

`package.json` has shortcuts for the commands you'll use most. Each one is a plain `dotnet` or `npm` command, and none of them needs `npm install` first.

| Script | Does |
|---|---|
| `npm run web` | Runs the site: `dotnet run --project src/ElevatorSite.Web` |
| `npm run web:watch` | Runs the site with `dotnet watch`, which restarts it when code changes |
| `npm run build` | Builds the solution |
| `npm run ui` | Builds the front end |
| `npm run ui:watch` | Rebuilds the front end whenever it changes, alongside `npm run web` |
| `npm run reset` | Deletes the local database, so the next run starts again with the starter content. Stop the site first: while it's running, the database can't be deleted and nothing is removed |

The first run installs Umbraco into a local SQLite database (`src/ElevatorSite.Web/umbraco/Data/`, not in git), imports the site's schema from git, and imports the starter content (see below). The site's URL is in `src/ElevatorSite.Web/Properties/launchSettings.json`.

Sign in to the backoffice at `/umbraco` with `development@yoyodesign.com` and the password in `src/ElevatorSite.Web/appsettings.Development.json`. That account exists only in your local database.

### Starter content

`src/ElevatorSite.Web/umbraco/Deploy/starter-content.zip` holds content, media, forms and dictionary items to start from: the home page and its Settings (with a main navigation, Volunteer and Donate buttons, and a footer with four social links and a placeholder logo), About (with a photo and its credit, in a Media component), Our team, Careers, Get involved, Volunteer, Donate, Contact, Privacy policy and Terms and conditions pages (each with a few paragraphs of placeholder text to search), a Components page with one of every component, to see how each looks, its Accordion shown to search engines as FAQs, and a YouTube and a Vimeo video in a Media component (Blender's open films Big Buck Bunny and Elephants Dream, under Creative Commons Attribution licences, credited, the Vimeo one with a poster) (About, Get involved and News have a summary and photo on their Listing tabs, for cards), Page not found and Something went wrong error pages, a News page with 20 articles to list, filter and page through (each with a photo and summary on its Listing tab, from [Picsum](https://picsum.photos), free to use under the Unsplash licence, with its alt text and its photographer's credit), and the Shared folder's 5 authors and 5 tags (see [Pages and shared content](#pages-and-shared-content)). The Translation section's dictionary items hold the site's own text, such as "Skip to content" and the search page's labels, in English (United Kingdom). The "Example form" has one of each Umbraco Forms field type, to style and test with, except the three reCAPTCHA types, which show an error until their keys are configured. Whenever a build finds no local database, it prepares that ZIP for Umbraco Deploy to import on the next startup, so everyone who clones the site gets the same content on their first run. To get it again, stop the site, run `npm run reset` (which deletes `umbraco/Data/`), and run the site.

This happens only in Debug builds and only with `appsettings.Development.json`, which turns on Deploy's `ImportOnStartup`. Servers never import it. Deploy imports content before it deploys the schema from git, so the build also zips `umbraco/Deploy/Revision` and that's imported first.

Make the starter content this site's own: build it in your local backoffice, then replace `starter-content.zip` with an export.

1. In the content tree, media library, forms and the Translation section's dictionary, choose **Add to Export Queue** on each item, with its subitems.
2. Open the Deploy overview and its **Export** tab. Turn on **Include content dependencies** and **Include content file dependencies** (the media files). Leave both **schema** options off: schema only comes from git.
3. **Export to Zip**, then copy the ZIP from `umbraco/Data/TEMP/Deploy/Export/` over `starter-content.zip`.

If an import fails, Deploy leaves `umbraco/Deploy/import-*.zip` in place and the site fails to start. Check the log, then delete those files.

## Front end

The front end is in `src/ElevatorSite.UI`. `src/main.ts` is the entry point and imports `src/main.css` and the scripts, which are in `src/scripts/`, such as `gallery.ts`, the Gallery's. Scripts that add something to the page are [Lit](https://lit.dev) elements, such as `<elevator-gallery>`, which render in the light DOM (`createRenderRoot()` returns the element), so the site's CSS styles what they render, and the server renders the content they work with, so it's there without them. `main.css` sets up Tailwind CSS and imports the site's styles, which are in `src/styles/`, one file per topic (`layout.css`, `typography.css`, `header.css`, `umbraco-forms.css` and so on). The site starts with a plain, grey look: Tailwind's system fonts and grays, white cards and panels with thin borders and rounded corners, and dark primary buttons. A design replaces it by changing the colour tokens (below), then the files. Add a file for each new topic in `src/styles/` and import it in `main.css`, and a script in `src/scripts/` and import it in `main.ts`. Files in a `static/` folder, such as fonts and SVGs, are copied to `/assets/` as they are.

- **There's no dev server.** `dotnet build` and `dotnet run` build the front end whenever it has changed, so the site always serves real, built files, locally and on servers alike.
- **While you work on the front end**, run `npm run ui:watch` alongside the site, and refresh the browser to see changes.
- **Tailwind finds class names** in `ElevatorSite.Web/Views` and `ElevatorSite.Core`, so changing a view rebuilds the CSS on the next build. Add other places with `@source` in `main.css`.
- **Form controls** get a consistent base look from Tailwind's forms plugin (`@plugin` in `main.css`), which `layout.css` rounds off with the colour tokens, and `umbraco-forms.css` lays out Umbraco Forms' default theme around them: a readable width, labels above the controls, spacing, choice lists, where messages go (in the `error` colour), and the submit button, a `button-primary`.
- **Colours** are a handful of named tokens in `main.css`'s `@theme`, by what they're for: `page`, `surface`, `tint`, `ink`, `body`, `muted`, `subtle`, `line`, `line-strong`, `primary`, `primary-hover` and `error`. Each is a utility too (`bg-page`, `text-ink`, `border-line`). They start as Tailwind's grays, so a design changes them there and the whole site follows.
- **The page** (`layout.css`): the main content is in `.site-main`, up to 1600px wide with gutters that grow with the screen, and things on a page (components, an article's header) are spaced apart. Every focusable thing gets the same outline from the keyboard, and links in text (with no classes) are underlined.
- **Text** (`typography.css`): semibold headings in the `ink` colour, from H1 (48px on large screens) to H4 (18px), body text in `body`, and the `.lead` intro in `muted`. Rich text (`.rich-text`, from `<elevator-rich-text>`) gets space between its paragraphs and list bullets.
- **Buttons** share one base, the `button` utility in `button.css`: `class="button"` on a `<button>` or a link, or `@apply button` in CSS. On its own it's outlined. `button-primary` fills it with the `primary` colour, for the main action, such as Forms' submit, and `button-light` makes it white, for a dark background. The variants only set colours, so `class="button button-primary"`. Two more utilities sit beside it: `icon-button`, a square button with only an icon (an `<svg>` from the sprite, with a screen reader label), such as the header's Menu and Search, and `pill`, a small rounded link that's filled in when it's selected (`aria-current`), for the Article List's tags and the Search page's filters.
- **The layout links `main.css` and `main.js`** with `asp-append-version`, which adds a version to the URL so browsers fetch the file again when it changes. Keep those entry names.
- **Browsers keep versioned files for a year** without checking them again: any static file requested with a `v` in its query string, such as `main.css` (Core's `VersionedFilesComposer`), and resized media images, whose URLs change with the image (`Umbraco:CMS:Imaging:Cache:BrowserMaxAge` in `appsettings.json`). Files without a version, such as `icons.svg`, are checked each time.
- **`wwwroot/` is build output.** It's git-ignored and emptied on every build, so never edit it.
- **Icons are symbols in `static/icons.svg`**, served at `/assets/icons.svg`. Add an icon as a `<symbol>` with an `id` and a `viewBox`, drawn in `currentColor` so text colour classes colour it. Editors pick icons with the Elevator Icon Picker property editor; see [`<elevator-icon>`](#views-and-elevator-tag-helpers).

## Backoffice branding

Brand the backoffice with the files in `src/ElevatorSite.Web/wwwroot/umbraco/branding/`. No settings need to change.

- **Header colours:** set the `--uui-color-header-*` variables in `theme.css`. Yoyo.Elevator.Core loads that file into the backoffice and the login screen.
- **Login screen curves:** `theme.css` hides the curves Umbraco draws over the background image (`--umb-login-curves-display`). To keep them, remove that line, and set their colour with `--umb-login-curves-color`.
- **Login screen:** replace `login-background.avif`, `logo.svg` (shown on the background) and `logo-alt.svg` (shown on light backgrounds, e.g. on small screens), keeping their names. They're set by `LoginBackgroundImage`, `LoginLogoImage` and `LoginLogoImageAlternative` under `Umbraco:CMS:Content` in `appsettings.json`, as paths relative to `/umbraco/`. To use other file names or formats, change those settings too.

## Views and Elevator tag helpers

Elevator's tag helpers are available in every view (registered in `Views/_ViewImports.cshtml`).

**`<elevator-heading>`** renders an Elevator Heading property as the element the editor chose. Other attributes, like `class`, are passed through, and nothing is rendered when there is no text to show. Put a fallback in the tag, to show when the heading has no text, such as the page's name: it goes in the element the editor chose, or in `h1` when no heading was saved:

```cshtml
<elevator-heading value="@Model.Heading" class="text-h2" />
@* <h3 class="text-h2">Welcome</h3> *@

<elevator-heading value="@Model.Heading">@Umbraco.AssignedContentItem.Name</elevator-heading>
@* with an empty heading set to h2: <h2>Home</h2> *@
```

**`<elevator-icon>`** renders an Elevator Icon Picker property as an inline SVG that uses the icon's sprite symbol. Other attributes are passed through, and nothing is rendered when no icon is picked. Icons are hidden from screen readers unless you give a `label`, so add one when the icon is the only thing saying what something is, such as an icon-only link:

```cshtml
<elevator-icon value="@Model.Icon" class="size-5" />
@* <svg class="size-5" aria-hidden="true"><use href="/assets/icons.svg#arrow-right"></use></svg> *@

<a href="@linkedInUrl"><elevator-icon value="@Model.SocialIcon" label="LinkedIn" class="size-6" /></a>
@* <a href="…"><svg role="img" aria-label="LinkedIn" class="size-6"><use href="/assets/social.svg#linkedin"></use></svg></a> *@
```

**`<elevator-rich-text>`** renders a Rich Text Editor property as the editor wrote it, in a `<div class="rich-text">` to style it by. Other attributes are passed through, a `class` is added after `rich-text`, and nothing is rendered when the text is empty, including when it has tags but no words, image, video, audio or iframe (`<p></p>`):

```cshtml
<elevator-rich-text value="@Model.Text" class="max-w-prose" />
@* <div class="rich-text max-w-prose"><h2>About us</h2><p>…</p></div> *@
```

To check for rich text yourself, use `IsEmpty()` and `IsNotEmpty()`, which work on the property the same way (`@if (Model.Content.Text.IsNotEmpty())`) and treat `<p></p>` and `<p>&nbsp;</p>` as empty, but not an image without any text. Wrap `<elevator-rich-text>` in that check when other markup around it, such as `<elevator-component>`, should disappear too.

**`<elevator-link>`** renders one of a Multi URL Picker's links (Umbraco's `Link`) as an `<a>` with its URL and target. The link's name is its text, unless the tag has content of its own. A link that opens in a new tab gets `rel="noopener noreferrer"`, unless you give a `rel`. Other attributes are passed through, and nothing is rendered when the link has no URL, such as a page that has since been unpublished:

```cshtml
@foreach (var link in Model.Links)
{
	<elevator-link value="@link" class="button" />
}
@* <a class="button" href="https://example.com" target="_blank" rel="noopener noreferrer">Example</a> *@

<elevator-link value="@link"><elevator-icon value="@Model.Icon" /> Read more</elevator-link>
```

An Elevator Icon Picker data type picks from `/assets/icons.svg` unless its **Sprite** setting names another file, such as a separate `social.svg` for a smaller set of icons. Only the icon's name is saved, so moving a sprite means changing the data type, not the content.

**`<elevator-image>`** renders an image from a Media Picker as an `<img>` in WebP at several widths (400, 800, 1,200, 1,600 and 2,400 pixels, never wider than the original), so the browser loads the smallest that fills the space it's shown in. It has `width` and `height`, so the page doesn't jump as it loads, its Alternative text and `loading="lazy"`; an `alt` or `loading` of your own wins, and other attributes are passed through. An SVG is rendered as it is, and nothing is rendered without media. Give an `aspect-ratio` to crop it around its focal point, or a `crop` to use one of the Image Cropper's crops, which editors can adjust on each image in the media library (add crops to the **Image Cropper** data type; an image without that crop falls back to the aspect ratio). `sizes` tells the browser how wide it's shown, and is the image's own width by default (`auto`) where the browser supports that, or the screen's:

```cshtml
<elevator-image value="@Model.Image" aspect-ratio="16/9" sizes="auto, (min-width: 64rem) 33vw, 100vw" />
<elevator-image value="@Model.Photo" crop="square" />
<elevator-image value="@Model.Background" alt="" loading="eager" fetchpriority="high" />
```

Use it for every image from the media library, rather than `<img>` and `GetCropUrl`. Cards, the Hero, the Gallery and the `_Media` partial all do.

### Writing views

- **Reduce nesting as much as possible.** Return early instead of wrapping the markup in an `@if`: `@if (Model.Content.Text.IsEmpty()) { return; }`, then the markup. Use a `@{ }` block only when a view needs code of its own.
- **Put common usings in `Views/_ViewImports.cshtml`.** A `@using` stays in a view only when that view alone needs it.
- **Use the generated models, not alias strings.** Read `Model.Content.Text`, not `Value("text")` or `HasValue("text")`.
- **Put the site's own text in the Dictionary**, not in the view (see below).

### Text and translations

The text the views write themselves, such as "Skip to content", the search page's labels and the pagination, comes from the Translation section's dictionary items, so editors can change it and a site can translate it. Each view reads its item with an English default: `@Umbraco.GetDictionaryValueOrDefault("Footer_BackToTop", "Back to top")`. A site without the item shows the default, so nothing breaks before it's added.

- **Keys** are `Area_Thing`, such as `Search_Label` and `Pagination_Previous`, under an item for their area (`Search`, `Pagination` and so on).
- **Values filled in** are `{0}`, `{1}` and so on, read with `string.Format`, such as `Pagination_PageOf`, "Page {0} of {1}". Wording that changes with a number or a choice has an item for each case, so each language can word it its own way: the search summary has `Search_Results_One`, `Search_Results_Other` and an `_InFilter` item of each.
- **Scripts** get their text from the view, as attributes: `<elevator-gallery previous-label="…">`.
- **Dictionary items are content** (`TransferDictionaryAsContent`), so a release never overwrites an editor's wording. New sites get them from the starter content, and they move between environments in the backoffice, like content.

To add some text, read it in the view with its English default, add its item in your local Translation section, and add it to the starter content. Existing sites show the default until someone adds the item, so list new keys in the release notes.

### Umbraco Forms

Render a form from a Form Picker property with the `_Form` partial. It renders nothing when no form is picked:

```cshtml
<partial name="_Form" model="Model.Form" />
```

Use the `<partial>` tag helper as shown, not `Html.Partial`, which replaces a null model with the page's own. Forms' scripts load only on pages that render a form: `_FormScripts`, at the end of `<body>` in `Shared/_Layout.cshtml`, adds them after every form on the page.

Forms renders with its default theme, which ships inside the Forms package. Avoid overriding its views. Where a site really needs to, copy only that view from the [Forms default theme](https://docs.umbraco.com/umbraco-forms/developer/themes) into `Views/Partials/Forms/Themes/default/`, keeping its path. Don't create other themes: a site uses one.

The default settings for new forms are in `appsettings.json` under `Umbraco:Forms`: no Forms stylesheet, entries kept for 30 days, and optional fields marked "(optional)". Old form versions are deleted after 90 days, matching Umbraco's content history.

For a list field (a dropdown, checkboxes or radio buttons), the **List of values** prevalue source lets editors type its values in, one per line: `value`, or `value, label` when the label differs, e.g. `uk, United Kingdom`. Put a value with a comma in double quotes, as in CSV: `"a,b,c", A, B, C` has the value `a,b,c` and the label `A, B, C`. Create one under Forms > Prevalue sources, then choose it on the field. It's `ElevatorSite.Core/Forms/ListOfValuesPrevalueSource.cs`, registered in `SiteComposer`.

### Cards

Render a card, a heading that links somewhere with an optional image, description, date and tags, with the `_Card` partial, and a grid of them with `_CardList`. Their models are in `ElevatorSite.Core/Cards`: a `Card` for each, and a `CardListViewModel` for the list, whose `HeadingElement` (`"h2"` unless you give one) is used for every card's heading, e.g. `"h3"` under a component's own heading, or `"p"` when the cards shouldn't add headings to the page:

```cshtml
@{
	var cards = new CardListViewModel([.. articles.Select(article => article.ToCard())], "h3");
}
<partial name="_CardList" model="cards" />
```

`ToCard()` makes a page's card from its [Listing tab](#pages-and-shared-content): its Listing heading (or name), Listing summary and Listing image, with an Article Page's date and tags. The Article List, the Cards component and the main navigation's promos all use it. A card's image is cropped to 16:9 around its focal point, loads lazily, and has its Alternative text (see [`<elevator-image>`](#views-and-elevator-tag-helpers)).

A card is a white box with a thin border and rounded corners, its image filling its top at 16:9, its tags as small grey pills, and a shadow when it's hovered. The whole card is its link's target. Their styles are in `src/ElevatorSite.UI/src/styles/card.css` (`.card-list`, `.card` and its `.card__…` parts). `_CardList` renders nothing when there are no cards.

### Layout and header

`Shared/_Layout.cshtml` wraps every page: a "Skip to content" link first, hidden until it's focused, then the `_Header` partial, then the page inside `<main id="main" class="site-main">`, which the skip link jumps to. The header shows the **Logo** from the Header tab of [Settings](#pages-and-shared-content) (an image or SVG, picked with the **Logo Picker** data type), linking to the home page, with the **Site name** as its alt text. Without a logo it shows the Site name as text, and without that, the home page's name. After the main navigation (below), the **Call to action links** on the same tab are shown as `button`s, such as Sponsor and Donate. The last one, or the only one, stands out: `.main-navigation__action:last-child` makes it a `button-primary`. They're part of the main navigation's markup, so on small screens they're at the top of the menu, except the last, which stays in the header beside the Search and Menu buttons. The header is a white bar that stays at the top as the page scrolls, with its content (`.site-header__inner`) lined up with the page's. Its styles are in `src/ElevatorSite.UI/src/styles/header.css` (`.skip-link`, `.site-header` and `.site-header__logo`).

The header's **main navigation** (the `_MainNavigation` partial) is the **Main navigation** on the Header tab of Settings, a Block List of **Navigation Items** (`navigationItem`, in the Settings folder of Document Types). Each item has:

- **Link**: the item itself, always a link. Its name is its text. An item without a link is left out.
- **Links**, **Text**, **Text link** and **Promo**: any of them gives the item a panel, opened by a toggle beside its link, with the text and the text link (shown as a `button`), then the links, then the promoted page as a [card](#cards).

The panels are `<details>`, so they open and close without a script, and they share a `name`, so opening one closes the others. Clicking elsewhere or pressing Escape doesn't close one. A link without a URL, such as an unpublished page, is left out. The link to the current page has `aria-current="page"`, and an item's link has `aria-current="true"` on the pages below it. The styles are in `src/ElevatorSite.UI/src/styles/navigation.css`. From `lg`, the items are small, each with a chevron when it has a panel, and a light background (`tint`) when it's hovered, current or open. An open panel drops below the header, lined up with the page, in three columns: the intro on the page's colour, the links, then the promo.

Below `lg`, the same `<nav>` is a **popover** below the header: the **Menu** icon button opens and closes it (showing a close icon while it's open), and so does Escape, with no script. The call to action buttons come first, full width, then the items, one per row, with their panels opening in place under their links, and the page behind doesn't scroll. There's one copy of the navigation's markup for every screen size. To switch at another width, change the `lg` variants in `navigation.css`.

Last in the header, after the navigation (and next to the Menu button on small screens), a **Search** icon button (the `_HeaderSearch` partial) opens a panel below the header with a search form for the **Search page** picked on the Header tab of Settings (the **Search Page Picker** data type, which only picks Search Pages). The form sends what's searched for to that page as `?q=`, which shows the results (see [Search](#search)). The search box is focused as soon as it opens, and the **Close** icon button, Escape or a click outside closes it, with no script. Without a Search page, or with one that isn't published, there's no Search button. The starter content's is "Search". Its structure is in `header.css` (`.header-search`).

Before the Search button, on a site with more than one language, a **Language** icon button (the `_LanguagePicker` partial) opens a list of the site's languages below it, each named in itself, such as "English" and "Français", with the current one ticked. Each links to the page in that language, or to that language's home page when the page isn't published in it. On an error page, each links to its language's home page. The site's languages are the ones its home page is published in. With only one, there's no button. The links come from Yoyo.Elevator.Core's `LanguageLinks`: override its `Name` for a site with two regions of one language, such as en-GB and en-US, which would otherwise both be "English". It's a popover, like the search, placed under its button with CSS anchor positioning, and in the middle of the screen in browsers without it. Its styles are in `header.css` (`.language-picker`).

### Footer

`Shared/_Layout.cshtml` ends every page with the `_Footer` partial, built from the **Footer** tab of [Settings](#pages-and-shared-content):

- **Link groups**: a Block List of **Footer Link Groups** (`footerLinkGroup`), shown in columns, each with a **Heading** over its **Links**. Give a group a **Heading link** to make its heading a link: the Heading is then the link's text, or the link's name when the Heading is empty.
- **Logos**: images or SVGs, such as a regulator's or B Corp's (the **Logos Picker** data type). Each one's alt text is its Alternative text in the media library.
- **Social links**: links to the site's profiles. A link to Bluesky, Facebook, Instagram, LinkedIn, Pinterest, X (or Twitter) or YouTube shows that site's icon, found by the link's domain by Core's `SocialIcons`, with the link's name (or the site's) as its label for screen readers. A link to any other site shows its name. The icons are Core's sprite (from [Simple Icons](https://simpleicons.org), CC0), served at `/App_Plugins/Yoyo.Elevator/social.svg`. To use your own icons, or add a site, set `SocialIconOptions` in `SiteComposer`:

  ```csharp
  builder.Services.Configure<SocialIconOptions>(options =>
  {
  	// Your own sprite for every site, with the same symbol ids as Core's, such as "linkedin".
  	options.SpritePath = "/assets/social.svg";

  	// Another site, or a different icon for one, optionally from a sprite of its own.
  	options.Sites["mastodon.social"] = new("mastodon", "Mastodon", "/assets/more-social.svg");
  });
  ```
- **Text**: rich text at the bottom, such as the copyright and registration details. `{year}` becomes the current year and `{site_name}` the Site name (`GetSiteName()`, which falls back to the home page's name), e.g. "{site_name} © {year}. All rights reserved.".
- **Legal links**: links below the text, such as the privacy policy.

A **Back to top** link (`href="#top"`, which browsers treat as the top of the page) sits beside the social links. Links without a URL, such as unpublished pages, are left out. The footer is a white band with its content lined up with the page's: the link groups under small capitals headings, the social icons, then the small print under a line. Its styles are in `src/ElevatorSite.UI/src/styles/footer.css`.

## Pages and shared content

Every page type except the Error and Search Pages has two compositions, from the Compositions folder under Pages: the **Listing Composition** and the [SEO Composition](#seo-and-sharing). The **Listing** tab is how a page appears in lists elsewhere on the site, such as [cards](#cards): a **Listing heading** (or the page's name), a **Listing image** and a **Listing summary**. The image and summary also fill in the page's sharing image and meta description when its SEO tab leaves them empty.

- **Content Page** (`contentPage`) is a page built from components. It can sit under the home page and under other Content Pages, to any depth.
- **Article Listing Page** (`articleListingPage`), such as News, holds **Article Pages** (`articlePage`), which the backoffice shows as a list view. An Article Page has an **Article title** (its title wherever it's shown, or the page's name when empty, from `ArticlePage.Title`), a **Date** (shown to readers, and the order articles are listed in; an article saved without one gets today's, from `ArticleDateDefault` in `ElevatorSite.Core/Articles`), **Authors** and **Tags**. Its view starts with a fixed header showing all four, the title as the page's `h1`, so articles don't need a Page Heading component. The header's styles are in `src/ElevatorSite.UI/src/styles/article.css`: the date and authors in small print, and the tags as small grey pills, like a card's. The listing page shows its articles with an [Article List](#article-list) component.
- **Settings** (`settings`), under Home, holds the site's own settings, such as its **Site name**, in tabs by feature. It has no page of its own. Read it from any page with `GetSettings()` (in `ElevatorSite.Core/Models/SettingsExtensions.cs`), which finds the first Settings under that page's Home, so each site in a multi-site install has its own: `Umbraco.AssignedContentItem.GetSettings()?.SiteName`. A site can have one for all its home pages instead (see [Home pages and settings](#home-pages-and-settings)).
- **Error Page** (`errorPage`), under Home, is a page built from components, like a Content Page, shown when something goes wrong. It has no Listing or SEO tab: it always has `noindex` and is never in the sitemap. The **Not found page** on Settings' **Errors** tab (the **Error Page Picker** data type, which only picks Error Pages) is shown, with a 404 status, whenever nothing matches the requested URL, for the requested domain's site. Without one, Umbraco shows its own "Page Not Found". The **Error page** on the same tab is shown, with a 500 status, when a page fails, such as from a bug in one component. The failed request is handled again at `/__error`, and the address bar keeps the original URL. When there's no Error page, or it fails too, the static `wwwroot/errors/500.html` is shown instead, so keep that page self-contained. Error pages only apply outside Development, where ASP.NET Core shows the exception. All of this comes from Yoyo.Elevator.Core (see [Core features](#core-features)), which reads both pickers through `IErrorSettings`. The starter content's are "Page not found" and "Something went wrong".
- **Search Page** (`searchPage`), under Home, is a page built from components, like a Content Page, with a search form and results below them (see [Search](#search)). It has an SEO tab but no Listing tab, and always has `noindex`. The starter content's is "Search", at `/search/`.
- **Shared** (`sharedFolder`), at the root next to Home, holds content that's used across the site rather than shown as pages: **People** (a People Folder of `person`s, picked as authors) and **Tags** (Tag Folders of `tag`s, which can be nested to group them, such as Tags > Article tags). The Person Picker and Tag Picker data types only pick those types.

**Everything is ready for more languages.** Pages, Settings, tags and components vary by culture, so a site can add a language in **Settings** › **Languages** later without changing its schema. Give each language its own URL in Home's **Culture and Hostnames**, such as `example.com/` for English and `example.com/fr/` for French, and the header gets a [Language button](#layout-and-header). Only text varies: text, rich text, headings and links, including the SEO and Listing tabs' text. Media, pickers, dates, numbers, toggles and the Block Lists themselves are shared by every language. Components vary block by block, so a page's components are the same in every language, each with its own text. People, folders, Component Settings and Scripts don't vary. The starter content is in English (`en-GB`), the default language.

Images and SVGs in the media library have the **Media Details** composition (`mediaDetailsComposition`, in **Custom** › **Compositions** in Media Types), which adds an **Alternative text** and a **Credit**. The Alternative text is only ever the image's `alt`, and is left empty when it's only decorative. The `_Media` partial shows the Credit under the image, in a `figcaption`. Cards, the Hero and the header logo don't show it.

### Videos

Videos are media items, so editors add one to the media library once and then pick it wherever media goes: the Media, Promo, Text & Media and Gallery components. There are two media types:

- **Video** (`umbracoMediaVideo`), an uploaded file such as an MP4, played in a `<video>` with the browser's controls.
- **Online Video** (`onlineVideo`, in the **Custom** folder of Media Types), a YouTube or Vimeo video, which can go in media folders, from a link to it in **Video URL** (the **Video URL** data type, Core's Elevator Video URL property editor): a watch, share (youtu.be), Shorts or live link, a Vimeo page or player link (an unlisted video's too), or just the video's ID. The editor only saves a link that one of Core's video providers knows (`IVideoParser`), and in views the property is that `Video`.

Both have a **Credit**, shown under the video like an image's, and an optional **Poster**, an image shown until the video plays, sized for the screen like any other image. Either is shown as its poster with a play button, in a link to the video (its file, or its page on YouTube or Vimeo), so they look and work the same. `<elevator-video>` (`src/ElevatorSite.UI/src/scripts/video.ts`) makes the link a button, which Space plays too, and plays the video in place, straight away: an uploaded one in the `<video>` under the poster, which then shows its controls, and an online one in the player it swaps in, YouTube's privacy-enhanced (`youtube-nocookie.com`) player or Vimeo's with tracking off. Nothing loads from YouTube or Vimeo until a visitor clicks, which is faster and keeps their cookies off the page. Without a poster, an uploaded video shows its first frame, a YouTube video its thumbnail (YouTube's HD one when it has one, which `<elevator-video>` swaps in once it loads; otherwise a smaller one, so a poster looks sharper), and a Vimeo video a dark background, since Vimeo's thumbnails need an API call. The media's name is the player's title and the play button's label, so name it after the video. The `_Video` partial renders both types (`<partial name="_Video" model="media" />`), and `_Media` uses it. Its styles are in `src/ElevatorSite.UI/src/styles/video.css` (`.video`, `.video__link` and `.video__play`). The players' and thumbnails' domains are in the default [Content Security Policy](#security).

To support another platform, implement Core's `IVideoProvider`, which has the platform's `Name` and finds a `Video` (its player, its page, a thumbnail, the player's URL without its settings, for structured data, and a sharper thumbnail it may not have) from a link, and register it in a composer with `builder.Services.AddSingleton<IVideoProvider, WistiaVideoProvider>()`. Core's YouTube and Vimeo providers are asked first, and the Video URL editor then accepts its links, and names it among the sites it lists when a link isn't to a video, and `_Video` shows its videos, with no change to the schema. Then add its player's domain to `frame-src` (and its thumbnails' to `img-src`) in CSP Management, and, so the gallery can pause it, its pause message to `pause()` in `video.ts`.

The Hero's background can only be an uploaded video (the **Background Media Picker** data type), since a YouTube or Vimeo player can't play silently behind text.

## Components

Pages are built from **components**: blocks in the **Components** Block List, which a page gets by using the Components Composition (`componentsComposition`). Render it in the page's view:

```cshtml
@await Html.GetBlockListHtmlAsync(Model.Components)
```

Editors can hide a component without deleting it: the eye in its action bar (from the [Hide It](https://github.com/andreaslborg/HideIt) package) sets the Component Settings **Hide** property (`hideIt`), and the component is dimmed in the backoffice. Hide It filters hidden blocks out of the Block List before views see them, so views need nothing for it. A component without Component Settings as its settings, or a settings type composing it, has no eye.

To add a component:

1. Create an element type in the **Components** folder of Document Types, with the alias `{name}Component`. Leave each property's label on the left, except a Block List's or Rich Text's, which go on top (**Label above** in the property's settings) for the width. This goes for every document type.
2. Add its view as `src/ElevatorSite.Web/Views/Partials/blocklist/Components/{alias}.cshtml`, inheriting `UmbracoViewPage<BlockListItem<{Name}Component>>`. Name the file exactly like the alias, including its case: Linux servers are case-sensitive. Wrap its markup in `<elevator-component value="@Model">`, as below.
3. Add the element type to the allowed blocks of the **Components Block List** data type (in the `Custom` folder of Data Types), with **Component Settings** (`componentSettings`) as its settings and `{elevatorComponent:}` as its label. Keep the allowed blocks in alphabetical order by name, which is the order editors see them in.

#### Rendering a component

Every component's view wraps its markup in `<elevator-component value="@Model">`, so they're all rendered the same way:

```cshtml
<elevator-component value="@Model">
	<elevator-heading value="@Model.Content.Heading">@Umbraco.AssignedContentItem.Name</elevator-heading>
</elevator-component>
```

```html
<section id="component-3f2b8c1d5a4e4c7b9d6f0e1a2b3c4d5e" class="component component-page-heading">
	<a class="anchor" id="contact"></a>
	<h1>Welcome</h1>
</section>
```

- **The id** comes from the component's key, and **the classes** from its element type alias: `component`, then `component-` and the alias in kebab case without `Component` (`pageHeadingComponent` becomes `component-page-heading`). Style a component with those. Other attributes pass through, and your `class` is added after Elevator's.
- **The anchor** is the Component Settings **Anchor**, rendered first as `<a class="anchor" id="…">`, so a link to `#contact` jumps to it. It's read from the settings property with the alias `anchor`, so keep that alias. Settings are optional on a block, and so is the anchor.
- **A component with nothing to show** renders nothing at all: return before `<elevator-component>`, as `formComponent.cshtml` and `textComponent.cshtml` do.

Properties are never mandatory. A component without enough to show, such as a Form with no form chosen, renders nothing, so its view checks for empty values (as `formComponent.cshtml` does), and its label says what's missing.

#### Block labels

`{elevatorComponent:}` labels a block in the backoffice with its component's name and a preview of its content, e.g. "Page Heading: Welcome". In a block list that allows only one element type, such as an Accordion's items, the name says nothing, so the label is just the preview, e.g. "1998: Founded", or the warning, and only the name when it has neither. The preview is found by convention, not by the component's type: the text of its `heading` or `text` property, otherwise the name of its `form` (a Form Picker (Single), looked up from the form's key), otherwise the first of its `links` (its name, or its URL when it has no name) and how many more there are, e.g. "Hero: Contact (+1 link)", otherwise the name of the first of its `media` and how many more there are, e.g. "Media: Logo (+2 items)", otherwise its `items`: the first one's `heading` or `text` and how many more there are, e.g. "Accordion: Item 1 (+2 items)", or how many there are when the first has no text. Give a new component's properties those aliases and its label works without any code. A component also gets a "No content" warning tag when it won't show anything: when every property is empty (no text, no heading, no items, no form), which includes an Accordion Item with neither. A true/false, such as "Media on the right", is an option rather than content, so it doesn't count. Every component that can be empty is marked the same way; Article List and Page Heading never are, since they always show something.

A component whose label needs more than that is handled in one file, `src/ElevatorSite.Web/wwwroot/App_Plugins/ElevatorSite/component-labels.js`. Umbraco loads that folder as a package, so it needs no Node. The file exports a function that switches on the component's element type alias, so adding a component means adding a `case`, and nothing is registered per component:

```js
export default ({ alias, preview, pageName }) => {
	switch (alias) {
		case "pageHeadingComponent":
			return preview ?? pageName;
	}
};
```

It gets the component's `alias`, its property values (`component`), the page's name (`pageName`) and what the conventions found (`preview`). Returning nothing keeps `preview`, and returning a string replaces it. Returning `{ preview, warning }` can also change the warning: `warning: null` shows none, which the Article List case uses, since it always shows articles. The Cards and Embed cases use `warning: "No content"` when they won't be shown despite having some content: Cards with text but no pages, and an Embed with a name but no code. Page Heading's case shows the page's name when its heading is empty, as its view does.

`umbraco-package.json` in that folder registers the file once, as an `elevatorComponentLabel` extension. Change its `version` when you change `component-labels.js`, so editors' browsers fetch it again.

All of it is schema, so make the changes locally and commit the `.uda` files, the generated models, the view and any label together. The components so far are `pageHeadingComponent`, which renders the page's heading, or the page name when the heading is left blank, `formComponent`, which renders an Umbraco Forms form with the `_Form` partial (see [Umbraco Forms](#umbraco-forms)), and `textComponent`, which renders its rich text as the editor wrote it. Its editor is the shared **Rich Text (Basic)** data type; see [Rich text](#rich-text). `accordionComponent` has optional text above a block list of `accordionItem`s (a heading and rich text each), and renders each item as a `<details>` element, so it opens and closes without any script. Each item's heading is an Elevator Heading limited to H2 to H4 (the **Heading H2-H4 (default H3)** data type), so editors choose its element. An item without a heading or without text is left out. Its settings are the **Accordion Settings**, which compose the Component Settings and add **Show as FAQs**, which tells search engines the items are questions and answers (see [Structured data](#structured-data)). A component needing settings of its own can do the same. Its styles and animation are in `src/ElevatorSite.UI/src/styles/accordion.css` (`.accordion`, `.accordion__summary` and `.accordion__content`): the items together make one white box, with a line between each and a chevron that turns over. The height animation uses CSS (`::details-content`), so a browser without it opens and closes without animating. `embedComponent` renders its **Embed code** (a Textarea) exactly as pasted, so it can hold a video, map or widget; its **Name** appears as an HTML comment and is its block label. With no name, the label shows the start of the embed code, and without code it's marked "No content", since it isn't shown (both are overrides in `component-labels.js`). `mediaComponent` renders each of its images, SVGs and [videos](#videos) with the `_Media` partial (`<partial name="_Media" model="media" />`), which you can use for any Media Picker. `heroComponent` has rich text, links shown as `button-light`s, and one background image or uploaded video (the **Background Media Picker** data type, which leaves out YouTube and Vimeo), which fills the component behind the text (an image has no alt text and a video plays silently on a loop, its Poster showing while it loads). It's a dark band across the full width of the page, with the text centred in white over the media, darkened so it stays readable, or over the `primary` colour without media. As a page's first component, it meets the header. Its styles are in `src/ElevatorSite.UI/src/styles/hero.css` (`.component-hero`, `.hero__content` and `.hero__media`). `quoteComponent` has the words quoted (a Textarea, without quotation marks, which the view adds), who said it, and optionally their role, and renders them as a `<figure>` with a `<blockquote>` and a `<figcaption>`, e.g. “A volunteer, Volunteering since 2020”. Its property for the words is `text`, so its block label shows them, and its case in `component-labels.js` puts them in quotation marks. `statisticsComponent` has optional text above a block list of `statisticsItem`s, each a **Statistic** (e.g. 700+) and a **Label** saying what it counts (both text boxes, with the aliases `heading` and `text`, so the labels show them; an item's label shows both, e.g. “700+ Horses cared for”, and so does the component's when it has no text, with how many more items there are), and renders them as a `<dl>`: each label is a `<dt>` and its number a `<dd>`, so they're read in that order, though the number is shown first. An item without both is left out. `promoComponent` has rich text, links shown as buttons (the first a `button-primary`), and an image or video, shown with the `_Media` partial, and **Media on the right** to put it on the right rather than the left. It's a white box with rounded corners, the media filling one half edge to edge, with its credit in its corner, and the text (its paragraphs smaller and muted) and buttons in the other; on small screens, the media is above. Without media, the text fills the box. Its styles are in `src/ElevatorSite.UI/src/styles/promo.css` (`.promo`, `.promo--media-right`, `.promo__media` and `.promo__content`). `textMediaComponent` has the same properties as the Promo, and the same data types, but sits on the page rather than in a box: the text and buttons beside the image or video in two columns, the media with rounded corners at 4:3, and square above the text on smaller screens. Without media, the text is at a reading width. Its styles are in `src/ElevatorSite.UI/src/styles/text-media.css` (`.text-media`, `.text-media--media-right`, `.text-media__media` and `.text-media__content`). `cardsComponent` has optional text above the pages picked (the **Page Picker** data type, which starts at the site's home page), and shows each page as a [card](#cards), in the order picked, with the `_CardList` partial. The cards' headings are `h3`s under the text, or `h2`s without it. Its block label shows the text and how many pages there are, e.g. “Cards (3 pages)”, or "No content" when there are none, since it isn't shown without them. `timelineComponent` has optional text above a block list of `timelineItem`s, each with **When** (a text box, so it can read 1998, Spring 2024 or Today), a **Heading** and rich text, and renders them as an `<ol>`, along a line with a dot for each. The items' headings are `h3`s under the text, or `h2`s without it. An item without a heading is left out, and without items the component isn't shown. `galleryComponent` has optional text above images and [videos](#videos) (the **Gallery Media Picker** data type; its property is `media`, so its label shows the first item's name and how many more there are), shown one at a time at 16:9, each with its Credit below, and an image with its Alternative text, in a strip that scrolls sideways and snaps to each slide, so visitors can swipe through them. A video plays in its slide, and pauses when the visitor moves to another. Below it are round previous and next buttons, going round at either end, either side of a dot for each slide, the one in view filled in. The view renders the slides in `<elevator-gallery>`, a Lit element in `src/ElevatorSite.UI/src/scripts/gallery.ts`, which renders the buttons and dots after them and pauses the videos, so without the script the strip still scrolls and there are no buttons. With one slide there are no buttons either, and without any the component isn't shown. Its styles are in `src/ElevatorSite.UI/src/styles/gallery.css` (`.gallery__slides`, `.gallery__caption`, `.gallery__button` and `.gallery__dot`). An item's block label shows when and its heading, e.g. “1998: Founded”, when it has both, or otherwise its heading or text, like other components, and so does the component's when it has no text, with how many more items there are, e.g. “1998: Founded (+2 items)”. The other components' styles are in `components.css`: text at a reading width, above the cards too, media and embeds with rounded corners, the quote large and centred, with who said it in small print, and the statistics in a white box, large over their labels, two to a row on small screens and then a column each, for three to five, and the timeline at a reading width, each item's when in small capitals above its heading.

#### Article List

`articleListComponent` lists Article Pages as [cards](#cards), newest **Date** first, with each article's date and tags. Its properties:

- **Article listings**: the Article Listing Pages to list the articles of. Left empty on an Article Listing Page, it lists that page's own.
- **Tags**: only list articles with any of these tags.
- **Number of articles**: list only the newest so many, e.g. the latest 3 on the home page. Empty lists them all.
- **Page size**: split the articles into pages of this many, with page links below them (`?page=2`). The links show the first and last pages and the ones around the current page, and on small screens just "Page 2 of 4" between Previous and Next. Empty shows them all on one page.
- **Filter tags**: tags visitors can filter by, shown as links above the articles (`?tag=design`, by the tag's URL name). Picking a Tag Folder offers every tag in it. Only a tag on offer is accepted, and the page links keep it.

It all happens on the server, with no script: filtering and paging reload the page. The query string is the page's, so two Article Lists with filters or pages on one page would follow the same `?tag=` and `?page=`.

The articles come from **Umbraco Search** (its Examine provider), in one query, through `ArticleSearch` in `ElevatorSite.Core/Articles`. A picker property is indexed by its items' keys, so tags are filtered by key. Sorting by a property's field only works once it's declared sortable, as `SiteComposer` does for the Article Page's `date`. **After changing those field options, rebuild the indexes:** stop the site, delete the `Umb_*` folders in `umbraco/Data/TEMP/ExamineIndexes`, and start it again. New and republished content is indexed about a minute after it's published.

The filter is styled in `src/ElevatorSite.UI/src/styles/article-list.css` (`.article-filter`). The page links are the `_Pagination` partial, styled in `pagination.css` (`.pagination`), which the Search page uses too.

## Rich text

The Text component's editor is the shared **Rich Text (Basic)** data type, which is Tiptap. Its toolbar has the headings H2 to H4, a **Styles** menu, bold, italic, bulleted and numbered lists, and links. Change what editors can do in the data type's **Extensions** and **Toolbar** settings.

The buttons and the Styles menu do different jobs, so a heading can mean one thing and look like another: **the Heading buttons choose the element** (its meaning, for headings and search engines), and **the Styles menu only adds a class** (its look): `<h2 class="h1">`. Changing a heading's level with the buttons keeps its class.

### Styles

| Style | Added to | Result |
| --- | --- | --- |
| Looks like H1 to H4 | a heading | `<h2 class="h1">`; choosing another look replaces it, and choosing the active one removes it |
| Lead paragraph | a paragraph | `<p class="lead">` |
| Highlight | the selected text | `<span class="highlight">` |

A style only touches what it's for, so Looks like H1 can't land on the bold text or links inside a heading, or on a paragraph. To add or change a style:

1. **Add it to the menu** in `src/ElevatorSite.Web/wwwroot/App_Plugins/ElevatorSite/umbraco-package.json`, as an item with `"data": { "type": "heading", "class": "h1" }`. The `type` is what the class goes on: a block (`heading`, `paragraph`) or the inline `span`. Styles of the same type in one group are alternatives. Restart the site after changing the file, because Umbraco reads packages at startup.
2. **Style the class** in `src/ElevatorSite.UI/src/styles/typography.css`. Write it as a plain rule, not a Tailwind utility: Tailwind only generates utilities for class names it finds in the source, and the classes editors save live in content.
3. **Show it in the editor** with the same look in `src/ElevatorSite.Web/wwwroot/css/rich-text-editor.css`, which the data type's **Stylesheets** setting loads into the editor. It's plain CSS and repeats the sizes from `typography.css`, so keep the two in step.

The Styles menu is the `elevatorStyleMenu` toolbar kind from Yoyo.Elevator.Core. The data type needs the **Html Attribute Class** extension, and **Html Tag Span** for inline styles such as Highlight. Classes in text pasted from elsewhere are kept as written, so they aren't filtered yet.

## SEO and sharing

Every page type has the **SEO Composition** (`seoComposition`), which adds an **SEO** tab. Its **Search** group holds the Meta title, Meta description, Hide from search engines and Don't follow links. Its **Sharing** group holds the Sharing title, Sharing description and Sharing image. The **SEO** tab of [Settings](#pages-and-shared-content) holds the site's Title format, Default description and Default sharing image.

The `_Metadata` partial, in the layout's `<head>`, renders the page's `<title>`, meta description, canonical link, `hreflang` alternates, robots meta tag and Open Graph tags (with `og:locale`, an article's `article:published_time` and `twitter:card`), leaving out empty ones. It all comes from Yoyo.Elevator.Core (see [Core features](#core-features)): its `PageMetadataBuilder` works them out with these fallbacks:

| Field | From |
|---|---|
| Title | The Title format (`{page_name} \| {site_name}` when empty), with `{page_name}` the Meta title, an Article Page's title or the page's name, and `{site_name}` the Site name |
| Description | Meta description, then the Listing summary, then the Default description |
| Sharing title | Sharing title, then the title, before the Title format |
| Sharing description | Sharing description, then the description |
| Sharing image | Sharing image, then the Listing image, then the Default sharing image, with its Alternative text as `og:image:alt` and `twitter:image:alt` |
| Canonical URL | The page's own absolute URL, keeping only the query string parameters in `SeoOptions.CanonicalQueryParameters`: the Article List's `page`, added in `SiteComposer`. Add a parameter there when a new component's or page type's parameter should make a page of its own. Editors can't change it, because a mistaken canonical URL takes a page out of search results |
| Robots | `noindex` when the page is hidden from search engines, is an Error Page, or `Elevator:Seo:AllowIndexing` is off, and `nofollow` when its links aren't to be followed |
| Locale (`og:locale`) | The page's culture, e.g. `en_US`, which Umbraco sets for each request |
| Published time | An Article Page's Date, in UTC (left out without one) |
| Alternates (`hreflang`) | The page in each language it's published in, itself included, each with its absolute URL. Only on pages in more than one language |

Each field's fallbacks are a method of `PageMetadataBuilder`. To make a page type use one of its own properties, such as its heading as its title, override that method in a subclass, and register the subclass in a composer that composes after Core's:

```csharp
public sealed class SitePageMetadataBuilder(IOptions<SeoOptions> options) : PageMetadataBuilder(options)
{
	protected override string Title(IPublishedContent page) =>
		page is ArticlePage { ArticleHeading: var heading } && heading.IsNotEmpty() ? heading : base.Title(page);
}

[ComposeAfter(typeof(SeoComposer))]
public sealed class SeoOverridesComposer : IComposer
{
	public void Compose(IUmbracoBuilder builder) =>
		builder.Services.AddTransient<PageMetadataBuilder, SitePageMetadataBuilder>();
}
```

To change the markup, add your own `Views/Shared/_Metadata.cshtml`, which replaces Core's. Start from a copy of Core's (`src/Yoyo.Elevator.Core/Views/Shared/_Metadata.cshtml` in the Elevator Forever repo), so you keep its tags.

### Structured data

The `_Metadata` partial also renders the page's [schema.org](https://schema.org) structured data as one JSON-LD graph in a `<script type="application/ld+json">`, so search engines understand the page (with Core's `<elevator-schema value="@Model" />`, which a replacement `_Metadata` should keep). Empty values are left out, and nothing is rendered when there are no items, or on pages hidden from search engines (which ignore it there). The items come from **schema providers** in Core:

- **WebSite**, on the home page: the Settings **Site name** (or the home page's name without one) and the home page's URL, so search engines can show the name in results, with the Organization as its `publisher`.
- **Organization**, on the home page, and on any other page whose **Structured data** has an Organisation, such as About, merged with it: the Site name and the home page's URL, the Settings **Logo**, and the Settings **Social links** as `sameAs`. Other pages refer to it by its `@id`.
- **WebPage**, on every page: its title (as in its `<title>`), description and sharing image, with the same fallbacks as its metadata, its URL, its language and when it was last updated, part of the WebSite, with the Organization as its `publisher` and, below Home, its BreadcrumbList. A Search Page's is a `SearchResultsPage`, and a page whose model takes on Core's `ICollectionPage`, such as the Article Listing Page, a `CollectionPage`.
- **Article**, on Article Pages: the title as the headline, the page's URL, the Date and when it was last updated (in UTC), the Sharing image or else the Listing image (images only, not SVGs), and each of the Authors as a `Person`, with the Organization as its `publisher`, and its WebPage as the page it's the main entity of.
- **BreadcrumbList**, for every page below Home: each page from Home down to the page, with its name and absolute URL. Pages without a URL are left out.

A page's home page is the one [`SiteResolver`](#home-pages-and-settings) gives, so a page outside the home pages can still be part of a site. When there's none, or it has no URL, the page's items don't refer to a WebSite, Organization or BreadcrumbList. A page without a URL of its own has no WebPage, Article or BreadcrumbList.

A provider is a class implementing `ISchemaProvider` (in `Yoyo.Elevator.Schema`), which returns a page's items made with `SchemaItem.Create`. Each of Core's items has an `@id`, a URL naming it, such as `https://example.com/#organization`, so items refer to each other rather than repeating themselves: `{"@id": "https://example.com/#organization"}`. Core's `SchemaIds` makes them, so your own items can refer to Core's, e.g. `["publisher"] = SchemaIds.Reference(SchemaIds.Organization(homeUrl))`. Register your own in a composer with `builder.Services.AddTransient<ISchemaProvider, MyProvider>()`. To turn one of Core's off, remove it in a composer that composes after Core's:

```csharp
[ComposeAfter(typeof(SchemaComposer))]
public sealed class SchemaOverridesComposer : IComposer
{
	public void Compose(IUmbracoBuilder builder) =>
		builder.Services.Remove(builder.Services.First(service => service.ImplementationType == typeof(BreadcrumbListSchemaProvider)));
}
```

Editors can add their own items to any page in its SEO tab's **Structured data** (the **Structured Data** data type, with Core's Elevator Schema editor, on the SEO Composition), for what isn't anywhere else on the site. Each item is a schema.org type with a form of its fields. An item merges with the provider's item of its kind, field by field: what the editor fills in replaces the provider's value, and anything left blank keeps it. Its kind is its type, or the type it's a more specific version of: a page type such as an `AboutPage` merges with the WebPage, and an article type such as a `TechArticle` with the Article, and takes its place. So a Website on the home page with only an **Alternate name** still has the site's name and URL. A list, like an Organisation's profiles, is replaced whole, not added to. Leaving a field blank can't remove a provider's value; remove the provider instead (above). Items with no provider item of their kind are rendered after the providers'.

Core's types are **Website**; **Web page**, whose **Page type** makes a page an about, contact, collection or profile page; **Organisation**, with its address and contact points; **Article**, whose **Article type** makes it a news article, blog post or technical article such as a help guide; **Service**; **Product**; and **Person**, such as an article's author. A type can let editors pick its schema.org type the same way, with a field whose alias is `@type`. A field can hold items of other types, such as an Organisation's **Address** (a `PostalAddress`), its **Contact points**, or a Service's or Product's **Offers** (each an `Offer`, with a price, currency and availability). Editors add them in the same way, in a sidebar over the item's. They're rendered inside the item, e.g. `"address": {"@type": "PostalAddress", …}`, and Address, Contact point and Offer are only offered in such fields. Every value must also be visible on the page, or search engines may ignore the markup.

Add your own types, or replace one of Core's, in `wwwroot/App_Plugins/ElevatorSite/schema-types.js`, where a commented-out example adds a Software application with its offers. Each type lists its fields, each with a property editor and its schema.org name as its alias. Only editors whose values are plain text or lists of text work as they are. A field of items uses the Elevator Schema editor (`Yoyo.Elevator.PropertyEditorUi.Schema`), with the types it allows (`types`) and how many (`max`) as its config, and a type with `nested: true` is only offered in such fields. For values from content, write a provider too.

Views add items for what they render, so the items match the page, with Core's `SchemaCollector` (`@inject SchemaCollector Schema`), whose items are rendered with the providers' and merged the same way, under the editor's. They're rendered in the layout's `<head>` after the page itself, so a view in the page can add them, but the layout's own partials, such as `_Header`, can't. The Article List adds an `ItemList` of the articles it shows, each a `ListItem` with its URL, numbered from the first on the current page of results. The `_Video` partial adds a `VideoObject` for each video it plays, with its name, its Poster (or YouTube's thumbnail) as `thumbnailUrl`, when it was added to the media library as `uploadDate`, its Credit as its `description`, and an uploaded video's file as its `contentUrl` or an online one's player as its `embedUrl` (for YouTube, without the player's settings, e.g. `https://www.youtube.com/embed/{id}`). A video shown twice on a page is listed once. An image or SVG shown with its Credit, by the `_Media` partial or the Gallery, adds an `ImageObject` with its file's URL as `contentUrl` and the Credit as `creditText`, so search engines can show who it's by. An Accordion with **Show as FAQs** on adds its items to the page's `FAQPage` as its `mainEntity`, each a `Question` with its heading and an `Answer` with its text (as HTML). It merges with the WebPage, so the page becomes an `FAQPage`, unless an editor has given it another page type, and a page's accordions share one. Google only shows FAQs in its results for well-known government and health sites, but other search engines and AI assistants still read them, so use it only where the items really are questions and answers. Search engines need a thumbnail, so a Vimeo video without a Poster has none, and a Hero's background video, being decoration, has none either.

### Search engines and crawlers

**Each page has one URL, with a trailing slash.** Umbraco writes every URL with one (`Umbraco:CMS:RequestHandler:AddTrailingSlash`, on by default), and Core's `TrailingSlashComposer` redirects (301) the same URL without it, keeping the query string: `/news?page=2` goes to `/news/?page=2`. Files (a last segment with a dot, such as `/sitemap.xml`), `/umbraco`, `/App_Plugins` and `/.well-known` are left alone. It's off whenever `AddTrailingSlash` is.

**Turn off `Elevator:Seo:AllowIndexing` on QA and UAT**, in their own settings or with `Elevator__Seo__AllowIndexing=false`, so test sites stay out of search engines.

**`/sitemap.xml`** lists every published page of the site with a template, so Settings and the Shared folder's people and tags are left out, and so are pages hidden from search engines. Each has its absolute URL and the date it was last updated. It's empty when `AllowIndexing` is off. It's a route, Core's `Sitemap`, so it needs no page or template. In a multi-site install, each host gets the pages of every home page with a domain on it, in each domain's language, so a site with regions or languages on paths, such as `example.com/` and `example.com/fr/`, lists them all. A domain that's only a path, such as `/fr/`, is on every host. When none of the domains is at the host's root, the home page that's there without one is listed too, in the default language. A host that no domain names, such as localhost, gets the first home page's pages when they all have domains. To list pages outside the home pages too, override its `Pages`, and register your class after `SeoComposer`.

**`/robots.txt`** lets search engines crawl everything and points them to `/sitemap.xml` on the same domain. When `AllowIndexing` is off, it disallows everything instead. It's a route too, Core's `RobotsTxt`.

### Redirects

The Content section's **Redirects** dashboard redirects original URLs that aren't pages, such as the old site's after a move, to a page, a media item or any other URL. Umbraco already redirects a page's own old URLs when it's renamed or moved (its **Redirect URL Management** dashboard). Redirects can be added one by one, or imported from a CSV, and the dashboard lists the newest first. Tick redirects to delete them together: the box at the top ticks every redirect the search finds, on every page. Each redirect has:

- **Original URL:** a path on the site, such as `/old-page`, or the old site's full URL, whose domain is ignored. Letter case and a trailing slash don't matter, nor whether accents and spaces are encoded (`/café` is the same as `/caf%C3%A9`), and it applies on every site. Or a **regular expression** matched against the path without its trailing slash, such as `^/old-news/(.*)$`, whose groups a URL to redirect to can use, such as `/news/$1/`.
- **Match the query string:** only redirect when the query string is the original URL's, so `/page.php?id=1` and `/page.php?id=2` can go to different places. Otherwise it's ignored.
- **Exclude the query string:** leave the visitor's query string off the URL they're redirected to. Otherwise it's added, so UTM parameters and the like still attribute the visit.
- **Redirect to:** a page or media item, picked, whose URL is worked out on each visit so it survives renames and moves (a deleted or unpublished one stops the redirect), or a URL, on this site (`/news/`) or another (`https://…`).
- **Type:** permanent (301), or temporary (302) when the original URL will be back.

A redirect only applies when nothing else is at the URL, so a page always wins. Paths are matched before regular expressions, which are tried oldest first. A path without a trailing slash, like `/old-page`, is first redirected to `/old-page/` (see above), so it takes two redirects. Files that don't exist, such as `/old-page.html`, are redirected too. The dashboard won't save a redirect without an original URL or somewhere to go, with a regular expression that isn't valid, or from an original URL another redirect has.

**Export** downloads every redirect as a CSV, named with the **Site name** from the site's Settings, if it has one, and the date and time, such as `Acme redirects 2026-12-07 17-24-55.csv`, with a column for each setting: `Original URL`, `Redirect to`, `Regular expression`, `Match the query string`, `Exclude the query string` (each `Yes` or `No`) and `Type` (`301` or `302`), oldest first, the order regular expressions are tried in. A page or media item is its URL, or its UDI (`umb://document/…`) when it hasn't got one. **Import** reads the same columns, found by their headers, in any order. Only `Original URL` and `Redirect to` are needed, so a spreadsheet of old and new URLs imports as it is, and the rest take the dashboard's defaults. A `Redirect to` URL on this site that's a page or media item, or a UDI, is saved as that page or media item. A row with the original URL of a redirect already on the site updates it, and the rest are added. **Import** opens a panel to upload the file to, which then shows what importing it would do, row by row, and what changes in each redirect it updates, before anything's saved. When any row can't be imported, nothing is, and the panel lists the problems by line.

The redirects are in the database's `elevatorRedirect` table, made by Core's package migration when the site starts, so Deploy doesn't move them between environments: export them from one and import them into the other. Each server caches them, and reads them again after a change, so on a load-balanced site the other servers see a change when they restart. Code can use Core's `IRedirectService`, and the dashboard's API is at `/umbraco/management/api/v1/elevator/redirects`, for users with access to the Content section.

## Scripts

Editors add scripts, or any HTML, such as a Google Tag Manager container or a cookie banner, on a page's **Scripts** tab (the **Scripts Composition**, on Home, Content Page, Article Listing Page and Article Page; Error Pages get the home page's). Each **Script** has a **Name** (shown in the block's label and as a comment around the script in the page's HTML), the **Script** itself, added exactly as it is, a **Position**, and **Apply to descendants**:

- **Position**: the start or end of `<head>` or `<body>`, from the **Script Position** data type. The layout has an `<elevator-scripts position="…" />` for each. A script without a position isn't added, and its label says so.
- **Apply to descendants**: also adds the script to every page below. Site-wide scripts go on the home page with this on. A page gets its ancestors' scripts first, from the home page down, then its own.

Scripts aren't added locally: `appsettings.Development.json` turns off `Elevator:Scripts:Enabled`, so developers' visits stay out of the client's analytics. To test one, run with `Elevator__Scripts__Enabled=true`. Turn it off on QA and UAT too, unless the client wants their tracking tested there.

**Anyone who can edit the Scripts tab can run any code on the site**, so only trusted users should. To limit it, take the `scripts` property away from other user groups with Umbraco's property value permissions, in each user group's granular permissions.

It all comes from Yoyo.Elevator.Core: `PageScripts` works out a page's scripts, and its `Get` can be overridden like `PageMetadataBuilder` (see [SEO and sharing](#seo-and-sharing)). To rename the positions, change the data type's options and `ScriptOptions.Positions` together.

## Security

Yoyo.Elevator.Core sets these up on every site:

- **Security headers** on every response: `X-Frame-Options: SAMEORIGIN`, `X-Content-Type-Options: nosniff`, `Referrer-Policy: strict-origin-when-cross-origin`, and `Strict-Transport-Security` outside Development. Kestrel's `Server` header is left out; on IIS or Azure, remove IIS's own in `web.config`. To change them, compose after Core's `SecurityHeadersComposer` and call `builder.Services.AddSecurityHeaderPolicies(...)` with your own default policy (NetEscapades.AspNetCore.SecurityHeaders); the last one wins.
- **Data protection keys** in Umbraco's database (Umbraco.Community.DataProtection), so sign-ins and form tokens survive restarts and work across deployment slots and servers. A site's first run, and its first after an upgrade that adds this, keeps its key in memory, and logs a few "no such table: DataProtectionKeys" errors because the package creates its table a moment later. It's harmless: anyone who signs in then signs in again after the next restart.
- **Content Security Policy**, managed in the backoffice's **CSP Management** section (Umbraco.Community.CSPManager). There's a policy for the front end and one for the backoffice. They're stored in each environment's database, so Umbraco Deploy doesn't transfer them. The first time a database's site starts with Elevator's CSP, Core gives the front end's policy the default below, turned on and enforced, unless it already has sources (`CspDefaultPolicy`). It never does it again, so admins' changes stay. The backoffice's policy stays off. Leave it off: it needs `'unsafe-inline'` and `'unsafe-eval'` anyway, and can break packages.

  Each request has a nonce, which CSP Manager adds to `script-src`. The layout's `main.js`, Umbraco Forms' scripts and each `<script>` tag in editors' [scripts](#scripts) get it. With `'strict-dynamic'`, scripts those load, such as Google Tag Manager's tags, are trusted too, so a new tag needs no change to the policy. Browsers then ignore `'self'` and domains in `script-src`, so **every `<script>` in a view needs the nonce**: add `csp-manager-add-nonce="true"` to it. Inline styles get no nonce, since a nonce in `style-src` would block every `style` attribute.

  The default has these sources. Add the domains the site's embeds and other tags need, such as a map's in `frame-src`. Google Analytics with Google Signals or Ads features also needs `https://*.g.doubleclick.net` and `https://*.google.com` in `img-src` and `connect-src`:

  | Directive | Sources | For |
  |---|---|---|
  | `default-src` | `'self'` | Anything not listed |
  | `script-src` | `'self' 'strict-dynamic'` | `'self'` only for old browsers without `'strict-dynamic'` |
  | `style-src` | `'self' 'unsafe-inline'` | Inline `style` attributes, from Forms and views |
  | `img-src` | `'self' data: https://*.google-analytics.com https://*.googletagmanager.com https://i.ytimg.com` | Media, the form select's arrow, Google Analytics 4, and YouTube thumbnails for [online videos](#videos) |
  | `connect-src` | `'self' https://*.google-analytics.com https://*.analytics.google.com https://*.googletagmanager.com` | Google Analytics 4 and Tag Manager |
  | `frame-src` | `'self' https://www.youtube-nocookie.com https://player.vimeo.com` | Embeds, and YouTube's and Vimeo's players for [online videos](#videos) |
  | `object-src` | `'none'` | No plugins |
  | `base-uri` | `'self'` | |
  | `form-action` | `'self'` | |
  | `frame-ancestors` | `'self'` | Only this site frames its pages, such as the backoffice's preview |

  It also turns on **Upgrade Insecure Requests**. It's enforced from the start, so a script, embed or image from another domain fails locally until its domain is added, and the browser's console says what was blocked. Each server's database starts with the same default, not your local policy, so give each server the domains you added locally (see [Setting up a server](#setting-up-a-server-qa-uat-live)). To start again from the default, import it in CSP Management (**…**, **Import…**):

  ```
  default-src 'self'; script-src 'self' 'strict-dynamic'; style-src 'self' 'unsafe-inline'; img-src 'self' data: https://*.google-analytics.com https://*.googletagmanager.com https://i.ytimg.com; connect-src 'self' https://*.google-analytics.com https://*.analytics.google.com https://*.googletagmanager.com; frame-src 'self' https://www.youtube-nocookie.com https://player.vimeo.com; object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'self'; upgrade-insecure-requests
  ```

## Search

The **Search Page** searches its site's content. Its form submits to the page itself, as does the header's Search button when it's picked on Settings (see [Layout and header](#layout-and-header)), with what was searched for in `?q=`, and the results show a page at a time (`?page=2`), with the same page links as the [Article List](#article-list). Its **Results** tab has **Results per page**, 10 when empty. Each result is the page's card heading (its Listing heading, an Article Page's title, or its name), linking to it, and its Meta description or Listing summary. The form and results are styled in `src/ElevatorSite.UI/src/styles/search.css` (`.search`).

- **What's searched**: all of a page's content, including the text in its components. A page needs every word searched for, and each word also finds longer ones that start with it, so "volunt" finds "volunteer". Results are best matches first.
- **What's found**: published pages under the Search Page's own Home (so each site in a multi-site install searches only itself), of document types with a template. That leaves out Settings, the Shared folder, Error Pages and Search Pages. Pages hidden from search engines (**Hide from search engines** on their SEO tab) are left out too.
- **Filters**: links above the results narrow them to one kind of page at a time: **All**, **Pages** (Home, Content Pages and Article Listing Pages) or **Articles** (Article Pages), with the filter's key in `?type=articles`. Picking one starts again at page 1, and the page links and a new search keep it. They're set in code, in `SiteComposer`, as `SearchOptions.Filters`: each `SearchFilter` has a key, a label and its document types' aliases. Each also has a dictionary key for its label: the view shows that dictionary item, in the request's language, or the label when there's no such item. They're `Search_Filters_Pages` and `Search_Filters_Articles`, with "Pages" and "Articles" as their labels. Add, change or remove filters there, and with none, there are no filter links. Only the filters with results are shown, and only when the results are of more than one, so a search that only finds articles shows no filters. A picked filter is always shown, with All, so there's a way back.

The search comes from Yoyo.Elevator.Core: its `SiteSearch` uses **Umbraco Search**, like the Article List. Core filters by the SEO tab's `noIndex` and counts results by document type, so `SiteComposer` declares `noIndex` a number (`FieldValues.Integers`) and the document type field facetable. A site without them gets an error from the search. Change what's found by overriding `SiteSearch`'s `IndexFilters` or `SearchableContentTypes`, like `PageMetadataBuilder` (see [SEO and sharing](#seo-and-sharing)), and register yours after `SearchComposer`.

Searches are in the request's language, as is the Article List: pages vary by culture, so their text is indexed in each language.

New and republished pages are found about a minute after they're published.

## Core features

Elevator's own features live in the Yoyo.Elevator.Core package, so a fix or a change in best practice reaches every site with a package update. Core's composers set them up automatically. Core can't see this site's ModelsBuilder models, so it reads content through small interfaces of its own, and `Models/ElevatorContracts.cs` gives the models those interfaces, one line each:

```csharp
public partial class Settings : IErrorSettings, ISeoSettings, IOrganizationSettings;
```

The model already has the interface's properties by name, so there's nothing to implement. If a property is renamed, the build fails on that line, instead of the feature quietly stopping.

| Feature | Interface | Model |
|---|---|---|
| [Error pages](#pages-and-shared-content) | `IErrorSettings` (`NotFoundPage`, `ErrorPage`) | Settings |
| [SEO and sharing](#seo-and-sharing) | `ISeoSettings` (`SiteName`, `TitleFormat`, `DefaultDescription`, `DefaultSharingImage`) | Settings |
| | `ISeoPage` (the SEO tab's fields) | `ISeoComposition`, so every page type with the SEO tab |
| | `IListingPage` (`ListingSummary`, `ListingImage`) | `IListingComposition` |
| | `IArticlePage` (`Title`, `Date`, `Authors`) | Article Page |
| | `IErrorPage` (no properties: never indexed) | Error Page |
| | `IMediaDetails` (`AlternativeText`) | `IMediaDetailsComposition`, so Images and SVGs |
| [Structured data](#structured-data) | `IOrganizationSettings` (`Logo`, `SocialLinks`) | Settings |
| | `ICollectionPage` (no properties: its WebPage is a CollectionPage) | Article Listing Page |
| [Social icons](#footer) in the footer | None: set `SocialIconOptions` to change them | |
| [Scripts](#scripts) | `IScript` (`ScriptName`, `ScriptCode`, `ScriptPosition`, `ApplyToDescendants`) | Script |
| | `IScriptsPage` (`Scripts`) | `IScriptsComposition`, so every page type with the Scripts tab |
| [Language picker](#layout-and-header) | None: override `LanguageLinks` to change it | |
| [Home pages and settings](#home-pages-and-settings) | None: override `SiteResolver` to change them | |
| [Search](#search) | `ISearchPage` (`PageSize`; never indexed or found), and `SearchOptions` for its filters | Search Page |

A composition's interface (`ISeoComposition`) re-declares its properties, which "hides" the same ones on Core's interface. That's harmless, since both are the same property, so `.editorconfig` turns off that warning (CS0108) for the generated models.

To change a feature, from lightest to heaviest:

- **Replace a part.** Compose after Core's composer and swap in your own class, e.g. `[ComposeAfter(typeof(ErrorsComposer))]` then `builder.SetContentLastChanceFinder<MyNotFoundFinder>()`.
- **Turn a feature off.** Put `[Disable(typeof(ErrorsComposer))]` on one of this site's composers.

### Home pages and settings

Core's `SiteResolver` says which home page and settings a page belongs to: its root, and the first Settings under that. The error pages, page metadata, structured data, sitemap, search and language picker all ask it, and so do `GetHomePage()`, `GetSettings()` and `GetSiteName()` in views. A site built another way overrides it once, for all of them, such as one whose home pages share a Settings page at the root, with pages they share outside them:

```csharp
public class SharedSettingsResolver(IPublishedContentCache contentCache, IDocumentNavigationQueryService navigation, IUmbracoContextAccessor umbracoContextAccessor)
	: SiteResolver(contentCache, navigation)
{
	/// <summary>A page outside the home pages belongs to the home page of the domain it's requested on.</summary>
	public override IPublishedContent? Home(IPublishedContent page) =>
		base.Home(page) is HomePage home ? home
		: umbracoContextAccessor.TryGetUmbracoContext(out var context) && context.PublishedRequest?.Domain is { } domain ? Home(domain)
		: Homes().FirstOrDefault();

	/// <summary>The home pages, for requests without a domain.</summary>
	public override IEnumerable<IPublishedContent> Homes() => base.Homes().OfType<HomePage>();

	/// <summary>The Settings page at the root, for every home page.</summary>
	public override T? Settings<T>(IPublishedContent home) where T : class => base.Homes().OfType<T>().FirstOrDefault();
}

[ComposeAfter(typeof(SitesComposer))]
public sealed class SharedSettingsComposer : IComposer
{
	public void Compose(IUmbracoBuilder builder) => builder.Services.AddSingleton<SiteResolver, SharedSettingsResolver>();
}
```

It's a singleton, so it can't take scoped services.

## Schema and Umbraco Deploy

The site uses [Umbraco Deploy On-Premises](https://docs.umbraco.com/umbraco-deploy/) with one rule: **schema (document types, data types, templates, member groups and so on) only comes from git, and is only ever created on a developer's machine.** Content, media, forms and dictionary items move between environments in the backoffice.

| Environment | Deploy workspace | Schema |
|---|---|---|
| Developer machine | `Local` | Created and edited in the backoffice. Each save writes a `.uda` file to `src/ElevatorSite.Web/umbraco/Deploy/Revision/` |
| Internal testing | `QA` | Read-only: imported from git at every startup |
| Client testing | `UAT` | Read-only: imported from git at every startup |
| Production | `Live` | Read-only: imported from git at every startup |

### Day to day

- **Changing schema:** make the change in your local backoffice, then commit the new or changed `.uda` files together with the related code, views and generated models.
- **Picking up other people's schema:** after `git pull`, restart your site. It imports the `.uda` files on startup.
- **Releasing:** deploy the build (`dotnet publish` includes `umbraco/Deploy/Revision/`) and let the site restart. It imports the schema on startup.
- **Moving content and media:** use Deploy's transfer and restore options in the backoffice. Deploy refuses to move schema this way: on the servers, imports that include schema are rejected.

Admins can still change schema in a server's backoffice. Those changes never reach git, and the next deployment, or any restart, reverts changes to schema that exists in git. New items created on a server stay there until someone removes them, so make schema changes locally.

### How it's configured

The settings are in `src/ElevatorSite.Web/appsettings.json`. `appsettings.Development.json` overrides them for your machine. [APPSETTINGS.md](APPSETTINGS.md#umbraco-deploy-umbracodeploy) lists each one, with its default and why it's set.

> **Never enable `CleanSchema`** (as a `StartupOperations` or `PostDeploySchemaOperation` value). It deletes every schema item that has no `.uda` file, including Umbraco's built-in types, and deleting a document type also deletes all its content.

## Setting up a server (QA, UAT, Live)

1. **Once, in `appsettings.json`:** replace the placeholder workspace URLs (`https://uat.example.com`, `https://www.example.com`, and the QA URL if it's different) with the real ones. Each environment must be reachable from the others over HTTPS for content transfers.
2. **On each server**, in its own settings: an untracked `appsettings.Production.json`, or environment variables such as `Umbraco__Deploy__Project__CurrentWorkspaceName`. Set:
   - `ConnectionStrings:umbracoDbDSN` and `ConnectionStrings:umbracoDbDSN_ProviderName`: the server's database.
   - `Umbraco:Deploy:Project:CurrentWorkspaceName`: `QA` or `UAT`. Live needs nothing, because `Live` is the default.
   - `Umbraco:Licenses:Products:Umbraco.Deploy.OnPrem`: the Deploy licence key. Without it, the server logs licence warnings. Localhost needs no licence.
   - `Umbraco:Licenses:Products:Umbraco.Forms`: the Forms licence key. Localhost needs no licence.
   - `Umbraco:CMS:WebRouting:UmbracoApplicationUrl`: the site's public URL, which licence validation needs.
   - `Elevator:Seo:AllowIndexing`: `false` on QA and UAT, so search engines leave them out. Live needs nothing, because it's on by default.
   - `Elevator:Scripts:Enabled`: `false` on QA and UAT unless the client wants their tracking tested there, so test visits stay out of their analytics. Live needs nothing.
3. **In each environment's backoffice**, give its [Content Security Policy](#security) the domains you added locally: in CSP Management, **…**, **Import…** the `Content-Security-Policy` header value from your local site (without its `'nonce-…'`). Do it before the site goes live there, since the policy is enforced. To try a change without blocking anything, turn on **Report Only**, and the browser's console lists what it would block.

All environments share the `Deploy:Settings:ApiSecret` in `appsettings.json`, which was generated when this site was created. Keep it the same everywhere.

## Upgrading

Package versions are in `Directory.Packages.props`:

- **Umbraco:** change the `Umbraco.Cms` version. Umbraco Deploy (`Umbraco.Deploy.OnPrem`) usually moves with it. Read Umbraco's upgrade notes first.
- **Elevator:** change the `Yoyo.Elevator.Core` version to take fixes and features. If an Umbraco upgrade goes beyond what the installed Elevator version supports, the build fails with `NU1608`, so update Elevator at the same time.
