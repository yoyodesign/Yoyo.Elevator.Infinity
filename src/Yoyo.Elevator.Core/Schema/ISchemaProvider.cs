using Umbraco.Cms.Core.Models.PublishedContent;

namespace Yoyo.Elevator.Schema;

/// <summary>
/// Makes schema.org items for a page, e.g. its <c>BreadcrumbList</c> from where it is in the content tree.
/// <c>&lt;elevator-schema&gt;</c> renders the items of every registered provider, in the order they were registered.
/// Register one in a composer with <c>builder.Services.AddTransient&lt;ISchemaProvider, MyProvider&gt;()</c>. To remove
/// one of Elevator's (see <see cref="SchemaComposer"/>), use a composer with
/// <c>[ComposeAfter(typeof(SchemaComposer))]</c> that removes the service whose implementation type it is.
/// </summary>
public interface ISchemaProvider
{
	/// <summary>The page's items, each made with <see cref="SchemaItem.Create"/>. Empty when the provider has none for it.</summary>
	IEnumerable<SchemaItem> GetSchema(IPublishedContent content);
}
