using NPoco;
using Umbraco.Cms.Infrastructure.Persistence.DatabaseAnnotations;

namespace Yoyo.Elevator.Redirects;

/// <summary>A row of the redirects table, made by <see cref="RedirectsMigrationPlan"/>.</summary>
[TableName(TableName)]
[PrimaryKey("key", AutoIncrement = false)]
[ExplicitColumns]
internal sealed class RedirectDto
{
	public const string TableName = "elevatorRedirect";

	[Column("key")]
	[PrimaryKeyColumn(AutoIncrement = false)]
	public Guid Key { get; set; }

	[Column("originalUrl")]
	[Length(2000)]
	public string OriginalUrl { get; set; } = "";

	[Column("isRegex")]
	public bool IsRegex { get; set; }

	[Column("matchQueryString")]
	public bool MatchQueryString { get; set; }

	[Column("excludeQueryString")]
	public bool ExcludeQueryString { get; set; }

	[Column("targetType")]
	public int TargetType { get; set; }

	[Column("targetKey")]
	[NullSetting(NullSetting = NullSettings.Null)]
	public Guid? TargetKey { get; set; }

	[Column("targetUrl")]
	[Length(2000)]
	[NullSetting(NullSetting = NullSettings.Null)]
	public string? TargetUrl { get; set; }

	[Column("permanent")]
	public bool Permanent { get; set; }

	[Column("createDate")]
	public DateTime CreateDate { get; set; }

	[Column("updateDate")]
	public DateTime UpdateDate { get; set; }

	public Redirect ToRedirect() => new()
	{
		Key = Key,
		OriginalUrl = OriginalUrl,
		IsRegex = IsRegex,
		MatchQueryString = MatchQueryString,
		ExcludeQueryString = ExcludeQueryString,
		TargetType = (RedirectTargetType)TargetType,
		TargetKey = TargetKey,
		TargetUrl = TargetUrl,
		Permanent = Permanent,
		CreateDate = DateTime.SpecifyKind(CreateDate, DateTimeKind.Utc),
		UpdateDate = DateTime.SpecifyKind(UpdateDate, DateTimeKind.Utc),
	};

	public static RedirectDto From(Redirect redirect) => new()
	{
		Key = redirect.Key,
		OriginalUrl = redirect.OriginalUrl,
		IsRegex = redirect.IsRegex,
		MatchQueryString = redirect.MatchQueryString,
		ExcludeQueryString = redirect.ExcludeQueryString,
		TargetType = (int)redirect.TargetType,
		TargetKey = redirect.TargetKey,
		TargetUrl = redirect.TargetUrl,
		Permanent = redirect.Permanent,
		CreateDate = redirect.CreateDate,
		UpdateDate = redirect.UpdateDate,
	};
}
