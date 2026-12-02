using Umbraco.Cms.Core.Models.Blocks;
using Yoyo.Elevator.Scripts;

namespace Yoyo.Elevator.Core.Tests.Scripts;

/// <summary>Stand-ins for a site's scripts and the pages they're on.</summary>
internal static class ScriptStubs
{
	public static IScript Script(string? code, string? position = "Start of <head>", bool applyToDescendants = false, string? name = null) =>
		Stub.Of<IScript>(("ScriptCode", code), ("ScriptPosition", position), ("ApplyToDescendants", applyToDescendants), ("ScriptName", name));

	public static IScriptsPage Page(params IScript[] scripts) =>
		Stub.Of<IScriptsPage>(("Scripts", new BlockListModel([.. scripts.Select(script => new BlockListItem(Guid.NewGuid(), script, null, null))])));
}
