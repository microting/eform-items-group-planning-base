// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.ItemsGroupPlanningBase.Infrastructure.Data.Factories
{
    using System;
    using System.Linq;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;

    public class ItemsGroupPlanningPnContextFactory : IDesignTimeDbContextFactory<ItemsGroupPlanningPnDbContext>
    {
        public ItemsGroupPlanningPnDbContext CreateDbContext(string[] args)
        {
            const string defaultConnectionString = "Server = localhost; port = 3306; Database = items-group-planning-db; user = root; password = secretpassword; Convert Zero Datetime = true;";
            var optionsBuilder = new DbContextOptionsBuilder<ItemsGroupPlanningPnDbContext>();
            optionsBuilder.UseMySql(args.Any() ? args[0] : defaultConnectionString, new MariaDbServerVersion(
                new Version(10, 4, 0)), mySqlOptionsAction: builder =>
            {
                builder.EnableRetryOnFailure();
            });
            return new ItemsGroupPlanningPnDbContext(optionsBuilder.Options);
            // dotnet ef migrations add InitialCreate --project Microting.ItemsPlanningBase --startup-project DBMigrator
        }
    }
}