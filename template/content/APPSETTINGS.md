# App settings

Every setting in `src/ElevatorSite.Web/appsettings.json` and `appsettings.Development.json`, Umbraco's and Elevator's own: what it does, its default, and why the site sets it.

- **`appsettings.json`** applies everywhere. It's the configuration for the servers (QA, UAT, Live), so its values are the safe, production ones.
- **`appsettings.Development.json`** applies only on a developer's machine (`ASPNETCORE_ENVIRONMENT=Development`) and overrides `appsettings.json`.
- **Server-specific values** (connection strings, licence keys, the workspace name) go in each server's own settings, not in git. See "Setting up a server" in the [README](README.md#setting-up-a-server-qa-uat-live).

The **Source** column says where a setting comes from:

- **Umbraco**: Umbraco's own `dotnet new umbraco` template sets it this way. Elevator keeps it as it is so the site stays close to stock.
- **Elevator**: Elevator added or changed it.

A setting the site doesn't mention keeps Umbraco's default. **Default** is the value Umbraco uses when the setting is left out. The defaults come from the `appsettings-schema.*.json` files that Umbraco, Deploy and Forms ship, which are also what gives your editor autocomplete in these files.

## `appsettings.json`

### Umbraco CMS (`Umbraco:CMS`)

| Setting | Value | Default | Source | Why |
|---|---|---|---|---|
| `InstallDefaultData:Languages:InstallData` and `Values` | `Values`, `["en-GB"]` | `All` (`en-US`) | Elevator | A new database's default language is English (United Kingdom), not Umbraco's English (United States), so pages say `lang="en-GB"`. Only applies when Umbraco installs; to change an existing site's language, edit it in **Settings > Languages**. |
| `Global:UseHttps` | `true` | `true` | Umbraco | Umbraco serves the backoffice and its cookies over HTTPS only. This is already the default, but setting it keeps Umbraco's security health check happy. Developers use HTTPS too. |
| `Global:Id` | A GUID | None | Umbraco | Identifies this site in Umbraco's telemetry. Generated for each new site. |
| `Global:TimeOut` | `01:00:00` | `00:20:00` | Elevator | Editors are signed out of the backoffice after an hour without activity, rather than 20 minutes, so a long edit doesn't end at the login screen. |
| `Global:VersionCheckPeriod` | `0` | `7` (days) | Elevator | Turns off the backoffice's "a new version of Umbraco is available" notice. Yoyo handles upgrades, so admins don't need it. |
| `Content:AllowEditInvariantFromNonDefault` | `true` | `false` | Umbraco | On multilingual sites, editors can change properties shared by all languages while editing any language, not only the default one. |
| `Content:LoginBackgroundImage` | `branding/login-background.avif` | `assets/login.jpg` | Elevator | The login screen's background image. See "Backoffice branding" in the [README](README.md#backoffice-branding). |
| `Content:LoginLogoImage` | `branding/logo.svg` | `assets/logo_light.svg` | Elevator | The logo shown over the background image. |
| `Content:LoginLogoImageAlternative` | `branding/logo-alt.svg` | `assets/logo_dark.svg` | Elevator | The logo shown on light backgrounds, e.g. on small screens. |
| `Content:ContentVersionCleanupPolicy:EnableCleanup` | `true` | `false` | Umbraco | Runs the daily job that deletes old content versions, so the database doesn't grow forever. It uses Umbraco's default policy: every version is kept for 7 days (`KeepAllVersionsNewerThanDays`), then the latest version of each day until it's 90 days old (`KeepLatestVersionPerDayForDays`). The current draft and published versions are never deleted, and each document type can set its own policy or opt out. |
| `Unattended:UpgradeUnattended` | `true` | `false` | Umbraco | After an Umbraco upgrade, the database is migrated on startup instead of waiting for someone to click through the upgrade screen. Servers are upgraded by deploying, with nobody there to click. |
| `Runtime:Mode` | `Production` | `BackofficeDevelopment` | Umbraco | Views are compiled at build time, and Umbraco refuses to start unless the settings are production-safe (for instance `ModelsMode` `Nothing`, `Hosting:Debug` off and `UseHttps` on). Schema can't be changed on servers anyway (see [Deploy](#umbraco-deploy-umbracodeploy)). |
| `ModelsBuilder:ModelsMode` | `Nothing` | `InMemoryAuto` | Umbraco | ModelsBuilder generates nothing on servers. The models are committed in `ElevatorSite.Core/Models/Generated` and compiled into the site. Production mode requires this value. |
| `Security:AllowConcurrentLogins` | `false` | `false` | Umbraco | Signing in to the backoffice signs the same user out anywhere else. This is already the default; Umbraco's template sets it anyway. |
| `Security:UserPassword` | `RequiredLength` 16, and `RequireNonLetterOrDigit`, `RequireDigit`, `RequireLowercase` and `RequireUppercase` all `true` | 10, with none required | Elevator | Backoffice users can change content, schema and settings, so their passwords must be long and mix symbols, digits and upper and lower case. The rules apply when a password is set, so existing passwords still work. |
| `Security:MemberPassword` | The same as `UserPassword` | 10, with none required | Elevator | Members, when a site has them, get the same rules, so there is one rule to explain on sign-up forms. |
| `Imaging:HMACSecretKey` | A random 128-character key | None | Elevator | Signs image-processing URLs (`?width=…`) so that only URLs the site generated are processed. Generated for each new site from four GUIDs. Umbraco reads the value as base64, not hex, so these 128 characters make a 96-byte key. If it's missing, Umbraco generates a key on first boot and writes it into this file, re-saving the whole file. That re-indents it and escapes characters in the other secrets, so the key is kept here. |

