namespace Yoyo.Elevator.PropertyEditors;

/// <summary>
/// The value of a Yoyo Heading property: the text, and the element (h1 to h6) to render it with.
/// </summary>
public sealed record Heading(string Text, string Element)
{
	public override string ToString() => Text;
}
