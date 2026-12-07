using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace Yoyo.Elevator.Schema;

/// <summary>
/// Elevator's schema providers, whose items <c>&lt;elevator-schema&gt;</c> renders, and the request's
/// <see cref="SchemaCollector"/>. Umbraco runs it automatically. See <see cref="ISchemaProvider"/> to add a site's own
/// or remove one of these.
/// </summary>
public sealed class SchemaComposer : IComposer
{
	public void Compose(IUmbracoBuilder builder)
	{
		builder.Services.AddScoped<SchemaCollector>();
		builder.Services.AddTransient<ISchemaProvider, WebSiteSchemaProvider>();
		builder.Services.AddTransient<ISchemaProvider, OrganizationSchemaProvider>();
		builder.Services.AddTransient<ISchemaProvider, WebPageSchemaProvider>();
		builder.Services.AddTransient<ISchemaProvider, ArticleSchemaProvider>();
		builder.Services.AddTransient<ISchemaProvider, BreadcrumbListSchemaProvider>();
	}
}
