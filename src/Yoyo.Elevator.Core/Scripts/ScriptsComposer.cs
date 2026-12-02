using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace Yoyo.Elevator.Scripts;

/// <summary>
/// Editors' scripts (<see cref="PageScripts"/>, added by the <c>&lt;elevator-scripts&gt;</c> tag helper), with their
/// settings from Elevator:Scripts. Umbraco runs it automatically; a site only needs its models to take on
/// <see cref="IScript"/> and <see cref="IScriptsPage"/>. To replace <see cref="PageScripts"/>, compose after this and
/// register a subclass: <c>builder.Services.AddTransient&lt;PageScripts, SitePageScripts&gt;()</c>.
/// </summary>
public sealed class ScriptsComposer : IComposer
{
	public void Compose(IUmbracoBuilder builder)
	{
		builder.Services.Configure<ScriptOptions>(builder.Config.GetSection(ScriptOptions.Section));
		builder.Services.AddTransient<PageScripts>();
	}
}
