using Yoyo.Elevator.Extensions;
using Yoyo.Elevator.PropertyEditors;

namespace Yoyo.Elevator.Core.Tests.Extensions;

public class HeadingExtensionsTests
{
	[Fact]
	public void IsEmpty_Null_IsTrue()
	{
		Heading? heading = null;

		heading.IsEmpty().ShouldBeTrue();
		heading.IsNotEmpty().ShouldBeFalse();
	}

	[Theory]
	[InlineData("")]
	[InlineData(" ")]
	public void IsEmpty_NoText_IsTrue(string text)
	{
		var heading = new Heading(text, "h2");

		heading.IsEmpty().ShouldBeTrue();
		heading.IsNotEmpty().ShouldBeFalse();
	}

	[Fact]
	public void IsEmpty_Text_IsFalse()
	{
		var heading = new Heading("Hello", "h2");

		heading.IsEmpty().ShouldBeFalse();
		heading.IsNotEmpty().ShouldBeTrue();
	}
}
