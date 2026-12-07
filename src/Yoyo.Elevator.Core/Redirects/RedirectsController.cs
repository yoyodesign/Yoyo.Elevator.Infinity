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
public sealed class RedirectsController(IRedirectService redirects) : ManagementApiControllerBase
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
