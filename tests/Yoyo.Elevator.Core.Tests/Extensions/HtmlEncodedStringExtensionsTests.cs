using Umbraco.Cms.Core.Strings;
using Yoyo.Elevator.Extensions;

namespace Yoyo.Elevator.Core.Tests.Extensions;

public class HtmlEncodedStringExtensionsTests
{
	[Fact]
	public void IsEmpty_Null_IsTrue()
	{
		IHtmlEncodedString? html = null;

		html.IsEmpty().ShouldBeTrue();
		html.IsNotEmpty().ShouldBeFalse();
	}

	[Theory]
	[InlineData("")]
	[InlineData("  ")]
	[InlineData("<p></p>")]
	[InlineData("<p> </p><p>&nbsp;</p>")]
	[InlineData("<p><br></p><imgs></imgs>")]
	public void IsEmpty_NoText_IsTrue(string markup)
	{
		var html = new HtmlEncodedString(markup);

		html.IsEmpty().ShouldBeTrue();
		html.IsNotEmpty().ShouldBeFalse();
	}

	[Theory]
	[InlineData("<p><img src=\"/media/a.jpg\" alt=\"\"></p>")]
	[InlineData("<P><IMG\nsrc=\"/media/a.jpg\"/></P>")]
	[InlineData("<p><iframe src=\"https://example.com/map\"></iframe></p>")]
	[InlineData("<video controls><source src=\"/media/a.mp4\"></video>")]
	[InlineData("<audio src=\"/media/a.mp3\"></audio>")]
	public void IsEmpty_MediaWithoutText_IsFalse(string markup)
	{
		var html = new HtmlEncodedString(markup);

		html.IsEmpty().ShouldBeFalse();
		html.IsNotEmpty().ShouldBeTrue();
	}

	[Theory]
	[InlineData("Hello")]
	[InlineData("<p>Hello</p>")]
	[InlineData("<ul><li>One</li></ul>")]
	public void IsEmpty_Text_IsFalse(string markup)
	{
		var html = new HtmlEncodedString(markup);

		html.IsEmpty().ShouldBeFalse();
		html.IsNotEmpty().ShouldBeTrue();
	}
}
