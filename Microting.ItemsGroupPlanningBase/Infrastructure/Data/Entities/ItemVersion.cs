// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.ItemsGroupPlanningBase.Infrastructure.Data.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;

    public class ItemVersion: PnBase
    {
        public string Sku { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Enabled { get; set; }
        public string ItemNumber { get; set; }
        public string LocationCode { get; set; }
        public string BuildYear { get; set; }
        public string Type { get; set; }
        
        public int ItemListId { get; set; }    
        
        [ForeignKey("Item")]
        public int ItemId { get; set; }
    }
}
