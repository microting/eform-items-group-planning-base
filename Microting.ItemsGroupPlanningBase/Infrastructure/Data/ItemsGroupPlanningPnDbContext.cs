// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.ItemsGroupPlanningBase.Infrastructure.Data
{
    using eFormApi.BasePn.Abstractions;
    using eFormApi.BasePn.Infrastructure.Database.Entities;
    using Entities;
    using Microsoft.EntityFrameworkCore;

    public class ItemsGroupPlanningPnDbContext: DbContext, IPluginDbContext
    {
        public ItemsGroupPlanningPnDbContext() { }

        public ItemsGroupPlanningPnDbContext(DbContextOptions<ItemsGroupPlanningPnDbContext> options) : base(options)
        {
        }

        // tables
        public DbSet<Item> Items { get; set; }
        public DbSet<ItemList> ItemLists { get; set; }
        public DbSet<ItemCase> ItemCases { get; set; }
        public DbSet<ItemCaseSite> ItemCaseSites { get; set; }
        public DbSet<UploadedData> UploadedDatas { get; set; }

        // versions table
        public DbSet<ItemVersion> ItemVersions { get; set;}
        public DbSet<ItemListVersion> ItemListVersions { get; set; }
        public DbSet<ItemCaseVersion> ItemCaseVersions { get; set; }
        public DbSet<ItemCaseSiteVersion> ItemCaseSiteVersions { get; set; }
        public DbSet<UploadedDataVersion> UploadedDataVersions { get; set; }
        
        // common tables
        public DbSet<PluginConfigurationValue> PluginConfigurationValues { get; set; }
        public DbSet<PluginConfigurationValueVersion> PluginConfigurationValueVersions { get; set; }
        public DbSet<PluginPermission> PluginPermissions { get; set; }
        public DbSet<PluginGroupPermission> PluginGroupPermissions { get; set; }
        public DbSet<PluginGroupPermissionVersion> PluginGroupPermissionVersions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

        }
    }
}