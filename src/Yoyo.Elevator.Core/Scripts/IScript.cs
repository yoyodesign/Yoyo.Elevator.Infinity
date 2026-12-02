using Umbraco.Cms.Core.Models.PublishedContent;

namespace Yoyo.Elevator.Scripts;

/// <summary>A script, or any HTML, to add to pages. Taken on by the site's Script element.</summary>
public interface IScript : IPublishedElement
{
	/// <summary>What the script is, written as a comment around it.</summary>
	string? ScriptName { get; }

	/// <summary>The code, added exactly as it is.</summary>
	string? ScriptCode { get; }

	/// <summary>Where it goes: one of <see cref="ScriptOptions.Positions"/>. Without one, it isn't added.</summary>
	string? ScriptPosition { get; }

	/// <summary>Also adds it to every page below the one it's on.</summary>
	bool ApplyToDescendants { get; }
}
