using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;
using Yoyo.Elevator.Extensions;

namespace Yoyo.Elevator.Scripts;

/// <summary>
/// Works out a page's scripts for a position: those of its ancestors that apply to descendants, from the home page
/// down, then its own. Scripts without code or a position are left out, and there are none when
/// <see cref="ScriptOptions.Enabled"/> is off.
/// </summary>
public class PageScripts(IOptions<ScriptOptions> options)
{
	public virtual IEnumerable<IScript> Get(IPublishedContent page, ScriptPosition position)
	{
		if (!options.Value.Enabled)
		{
			return [];
		}

		var inherited = Ancestors(page).Reverse().SelectMany(Scripts).Where(script => script.ApplyToDescendants);
		return inherited.Concat(Scripts(page)).Where(script => script.ScriptCode.IsNotEmpty() && Position(script) == position);
	}

	/// <summary>The page's ancestors, nearest first.</summary>
	protected virtual IEnumerable<IPublishedContent> Ancestors(IPublishedContent page) => page.Ancestors();

	private static IEnumerable<IScript> Scripts(IPublishedContent content) =>
		(content as IScriptsPage)?.Scripts?.Select(block => block.Content).OfType<IScript>() ?? [];

	private ScriptPosition? Position(IScript script) =>
		script.ScriptPosition is { } label && options.Value.Positions.TryGetValue(label, out var position) ? position : null;
}
