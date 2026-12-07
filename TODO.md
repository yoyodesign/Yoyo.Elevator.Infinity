# To do

What's left before the next release, in order. Plan each item before building it, and commit each one on its own.

## 1. 301 redirects

Redirects that editors manage, such as old site URLs after a migration, built into Core with its own dashboard. Umbraco already redirects a page's old URL when it's renamed or moved, but not URLs it never had.

- **Original URL:** a site-relative path, matched without case and with or without a trailing slash, on every site. Or a regex, e.g. `^/old-news/(.*)$`, whose groups the target can use.
- **Query string:** whether it's part of the original URL to match, and whether it's excluded from the target (it's passed on by default).
- **Target:** a page or media item, stored by key so its URL is worked out when redirecting, or any other URL. 301 or 302.
- **Only for 404s:** a content finder after Umbraco's, so a real page always wins. Redirects are kept in a custom table and cached in memory.

In steps:

1. **The table and the redirects:** the migration, the content finder and the cache.
2. **The API:** list, add, edit and delete, for backoffice users.
3. **The dashboard:** a Redirects dashboard in the Content section, with the content and media pickers or a URL.
4. **CSV import and export,** with every setting. A target URL that's a page or media item is stored by its key.

Deploy doesn't move the table between environments, so redirects move by CSV. No hit counts.

## 2. Email senders

A Microsoft Graph email sender, so Umbraco Forms' emails and password resets send without SMTP, and a sender that writes emails to the log, for development.

## 3. Theming

A colour theme setting for components and pages, such as a dark band. Plan it with the design.

## 4. Language picker

A language switcher for sites in more than one language, linking to the same pages as the `hreflang` alternates (`PageMetadata.Alternates`).

## 5. Caching

Decide what to cache beyond Umbraco's published content cache, such as the header, navigation and footer, or whole responses.

## 6. Default language

Decide whether new sites should install with `en` (or `en-GB`) as their default language rather than Umbraco's `en-US`, as Elevator Next did (`Umbraco:CMS:InstallDefaultData:Languages`). It changes the starter content's dictionary items and the `lang` attribute, so check both.

## 7. Release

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
