using Umbraco.Cms.Core.Packaging;
using Umbraco.Cms.Infrastructure.Migrations;

namespace Yoyo.Elevator.Redirects;

/// <summary>
/// Makes the redirects table. Umbraco finds package migration plans itself and runs them when the site starts, once
/// for each database.
/// </summary>
public sealed class RedirectsMigrationPlan : PackageMigrationPlan
{
	public RedirectsMigrationPlan()
		: base("Elevator Redirects")
	{
	}

	protected override void DefinePlan() => To<AddRedirectsTable>(new Guid("4b8f1d3e-2c6a-4f7e-9a51-7d2e8c0b6f13"));

	private sealed class AddRedirectsTable(IMigrationContext context) : AsyncMigrationBase(context)
	{
		protected override Task MigrateAsync()
		{
			if (!TableExists(RedirectDto.TableName))
			{
				Create.Table<RedirectDto>().Do();
			}

			return Task.CompletedTask;
		}
	}
}
