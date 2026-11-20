using Yoyo.Elevator.Extensions;

namespace Yoyo.Elevator.Core.Tests.Extensions;

public class StringExtensionsTests
{
	private const string StringEmpty = "";
	private const string StringNull = null!;
	private const string StringWhiteSpace = " ";
	private const string StringWord = "Monday";
	private const string StringMultipleWords = "This has multiple words";
	private const string StringPaddedWord = "  Monday  ";

	[Theory]
	[InlineData(StringEmpty)]
	[InlineData(StringNull)]
	[InlineData(StringWhiteSpace)]
	public void IsEmpty_ShouldReturnTrue_WhenStringIsNullOrWhiteSpace(string? s)
	{
		s.IsEmpty().ShouldBeTrue();
	}

	[Theory]
	[InlineData(StringWord)]
	[InlineData(StringMultipleWords)]
	[InlineData(StringPaddedWord)]
	public void IsEmpty_ShouldReturnFalse_WhenStringHasContent(string s)
	{
		s.IsEmpty().ShouldBeFalse();
	}

	[Theory]
	[InlineData(StringWord)]
	[InlineData(StringMultipleWords)]
	[InlineData(StringPaddedWord)]
	public void IsNotEmpty_ShouldReturnTrue_WhenStringHasContent(string s)
	{
		s.IsNotEmpty().ShouldBeTrue();
	}

	[Theory]
	[InlineData(StringEmpty)]
	[InlineData(StringNull)]
	[InlineData(StringWhiteSpace)]
	public void IsNotEmpty_ShouldReturnFalse_WhenStringIsNullOrWhiteSpace(string? s)
	{
		s.IsNotEmpty().ShouldBeFalse();
	}
}
