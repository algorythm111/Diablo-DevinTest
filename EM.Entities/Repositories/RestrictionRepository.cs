using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.FieldLevelRestriction.Enums;
using EM.Entities.FieldLevelRestriction;
using EM.Entities.Functions;
using EM.Entities.ReportRestriction;
using EM.Entities.Results;
using Datadog.Trace.Annotations;
using Serilog;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class RestrictionRepository : SessionInfoRepository, IRestrictionRepository
    {
        private const string errorMessage = "Error while saving the restrictions.";
        public RestrictionRepository(IOracleContext databaseContext) : base(databaseContext) { }

        [Trace]
        public async Task<List<UserRestrictionsToGet>> GetUsers(int companyId)
        {
            var users = from user in context.BS__EMS_USERS
                        join info in context.BS__EMS_CONTACT_INFO
                        on user.CONTACTINFOID equals info.CONTACTINFOID
                        join mapping in context.BS__EMS_COMPANY_ROLE_USERS
                        on user.USERID equals mapping.USERID
                        join mask in context.EMS_EQUITYHOLDER_MASK_USER_MAPPING
                        on user.USERID equals mask.USERID into usermask
                        from x in usermask.DefaultIfEmpty()
                        join filter in context.EMS_EQUITYHOLDER_FILTER_USER_MAPPINGS
                        on user.USERID equals filter.USERID into userfilter
                        from y in userfilter.DefaultIfEmpty()
                        join report in context.EMS_REPORT_RESTRICTION_USER_MAPPING
                        on user.USERID equals report.USERID into userreport
                        from z in userreport.DefaultIfEmpty()
                        where mapping.COMPANYID == companyId
                        select new UserRestrictionsToGet()
                        {
                            UserId = user.USERID,
                            LoginId = user.LOGINID,
                            Name = OracleFunctions.F_CONCAT(OracleFunctions.F_CONCAT(info.LASTNAME, ", "), info.FIRSTNAME),
                            MaskId = x.MASKID,
                            FilterId = y.FILTERID,
                            ReportRestrictionId = z.RESTRICTIONID
                        };

            return await users.Distinct().OrderBy(x => x.Name).ToListAsync();
        }

        [Trace]
        public async Task<ISaveResult> SaveRestrictions(UserRestrictionsToSave request, int currentUserId)
        {
            var result = new SaveResult();
            try
            {
                foreach (var userId in request.UserIds)
                {
                    foreach (var restriction in request.Restrictions)
                    {
                        switch (restriction.Type)
                        {
                            case RestrictionType.ParticipantFieldMasking:
                                var existingMaskMappings = context.EMS_EQUITYHOLDER_MASK_USER_MAPPING
                                    .FirstOrDefault(x => x.USERID == userId);

                                if (existingMaskMappings == null) // Entry Exist
                                {
                                    if (restriction.Id == null) // Remove if null
                                    {
                                        continue;
                                    }
                                    else // Else Create
                                    {
                                        context.EMS_EQUITYHOLDER_MASK_USER_MAPPING.Add(new EMS_EQUITYHOLDER_MASK_USER_MAPPING()
                                        {
                                            USERID = userId,
                                            MASKID = (int)restriction.Id,
                                            LASTMODUSERID = currentUserId,
                                            LASTMODDATETIME = DateTime.UtcNow,
                                            USERROLEID = null
                                        });
                                    }
                                }
                                else // If Not Exist
                                {
                                    if (restriction.Id == null) //Dont add if Null
                                    {
                                        context.EMS_EQUITYHOLDER_MASK_USER_MAPPING.Remove(existingMaskMappings);
                                    }
                                    else // else update
                                    {
                                        existingMaskMappings.MASKID = (int)restriction.Id;
                                        existingMaskMappings.LASTMODUSERID = currentUserId;
                                        existingMaskMappings.LASTMODDATETIME = DateTime.UtcNow;
                                    }
                                }
                                break;

                            case RestrictionType.ParticipantFiltering:
                                var existingFilterMappings = context.EMS_EQUITYHOLDER_FILTER_USER_MAPPINGS
                                    .FirstOrDefault(x => x.USERID == userId);

                                if (existingFilterMappings == null)
                                {
                                    if (restriction.Id == null)
                                    {
                                        continue;
                                    }
                                    else
                                    {
                                        context.EMS_EQUITYHOLDER_FILTER_USER_MAPPINGS.Add(new EMS_EQUITYHOLDER_FILTER_USER_MAPPING()
                                        {
                                            USERID = userId,
                                            FILTERID = (int)restriction.Id,
                                            CREATEDBYUSERID = currentUserId,
                                            CREATIONDATE = DateTime.UtcNow,
                                            LASTMODUSERID = currentUserId,
                                            LASTMODDATETIME = DateTime.UtcNow,
                                            USERROLEID = null
                                        });
                                    }
                                }
                                else
                                {
                                    if (restriction.Id == null)
                                    {
                                        context.EMS_EQUITYHOLDER_FILTER_USER_MAPPINGS.Remove(existingFilterMappings);
                                    }
                                    else
                                    {
                                        existingFilterMappings.FILTERID = (int)restriction.Id;
                                        existingFilterMappings.LASTMODUSERID = currentUserId;
                                        existingFilterMappings.LASTMODDATETIME = DateTime.UtcNow;
                                    }
                                }
                                break;

                            case RestrictionType.Report:
                                var existingMappings = context.EMS_REPORT_RESTRICTION_USER_MAPPING
                                    .FirstOrDefault(x => x.USERID == userId);

                                if (existingMappings == null)
                                {
                                    if (restriction.Id == null)
                                    {
                                        continue;
                                    }
                                    else
                                    {
                                        context.EMS_REPORT_RESTRICTION_USER_MAPPING.Add(new EMS_REPORT_RESTRICTION_USER_MAPPING()
                                        {
                                            USERID = userId,
                                            RESTRICTIONID = (int)restriction.Id,
                                            LASTMODUSERID = currentUserId,
                                            LASTMODDATETIME = DateTime.UtcNow,
                                            USERROLEID = null
                                        });
                                    }
                                }
                                else
                                {
                                    if (restriction.Id == null)
                                    {
                                        context.EMS_REPORT_RESTRICTION_USER_MAPPING.Remove(existingMappings);
                                    }
                                    else
                                    {
                                        existingMappings.RESTRICTIONID = (int)restriction.Id;
                                        existingMappings.LASTMODUSERID = currentUserId;
                                        existingMappings.LASTMODDATETIME = DateTime.UtcNow;
                                    }
                                }
                                break;
                        }
                    }
                }
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, errorMessage);
                result.Errors.Add(errorMessage);
                return result;
            }

            result.RecordsChanged = 1;
            return result;
        }

        /// <inheritdoc cref="IRestrictionRepository.GetDatacubeFolderIdsForMaskIdAsync"/>

        [Trace]
        public async Task<IList<Guid>> GetDatacubeFolderIdsForMaskIdAsync(decimal maskID, int companyId)
        {
            return await context.EMS_EQUITYHOLDER_MASK_ENTITY
                .Where(x => x.COMPANYID == companyId && x.MASKID == maskID)
                .SelectMany(x => x.EMS_LOGIDATACUBE_MASK_FOLDER_DATA.Select(y => y.DatacubeFolderId))
                .ToListAsync();
        }


        /// <inheritdoc cref="IRestrictionRepository.GetDatacubeFolderIdsByUserIdAsync"/>
        [Trace]
        public async Task<List<KeyValuePair<long, IList<Guid>>>> GetDatacubeFolderIdsByUserIdAsync(IList<decimal> userIds, int companyId)
        {
            var query = context.EMS_EQUITYHOLDER_MASK_USER_MAPPING
                .Join(context.EMS_EQUITYHOLDER_MASK_ENTITY,
                    maskUser => maskUser.MASKID,
                    maskEntity => maskEntity.MASKID,
                    (maskUser, maskEntity) => new
                    {
                        maskUser.USERID,
                        EMS_EQUITYHOLDER_MASK_ENTITY = maskEntity
                    })
                .Where(x => x.EMS_EQUITYHOLDER_MASK_ENTITY.COMPANYID == companyId && userIds.Contains(x.USERID))
                .Select(x => new
                {
                    UserId = x.USERID,
                    FolderIds = x.EMS_EQUITYHOLDER_MASK_ENTITY.EMS_LOGIDATACUBE_MASK_FOLDER_DATA.Select(y => y.DatacubeFolderId)
                });

            var result = await query.ToListAsync();

            return result
                .GroupBy(x => x.UserId)
                .Select(g => new KeyValuePair<long, IList<Guid>>((long)g.Key, g.SelectMany(x => x.FolderIds).Distinct().ToList()))
                .ToList();
        }
    }
}
