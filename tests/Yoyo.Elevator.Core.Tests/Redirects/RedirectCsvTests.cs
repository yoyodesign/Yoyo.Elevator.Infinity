using Microsoft.VisualBasic.FileIO;
using Yoyo.Elevator.Redirects;

namespace Yoyo.Elevator.Core.Tests.Redirects;

public class RedirectCsvTests
{
	[Fact]
	public void Row_ValuesWithCommasQuotesOrLineBreaks_ReadBackTheSame()
	{
		string[] values = ["/plain", "^/a,b/(.*)$", "say \"hi\"", "two\nlines", ""];
		using var parser = new TextFieldParser(new StringReader(RedirectCsv.Row(values))) { HasFieldsEnclosedInQuotes = true };
		parser.SetDelimiters(",");

		parser.ReadFields().ShouldBe(values);
	}

	[Fact]
	public void Row_PlainValues_AreNotQuoted() => RedirectCsv.Row(["/old", "No", "301"]).ShouldBe("/old,No,301");

	[Theory]
	[InlineData("/Old-Page/", false, "/old-page", false, true)]
	[InlineData("https://old.example.com/old-page", false, "/old-page", false, true)]
	[InlineData("/page?id=1", false, "/page?ID=1", false, true)]
	[InlineData("/page?id=1", false, "/page?id=2", false, false)]
	[InlineData("^/old/(.*)$", true, "^/old/(.*)$", true, true)]
	[InlineData("^/old/(.*)$", true, "^/OLD/(.*)$", true, false)]
	[InlineData("/old", false, "/old", true, false)]
	public void SameOriginalUrl_ComparesPathsLooselyAndPatternsExactly(string a, bool aIsRegex, string b, bool bIsRegex, bool same) =>
		RedirectService.SameOriginalUrl(new() { OriginalUrl = a, IsRegex = aIsRegex }, new() { OriginalUrl = b, IsRegex = bIsRegex }).ShouldBe(same);
}
