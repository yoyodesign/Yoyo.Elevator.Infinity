namespace Yoyo.Elevator.PropertyEditors;

/// <summary>
/// The value of an Elevator Heading property: the text, and the element (h1 to h6) to render it with. The text is
/// empty when an editor chose only an element, e.g. so a view can fall back to its own text in that element.
/// </summary>
public sealed record Heading(string Text, string Element)
{
	public override string ToString() => Text;
}
