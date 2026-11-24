namespace Yoyo.Elevator.PropertyEditors;

/// <summary>
/// The value of an Elevator Icon Picker property: a symbol in an SVG sprite.
/// </summary>
/// <param name="Name">The symbol's id in the sprite.</param>
/// <param name="SpritePath">The sprite's URL, from the data type's settings.</param>
public sealed record Icon(string Name, string SpritePath)
{
	/// <summary>The symbol's URL, for <c>&lt;use href="…"&gt;</c>.</summary>
	public string Href => $"{SpritePath}#{Name}";

	public override string ToString() => Name;
}
