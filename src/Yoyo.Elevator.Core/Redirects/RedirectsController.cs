using System.Text;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Api.Management.Controllers;
using Umbraco.Cms.Api.Management.Routing;
using Umbraco.Cms.Web.Common.Authorization;

namespace Yoyo.Elevator.Redirects;

/// <summary>
/// The redirects, for the Redirects dashboard, at <c>/umbraco/management/api/v1/elevator/redirects</c>, for backoffice
/// users with access to the Content section.
/// </summary>
[ApiVersion("1.0")]
[VersionedApiBackOfficeRoute("elevator/redirects")]
[ApiExplorerSettings(GroupName = "Elevator Redirects")]
[Authorize(Policy = AuthorizationPolicies.SectionAccessContent)]
public sealed class RedirectsController(IRedirectService redirects, RedirectCsv csv) : ManagementApiControllerBase
{
	[HttpGet]
	[ProducesResponseType<IReadOnlyList<Redirect>>(StatusCodes.Status200OK)]
	public IActionResult GetAll() => Ok(redirects.GetAll());

	[HttpPost]
	[ProducesResponseType<Redirect>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
	public IActionResult Create(Redirect redirect) => Save(redirect with { Key = Guid.NewGuid() });

	[HttpPut("{key:guid}")]
	[ProducesResponseType<Redirect>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public IActionResult Update(Guid key, Redirect redirect) =>
		redirects.GetAll().Any(existing => existing.Key == key) ? Save(redirect with { Key = key }) : NotFound();

	/// <summary>Deletes the redirects with the keys in the request body.</summary>
	[HttpPost("delete")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	public IActionResult Delete(Guid[] keys)
	{
		redirects.Delete(keys);
		return Ok();
	}

	/// <summary>
	/// Every redirect as a CSV file, named with the site's name and the date and time, with a byte order mark so Excel reads it
	/// as UTF-8.
	/// </summary>
	[HttpGet("export")]
	[Produces("text/csv")]
	public IActionResult Export() => File([.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv.Export())], "text/csv", csv.FileName(Site));

	/// <summary>
	/// Imports the CSV in the request body, all of it or, when a row has a problem, none of it, and says what it did or why
	/// it couldn't. A dry run imports nothing, to show what an import would do.
	/// </summary>
	[HttpPost("import")]
	[ProducesResponseType<RedirectImport>(StatusCodes.Status200OK)]
	public async Task<IActionResult> Import(bool dryRun = false)
	{
		using var body = new StreamReader(Request.Body);
		return Ok(csv.Import(new StringReader(await body.ReadToEndAsync()), Site, dryRun));
	}

	/// <summary>The site the backoffice is on.</summary>
	private Uri Site => new($"{Request.Scheme}://{Request.Host}/");

	private IActionResult Save(Redirect redirect)
	{
		try
		{
			return Ok(redirects.Save(redirect));
		}
		catch (ArgumentException exception)
		{
			return BadRequest(new ProblemDetails { Type = "Error", Title = "The redirect can't be saved", Detail = exception.Message });
		}
	}
}
