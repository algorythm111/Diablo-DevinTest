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
                        join filter in context.EMS_PARTICIPANT_FILTER_USER_MAPPING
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
                switch (request.restrictionType)
                {
                    case RestrictionType.ParticipantFieldMasking:
                        var existingMaskMappings = context.EMS_PARTICIPANT_MASK_USER_MAPPING
                            .FirstOrDefault(x => x.USERID == request.UserId);

                        if (existingMaskMappings == null)
                        {
                            context.EMS_PARTICIPANT_MASK_USER_MAPPING.Add(new EMS_PARTICIPANT_MASK_USER_MAPPING()
                            {
                                USERID = request.UserId,
                                MASKID = request.restrictionId,
                                LASTMODUSERID = currentUserId,
                                LASTMODDATETIME = DateTime.UtcNow,
                                USERROLEID = null
                            });
                        }
                        else
                        {
                            existingMaskMappings.MASKID = request.restrictionId;
                            existingMaskMappings.LASTMODUSERID = currentUserId;
                            existingMaskMappings.LASTMODDATETIME = DateTime.UtcNow;
                        }
                        break;

                    case RestrictionType.ParticipantFiltering:
                        var existingFilterMappings = context.EMS_PARTICIPANT_FILTER_USER_MAPPING
                            .FirstOrDefault(x => x.USERID == request.UserId);

                        if (existingFilterMappings == null)
                        {
                            context.EMS_PARTICIPANT_FILTER_USER_MAPPING.Add(new EMS_PARTICIPANT_FILTER_USER_MAPPING()
                            {
                                USERID = request.UserId,
                                FILTERID = request.restrictionId,
                                LASTMODUSERID = currentUserId,
                                LASTMODDATETIME = DateTime.UtcNow,
                                USERROLEID = null
                            });
                        }
                        else
                        {
                            existingFilterMappings.FILTERID = request.restrictionId;
                            existingFilterMappings.LASTMODUSERID = currentUserId;
                            existingFilterMappings.LASTMODDATETIME = DateTime.UtcNow;
                        }
                        break;

                    case RestrictionType.Report:
                        var existingMappings = context.EMS_REPORT_RESTRICTION_USER_MAPPING
                            .FirstOrDefault(x => x.USERID == request.UserId);

                        if (existingMappings == null)
                        {
                            context.EMS_REPORT_RESTRICTION_USER_MAPPING.Add(new EMS_REPORT_RESTRICTION_USER_MAPPING()
                            {
                                USERID = request.UserId,
                                RESTRICTIONID = request.restrictionId,
                                LASTMODUSERID = currentUserId,
                                LASTMODDATETIME = DateTime.UtcNow,
                                USERROLEID = null
                            });
                        }
                        else
                        {
                            existingMappings.RESTRICTIONID = request.restrictionId;
                            existingMappings.LASTMODUSERID = currentUserId;
                            existingMappings.LASTMODDATETIME = DateTime.UtcNow;
                        }
                        break;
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