### Umbraco Deploy (`Umbraco:Deploy`)

The rule behind these settings: **schema only comes from git, and is only ever created on a developer's machine.** The [README](README.md#schema-and-umbraco-deploy) explains the workflow.

| Setting | Value | Default | Source | Why |
|---|---|---|---|---|
| `Settings:ApiSecret` | A 128-character hex key | None | Elevator | The shared secret environments use to authenticate content transfers with each other. It must be the same on every environment. Generated for each new site. |
| `Settings:Edition` | `Default` | `Default` | Elevator | Schema travels as `.uda` files in git and content travels through the backoffice. `BackOfficeOnly` would move schema through the backoffice too. Set explicitly because the whole workflow depends on it. |
| `Settings:DiskMode` | `ReadOnly` | `ReadWrite` | Elevator | Servers never write `.uda` files and reject imports or transfers that contain schema. It's set here rather than per server so that a server someone forgets to configure is still safe. `appsettings.Development.json` sets it back to `ReadWrite` on developer machines. |
| `Settings:StartupOperations` | `DeploySchema` | `None` | Elevator | Imports the `.uda` files from git at every startup, so a deployment plus a restart brings a server's schema up to date. With `None`, a `deploy` marker file is needed to trigger the import. **Never use `CleanSchema`**: it deletes every schema item without a `.uda` file, including Umbraco's built-in types, and deleting a document type deletes its content. |
| `Settings:TransferDictionaryAsContent` | `true` | `false` | Elevator | Dictionary items are content, so editors' translations on a server are never overwritten by a release. They're transferred through the backoffice like content, and no dictionary items are written to git. The views have English defaults for them, so a site without an item shows those. |
| `Settings:TransferMemberGroupsAsContent` | `false` | `false` | Elevator | Member groups are schema, so they come from git. This is already the default; set explicitly to document the choice. |
| `Settings:TransferFormsAsContent` | `true` | `true` | Elevator | Forms are content. Editors build them on any environment and transfer them through the backoffice, and no form definitions are written to git. This is already the default; set explicitly because it's the opposite of how member groups are handled. This setting comes from Umbraco.Forms.Deploy. |
| `Settings:AllowIgnoreDependenciesOperations` | `None` | `None` | Elevator | Users can't skip Deploy's dependency checks when transferring or restoring. This is already the default; set explicitly because skipping the checks can leave content pointing at schema that doesn't exist. |
| `ImportOnStartup:Enabled` | `false` | `true` | Elevator | By default, Deploy imports `umbraco/Deploy/import-on-startup.zip` whenever that file exists. Turning it off on servers closes the "drop a ZIP on the server" route. `appsettings.Development.json` turns it on locally for the starter content. |
| `Project:CurrentWorkspaceName` | `Live` | None | Elevator | Which of the workspaces below this environment is. The base file says `Live`, so Live needs no extra setting. QA and UAT set their own, and `appsettings.Development.json` sets `Local`. |
| `Project:Workspaces` | `Local`, `QA`, `UAT`, `Live` | None | Elevator | Every environment, with the URL other environments use to reach it. The IDs are generated for each new site. Replace the placeholder URLs with the real ones once they're known. |

### Umbraco Forms (`Umbraco:Forms`)

`FormDesign:Defaults` only sets the starting values for **new** forms. Editors can change each form's own settings afterwards, and existing forms keep theirs.

