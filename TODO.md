# To do

What's left before the next release, in order. Plan each item before building it, and commit each one on its own.

## 1. Email senders

A Microsoft Graph email sender, so Umbraco Forms' emails and password resets send without SMTP, and a sender that writes emails to the log, for development.

## 2. Theming

A colour theme setting for components and pages, such as a dark band. Plan it with the design.

## 3. Vary by culture

Make every page and component type vary by culture, so a site can add a language later without changing its schema. Once a site has more than one language, it needs the language picker.

## 4. Language picker

A language switcher, shown when a site has more than one language, linking to the same pages as the `hreflang` alternates (`PageMetadata.Alternates`).

## 5. Caching

Decide what to cache beyond Umbraco's published content cache, such as the header, navigation and footer, or whole responses.

## 6. Release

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
