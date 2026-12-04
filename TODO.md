# To do

What's left before the next release, in order. Plan each item before building it, and commit each one on its own.

## 1. Text & Media component

The last of the components from the Return to Freedom prototype (`wf-text-media`). It's a component and partial of its own, separate from Promo, since the two look quite different in practice. Add one to the starter Components page and re-export `starter-content.zip`.

## 2. Card base model in Core

Move `Card` and `ToCard()` from the template into Yoyo.Elevator.Core, as a base model a project can extend with its own fields. `ToCard()` can build on Core's `IListingPage` and `IArticlePage` contracts. `_Card.cshtml` stays in the template, since it's design.

## 3. SEO extras in Core

Add these to Core's `PageMetadataBuilder` and `_Metadata` view:

- `article:published_time`, from `IArticlePage.Date`
- `og:locale`
- `hreflang` alternates

## 4. Structured data (schema.org)

JSON-LD in each page's `<head>`, such as `Organization` and `WebSite` on the home page, `Article` on Article Pages and `BreadcrumbList`, so search engines understand the site. Core has none yet.

## 5. 301 redirects

Redirects that editors manage, such as old site URLs after a migration. Umbraco already redirects a page's old URL when it's renamed or moved, but not URLs it never had. Decide whether to build them into Core or use a package.

## 6. Responsive images

`<picture>` with `srcset` at several sizes, named crops and modern formats (WebP, AVIF), so each image is served at the size it's shown. The site serves one size of each image today (800 pixels wide on cards, 1,600 in the Gallery).

## 7. Email senders

A Microsoft Graph email sender, so Umbraco Forms' emails and password resets send without SMTP, and a sender that writes emails to the log, for development.

## 8. Theming

A colour theme setting for components and pages, such as a dark band. Plan it with the design.

## 9. YouTube and Vimeo media types

Media types for YouTube and Vimeo videos, so editors pick a video rather than paste embed code, with an embed that loads the player only when it's played, for speed and privacy.

## 10. Language picker

A language switcher for sites in more than one language, alongside the `hreflang` alternates in the SEO extras.

## 11. Caching

Decide what to cache beyond Umbraco's published content cache, such as the header, navigation and footer, or whole responses.

## 12. Content Security Policy

A CSP package, so a site can set its Content Security Policy, including what editors' scripts (Google Tag Manager, cookie banners) need. Choose the package, such as Umbraco.Community.CSPManager, which lets admins manage the policy in the backoffice.

## 13. Umbraco Forms textarea prevalue source

A custom prevalue source type for Umbraco Forms where editors type the options into a textarea, one per line, instead of setting up a separate data source.

## 14. Password rules

Stricter backoffice and member password rules in `appsettings.json` (`Umbraco:CMS:Security:UserPassword` and `MemberPassword`), such as a longer minimum length and requiring digits, upper and lower case and symbols.

## 15. Review Elevator Next's app settings

Go through all of Elevator Next's app settings for things to make defaults here, such as the backoffice timeout.

## 16. Release

- Release Yoyo.Elevator.Core 0.10.0. Generated sites need it for `Or`, Errors, SEO, social icons, scripts, site search, security headers, data protection keys and the block label change for single-type block lists.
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
