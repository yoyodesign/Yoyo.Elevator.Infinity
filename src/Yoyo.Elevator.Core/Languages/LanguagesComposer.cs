using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace Yoyo.Elevator.Languages;

/// <summary>
/// <see cref="LanguageLinks"/>, for a language picker. Umbraco runs it automatically. To replace it, compose after this
/// and register a subclass: <c>builder.Services.AddSingleton&lt;LanguageLinks, SiteLanguageLinks&gt;()</c>.
/// </summary>
public sealed class LanguagesComposer : IComposer
{
	public void Compose(IUmbracoBuilder builder) => builder.Services.AddSingleton<LanguageLinks>();
}
