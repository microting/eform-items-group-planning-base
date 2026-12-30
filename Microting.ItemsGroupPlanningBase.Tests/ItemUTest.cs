// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.ItemsGroupPlanningBase.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using eForm.Infrastructure.Constants;
    using Infrastructure.Data.Entities;
    using Microsoft.EntityFrameworkCore;
    using NUnit.Framework;

    [TestFixture]
    public class ItemUTest : DbTestFixture
    {
        [Test]
        public async Task Item_Save_DoesSave()
        {
            // Arrange
            ItemList itemList = new ItemList
            {
                Name = Guid.NewGuid().ToString()
            };

            await itemList.Create(DbContext);
            
            Item item = new Item
            {
                Name = Guid.NewGuid().ToString(),
                Description = Guid.NewGuid().ToString(),
                Enabled = true,
                ItemListId = itemList.Id,
                UpdatedByUserId = 1,
                CreatedByUserId = 1,
                Version = 1,
                WorkflowState = Constants.WorkflowStates.Created,
                ItemNumber = "1",
                LocationCode = "2",
                Sku = "3",
            };

            // Act
            await item.Create(DbContext);

            List<Item> items = DbContext.Items.AsNoTracking().ToList();
            List<ItemVersion> itemVersions = DbContext.ItemVersions.AsNoTracking().ToList();
            
            // Assert
            Assert.AreEqual(1, items.Count);
            Assert.AreEqual(1, itemVersions.Count);
            Assert.AreEqual(item.Name, items[0].Name);
            Assert.AreEqual(item.Description, items[0].Description);
            Assert.AreEqual(item.Enabled, items[0].Enabled);
            Assert.AreEqual(item.ItemListId, items[0].ItemListId);

            Assert.AreEqual(item.UpdatedByUserId, items[0].UpdatedByUserId);
            Assert.AreEqual(item.CreatedByUserId, items[0].CreatedByUserId);
            Assert.AreEqual(item.Version, items[0].Version);
            Assert.AreEqual(item.WorkflowState, items[0].WorkflowState);
            Assert.AreEqual(item.ItemNumber, items[0].ItemNumber);
            Assert.AreEqual(item.LocationCode, items[0].LocationCode);

            Assert.AreEqual(Constants.WorkflowStates.Created, items[0].WorkflowState);
            Assert.AreEqual(item.Id, items[0].Id);
            Assert.AreEqual(1, items[0].Version);
                        
            Assert.AreEqual(item.Name, itemVersions[0].Name);
            Assert.AreEqual(item.Description, itemVersions[0].Description);
            Assert.AreEqual(item.Enabled, itemVersions[0].Enabled);
            Assert.AreEqual(item.ItemListId, itemVersions[0].ItemListId);

            Assert.AreEqual(item.UpdatedByUserId, itemVersions[0].UpdatedByUserId);
            Assert.AreEqual(item.CreatedByUserId, itemVersions[0].CreatedByUserId);
            Assert.AreEqual(item.Version, itemVersions[0].Version);
            Assert.AreEqual(item.WorkflowState, itemVersions[0].WorkflowState);
            Assert.AreEqual(item.ItemNumber, itemVersions[0].ItemNumber);
            Assert.AreEqual(item.LocationCode, itemVersions[0].LocationCode);

            Assert.AreEqual(Constants.WorkflowStates.Created, itemVersions[0].WorkflowState);
            Assert.AreEqual(1, itemVersions[0].Version);
        }

        [Test]
        public async Task Item_Update_DoesUpdate()
        {            
            // Arrange
            ItemList itemList = new ItemList
            {
                Name = Guid.NewGuid().ToString()
            };

            await itemList.Create(DbContext);
            
            Item item = new Item
            {
                Name = Guid.NewGuid().ToString(),
                Description = Guid.NewGuid().ToString(),
                Enabled = true,
                ItemListId = itemList.Id,
                UpdatedByUserId = 1,
                CreatedByUserId = 1,
                ItemNumber = "1",
                LocationCode = "2",
                Sku = "3",
            };
            await item.Create(DbContext);

            // Act
            item = await DbContext.Items.FirstOrDefaultAsync();

            string oldName = item.Name;
            item.Name = "hello";
            await item.Update(DbContext);
            
            List<Item> items = DbContext.Items.AsNoTracking().ToList();
            List<ItemVersion> itemVersions = DbContext.ItemVersions.AsNoTracking().ToList();

            // Assert
            Assert.AreEqual(1, items.Count);
            Assert.AreEqual(2, itemVersions.Count);
            Assert.AreEqual("hello", items[0].Name);
            Assert.AreEqual(item.Description, items[0].Description);
            Assert.AreEqual(item.Enabled, items[0].Enabled);
            Assert.AreEqual(item.ItemListId, items[0].ItemListId);

            Assert.AreEqual(item.UpdatedByUserId, items[0].UpdatedByUserId);
            Assert.AreEqual(item.CreatedByUserId, items[0].CreatedByUserId);
            Assert.AreEqual(item.WorkflowState, items[0].WorkflowState);
            Assert.AreEqual(item.ItemNumber, items[0].ItemNumber);
            Assert.AreEqual(item.LocationCode, items[0].LocationCode);
            
            Assert.AreEqual(Constants.WorkflowStates.Created, items[0].WorkflowState);
            Assert.AreEqual(item.Id, items[0].Id);
            Assert.AreEqual(2, items[0].Version);
                        
            Assert.AreEqual(oldName, itemVersions[0].Name);
            Assert.AreEqual(item.Description, itemVersions[0].Description);
            Assert.AreEqual(item.Enabled, itemVersions[0].Enabled);
            Assert.AreEqual(item.ItemListId, itemVersions[0].ItemListId);

            Assert.AreEqual(item.UpdatedByUserId, itemVersions[0].UpdatedByUserId);
            Assert.AreEqual(item.CreatedByUserId, itemVersions[0].CreatedByUserId);
            Assert.AreEqual(item.Version, itemVersions[1].Version);
            Assert.AreEqual(item.WorkflowState, itemVersions[0].WorkflowState);
            Assert.AreEqual(item.ItemNumber, itemVersions[0].ItemNumber);
            Assert.AreEqual(item.LocationCode, itemVersions[0].LocationCode);

            Assert.AreEqual(Constants.WorkflowStates.Created, itemVersions[0].WorkflowState);
            Assert.AreEqual(item.Id, itemVersions[0].ItemId);
            Assert.AreEqual(1, itemVersions[0].Version);            
                        
            Assert.AreEqual("hello", itemVersions[1].Name);
            Assert.AreEqual(item.Description, itemVersions[1].Description);
            Assert.AreEqual(item.Enabled, itemVersions[1].Enabled);
            Assert.AreEqual(item.ItemListId, itemVersions[1].ItemListId);

            Assert.AreEqual(item.UpdatedByUserId, itemVersions[1].UpdatedByUserId);
            Assert.AreEqual(item.CreatedByUserId, itemVersions[1].CreatedByUserId);
            Assert.AreEqual(2, itemVersions[1].Version);
            Assert.AreEqual(item.WorkflowState, itemVersions[1].WorkflowState);
            Assert.AreEqual(item.ItemNumber, itemVersions[1].ItemNumber);
            Assert.AreEqual(item.LocationCode, itemVersions[1].LocationCode);

            Assert.AreEqual(Constants.WorkflowStates.Created, itemVersions[1].WorkflowState);
            Assert.AreEqual(item.Id, itemVersions[1].ItemId);
        }

        [Test]
        public async Task Item_Delete_DoesDelete()
        {
            // Arrange
            ItemList itemList = new ItemList
            {
                Name = Guid.NewGuid().ToString()
            };

            await itemList.Create(DbContext);
            
            Item item = new Item
            {
                Name = Guid.NewGuid().ToString(),
                Description = Guid.NewGuid().ToString(),
                Enabled = true,
                ItemListId = itemList.Id,
                UpdatedByUserId = 1,
                CreatedByUserId = 1,
                Version = 1,
                WorkflowState = Constants.WorkflowStates.Created,
                ItemNumber = "1",
                LocationCode = "2",
                Sku = "3",
            };
            await item.Create(DbContext);

            // Act
            item = await DbContext.Items.FirstOrDefaultAsync();

            await item.Delete(DbContext);
            
            
            List<Item> items = DbContext.Items.AsNoTracking().ToList();
            List<ItemVersion> itemVersions = DbContext.ItemVersions.AsNoTracking().ToList();

            // Assert
            Assert.AreEqual(1, items.Count);
            Assert.AreEqual(2, itemVersions.Count);
            Assert.AreEqual(item.Name, items[0].Name);
            Assert.AreEqual(item.Description, items[0].Description);
            Assert.AreEqual(item.Enabled, items[0].Enabled);
            Assert.AreEqual(item.ItemListId, items[0].ItemListId);
            Assert.AreEqual(item.UpdatedByUserId, items[0].UpdatedByUserId);
            Assert.AreEqual(item.CreatedByUserId, items[0].CreatedByUserId);
            Assert.AreEqual(item.Version, items[0].Version);
            Assert.AreEqual(item.WorkflowState, items[0].WorkflowState);
            Assert.AreEqual(item.ItemNumber, items[0].ItemNumber);
            Assert.AreEqual(item.LocationCode, items[0].LocationCode);

            Assert.AreEqual(Constants.WorkflowStates.Removed, items[0].WorkflowState);
            Assert.AreEqual(item.Id, items[0].Id);
            Assert.AreEqual(2, items[0].Version);
                        
            Assert.AreEqual(item.Name, itemVersions[0].Name);
            Assert.AreEqual(item.Description, itemVersions[0].Description);
            Assert.AreEqual(item.Enabled, itemVersions[0].Enabled);
            Assert.AreEqual(item.ItemListId, itemVersions[0].ItemListId);
            Assert.AreEqual(Constants.WorkflowStates.Created, itemVersions[0].WorkflowState);
            Assert.AreEqual(item.Id, itemVersions[0].ItemId);
            Assert.AreEqual(1, itemVersions[0].Version);            
                        
            Assert.AreEqual(item.Name, itemVersions[1].Name);
            Assert.AreEqual(item.Description, itemVersions[1].Description);
            Assert.AreEqual(item.Enabled, itemVersions[1].Enabled);
            Assert.AreEqual(item.ItemListId, itemVersions[1].ItemListId);
            Assert.AreEqual(Constants.WorkflowStates.Removed, itemVersions[1].WorkflowState);
            Assert.AreEqual(item.Id, itemVersions[1].ItemId);
            Assert.AreEqual(2, itemVersions[1].Version);
        }
    }
}