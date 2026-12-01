using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Yoyo.Elevator.Errors;

/// <summary>
/// Outside Development, a request that fails is handled again, so <see cref="ErrorContentFinder"/> can show the
/// requested site's Error page. When that fails too, or there's no Error page, the site's static
/// <see cref="StaticPage"/> is shown instead. In Development, ASP.NET Core shows the exception.
/// </summary>
public static class ErrorPages
{
	/// <summary>The static page, in the site's wwwroot, for when even the Error page can't be shown.</summary>
	public const string StaticPage = "errors/500.html";

	/// <summary>The path a failed request is handled again at; the address bar keeps the original URL.</summary>
	private const string Path = "/__error";

	public static void Use(IApplicationBuilder app)
	{
		var environment = app.ApplicationServices.GetRequiredService<IWebHostEnvironment>();
		if (environment.IsDevelopment())
		{
			return;
		}

		app.UseExceptionHandler(new ExceptionHandlerOptions
		{
			ExceptionHandler = context =>
			{
				context.Response.ContentType = "text/html; charset=utf-8";
				return context.Response.SendFileAsync(environment.WebRootFileProvider.GetFileInfo(StaticPage));
			},
		});
		app.UseExceptionHandler(Path);
	}
}
