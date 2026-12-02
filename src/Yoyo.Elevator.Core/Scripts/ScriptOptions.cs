namespace Yoyo.Elevator.Scripts;

/// <summary>
/// The scripts settings: from appsettings.json, under Elevator:Scripts, and from the site's code. Override them per
/// environment, e.g. in appsettings.Development.json or with the environment variable Elevator__Scripts__Enabled.
/// </summary>
public sealed class ScriptOptions
{
	public const string Section = "Elevator:Scripts";

	/// <summary>
	/// Whether editors' scripts are added to pages. Turn it off where they shouldn't run, such as on developers' machines,
	/// so tracking doesn't record test visits.
	/// </summary>
	public bool Enabled { get; set; } = true;

	/// <summary>
	/// The site's Script Position data type's options, and the position each one means. Change them here and in the
	/// data type together.
	/// </summary>
	public Dictionary<string, ScriptPosition> Positions { get; } = new()
	{
		["Start of <head>"] = ScriptPosition.HeadStart,
		["End of <head>"] = ScriptPosition.HeadEnd,
		["Start of <body>"] = ScriptPosition.BodyStart,
		["End of <body>"] = ScriptPosition.BodyEnd,
	};
}
