using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data.Entity;
using Serilog;
using NewRelic.Api.Agent;
using EM.DTO.FieldLevelRestriction.Enums;
using EM.Entities.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Results;

namespace EM.Entities.Repositories
{
    public class RestrictionRepository : SessionInfoRepository, IRestrictionRepository
    {
        const string errorMessage = "Error while saving the restrictions.";
        public RestrictionRepository(IOracleContext databaseContext) : base(databaseContext) { }

        [Transaction]
        public async Task<List<UserRestrictionResponseDTO>> GetUsers(int companyId)
        {
            var users = from user in context.BS__EMS_USERS
                        join mask in context.EMS_PARTICIPANT_MASK_USER_MAPPING
                        on user.USERID equals mask.USERID into usermask
                        from x in usermask.DefaultIfEmpty()
                        join filter in context.EMS_PARTICIPANT_FILTER_USER_MAPPINGS
                        on user.USERID equals filter.USERID into userfilter
                        from y in userfilter.DefaultIfEmpty()
                        join report in context.EMS_REPORT_RESTRICTION_USER_MAPPING
                        on user.USERID equals report.USERID into userreport
                        from z in userreport.DefaultIfEmpty()
                        where user.BS__EMS_USER_ROLE.Any(b => b.BS__EMS_COMPANY_ROLE_USER.Any(company => company.COMPANYID == companyId))
                        select new UserRestrictionResponseDTO()
                        {
                            UserId = user.USERID,
                            Name = user.BS__EMS_CONTACT_INFO.FIRSTNAME,
                            MaskId = x.MASKID,
                            FilterId = y.FILTERID,
                            ReportRestrictionId = z.RESTRICTIONID
                        };

            return await users.ToListAsync();
        }

        [Transaction]
        public async Task<ISaveResult> SaveRestrictions(UserRestrictionRequestDTO request, int currentUserId)
        {
            var result = new SaveResult();
            try
            {
                foreach (var userId in request.UserIds)
                {
                    foreach (var restriction in request.Restrictions)
                    {
                        switch (restriction.restrictionType)
                        {
                            case RestrictionType.ParticipantFieldMasking:
                                var existingMaskMappings = context.EMS_PARTICIPANT_MASK_USER_MAPPING
                                    .FirstOrDefault(x => x.USERID == userId);

                                if (existingMaskMappings == null) // Entry Exist
                                {
                                    if (restriction.restrictionId == null) // Remove if null
                                    {
                                        context.EMS_PARTICIPANT_MASK_USER_MAPPING.Remove(existingMaskMappings);
                                    }
                                    else // Else Create
                                    {
                                        context.EMS_PARTICIPANT_MASK_USER_MAPPING.Add(new EMS_PARTICIPANT_MASK_USER_MAPPING()
                                        {
                                            USERID = userId,
                                            MASKID = (int)restriction.restrictionId,
                                            LASTMODUSERID = currentUserId,
                                            LASTMODDATETIME = DateTime.UtcNow,
                                            USERROLEID = null
                                        });
                                    }
                                }
                                else // If Not Exist
                                {
                                    if (restriction.restrictionId == null) //Dont add if Null
                                    {
                                        continue;
                                    }
                                    // else update
                                    existingMaskMappings.MASKID = (int)restriction.restrictionId;
                                    existingMaskMappings.LASTMODUSERID = currentUserId;
                                    existingMaskMappings.LASTMODDATETIME = DateTime.UtcNow;
                                }
                                break;

                            case RestrictionType.ParticipantFiltering:
                                var existingFilterMappings = context.EMS_PARTICIPANT_FILTER_USER_MAPPINGS
                                    .FirstOrDefault(x => x.USERID == userId);

                                if (existingFilterMappings == null)
                                {
                                    if (restriction.restrictionId == null)
                                    {
                                        context.EMS_PARTICIPANT_FILTER_USER_MAPPINGS.Remove(existingFilterMappings);
                                    }
                                    else
                                    {
                                        context.EMS_PARTICIPANT_FILTER_USER_MAPPINGS.Add(new EMS_PARTICIPANT_FILTER_USER_MAPPING()
                                        {
                                            USERID = userId,
                                            FILTERID = (int)restriction.restrictionId,
                                            LASTMODUSERID = currentUserId,
                                            LASTMODDATETIME = DateTime.UtcNow,
                                            USERROLEID = null
                                        });
                                    }
                                }
                                else
                                {
                                    if (restriction.restrictionId == null)
                                    {
                                        continue;
                                    }
                                    existingFilterMappings.FILTERID = (int)restriction.restrictionId;
                                    existingFilterMappings.LASTMODUSERID = currentUserId;
                                    existingFilterMappings.LASTMODDATETIME = DateTime.UtcNow;
                                }
                                break;

                            case RestrictionType.Report:
                                var existingMappings = context.EMS_REPORT_RESTRICTION_USER_MAPPING
                                    .FirstOrDefault(x => x.USERID == userId);

                                if (existingMappings == null)
                                {
                                    if (restriction.restrictionId == null)
                                    {
                                        context.EMS_REPORT_RESTRICTION_USER_MAPPING.Remove(existingMappings);
                                    }
                                    else
                                    {
                                        context.EMS_REPORT_RESTRICTION_USER_MAPPING.Add(new EMS_REPORT_RESTRICTION_USER_MAPPING()
                                        {
                                            USERID = userId,
                                            RESTRICTIONID = (int)restriction.restrictionId,
                                            LASTMODUSERID = currentUserId,
                                            LASTMODDATETIME = DateTime.UtcNow,
                                            USERROLEID = null
                                        });
                                    }
                                }
                                else
                                {
                                    if (restriction.restrictionId == null)
                                    {
                                        continue;
                                    }
                                    existingMappings.RESTRICTIONID = (int)restriction.restrictionId;
                                    existingMappings.LASTMODUSERID = currentUserId;
                                    existingMappings.LASTMODDATETIME = DateTime.UtcNow;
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
    }
}
