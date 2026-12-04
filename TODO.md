# To do

What's left before the next release, in order. Plan each item before building it, and commit each one on its own.

## 1. SEO extras in Core

Add these to Core's `PageMetadataBuilder` and `_Metadata` view:

- `article:published_time`, from `IArticlePage.Date`
- `og:locale`
- `hreflang` alternates

## 2. Structured data: property editor (phase 2)

Core's schema providers make WebSite, Organization, Article and BreadcrumbList structured data from the site's content. Add a property editor so SEO specialists can add their own items and correct the providers' (such as a business address, which isn't used anywhere else on the site), building on `feature/schema`'s Elevator Schema editor.

## 3. 301 redirects

Redirects that editors manage, such as old site URLs after a migration. Umbraco already redirects a page's old URL when it's renamed or moved, but not URLs it never had. Decide whether to build them into Core or use a package.

## 4. Responsive images

`<picture>` with `srcset` at several sizes, named crops and modern formats (WebP, AVIF), so each image is served at the size it's shown. The site serves one size of each image today (800 pixels wide on cards, 1,600 in the Gallery).

## 5. Email senders

A Microsoft Graph email sender, so Umbraco Forms' emails and password resets send without SMTP, and a sender that writes emails to the log, for development.

## 6. Theming

A colour theme setting for components and pages, such as a dark band. Plan it with the design.

## 7. YouTube and Vimeo media types

Media types for YouTube and Vimeo videos, so editors pick a video rather than paste embed code, with an embed that loads the player only when it's played, for speed and privacy.

## 8. Language picker

A language switcher for sites in more than one language, alongside the `hreflang` alternates in the SEO extras.

## 9. Caching

Decide what to cache beyond Umbraco's published content cache, such as the header, navigation and footer, or whole responses.

## 10. Default language

Decide whether new sites should install with `en` (or `en-GB`) as their default language rather than Umbraco's `en-US`, as Elevator Next did (`Umbraco:CMS:InstallDefaultData:Languages`). It changes the starter content's dictionary items and the `lang` attribute, so check both.

## 11. Release

- Release Yoyo.Elevator.Core 0.10.0. Generated sites need it for `Or`, Errors, SEO, social icons, scripts, site search, security headers, data protection keys, the Content Security Policy and the block label change for single-type block lists.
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
