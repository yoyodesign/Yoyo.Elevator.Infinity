using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Core.Services;
using Umbraco.Community.CSPManager.Models;
using Umbraco.Community.CSPManager.Services;

namespace Yoyo.Elevator.Security;

/// <summary>
/// Gives each database's front-end Content Security Policy Elevator's default, turned on and enforced, the first
/// time the site starts with this, unless the policy already has sources. It never runs again, so admins' changes
/// stay. The default allows the site's own files, nonced scripts and the scripts they load (<c>'strict-dynamic'</c>),
/// inline styles, <c>data:</c> images, Google Analytics 4 and Tag Manager, and YouTube and Vimeo players and YouTube's
/// thumbnails, for online videos (<see cref="Media.YouTubeVideoProvider"/> and <see cref="Media.VimeoVideoProvider"/>).
/// A site adds the domains its embeds, images and other tags need.
/// </summary>
public sealed class CspDefaultPolicy(ICspService cspService, IKeyValueService keyValueService, IRuntimeState runtimeState)
	: INotificationAsyncHandler<UmbracoApplicationStartedNotification>
{
	private const string DoneKey = "Yoyo.Elevator.Security.CspDefaultPolicy";

	/// <summary>Each source, and the directives it's in.</summary>
	public static readonly IReadOnlyDictionary<string, string[]> Sources = new Dictionary<string, string[]>
	{
		["'self'"] = ["default-src", "script-src", "style-src", "img-src", "connect-src", "frame-src", "base-uri", "form-action", "frame-ancestors"],
		["'strict-dynamic'"] = ["script-src"],
		["'unsafe-inline'"] = ["style-src"],
		["data:"] = ["img-src"],
		["'none'"] = ["object-src"],
		// Google Analytics 4 and Google Tag Manager, which most sites have.
		["https://*.google-analytics.com"] = ["img-src", "connect-src"],
		["https://*.analytics.google.com"] = ["connect-src"],
		["https://*.googletagmanager.com"] = ["img-src", "connect-src"],
		// Online videos: YouTube's privacy-enhanced player and its thumbnails, and Vimeo's player.
		["https://www.youtube-nocookie.com"] = ["frame-src"],
		["https://i.ytimg.com"] = ["img-src"],
		["https://player.vimeo.com"] = ["frame-src"],
	};

	public async Task HandleAsync(UmbracoApplicationStartedNotification notification, CancellationToken cancellationToken)
	{
		if (runtimeState.Level != RuntimeLevel.Run || keyValueService.GetValue(DoneKey) is not null)
		{
			return;
		}

		var policy = await cspService.GetCspDefinitionAsync(false, cancellationToken);
		if (policy.Sources.Count == 0)
		{
			policy.Enabled = true;
			policy.ReportOnly = false;
			policy.UpgradeInsecureRequests = true;
			policy.Sources = [.. Sources.Select(source => new CspDefinitionSource
			{
				DefinitionId = policy.Id,
				Source = source.Key,
				Directives = [.. source.Value],
			})];
			await cspService.SaveCspDefinitionAsync(policy, cancellationToken);
		}

		keyValueService.SetValue(DoneKey, "done");
	}
}
