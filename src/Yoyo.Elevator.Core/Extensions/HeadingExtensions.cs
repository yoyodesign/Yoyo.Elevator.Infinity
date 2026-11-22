using System.Diagnostics.CodeAnalysis;
using Yoyo.Elevator.PropertyEditors;

namespace Yoyo.Elevator.Extensions;

public static class HeadingExtensions
{
	/// <summary>True when there's no heading, or its text is empty or whitespace.</summary>
	public static bool IsEmpty([NotNullWhen(false)] this Heading? heading) => heading is null || heading.Text.IsEmpty();

	/// <summary>True when there's a heading with text.</summary>
	public static bool IsNotEmpty([NotNullWhen(true)] this Heading? heading) => !heading.IsEmpty();
}
