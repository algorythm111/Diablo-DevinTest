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
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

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

        public List<EquityHolderGroup> GetEquityHolderGroups(int companyId)
        {
            Expression<Func<EMS_EQUITYHOLDER_GROUP, bool>> where = PredicateBuilder
                .True<EMS_EQUITYHOLDER_GROUP>()
                .And(g => g.HEADEQUITYHOLDER.COMPANYID == companyId);

            List<EquityHolderGroup> groups = this.QueryGroups(where, includeGroupMembers: false);
            return groups;
        }

        public EquityHolderGroup GetEquityHolderGroup(int companyId, int equityHolderGroupId)
        {
            Expression<Func<EMS_EQUITYHOLDER_GROUP, bool>> where = PredicateBuilder
                .True<EMS_EQUITYHOLDER_GROUP>()
                .And(g => g.ID == equityHolderGroupId)
                .And(g => g.HEADEQUITYHOLDER.COMPANYID == companyId);

            EquityHolderGroup group = this.QueryGroups(where, includeGroupMembers: true).FirstOrDefault();

            if (group == null)
            {
                _logger.LogError("Unable to find equity holder group in company {companyId} with ID {equityHolderGroupId}", companyId, equityHolderGroupId);
                return null;
            }

            return group;
        }

        public ISaveResult CreateGroup(EquityHolderGroup equityHolderGroup, int userId)
        {
            try
            {
                return this.PersistEquityHolderGroup(equityHolderGroup, userId, createNew: true);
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

        public ISaveResult UpdateGroup(EquityHolderGroup equityHolderGroup, int userId)
        {
            try
            {
                return this.PersistEquityHolderGroup(equityHolderGroup, userId, createNew: false);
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

        public SaveResult PersistEquityHolderGroup(EquityHolderGroup group, int userId, bool createNew)
        {
            var result = new SaveResult();

            using (DbContextTransaction tx = this.context.Database.BeginTransaction())
            {
                EMS_EQUITYHOLDER_GROUP dbGroup;
                DateTime now = DateTime.Now;

                if (createNew)
                {
                    ISequence seqEqhGroup = this.context.GetSequence("SEQ_EMS_EQH_GROUP");

                    dbGroup = new EMS_EQUITYHOLDER_GROUP()
                    {
                        ID = seqEqhGroup.GetNextVal(),
                        CREATEDBYUSERID = userId,
                        CREATIONDATETIME = now,
                    };

                    this.context.EMS_EQUITYHOLDER_GROUPS.Add(dbGroup);
                }
                else
                {
                    dbGroup = this.context.EMS_EQUITYHOLDER_GROUPS.FirstOrDefault(g => g.ID == group.Id);

                    if (dbGroup == null)
                    {
                        result.Errors.Add($"Cannot find an equity holder group with ID {group.Id}");
                        return result;
                    }
                }

                dbGroup.HEADEQUITYHOLDERID = group.HeadEquityHolderId;
                dbGroup.LASTMODUSERID = userId;
                dbGroup.LASTMODDATETIME = now;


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
                        result.Errors.Add($"Could not create equity holder group - {group}");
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
                        result.Errors.Add($"Could not update equity holder group - {group}");
                        return result;
                    }
                }

                if (group.GroupMembers != null)
                {
                    this.PersistGroupMembers(group.Id, group.GroupMembers, result);
                }

                tx.Commit();
            }

            return result;
        }

        /// <summary>
        /// Saves a collection of group members and updates <paramref name="saveResult"/>
        /// </summary>
        /// <param name="eqhGroupId"></param>
        /// <param name="groupMembers"></param>
        /// <param name="saveResult"></param>
        public void PersistGroupMembers(int eqhGroupId, List<EquityHolderGroupMember> groupMembers, SaveResult saveResult)
        {
            ISequence seqEqhGroupMem = this.context.GetSequence("SEQ_EMS_EQH_GRP_MEMBER");

            // Get the existing group members
            List<EMS_EQUITYHOLDER_GROUP_MEMBER> dbMembers = this.context.EMS_EQUITYHOLDER_GROUP_MEMBERS
                .Where(m => m.EQUITYHOLDERGROUPID == eqhGroupId)
                .ToList();

            // Figure out records to add and remove
            var toAdd = groupMembers
                .GroupJoin(dbMembers, m => m.EquityHolderId, dbm => dbm.EQUITYHOLDERID, (m, dbm) => (m, dbm))
                .Where(x => !x.dbm.Any())
                .Select(x => new
                {
                    Entity = new EMS_EQUITYHOLDER_GROUP_MEMBER()
                    {
                        ID = seqEqhGroupMem.GetNextVal(),
                        EQUITYHOLDERGROUPID = eqhGroupId,
                        EQUITYHOLDERID = x.m.EquityHolderId
                    },
                    Model = x.m
                })
                .ToList();

            var toRemove = dbMembers
                .GroupJoin(groupMembers, dbm => dbm.EQUITYHOLDERID, m => m.EquityHolderId, (dbm, m) => (dbm, m))
                .Where(x => !x.m.Any())
                .Select(x => new
                {
                    Entity = x.dbm,
                    Model = x.m
                });


            this.context.EMS_EQUITYHOLDER_GROUP_MEMBERS.AddRange(toAdd.Select(x => x.Entity));
            this.context.EMS_EQUITYHOLDER_GROUP_MEMBERS.RemoveRange(toRemove.Select(x => x.Entity));

            try
            {
                saveResult.RecordsChanged += this.context.SaveChanges();
                toAdd.ForEach(x => x.Model.Id = x.Entity.ID.ToInt());
            }
            catch (Exception ex)
            {
                saveResult.Errors.Add($"Error saving group members group with ID {eqhGroupId}");
            }
        }

        public List<EquityHolderGroup> QueryGroups(Expression<Func<EMS_EQUITYHOLDER_GROUP, bool>> predicate, bool includeGroupMembers)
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
                    CreatedBy = this.MapUser(g.CREATEDBY, g.CREATEDBY?.BS__EMS_CONTACT_INFO),
                    LastModifiedBy = this.MapUser(g.LASTMODIFIEDBY, g.LASTMODIFIEDBY?.BS__EMS_CONTACT_INFO),
                    HeadEquityHolder = this.MapEquityHolder(g.HEADEQUITYHOLDER),
                    GroupMembers = includeGroupMembers ?
                        g.GROUP_MEMBERS.Select(m => this.MapGroupMember(m, m.EMS_EQUITYHOLDER)).ToList() : null
                }) // Map to business objects
                .ToList();

            return groups;
        }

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

        private EquityHolder MapEquityHolder(EMS_EQUITYHOLDER eqh)
        {
            if (eqh == null)
            {
                return null;
            }

            return new EquityHolder()
            {
                EquityHolderId = eqh.EQUITYHOLDERID.ToInt(),
                OwnerName = eqh.OWNERNAME,
                FirstName = eqh.FIRSTNAME,
                MiddleName = eqh.MIDDLENAME,
                LastName = eqh.LASTNAME,
                EquityHolderCode = eqh.EQUITYHOLDERCODE
            };
        }

        public ISaveResult DeleteGroup(int companyId, int equityHolderGroupId)
        {
            SaveResult result = new SaveResult();

            using (DbContextTransaction tx = this.context.Database.BeginTransaction())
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