| Setting | Value | Default | Source | Why |
|---|---|---|---|---|
| `FieldTypes:RichText:DataTypeId` | The **Rich Text (Basic)** data type | Umbraco's **Richtext editor** data type | Elevator | The Rich Text field's editor in forms uses the same data type as the rest of the site, so editors get the same toolbar. It's the data type's key, which is the same in every environment. |
| `FormDesign:Defaults:DisableStylesheet` | `true` | `false` | Elevator | Forms doesn't load its own stylesheet. The site styles forms in `ElevatorSite.UI`. |
| `FormDesign:Defaults:DaysToRetainSubmittedRecordsFor` | `30` | `0` (keep forever) | Elevator | Entries are personal data, so they're kept for 30 days rather than forever. They're only deleted while `ScheduledRecordDeletion` is enabled (below). |
| `FormDesign:Defaults:DaysToRetainApprovedRecordsFor` | `30` | `0` (keep forever) | Elevator | As above, for approved entries. |
| `FormDesign:Defaults:DaysToRetainRejectedRecordsFor` | `30` | `0` (keep forever) | Elevator | As above, for rejected entries. |
| `FormDesign:Defaults:MarkFieldsIndicator` | `MarkOptionalFields` | `NoIndicator` | Elevator | Marks the optional fields rather than the required ones: most fields on a form are usually required, so the few optional ones are the ones worth pointing out. |
| `FormDesign:Defaults:Indicator` | `(optional)` | `*` | Elevator | The text added to optional fields. A `*` suits required fields, not optional ones. |
| `Options:DisableClientSideValidationDependencyCheck` | `true` | `false` | Elevator | Forms checks that its validation scripts are on the page and shows a warning if they aren't. The `_FormScripts` partial loads them asynchronously at the end of the page, so that check would warn when nothing is wrong. |
| `Options:ScheduledRecordDeletion:Enabled` | `true` | `false` | Elevator | Runs the daily job that deletes entries older than each form's retention setting. Without it, the 30-day retention above is never applied. |
| `Options:FormVersionCleanup:Enabled` | `true` | `false` | Elevator | Runs the daily job that deletes old form versions. It deletes nothing unless `KeepVersionsNewerThanDays` or `KeepLatestVersions` is also set. |
| `Options:FormVersionCleanup:KeepVersionsNewerThanDays` | `90` | `0` (no age limit) | Elevator | Deletes form versions older than 90 days, matching content's 90-day history (above). Forms can't keep one version per day the way content does, so it keeps every version for the full 90 days. `KeepLatestVersions` is left at `0` because content has no count-based limit either. |

### Licences (`Umbraco:Licenses:Products`)

| Setting | Value | Default | Source | Why |
|---|---|---|---|---|
| `Umbraco.Deploy.OnPrem` | Empty | None | Elevator | A placeholder that shows where the Deploy licence key goes. Set the real key in each server's own settings. Localhost needs no licence. |
| `Umbraco.Forms` | Empty | None | Elevator | A placeholder for the Forms licence key, as above. |

### SEO (`Elevator:Seo`)

Elevator's own settings, read by `PageMetadataBuilder` (see "SEO and sharing" in the [README](README.md#seo-and-sharing)). **Default** is the value when the setting is left out.

| Setting | Value | Default | Source | Why |
|---|---|---|---|---|
| `AllowIndexing` | `true` | `true` | Elevator | Whether search engines may index the site. Turn it off on QA and UAT, in their own settings or with the environment variable `Elevator__Seo__AllowIndexing=false`: every page then has `<meta name="robots" content="noindex">`, `/robots.txt` disallows everything and `/sitemap.xml` is empty. It's on by default because a live site left out of search engines is worse than a test site found in them. |

### Scripts (`Elevator:Scripts`)

Elevator's own settings, read by `PageScripts` (see "Scripts" in the [README](README.md#scripts)).

| Setting | Value | Default | Source | Why |
|---|---|---|---|---|
| `Enabled` | `true` | `true` | Elevator | Whether the scripts editors add on the Scripts tab are added to pages. Turn it off where they shouldn't run, with the environment variable `Elevator__Scripts__Enabled=false` or in that environment's settings, so tracking doesn't record test visits. `appsettings.Development.json` turns it off locally. |

## `appsettings.Development.json`

These settings apply only on a developer's machine. Where a setting also appears in `appsettings.json`, this value wins.

