using System.Diagnostics.CodeAnalysis;
using Yoyo.Elevator.PropertyEditors;

namespace Yoyo.Elevator.Extensions;

public static class IconExtensions
{
	/// <summary>True when there's no icon, or its name is empty or whitespace.</summary>
	public static bool IsEmpty([NotNullWhen(false)] this Icon? icon) => icon is null || icon.Name.IsEmpty();

	/// <summary>True when there's an icon with a name.</summary>
	public static bool IsNotEmpty([NotNullWhen(true)] this Icon? icon) => !icon.IsEmpty();
}
