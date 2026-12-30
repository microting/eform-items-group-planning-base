// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.ItemsGroupPlanningBase.Infrastructure.Data.Entities
{
    using System;
    using System.Reflection;
    using System.Threading.Tasks;
    using eForm.Infrastructure.Constants;
    using eFormApi.BasePn.Infrastructure.Database.Base;

    public class PnBase : BaseEntity
    {
        public async Task Create(ItemsGroupPlanningPnDbContext dbContext)
        {
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
            Version = 1;
            WorkflowState = Constants.WorkflowStates.Created;

            await dbContext.AddAsync(this);
            await dbContext.SaveChangesAsync();

            var res = MapVersion(this);
            if (res != null)
            {
                await dbContext.AddAsync(res);
                await dbContext.SaveChangesAsync();
            }
        }

        public async Task Update(ItemsGroupPlanningPnDbContext dbContext)
        {
            await UpdateInternal(dbContext);
        }

        public async Task Delete(ItemsGroupPlanningPnDbContext dbContext)
        {
            await UpdateInternal(dbContext, Constants.WorkflowStates.Removed);
        }

        private async Task UpdateInternal(ItemsGroupPlanningPnDbContext dbContext, string state = null)
        {
            if (state != null)
            {
                WorkflowState = state;
            }

            if (dbContext.ChangeTracker.HasChanges())
            {
                Version += 1;
                UpdatedAt = DateTime.UtcNow;

                await dbContext.SaveChangesAsync();

                var res = MapVersion(this);
                if (res != null)
                {
                    await dbContext.AddAsync(res);
                    await dbContext.SaveChangesAsync();
                }
            }
        }

        private static object MapVersion(object obj)
        {
            var type = obj.GetType().UnderlyingSystemType;
            var className = type.Name;
            var name = obj.GetType().FullName + "Version";
            var resultType = Assembly.GetExecutingAssembly().GetType(name);
            if (resultType == null)
            {
                return null;
            }

            var returnObj = Activator.CreateInstance(resultType);

            var curreList = obj.GetType().GetProperties();
            foreach (var prop in curreList)
            {
                if (prop.PropertyType.FullName != null && !prop.PropertyType.FullName.Contains("Microting.ItemsGroupPlanningBase.Infrastructure.Data.Entities"))
                {
                    try
                    {
                        var propName = prop.Name;
                        if (propName != "Id")
                        {
                            var propValue = prop.GetValue(obj);
                            var targetType = returnObj?.GetType();
                            var targetProp = targetType?.GetProperty(propName);

                            targetProp?.SetValue(returnObj, propValue, null);
                        }
                        else
                        {
                            var propValue = prop.GetValue(obj);
                            var targetType = returnObj?.GetType();
                            var targetProp = targetType?.GetProperty($"{className}Id");

                            targetProp?.SetValue(returnObj, propValue, null);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"{ex.Message} - Property:{prop.Name} probably not found on Class {returnObj?.GetType().Name}");
                    }
                }
            }

            return returnObj;
        }
    }
}