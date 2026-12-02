namespace ElevatorSite.Core.Pagination;

/// <summary>What the _Pagination partial shows: links to the pages of a list, given the current page and a page's URL.</summary>
public sealed record PaginationViewModel(int Page, int PageCount, Func<int, string> PageUrl)
{
	/// <summary>
	/// The pages to link to: the first, the last, and the current one with one either side, moved in near the ends so
	/// there are always 7. Null is a gap of two or more pages; a gap of one shows that page instead.
	/// </summary>
	public IReadOnlyList<int?> PageNumbers()
	{
		if (PageCount <= 7)
		{
			return [.. Enumerable.Range(1, PageCount).Select(pageNumber => (int?)pageNumber)];
		}

		var start = Math.Clamp(Page - 1, 3, PageCount - 4);
		int[] pages = [1, start, start + 1, start + 2, PageCount];

		List<int?> numbers = [1];
		for (var index = 1; index < pages.Length; index++)
		{
			var gap = pages[index] - pages[index - 1] - 1;
			if (gap == 1)
			{
				numbers.Add(pages[index] - 1);
			}
			else if (gap > 1)
			{
				numbers.Add(null);
			}

			numbers.Add(pages[index]);
		}

		return numbers;
	}
}
