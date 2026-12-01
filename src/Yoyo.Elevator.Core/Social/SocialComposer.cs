using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace Yoyo.Elevator.Social;

/// <summary>
/// <see cref="SocialIcons"/>, with its sites and sprite from <see cref="SocialIconOptions"/>. Umbraco runs it
/// automatically. To replace it, compose after this and register a subclass:
/// <c>builder.Services.AddSingleton&lt;SocialIcons, SiteSocialIcons&gt;()</c>.
/// </summary>
public sealed class SocialComposer : IComposer
{
	public void Compose(IUmbracoBuilder builder) => builder.Services.AddSingleton<SocialIcons>();
}
