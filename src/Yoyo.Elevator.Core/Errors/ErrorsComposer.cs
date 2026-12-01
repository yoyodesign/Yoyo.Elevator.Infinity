using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Web.Common.ApplicationBuilder;
using Umbraco.Extensions;

namespace Yoyo.Elevator.Errors;

/// <summary>
/// Shows each site's Not found page for URLs nothing matches, and its Error page, or the static page, for requests
/// that fail. Umbraco runs it automatically; a site only needs its settings model to take on <see cref="IErrorSettings"/>.
/// To replace a finder, compose after this, e.g. <c>[ComposeAfter(typeof(ErrorsComposer))]</c>, and call
/// <c>builder.SetContentLastChanceFinder&lt;T&gt;()</c> or <c>builder.ContentFinders().Replace&lt;ErrorContentFinder, T&gt;()</c>.
/// </summary>
public sealed class ErrorsComposer : IComposer
{
	public void Compose(IUmbracoBuilder builder)
	{
		builder.SetContentLastChanceFinder<NotFoundContentFinder>();
		builder.ContentFinders().Insert<ErrorContentFinder>();
		builder.Services.Configure<UmbracoPipelineOptions>(options => options.AddFilter(new UmbracoPipelineFilter("Elevator.Errors")
		{
			PrePipeline = ErrorPages.Use,
		}));
	}
}
