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

	[HttpDelete("{key:guid}")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	public IActionResult Delete(Guid key)
	{
		redirects.Delete(key);
		return Ok();
	}

	/// <summary>Every redirect as a CSV file, with a byte order mark so Excel reads it as UTF-8.</summary>
	[HttpGet("export")]
	[Produces("text/csv")]
	public IActionResult Export() => File([.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv.Export())], "text/csv", "redirects.csv");

	/// <summary>Imports the CSV in the request body, all of it or, when a row has a problem, none of it.</summary>
	[HttpPost("import")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
	public async Task<IActionResult> Import()
	{
		using var body = new StreamReader(Request.Body);
		var (added, updated, problems) = csv.Import(new StringReader(await body.ReadToEndAsync()), new Uri($"{Request.Scheme}://{Request.Host}"));
		return problems.Count > 0
			? BadRequest(new ProblemDetails { Type = "Error", Title = "The CSV wasn't imported", Detail = string.Join('\n', problems) })
			: Ok(new { added, updated });
	}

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