| Setting | Value | Default | Source | Why |
|---|---|---|---|---|
| `ConnectionStrings:umbracoDbDSN` and `umbracoDbDSN_ProviderName` | SQLite in `umbraco/Data/` | None | Umbraco | Each developer gets a local SQLite database, which isn't in git. Servers set their own connection strings. |
| `Umbraco:CMS:WebRouting:UmbracoApplicationUrl` | `https://localhost:44300/` | None | Umbraco | The local site's address, which Umbraco's health checks and background jobs use. Servers set their own. |
| `Elevator:Scripts:Enabled` | `false` | `true` | Elevator | Editors' scripts, such as Google Tag Manager, don't run locally, so developers' visits stay out of the client's analytics. To test a script locally, run with `Elevator__Scripts__Enabled=true`. |
| `Umbraco:CMS:Unattended:InstallUnattended` | `true` | `false` | Umbraco | The first run creates the database and installs Umbraco without the installer screens. |
| `Umbraco:CMS:Unattended:UnattendedUserName`, `UnattendedUserEmail` and `UnattendedUserPassword` | `Yoyo`, `development@yoyodesign.com`, a password | None | Umbraco | The admin user the unattended install creates. The password is generated for each new site (`Elevator-` and a GUID, so it meets the password rules), and the account exists only in local databases. |
| `Umbraco:CMS:Unattended:UnattendedTelemetryLevel` | `Minimal` | `Detailed` | Elevator | Development installs send Umbraco only minimal telemetry. |
| `Umbraco:CMS:Runtime:Mode` | `Development` | `BackofficeDevelopment` | Umbraco | Views are compiled when the site builds, so a view change shows once the site is rebuilt: `npm run web:watch` (`dotnet watch`) updates them as you save, but `npm run web` needs a restart. Schema can be edited in the backoffice. Unlike `BackofficeDevelopment`, it requires ModelsBuilder to write source code (`SourceCodeAuto`), which is what the site uses. |
| `Umbraco:CMS:ModelsBuilder:ModelsMode` | `SourceCodeAuto` | `InMemoryAuto` | Umbraco | Writes the models as C# files whenever a document type changes. They're committed with the schema and compiled in, so views get IntelliSense and servers need no generation. |
| `Umbraco:CMS:ModelsBuilder:ModelsDirectory` | `~/../ElevatorSite.Core/Models/Generated` | `~/umbraco/models` | Elevator | Puts the models in the Core project, where the site's other C# can use them. |
| `Umbraco:CMS:ModelsBuilder:ModelsNamespace` | `ElevatorSite.Core.Models` | `Umbraco.Cms.Web.Common.PublishedModels` | Elevator | Matches the Core project's namespaces. |
| `Umbraco:CMS:ModelsBuilder:AcceptUnsafeModelsDirectory` | `true` | `false` | Elevator | Required because `ModelsDirectory` is outside the web project. |
| `Umbraco:CMS:ModelsBuilder:IncludeVersionNumberInGeneratedModels` | `false` | `true` | Elevator | Keeps the Umbraco version out of the generated files, so an Umbraco upgrade doesn't change every model file in git. |
| `Umbraco:CMS:Hosting:Debug` | `true` | `false` | Umbraco | Debug mode, with more detailed errors. Production mode doesn't allow it, so it's only on locally. |
| `Umbraco:Deploy:Settings:DiskMode` | `ReadWrite` | `ReadWrite` | Elevator | Undoes the base file's `ReadOnly`: saving schema in the local backoffice writes `.uda` files to `umbraco/Deploy/Revision/`. |
| `Umbraco:Deploy:ImportOnStartup:Enabled` | `true` | `true` | Elevator | Undoes the base file's `false`, so the starter content is imported on a new local database. See "Starter content" in the [README](README.md#starter-content). |
| `Umbraco:Deploy:ImportOnStartup:Files` | `import-schema-on-startup.zip`, `import-on-startup.zip` | `["~/umbraco/Deploy/import-on-startup.zip"]` | Elevator | Imports the schema first, then the starter content. Deploy runs these imports before `DeploySchema`, so the content would otherwise arrive before its document types exist. The build creates both files only when there's no local database. |
| `Umbraco:Deploy:Project:CurrentWorkspaceName` | `Local` | None | Elevator | This machine is the `Local` workspace. |

The `Serilog` sections in both files are Umbraco's template logging (less noise from Microsoft and System, plus console logging locally) and aren't Umbraco settings. Elevator adds one line to `appsettings.json`: `SixLabors.ImageSharp.Web.Middleware.ImageSharpMiddleware` logs only warnings and errors, because otherwise it logs every image request ("Sending image…"), which buries the useful lines.
