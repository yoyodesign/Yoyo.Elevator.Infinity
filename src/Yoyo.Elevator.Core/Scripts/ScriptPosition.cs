namespace Yoyo.Elevator.Scripts;

/// <summary>Where in a page a script goes: an <c>&lt;elevator-scripts&gt;</c> tag helper in the layout for each.</summary>
public enum ScriptPosition
{
	/// <summary>Straight after <c>&lt;head&gt;</c>.</summary>
	HeadStart,

	/// <summary>Just before <c>&lt;/head&gt;</c>.</summary>
	HeadEnd,

	/// <summary>Straight after <c>&lt;body&gt;</c>.</summary>
	BodyStart,

	/// <summary>Just before <c>&lt;/body&gt;</c>.</summary>
	BodyEnd,
}
