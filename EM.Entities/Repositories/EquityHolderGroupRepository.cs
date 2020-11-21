using Certent.EM.Logging;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using EM.Entities.Equityholders;
using EM.Entities.Results;
using EM.Entities.Users;
using EM.Utilities.Extensions;
using LinqKit;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class EquityHolderGroupRepository : BaseRepository, IEquityHolderGroupRepository
    {
        private readonly ILogger<EquityHolderGroupRepository> _logger;

        public EquityHolderGroupRepository(IOracleContext db, ILogger<EquityHolderGroupRepository> logger)
            : base(db)
        {
            _logger = logger;
        }

        [Transaction]
        public List<EquityHolderGroup> GetEquityHolderGroups(int companyId)
        {
            Expression<Func<EMS_EQUITYHOLDER_GROUP, bool>> where = PredicateBuilder
                .True<EMS_EQUITYHOLDER_GROUP>()
                .And(g => g.HEADEQUITYHOLDER.COMPANYID == companyId);

            List<EquityHolderGroup> groups = this.QueryGroups(where, companyId, includeGroupMembers: false);
            return groups;
        }

        [Transaction]
        public EquityHolderGroup GetEquityHolderGroup(int companyId, int equityHolderGroupId)
        {
            Expression<Func<EMS_EQUITYHOLDER_GROUP, bool>> where = PredicateBuilder
                .True<EMS_EQUITYHOLDER_GROUP>()
                .And(g => g.ID == equityHolderGroupId)
                .And(g => g.HEADEQUITYHOLDER.COMPANYID == companyId);

            EquityHolderGroup group = this.QueryGroups(where, companyId, includeGroupMembers: true).FirstOrDefault();

            if (group == null)
            {
                _logger.LogError("Unable to find equity holder group in company {companyId} with ID {equityHolderGroupId}", companyId, equityHolderGroupId);
                return null;
            }

            return group;
        }

        [Transaction]
        public ISaveResult CreateGroup(int companyId, EquityHolderGroup equityHolderGroup, int userId)
        {
            try
            {
                return this.PersistEquityHolderGroup(companyId, equityHolderGroup, userId, createNew: true);
            }
            catch (Exception ex)
            {
                SaveResult result = new SaveResult();
                using (_logger.CreateContext(cb => cb.WithProperty("group", equityHolderGroup)))
                {
                    _logger.LogError(ex, "Failed to save equity holder group");
                }
                result.Errors.Add("Database error during save operation.");
                throw;
            }
        }

        [Transaction]
        public ISaveResult UpdateGroup(int companyId, EquityHolderGroup equityHolderGroup, int userId)
        {
            try
            {
                return this.PersistEquityHolderGroup(companyId, equityHolderGroup, userId, createNew: false);
            }
            catch (Exception ex)
            {
                SaveResult result = new SaveResult();
                using (_logger.CreateContext(cb => cb.WithProperty("group", equityHolderGroup)))
                {
                    _logger.LogError(ex, "Failed to save equity holder group");
                }
                result.Errors.Add("Database error during save operation.");
                throw;
            }
        }

        [Transaction]
        public SaveResult PersistEquityHolderGroup(int companyId, EquityHolderGroup group, int userId, bool createNew)
        {
            bool IsEquityHolderInCompany(int equityHolderId) => this.context.EMS_EQUITYHOLDERS
                .Where(e => e.COMPANYID == companyId).Any(e => e.EQUITYHOLDERID == equityHolderId);

            bool IsEquityHolderHeadDuplicate(int groupId, int equityHolderId) =>
                this.context.EMS_EQUITYHOLDER_GROUPS.Any(e => e.ID != groupId && e.HEADEQUITYHOLDERID == equityHolderId);

            var result = new SaveResult();

            using (IDbTransaction tx = this.context.BeginTransaction())
            {
                EMS_EQUITYHOLDER_GROUP dbGroup;
                Lazy<DateTime> now = new Lazy<DateTime>(() => DateTime.Now);

                if (createNew)
                {
                    // The head equity holder must belong to the target company
                    if (!IsEquityHolderInCompany(group.HeadEquityHolderId))
                    {
                        _logger.LogError("Cannot create equity holder group with head from another company: equityHolderId: {equityHolderId}, companyId: {companyId}", group.HeadEquityHolderId, companyId);
                        result.Errors.Add("Head equity holder does not belong to this company.");
                        return result;
                    }

                    if (IsEquityHolderHeadDuplicate(group.Id, group.HeadEquityHolderId))
                    {
                        _logger.LogError("Cannot create equity holder group with head already a group head for another group in the company: equityHolderId: {equityHolderId}, companyId: {companyId}", group.HeadEquityHolderId, companyId);
                        result.Errors.Add("Head equity holder is already a group head for another group. Group head should be unique within a company.");
                        return result;
                    }

                    ISequence seqEqhGroup = this.context.GetSequence("SEQ_EMS_EQH_GROUP");

                    dbGroup = new EMS_EQUITYHOLDER_GROUP()
                    {
                        ID = seqEqhGroup.GetNextVal(),
                        CREATEDBYUSERID = userId,
                        CREATIONDATETIME = now.Value,
                    };

                    this.context.EMS_EQUITYHOLDER_GROUPS.Add(dbGroup);
                }
                else
                {
                    dbGroup = this.context.EMS_EQUITYHOLDER_GROUPS.Where(g => g.HEADEQUITYHOLDER.COMPANYID == companyId)
                        .FirstOrDefault(g => g.ID == group.Id);

                    if (dbGroup == null)
                    {
                        result.Errors.Add($"Cannot find an equity holder group with for the group head {group.HeadEquityHolder.DisplayName}");
                        return result;
                    }

                    // If the head equity holder is changing, it must be to someone in this company
                    if (group.HeadEquityHolderId != dbGroup.HEADEQUITYHOLDERID && !IsEquityHolderInCompany(group.HeadEquityHolderId))
                    {
                        _logger.LogError("Cannot change head equity holder to someone from another company: equityHolderId: {equityHolderId}, companyId: {companyId}", group.HeadEquityHolderId, companyId);
                        result.Errors.Add("Head equity holder does not belong to this company.");
                        return result;
                    }

                    if (IsEquityHolderHeadDuplicate(group.Id, group.HeadEquityHolderId))
                    {
                        _logger.LogError("Cannot update equity holder group with head already a group head for another group in the company: equityHolderId: {equityHolderId}, companyId: {companyId}", group.HeadEquityHolderId, companyId);
                        result.Errors.Add("Head equity holder is already a group head for another group. Group head should be unique within a company.");
                        return result;
                    }
                }

                dbGroup.HEADEQUITYHOLDERID = group.HeadEquityHolderId;
                dbGroup.GROUPMEMBERMANAGEMENTENABLED = group.GroupMemberManagementEnabled ? "Y" : "N";
                dbGroup.LASTMODUSERID = userId;
                dbGroup.LASTMODDATETIME = now.Value;

                if (createNew)
                {
                    try
                    {
                        result.RecordsChanged += this.context.SaveChanges();
                        group.Id = dbGroup.ID.ToInt();
                        result.CreatedIds.Add(group.Id);
                    }
                    catch (Exception ex)
                    {
                        using (_logger.CreateContext(cb => cb.WithProperty("group", group)))
                        {
                            _logger.LogError(ex, "Could not create equity holder group");
                        }
                        result.Errors.Add($"Could not create equity holder group for the group head - {group.HeadEquityHolder.DisplayName}");
                        return result;
                    }
                }
                else
                {
                    try
                    {
                        result.RecordsChanged += this.context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        using (_logger.CreateContext(cb => cb.WithProperty("group", group)))
                        {
                            _logger.LogError(ex, "Could not update equity holder group");
                        }
                        result.Errors.Add($"Could not update equity holder group for the group head - {group.HeadEquityHolder.DisplayName}");
                        return result;
                    }
                }

                if (group.GroupMembers != null)
                {
                    this.PersistGroupMembers(companyId, group.Id, group.GroupMembers, result);
                    if (result.Successful == false)
                    {
                        return result;
                    }
                }

                tx.Commit();
            }

            return result;
        }

        [Transaction]
        public void PersistGroupMembers(int companyId, int eqhGroupId, List<EquityHolderGroupMember> groupMembers, SaveResult saveResult)
        {
            ISequence seqEqhGroupMem = this.context.GetSequence("SEQ_EMS_EQH_GRP_MEMBER");

            // Get the group members who belong to this company
            List<EMS_EQUITYHOLDER_GROUP_MEMBER> currentMembers = this.context.EMS_EQUITYHOLDER_GROUP_MEMBERS
                .Where(m => m.EQUITYHOLDERGROUPID == eqhGroupId)
                .Where(m => m.EMS_EQUITYHOLDER.COMPANYID == companyId)
                .ToList();

            // Get the proposed members' equity holder records (only the ones that are in this company)
            decimal[] proposedEquityHolderIds = groupMembers.Select(x => x.EquityHolderId.ToDecimal()).ToArray();

            var proposedEquityHolders = this.context.EMS_EQUITYHOLDERS
                .Where(e => proposedEquityHolderIds.Contains(e.EQUITYHOLDERID))
                .Where(e => e.COMPANYID == companyId)
                .ToList();

            // Current members with matching proposed member (if applicable)
            List<EMS_EQUITYHOLDER_GROUP_MEMBER> toRemove = currentMembers
                .GroupJoin(proposedEquityHolders,
                    cm => cm.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                    peq => peq.EQUITYHOLDERID,
                    (cm, peq) => new
                    {
                        CurrentGroupMember = cm,
                        ProposedEquityHolder = peq.FirstOrDefault()
                    })
                .Where(x => x.ProposedEquityHolder == null)
                .Select(x => x.CurrentGroupMember)
                .ToList();

            this.context.EMS_EQUITYHOLDER_GROUP_MEMBERS.RemoveRange(toRemove);

            var toAdd = proposedEquityHolders
                .GroupJoin(currentMembers,
                    peq => peq.EQUITYHOLDERID,
                    cm => cm.EQUITYHOLDERID,
                    (peq, cm) => new
                    {
                        ProposedEquityHolder = peq,
                        CurrentGroupMember = cm.FirstOrDefault()
                    })
                .Where(x => x.CurrentGroupMember == null)
                .Select(x => new EMS_EQUITYHOLDER_GROUP_MEMBER()
                {
                    ID = seqEqhGroupMem.GetNextVal(),
                    EQUITYHOLDERGROUPID = eqhGroupId.ToDecimal(),
                    EQUITYHOLDERID = x.ProposedEquityHolder.EQUITYHOLDERID
                })
                .ToList();

            this.context.EMS_EQUITYHOLDER_GROUP_MEMBERS.AddRange(toAdd);

            try
            {
                saveResult.RecordsChanged += this.context.SaveChanges();
            }
            catch (Exception ex)
            {
                saveResult.Errors.Add($"Error saving group members group with ID {eqhGroupId}");
            }
        }

        [Transaction]
        public List<EquityHolderGroup> QueryGroups(Expression<Func<EMS_EQUITYHOLDER_GROUP, bool>> predicate, int companyId, bool includeGroupMembers)
        {
            IQueryable<EMS_EQUITYHOLDER_GROUP> qGroups = this.context.EMS_EQUITYHOLDER_GROUPS
                .AsExpandable()
                .AsNoTracking()
                .Where(predicate)
                .Include(g => g.HEADEQUITYHOLDER)
                .Include(g => g.CREATEDBY)
                .Include(g => g.CREATEDBY.BS__EMS_CONTACT_INFO)
                .Include(g => g.LASTMODIFIEDBY)
                .Include(g => g.LASTMODIFIEDBY.BS__EMS_CONTACT_INFO);

            if (includeGroupMembers)
            {
                qGroups = qGroups
                    .Include(g => g.GROUP_MEMBERS)
                    .Include(g => g.GROUP_MEMBERS.Select(m => m.EMS_EQUITYHOLDER));
            }

            var groupEntities = qGroups.ToList();

            List<EquityHolderGroup> groups = groupEntities
                .Select(g => new EquityHolderGroup()
                {
                    Id = g.ID.ToInt(),
                    HeadEquityHolderId = g.HEADEQUITYHOLDERID.ToInt(),
                    CreatedByUserId = g.CREATEDBYUSERID.ToInt(),
                    LastModUserId = g.LASTMODUSERID.ToInt(),
                    CreationDateTime = g.CREATIONDATETIME,
                    LastModDateTime = g.LASTMODDATETIME,
                    GroupMemberManagementEnabled = g.GROUPMEMBERMANAGEMENTENABLED.Equals("Y"),
                    CreatedBy = this.MapUser(g.CREATEDBY, g.CREATEDBY?.BS__EMS_CONTACT_INFO),
                    LastModifiedBy = this.MapUser(g.LASTMODIFIEDBY, g.LASTMODIFIEDBY?.BS__EMS_CONTACT_INFO),
                    HeadEquityHolder = this.MapEquityHolder(g.HEADEQUITYHOLDER),
                    GroupMembers = includeGroupMembers ?
                        g.GROUP_MEMBERS
                            // Only include group members who belong to the requested company
                            .Where(m => m.EMS_EQUITYHOLDER.COMPANYID.ToInt() == companyId)
                            .Select(m => this.MapGroupMember(m, m.EMS_EQUITYHOLDER)).ToList() : null
                }).OrderBy(a=>a.HeadEquityHolder.DisplayName) // Map to business objects
                .ToList();

            return groups;
        }

        [Trace]
        private EquityHolderGroupMember MapGroupMember(EMS_EQUITYHOLDER_GROUP_MEMBER mem, EMS_EQUITYHOLDER eqh)
        {
            if (mem == null)
            {
                return null;
            }

            var groupMember = new EquityHolderGroupMember()
            {
                Id = mem.ID.ToInt(),
                EquityHolderGroupId = mem.EQUITYHOLDERGROUPID.ToInt(),
                EquityHolderId = mem.EQUITYHOLDERID.ToInt(),
            };

            if (eqh != null)
            {
                groupMember.EquityHolder = this.MapEquityHolder(eqh);
            }

            return groupMember;
        }

        [Trace]
        private User MapUser(BS__EMS_USER u, BS__EMS_CONTACT_INFO ci)
        {
            if (u == null)
            {
                return null;
            }

            return new User()
            {
                Id = u.ToInt(),
                FirstName = ci?.FIRSTNAME,
                LastName = ci?.LASTNAME,
                Email = ci?.EMAILADDRESS,
                LoginId = u.LOGINID,
                OfficePhone = ci?.OFFICEPHONE
            };
        }

        [Trace]
        private EquityHolder MapEquityHolder(EMS_EQUITYHOLDER eqh)
        {
            if (eqh == null)
            {
                return null;
            }

            return new EquityHolder()
            {
                Id = eqh.EQUITYHOLDERID.ToInt(),
                EquityHolderId = eqh.EQUITYHOLDERID.ToInt(),
                OwnerName = eqh.OWNERNAME,
                FirstName = eqh.FIRSTNAME,
                MiddleName = eqh.MIDDLENAME,
                LastName = eqh.LASTNAME,
                EquityHolderCode = eqh.EQUITYHOLDERCODE
            };
        }

        [Transaction]
        public ISaveResult DeleteGroup(int companyId, int equityHolderGroupId)
        {
            SaveResult result = new SaveResult();

            using (IDbTransaction tx = this.context.BeginTransaction())
            {
                IQueryable<EMS_EQUITYHOLDER_GROUP> qGroupToDelete = this.context.EMS_EQUITYHOLDER_GROUPS
                    .Where(g => g.ID == equityHolderGroupId)
                    .Where(g => g.HEADEQUITYHOLDER.COMPANYID == companyId);

                this.context.EMS_EQUITYHOLDER_GROUPS.RemoveRange(qGroupToDelete);

                try
                {
                    result.RecordsChanged += this.context.SaveChanges();
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error deleting equityholder group with ID {id}", equityHolderGroupId);
                    result.Errors.Add("Error deleting equityholder group");
                }
            }

            return result;
        }
    }
}
