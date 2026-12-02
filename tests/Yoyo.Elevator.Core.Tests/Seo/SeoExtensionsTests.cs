using Umbraco.Cms.Core.Models.PublishedContent;
using Yoyo.Elevator.Errors;
using Yoyo.Elevator.Search;
using Yoyo.Elevator.Seo;
using static Yoyo.Elevator.Core.Tests.Seo.SeoStubs;

namespace Yoyo.Elevator.Core.Tests.Seo;

public class SeoExtensionsTests
{
	[Fact]
	public void IsHiddenFromSearch_PageSetToBeHidden_IsTrue() =>
		Page<ISeoPage>(("NoIndex", true)).IsHiddenFromSearch().ShouldBeTrue();

	[Fact]
	public void IsHiddenFromSearch_PageNotSetToBeHidden_IsFalse() =>
		Page<ISeoPage>().IsHiddenFromSearch().ShouldBeFalse();

	[Fact]
	public void IsHiddenFromSearch_ErrorPage_IsTrue() =>
		Page<IErrorPage>().IsHiddenFromSearch().ShouldBeTrue();

	[Fact]
	public void IsHiddenFromSearch_SearchPage_IsTrue() =>
		Page<ISearchPage>().IsHiddenFromSearch().ShouldBeTrue();

	[Fact]
	public void IsHiddenFromSearch_PageWithoutSeoTab_IsFalse() =>
		Page<IPublishedContent>().IsHiddenFromSearch().ShouldBeFalse();
}
