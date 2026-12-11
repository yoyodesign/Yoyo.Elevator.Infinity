using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace Yoyo.Elevator.Caching;

/// <summary>
/// Lets browsers keep a static file for a year, without checking it again, when it's requested with a version, such as
/// <c>/assets/main.css?v=…</c> from <c>asp-append-version</c>. The version changes whenever the file does, so a changed
/// file is a new URL. Files without one, such as <c>/assets/icons.svg</c>, are left to the browser to check.
/// Not in Development: ASP.NET Core works out a file's version once, so a front end rebuilt while the site runs keeps
/// its old version, and browsers would keep the old file.
/// </summary>
public sealed class VersionedFilesComposer : IComposer
{
	public void Compose(IUmbracoBuilder builder) =>
		builder.Services.AddOptions<StaticFileOptions>().Configure<IHostEnvironment>((options, environment) =>
		{
			if (environment.IsDevelopment())
			{
				return;
			}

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
