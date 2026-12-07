using System.Text.Encodings.Web;
using System.Text.Json;
using Yoyo.Elevator.Schema;

namespace Yoyo.Elevator.Core.Tests.Schema;

public class SchemaCollectorTests
{
	[Fact]
	public void AddItemList_ListsTheUrlsInOrderFromTheFirstPosition()
	{
		var collector = new SchemaCollector();

		collector.AddItemList(["https://yoyo.test/a/", "https://yoyo.test/b/"], firstPosition: 11);

		var list = collector.Items.ShouldHaveSingleItem();
		list.Type.ShouldBe("ItemList");
		list.Properties.ToJsonString().ShouldBe(
			"""{"itemListElement":[{"@type":"ListItem","position":11,"url":"https://yoyo.test/a/"},{"@type":"ListItem","position":12,"url":"https://yoyo.test/b/"}]}""");
	}

	[Fact]
	public void AddVideo_IsAVideoObjectWithItsDateInUtc()
	{
		var collector = new SchemaCollector();

		collector.AddVideo("Our story", "https://yoyo.test/poster.jpg", new DateTime(2026, 11, 2, 9, 30, 0, DateTimeKind.Utc), embedUrl: "https://www.youtube-nocookie.com/embed/abc", description: " ");
		collector.AddVideo("Uploaded", "https://yoyo.test/still.jpg", new DateTime(2026, 11, 3, 0, 0, 0, DateTimeKind.Utc), contentUrl: "https://yoyo.test/video.mp4", description: "Filmed by Yoyo");

		collector.Items.ShouldAllBe(item => item.Type == "VideoObject");
		collector.Items.Select(item => item.Properties.ToJsonString()).ShouldBe(
		[
			"""{"name":"Our story","thumbnailUrl":"https://yoyo.test/poster.jpg","uploadDate":"2026-11-02T09:30:00Z","embedUrl":"https://www.youtube-nocookie.com/embed/abc"}""",
			"""{"name":"Uploaded","description":"Filmed by Yoyo","thumbnailUrl":"https://yoyo.test/still.jpg","uploadDate":"2026-11-03T00:00:00Z","contentUrl":"https://yoyo.test/video.mp4"}""",
		]);
	}

	[Fact]
	public void AddVideo_WithoutAThumbnail_AddsNothing()
	{
		var collector = new SchemaCollector();

		collector.AddVideo("Our story", null, DateTime.UtcNow, embedUrl: "https://player.vimeo.com/video/1");

		collector.Items.ShouldBeEmpty();
	}

	[Fact]
	public void AddImage_WithACredit_IsAnImageObject()
	{
		var collector = new SchemaCollector();

		collector.AddImage("https://yoyo.test/media/horse.jpg", " Photo: Jo Bloggs ");

		var image = collector.Items.ShouldHaveSingleItem();
		image.Type.ShouldBe("ImageObject");
		image.Properties.ToJsonString().ShouldBe("""{"contentUrl":"https://yoyo.test/media/horse.jpg","creditText":"Photo: Jo Bloggs"}""");
	}

	[Theory]
	[InlineData("https://yoyo.test/media/horse.jpg", null)]
	[InlineData("https://yoyo.test/media/horse.jpg", " ")]
	[InlineData(null, "Jo Bloggs")]
	public void AddImage_WithoutACreditOrUrl_AddsNothing(string? url, string? credit)
	{
		var collector = new SchemaCollector();

		collector.AddImage(url, credit);

		collector.Items.ShouldBeEmpty();
	}

	[Fact]
	public void AddQuestions_JoinOnePageOfQuestions()
	{
		var collector = new SchemaCollector();

		collector.AddQuestions([("Can I visit?", "<p>Yes, <strong>every</strong> weekend.</p>"), ("No answer?", " ")]);
		collector.AddImage("https://yoyo.test/media/horse.jpg", "Jo Bloggs");
		collector.AddQuestions([("Can I volunteer?", "<p>Yes.</p>")]);

		collector.Items.Select(item => item.Type).ShouldBe(["FAQPage", "ImageObject"]);
		var questions = collector.Items[0].Properties["mainEntity"]!.AsArray();
		questions.Select(question => (string?)question!["name"]).ShouldBe(["Can I visit?", "Can I volunteer?"]);
		questions[0]!["acceptedAnswer"]!.ToJsonString(new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping })
			.ShouldBe("""{"@type":"Answer","text":"<p>Yes, <strong>every</strong> weekend.</p>"}""");
	}

	[Fact]
	public void AddQuestions_WithoutAnyAnswered_AddsNothing()
	{
		var collector = new SchemaCollector();

		collector.AddQuestions([("No answer?", null), (null, "An answer")]);

		collector.Items.ShouldBeEmpty();
	}

	[Fact]
	public void Add_TheSameItemAgain_AddsItOnce()
	{
		var collector = new SchemaCollector();

		collector.AddVideo("Our story", "https://yoyo.test/poster.jpg", new DateTime(2026, 11, 2), embedUrl: "https://yoyo.test/embed");
		collector.AddVideo("Our story", "https://yoyo.test/poster.jpg", new DateTime(2026, 11, 2), embedUrl: "https://yoyo.test/embed");
		collector.AddVideo("Our story", "https://yoyo.test/other.jpg", new DateTime(2026, 11, 2), embedUrl: "https://yoyo.test/embed");

		collector.Items.Count.ShouldBe(2);
	}

	[Fact]
	public void Add_NoItem_AddsNothing()
	{
		var collector = new SchemaCollector();

		collector.Add(null);
		collector.AddItemList([]);

		collector.Items.ShouldBeEmpty();
	}
}
