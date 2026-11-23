using Yoyo.Elevator.Extensions;
using Yoyo.Elevator.PropertyEditors;

namespace Yoyo.Elevator.Core.Tests.Extensions;

public class IconExtensionsTests
{
	[Fact]
	public void IsEmpty_Null_IsTrue()
	{
		Icon? icon = null;

		icon.IsEmpty().ShouldBeTrue();
		icon.IsNotEmpty().ShouldBeFalse();
	}

	[Theory]
	[InlineData("")]
	[InlineData(" ")]
	public void IsEmpty_NoName_IsTrue(string name)
	{
		var icon = new Icon(name, "/assets/icons.svg");

		icon.IsEmpty().ShouldBeTrue();
		icon.IsNotEmpty().ShouldBeFalse();
	}

	[Fact]
	public void IsEmpty_Name_IsFalse()
	{
		var icon = new Icon("arrow-right", "/assets/icons.svg");

		icon.IsEmpty().ShouldBeFalse();
		icon.IsNotEmpty().ShouldBeTrue();
	}
}
