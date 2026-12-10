using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace Yoyo.Elevator.Caching;

/// <summary>
/// Lets browsers keep a static file for a year, without checking it again, when it's requested with a version, such as
/// <c>/assets/main.css?v=…</c> from <c>asp-append-version</c>. The version changes whenever the file does, so a changed
/// file is a new URL. Files without one, such as <c>/assets/icons.svg</c>, are left to the browser to check.
/// </summary>
public sealed class VersionedFilesComposer : IComposer
{
	public void Compose(IUmbracoBuilder builder) => builder.Services.Configure<StaticFileOptions>(options =>
	{
		var prepareResponse = options.OnPrepareResponse;
		options.OnPrepareResponse = context =>
		{
			prepareResponse(context);
			if (context.Context.Request.Query.ContainsKey("v"))
			{
				context.Context.Response.Headers.CacheControl = "public, max-age=31536000, immutable";
			}
		};
	});
}
