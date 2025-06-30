using EM.BusinessLogic.Interfaces.Persistence;
using LinqKit;
using EM.BusinessLogic.Interfaces.Results;
using Datadog.Trace.Annotations;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EM.Entities.FieldLevelRestriction;
using System.Data.Entity;
using System;
using EM.DTO.FieldLevelRestriction;
using EM.Entities.Results;
using EM.Entities.Helpers;
using System.Text.RegularExpressions;
using EM.Entities.EquityHolderAttribute;
using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Enums;
using System.Net.Http;
using EM.BusinessLogic.Users;
using EM.Utilities;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Defining the contract for working with field level restriction database operation.
    /// </summary>
    public class FieldLevelRestrictionMaskingRepository : SessionInfoRepository, IFieldLevelRestrictionMaskingRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<FxRateRepository>();
        private const int PARTICIPANT_ATTRIBUTE_GROUP_ID = 14;
        private const string EQUITYHOLDER_ATTRIBUTE_PREFIX = "PA-";
        private const string MaskEntityNotFound = "Could not find the mask entity to delete.";

        public FieldLevelRestrictionMaskingRepository(IOracleContext dbContext) : base(dbContext)
        {

        }
        /// <inheritdoc cref="IFieldLevelRestrictionMaskingRepository.GetAllMaskingEntitiesAsync"/>
        [Trace]
        public async Task<IList<MaskEntitiesDTO>> GetAllMaskingEntitiesAsync(int companyId)
        {
            var entities = await context.EMS_EQUITYHOLDER_MASK_ENTITY
                .AsNoTracking()
                .Where(a => a.COMPANYID == companyId && a.ISDELETED == "N")
                .Select(x => new MaskEntitiesDTO
                {
                    MaskId = (int)x.MASKID,
                    MaskName = x.MASKNAME,
                    CompanyId = (int)x.COMPANYID,
                    IsDeleted = x.ISDELETED,
                    LastModUserId = (int)x.LASTMODUSERID,
                    LastModDateTime = x.LASTMODDATETIME
                })
                .OrderBy(x => x.MaskName)
                .ToListAsync();
            return entities;
        }

        [Trace]
        public async Task<IList<MaskMemberDTO>> GetMaskMembers(decimal maskId, int companyId)
        {
            List<MaskMemberDTO> result = new List<MaskMemberDTO>();

            // Groups
            var maskGroups = await context.EMS_EQUITYHOLDER_MASK_GROUP.Select(grp => new
            {
                Id = grp.GROUPID,
                DisplayName = grp.NAME,
                MemberType = "S",
                ParentMemberId = grp.PARENTGROUPID,
                ShowIndividualFields = grp.SHOWINDIVIDUALFIELDS,
                Selected = context.EMS_EQUITYHOLDER_MASK_GROUP_VALUE.Any(gv => gv.MASKID == maskId && gv.GROUPID == grp.GROUPID),
                RestrictionDefined = grp.RESTRICTIONDEFINED,
                RestrictioValue = context.EMS_EQUITYHOLDER_MASK_GROUP_VALUE.Where(gv => gv.MASKID == maskId && gv.GROUPID == grp.GROUPID).FirstOrDefault().RESTRICTIONVALUE
            }).OrderBy(g => g.Id).ToListAsync();

            foreach (var grp in maskGroups)
            {
                var g = new MaskMemberDTO
                {
                    MemberId = grp.Id,
                    DisplayName = grp.DisplayName,
                    MemberType = grp.MemberType,
                    ParentMemberId = grp.ParentMemberId,
                    IsSelected = grp.Selected,
                    IsChildrenSelectable = grp.ShowIndividualFields == "Y",
                    RestrictionDefined = grp.RestrictionDefined,
                    RestrictionValue = grp.RestrictioValue
                };
                result.Add(g);
            }

            // Fields
            var maskFields = await context.EMS_EQUITYHOLDER_MASK_FIELD.Select(fld => new
            {
                Id = fld.FIELDID,
                DisplayName = fld.DISPLAYNAME,
                MemberType = "F",
                ParentMemberId = fld.GROUPID,
                Selected = context.EMS_EQUITYHOLDER_MASK_FIELD_VALUE.Any(fv => fv.MASKID == maskId && fv.FIELDID == fld.FIELDID),
                RestrictionDefined = fld.RESTRICTIONDEFINED,
                RestrictioValue = context.EMS_EQUITYHOLDER_MASK_FIELD_VALUE.Where(fv => fv.MASKID == maskId && fv.FIELDID == fld.FIELDID).FirstOrDefault().RESTRICTIONVALUE
            }).OrderBy(f => f.Id).ToListAsync();

            foreach (var fld in maskFields)
            {
                var f = new MaskMemberDTO
                {
                    MemberId = fld.Id,
                    DisplayName = fld.DisplayName,
                    MemberType = fld.MemberType,
                    ParentMemberId = fld.ParentMemberId,
                    IsChildrenSelectable = false,
                    IsSelected = fld.Selected,
                    RestrictionDefined = fld.RestrictionDefined,
                    RestrictionValue = fld.RestrictioValue
                };
                result.Add(f);
            }

            // Participant Attributes
            var maskParticipantAttributes = await context.EMS_EQUITYHOLDER_ATTRIBUTE
                .Where(pa => pa.COMPANYID == companyId && pa.SECURITYMATRIXENABLED.ToUpper().Equals("Y") && pa.DISABLE.ToUpper().Equals("N"))
                .Select(pa => new
                {
                    Id = pa.ID,
                    DisplayName = pa.ATTRIBUTENAME,
                    MemberType = "P",
                    ParentMemberId = PARTICIPANT_ATTRIBUTE_GROUP_ID,
                    Selected = context.EMS_EQUITYHOLDER_MASK_ATTRIBUTE_VALUE.Any(pv => pv.MASKID == maskId && pv.EQUITYHOLDERATTRIBUTEID == pa.ID),
                    RestrictionValue = context.EMS_EQUITYHOLDER_MASK_ATTRIBUTE_VALUE.Where(pv => pv.MASKID == maskId && pv.EQUITYHOLDERATTRIBUTEID == pa.ID).FirstOrDefault().RESTRICTIONVALUE
                })
                .OrderBy(p => p.DisplayName.ToLower()).ToListAsync();

            foreach (var pa in maskParticipantAttributes)
            {
                var p = new MaskMemberDTO
                {
                    MemberId = pa.Id,
                    DisplayName = pa.DisplayName,
                    MemberType = pa.MemberType,
                    ParentMemberId = pa.ParentMemberId,
                    IsSelected = pa.Selected,
                    RestrictionDefined = "r",
                    RestrictionValue = pa.RestrictionValue
                };
                result.Add(p);
            }

            // Datacube Folders
            var maskDatacubeFolders = await context.EMS_LOGIDATACUBE_MASK_FOLDER_DATA
                .Where(p => p.MaskId == maskId)
                .Select(p => new
                {
                    Id = p.DatacubeFolderId,
                    p.RestrictionValue
                }).ToListAsync();

            foreach (var dc in maskDatacubeFolders)
            {
                var maskedMember = new MaskMemberDTO
                {
                    LogiGuid = dc.Id.ToString("D"),
                    IsSelected = true,
                    RestrictionDefined = "r",
                    RestrictionValue = dc.RestrictionValue,
                    MemberType = ConstantProvider.DatacubeFolderMemberType,
                    ParentMemberId = ConstantProvider.DatacubeFolderParentMemberId
                };
                result.Add(maskedMember);
            }

            return result;
        }

        [Trace]
        public async Task<IList<MaskMemberDTO>> GetMaskMembersByUserId(long userId, int companyId)
        {
            var maskEntity = context.EMS_EQUITYHOLDER_MASK_ENTITY
                .Where(x => x.COMPANYID == companyId &&
                x.EMS_EQUITYHOLDER_MASK_USER_MAPPING.Any(y => y.USERID == userId))
                .FirstOrDefault();

            if (maskEntity == null)
            {
                return null;
            }

            return await GetMaskMembers(maskEntity.MASKID, companyId).ConfigureAwait(false);
        }


        /// <inheritdoc cref="IFieldLevelRestrictionMaskingRepository.GetUserIdsForMaskId(decimal, int)"/>/>
        [Trace]
        public async Task<IList<long>> GetUserIdsForMaskId(decimal maskID, int companyId)
        {
            return await context.EMS_EQUITYHOLDER_MASK_ENTITY
                .Where(x => x.COMPANYID == companyId && x.MASKID == maskID)
                .SelectMany(x => x.EMS_EQUITYHOLDER_MASK_USER_MAPPING.Select(y => y.USERID))
                .ToListAsync();
        }

        [Trace]
        private async Task AddUpdateDatacubeMasking(MaskMemberDTO member, decimal maskId, int userId)
        {
            if (member.MemberType == "D")
            {
                Guid.TryParse(member.LogiGuid, out Guid logiGuid);
                var existingMask = await context.EMS_LOGIDATACUBE_MASK_FOLDER_DATA.Where(p => p.DatacubeFolderId == logiGuid && p.MaskId == maskId).FirstOrDefaultAsync();
                if (member.IsSelected && existingMask == null)
                {
                    var entity = new EMS_LOGIDATACUBE_MASK_FOLDER_DATA
                    {
                        DatacubeFolderId = logiGuid,
                        MaskId = (int)maskId,
                        LastModUserId = userId,
                        LastModDatetime = DateTime.Now,
                        RestrictionValue = member.RestrictionValue
                    };
                    context.EMS_LOGIDATACUBE_MASK_FOLDER_DATA.Add(entity);

                }
                else if (member.IsSelected && existingMask != null && member.RestrictionValue != existingMask.RestrictionValue)
                {
                    existingMask.RestrictionValue = member.RestrictionValue;
                }
                else if (!member.IsSelected && existingMask != null)
                {
                    context.EMS_LOGIDATACUBE_MASK_FOLDER_DATA.Remove(existingMask);
                }
            }
        }

        [Trace]
        public async Task<ISaveResult> SaveMasking(SaveMaskingDTO masking, int userId)
        {
            var result = new SaveResult();
            using (DbContextTransaction trans = context.Database.BeginTransaction())
            {
                try
                {
                    var maskId = masking.MaskId;
                    foreach (var member in masking.MaskMembers)
                    {
                        if (member.MemberType == "S")
                        {
                            var existingMask = await context.EMS_EQUITYHOLDER_MASK_GROUP_VALUE.Where(g => g.GROUPID == member.MemberId && g.MASKID == maskId).FirstOrDefaultAsync();
                            if (member.IsSelected && existingMask == null)
                            {
                                var grp = new EMS_EQUITYHOLDER_MASK_GROUP_VALUE
                                {
                                    GROUPID = (int)member.MemberId,
                                    MASKID = (int)maskId,
                                    LASTMODUSERID = userId,
                                    LASTMODDATETIME = DateTime.Now,
                                    RESTRICTIONVALUE = member.RestrictionValue
                                };
                                context.EMS_EQUITYHOLDER_MASK_GROUP_VALUE.Add(grp);

                            }
                            else if (member.IsSelected && existingMask != null && member.RestrictionValue != existingMask.RESTRICTIONVALUE)
                            {
                                existingMask.RESTRICTIONVALUE = member.RestrictionValue;
                            }
                            else if (!member.IsSelected && existingMask != null)
                            {
                                context.EMS_EQUITYHOLDER_MASK_GROUP_VALUE.Remove(existingMask);
                            }
                        }
                        else if (member.MemberType == "F")
                        {
                            var existingMask = await context.EMS_EQUITYHOLDER_MASK_FIELD_VALUE.Where(f => f.FIELDID == member.MemberId && f.MASKID == maskId).FirstOrDefaultAsync();
                            if (member.IsSelected && existingMask == null)
                            {
                                var fld = new EMS_EQUITYHOLDER_MASK_FIELD_VALUE
                                {
                                    FIELDID = (int)member.MemberId,
                                    MASKID = (int)maskId,
                                    LASTMODUSERID = userId,
                                    LASTMODDATETIME = DateTime.Now,
                                    RESTRICTIONVALUE = member.RestrictionValue
                                };
                                context.EMS_EQUITYHOLDER_MASK_FIELD_VALUE.Add(fld);

                            }
                            else if (member.IsSelected && existingMask != null && member.RestrictionValue != existingMask.RESTRICTIONVALUE)
                            {
                                existingMask.RESTRICTIONVALUE = member.RestrictionValue;
                            }
                            else if (!member.IsSelected && existingMask != null)
                            {
                                context.EMS_EQUITYHOLDER_MASK_FIELD_VALUE.Remove(existingMask);
                            }
                        }
                        else if (member.MemberType == "P")
                        {
                            var existingMask = await context.EMS_EQUITYHOLDER_MASK_ATTRIBUTE_VALUE.Where(p => p.EQUITYHOLDERATTRIBUTEID == member.MemberId && p.MASKID == maskId).FirstOrDefaultAsync();
                            if (member.IsSelected && existingMask == null)
                            {
                                var pa = new EMS_EQUITYHOLDER_MASK_ATTRIBUTE_VALUE
                                {
                                    EQUITYHOLDERATTRIBUTEID = (int)member.MemberId,
                                    MASKID = (int)maskId,
                                    LASTMODUSERID = userId,
                                    LASTMODDATETIME = DateTime.Now,
                                    RESTRICTIONVALUE = member.RestrictionValue
                                };
                                context.EMS_EQUITYHOLDER_MASK_ATTRIBUTE_VALUE.Add(pa);

                            }
                            else if (member.IsSelected && existingMask != null && member.RestrictionValue != existingMask.RESTRICTIONVALUE)
                            {
                                existingMask.RESTRICTIONVALUE = member.RestrictionValue;
                            }
                            else if (!member.IsSelected && existingMask != null)
                            {
                                context.EMS_EQUITYHOLDER_MASK_ATTRIBUTE_VALUE.Remove(existingMask);
                            }
                        }
                        await AddUpdateDatacubeMasking(member, maskId, userId);

                    }
                    await context.SaveChangesAsync();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error saving Masking Details");
                    result.AddError("Error saving Masking Details");
                    trans.Rollback();
                }
            }
            return result;
        }

        [Trace]
        public async Task<ISaveResult> CreateEntity(MaskEntitiesDTO MaskEntitiesDTO, int userId)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    var MaskEntitiesDTOdb = new EMS_EQUITYHOLDER_MASK_ENTITY();
                    MaskEntitiesDTOdb.ISDELETED = "N";
                    MapRulesToEntity(MaskEntitiesDTO, userId, MaskEntitiesDTOdb);
                    context.EMS_EQUITYHOLDER_MASK_ENTITY.Add(MaskEntitiesDTOdb);
                    result.RecordsChanged = await context.SaveChangesAsync();
                    result.CreatedIds.Add((int)MaskEntitiesDTOdb.MASKID);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error creating company rule");
                    result.Errors.Add("Error creating company rule");
                    trans.Rollback();
                    return result;
                }

                trans.Commit();
            }
            return result;
        }
        [Trace]
        public async Task<ISaveResult> UpdateEntity(MaskEntitiesDTO maskEntitiesDTO, int userId)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    var maskEntityDb = await context.EMS_EQUITYHOLDER_MASK_ENTITY.FindAsync(maskEntitiesDTO.MaskId);
                    if (maskEntityDb == null)
                    {
                        result.Errors.Add(MaskEntityNotFound);
                        return result;
                    }
                    maskEntityDb.MASKNAME = maskEntitiesDTO.MaskName;
                    result.RecordsChanged = await context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error updating mask entity");
                    result.Errors.Add("Error updating mask entity");
                    trans.Rollback();
                    return result;
                }

                trans.Commit();
            }
            return result;
        }



        private void MapRulesToEntity(MaskEntitiesDTO maskEntitiesDTO, int userId, EMS_EQUITYHOLDER_MASK_ENTITY maskEntitiesDTOdb)
        {
            maskEntitiesDTOdb.MASKNAME = maskEntitiesDTO.MaskName;
            maskEntitiesDTOdb.COMPANYID = maskEntitiesDTO.CompanyId;
            maskEntitiesDTOdb.ISDELETED = "N";
            maskEntitiesDTOdb.LASTMODUSERID = userId;
            maskEntitiesDTOdb.LASTMODDATETIME = DateTime.Now;
        }
        public async Task<ISaveResult> DeleteMaskEntities(int companyId, int userId, List<int> maskIds)
        {
            List<string> failedEntityNames = new List<string>();
            var result = new SaveResult();
            try
            {
                foreach (var maskId in maskIds)
                {
                    var mask = await GetMaskEntityQuery(companyId, maskId).FirstOrDefaultAsync();
                    if (mask is null)
                    {
                        result.Errors.Add(MaskEntityNotFound);
                        return result;
                    }

                    // Check if there are entries in EMS_PARTICIPANT_MASK_USER_MAPPING
                    var mappings = await context.EMS_EQUITYHOLDER_MASK_USER_MAPPING
                                              .Where(mapping => mapping.MASKID == maskId)
                                              .AnyAsync();

                    if (mappings)
                    {
                        failedEntityNames.Add(mask.MASKNAME);
                        continue;
                    }

                    mask.ISDELETED = "Y";
                    mask.LASTMODUSERID = userId;
                    mask.LASTMODDATETIME = DateTime.Now;
                }

                if (failedEntityNames.Count > 0)
                {
                    result.Errors.Add($"Cannot delete mask entities {string.Join(", ", failedEntityNames)} due to associated user mappings.");
                }

                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error deleting mask entity(s).");
                result.Errors.Add("There was an error while deleting mask entity(s).");
            }
            return result;
        }

        [Trace]
        public async Task<(decimal, string)> GetMaskEntityAsync(int companyId, decimal maskId)
        {
            var mask = await GetMaskEntityQuery(companyId, maskId).AsNoTracking()
                .Select(s => new
                {
                    maskId = s.MASKID,
                    maskName = s.MASKNAME
                })
                .FirstOrDefaultAsync();

            return mask == default ? (0m, string.Empty) : (mask.maskId, string.Join(", ", mask.maskName));
        }

        [Trace]
        public async Task<IList<string>> GetMaskValuesByParticipantAttributeId(decimal participantAttributeId)
        {
            var maskNamesResult = await context.EMS_EQUITYHOLDER_MASK_ATTRIBUTE_VALUE.AsExpandable()
                .Where(x => x.EQUITYHOLDERATTRIBUTEID == participantAttributeId && x.EMS_EQUITYHOLDER_MASK_ENTITY.ISDELETED.ToUpper().Equals("N"))
                .Select(x => x.EMS_EQUITYHOLDER_MASK_ENTITY.MASKNAME)
                .ToListAsync();
            return maskNamesResult;
        }

        [Trace]
        public async Task<IList<string>> GetMaskingConfiguration(int companyId, int userId)
        {
            var result = await context.Database
                .SqlQuery<string>("SELECT REGEXP_REPLACE(UPPER(MF.DISPLAYNAME), '[[:space:]]', '') || '-' || UPPER(MF.TABLENAME) || '-' || MF.GROUPID  " +
                "FROM EMS_EQUITYHOLDER_MASK_USER_MAPPING MUM JOIN EMS_EQUITYHOLDER_MASK_FIELD_VALUE MFV ON MFV.MASKID = MUM.MASKID " +
                "JOIN EMS_EQUITYHOLDER_MASK_FIELD MF ON MFV.FIELDID = MF.FIELDID JOIN EMS_EQUITYHOLDER_MASK_ENTITY EM ON EM.MASKID = MFV.MASKID " +
                "WHERE MUM.USERID = " + userId + " AND EM.COMPANYID = " + companyId).ToListAsync();


            result.AddRange(await context.EMS_EQUITYHOLDER_MASK_USER_MAPPING
                                        .Where(mum => mum.USERID == userId)
                                        .Join(context.EMS_EQUITYHOLDER_MASK_ATTRIBUTE_VALUE,
                                                mum => mum.MASKID,
                                                mav => mav.MASKID,
                                                (mum, mav) => new { mum, mav })
                                        .Join(context.EMS_EQUITYHOLDER_ATTRIBUTE,
                                                temp => temp.mav.EQUITYHOLDERATTRIBUTEID,
                                                ma => ma.ID,
                                                (temp, ma) => new { temp.mum, temp.mav, ma })
                                        .Join(context.EMS_EQUITYHOLDER_MASK_ENTITY,
                                                temp => temp.mav.MASKID,
                                                em => em.MASKID,
                                                (temp, em) => new { temp.mum, temp.ma, em })
                                        .Where(temp => temp.em.COMPANYID == companyId)
                                        .Select(temp => EQUITYHOLDER_ATTRIBUTE_PREFIX + temp.ma.ATTRIBUTENAME)
                                        .ToListAsync());

            return result;
        }

        [Trace]
        public async Task<IList<AccessRestrictionConfiguration>> GetAccessRestrictionConfiguration(int companyId, long userId)
        {
            var configs = await GetMaskMembersByUserId(userId, (int)companyId);
            var configurations = new List<AccessRestrictionConfiguration>();
            if (configs == null) return configurations;
            foreach (var c in configs)
            {
                if (!c.IsSelected) continue;
                configurations.Add(new AccessRestrictionConfiguration
                {
                    Id = (long)c.MemberId,
                    ComponentType = c.MemberType == "S" ? AccessRestrictionComponentType.Group : AccessRestrictionComponentType.Field,
                    RestrictionType = c.RestrictionValue == "r" ? AccessRestrictionType.Mask : AccessRestrictionType.Readonly
                });
            }
            return configurations;
        }

        [Trace]
        public async Task<bool> CanAccessUrl(int companyId, long userId, string route, HttpMethod httpMethod)
        {
            var groupId = await context.EMS_MASK_GROUP_API_ROUTE_MAPPING.Where(r => r.APIROUTE == route).Select(r => r.GROUPID).FirstOrDefaultAsync();
            var config = (await GetAccessRestrictionConfiguration(companyId, userId)).Where(c => groupId == c.Id && c.ComponentType == AccessRestrictionComponentType.Group).FirstOrDefault();

            if (config == null) return true;

            if (httpMethod == HttpMethod.Get && config.RestrictionType == AccessRestrictionType.Readonly)
            {
                return true;
            }

            return false;
        }

        [Trace]
        private IQueryable<EMS_EQUITYHOLDER_MASK_ENTITY> GetMaskEntityQuery(int companyId, decimal maskId)
        {
            var predicate = PredicateBuilder.True<EMS_EQUITYHOLDER_MASK_ENTITY>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.MASKID == maskId);
            predicate = predicate.And(x => x.ISDELETED == "N");
            return context.EMS_EQUITYHOLDER_MASK_ENTITY.AsExpandable()
                 .Where(predicate);
        }
    }
}
