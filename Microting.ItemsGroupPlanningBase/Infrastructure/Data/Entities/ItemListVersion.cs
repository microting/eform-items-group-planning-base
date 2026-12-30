// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.ItemsGroupPlanningBase.Infrastructure.Data.Entities
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    using Enums;

    public class ItemListVersion: PnBase
    {                              
        public string Name { get; set; }
        
        public string Description { get; set; }

        public int RepeatEvery { get; set; }
        
        public RepeatType RepeatType { get; set; }
        
        public DateTime? RepeatUntil { get; set; }
        
        public DayOfWeek? DayOfWeek { get; set; }
        
        public int? DayOfMonth { get; set; }
        
        public DateTime? LastExecutedTime { get; set; }

        public bool Enabled { get; set; }
        
        public int RelatedEFormId { get; set; }
        
        public string RelatedEFormName { get; set; }

        [ForeignKey("ItemList")]
        public int ItemListId { get; set; }
        
        public bool DeployedAtEnabled { get; set; }
        
        public bool DoneAtEnabled { get; set; }
        
        public bool DoneByUserNameEnabled { get; set; }
        
        public bool UploadedDataEnabled { get; set; }
        
        public bool LabelEnabled { get; set; }
        
        public bool DescriptionEnabled { get; set; }
        
        public bool SdkFieldEnabled1 { get; set; }
        
        public bool SdkFieldEnabled2 { get; set; }
        
        public bool SdkFieldEnabled3 { get; set; }
        
        public bool SdkFieldEnabled4 { get; set; }
        
        public bool SdkFieldEnabled5 { get; set; }
        
        public bool SdkFieldEnabled6 { get; set; }
        
        public bool SdkFieldEnabled7 { get; set; }
        
        public bool SdkFieldEnabled8 { get; set; }
        
        public bool SdkFieldEnabled9 { get; set; }
        
        public bool SdkFieldEnabled10 { get; set; }
        
        public bool ItemNumberEnabled { get; set; }
        
        public bool LocationCodeEnabled { get; set; }
        
        public bool BuildYearEnabled { get; set; }
        
        public bool TypeEnabled { get; set; }
        
        public bool NumberOfImagesEnabled { get; set; }
        
        public int? SdkFieldId1 { get; set; }

        public int? SdkFieldId2 { get; set; }

        public int? SdkFieldId3 { get; set; }

        public int? SdkFieldId4 { get; set; }

        public int? SdkFieldId5 { get; set; }

        public int? SdkFieldId6 { get; set; }

        public int? SdkFieldId7 { get; set; }

        public int? SdkFieldId8 { get; set; }

        public int? SdkFieldId9 { get; set; }

        public int? SdkFieldId10 { get; set; }
    }
}