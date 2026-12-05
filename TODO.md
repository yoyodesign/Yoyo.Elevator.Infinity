# To do

What's left before the next release, in order. Plan each item before building it, and commit each one on its own.

## 1. Structured data (phase 3)

Editors can add schema.org items to any page, merged with the providers'. What a typical SEO partner's plan needs next, in order:

1. **Linked items.** Give the providers' items an `@id` (e.g. `{home}#organization`, `{url}#webpage`) and link them (WebSite `publisher`, Article `publisher`), rendered together as one `@graph`, so pages can refer to the Organization rather than repeat it.
2. **WebPage on every page**, with its name, description, URL, language, image and dates, part of the WebSite and linked to its breadcrumbs. An editor's subtype (AboutPage, ContactPage, CollectionPage) or Article subtype (TechArticle, BlogPosting) merges with the provider's item and takes its type. Listing pages are CollectionPages and the Search Page a SearchResultsPage.
3. **Nested values** in the editor, such as an Organization's `address` (PostalAddress) or a product's `offers` (Offer): a field edited with the Elevator Schema editor itself, limited to some types. Then add Article, Service, Product, Offer and Person to Core's types, and an address and contact point to Organization's.
4. **The Organization on other pages**, such as About: an editor's Organization merges with the site's on any page, not only the home page.
5. **More from content:** ItemList on listing pages, VideoObject from online and uploaded videos, FAQPage from accordions, and ImageObject for images with a credit.

Field descriptions and the README should say that every value must also be visible on the page.

## 2. 301 redirects

Redirects that editors manage, such as old site URLs after a migration. Umbraco already redirects a page's old URL when it's renamed or moved, but not URLs it never had. Decide whether to build them into Core or use a package.

## 3. Email senders

A Microsoft Graph email sender, so Umbraco Forms' emails and password resets send without SMTP, and a sender that writes emails to the log, for development.

## 4. Theming

A colour theme setting for components and pages, such as a dark band. Plan it with the design.

## 5. Language picker

A language switcher for sites in more than one language, linking to the same pages as the `hreflang` alternates (`PageMetadata.Alternates`).

## 6. Caching

Decide what to cache beyond Umbraco's published content cache, such as the header, navigation and footer, or whole responses.

## 7. Default language

Decide whether new sites should install with `en` (or `en-GB`) as their default language rather than Umbraco's `en-US`, as Elevator Next did (`Umbraco:CMS:InstallDefaultData:Languages`). It changes the starter content's dictionary items and the `lang` attribute, so check both.

## 8. Release

- Release Yoyo.Elevator.Core 0.10.0. Generated sites need it for `Or`, Errors, SEO, social icons, scripts, site search, security headers, data protection keys, the Content Security Policy, structured data, the trailing slash redirect, the SEO extras (`og:locale`, `article:published_time`, `hreflang`), responsive images (`<elevator-image>`), online videos (`IVideoParser`, its YouTube and Vimeo providers and their domains in the default CSP) and the block label change for single-type block lists.
- Bump the template's version and its Core package version, then release the template.
- Push `main`.

## Not doing for now

- Links, Logos and Share components.
- Fuzzy search and "did you mean" suggestions. Umbraco Search's Examine provider only matches whole words and word starts.
- More social networks, such as Threads and TikTok.

## Not bringing over from Elevator Next

- Lottie animations.
- The rich text link block.
- Razor runtime compilation.
- Setting an Article Page's Date when it's saved without one.
- The AI Visibility package, and llms.txt.
