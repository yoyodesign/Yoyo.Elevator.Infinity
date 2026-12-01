using Yoyo.Elevator.Extensions;

namespace ElevatorSite.Core.Models;

public partial class ArticlePage
{
	/// <summary>The article's title: its Article title, or its name without one.</summary>
	public string Title => ArticleTitle.IsNotEmpty() ? ArticleTitle : Name;
}
