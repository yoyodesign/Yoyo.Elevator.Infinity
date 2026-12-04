namespace Yoyo.Elevator.Extensions;

internal static class DateTimeExtensions
{
	/// <summary>
	/// The date as ISO 8601 in UTC, e.g. 2026-11-02T09:30:00Z, for search engines and sharing sites, or null when it's
	/// unset (as an Article Page's Date is before it's chosen). Umbraco keeps its own dates in UTC, and a date picker's
	/// has no time zone, so only a date marked as local time is converted.
	/// </summary>
	public static string? ToIsoUtc(this DateTime date) =>
		date == default ? null : (date.Kind == DateTimeKind.Local ? date.ToUniversalTime() : date).ToString("yyyy-MM-dd'T'HH:mm:ss'Z'");
}
