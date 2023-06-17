using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using EM.BusinessLogic.Users.Enums;
using EM.Entities.Companies;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Entities.Users;
using EM.Utilities.Extensions;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using Certent.EM.Logging;
using Oracle.ManagedDataAccess.Client;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class UserManagementRepository : SessionInfoRepository, IUserManagementRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<UserManagementRepository>();

        public UserManagementRepository(IOracleContext dbContext) : base(dbContext)
        {
            
        }

        /// <summary>
        /// get user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Transaction]
        public User GetUser(int userId)
        {
            var predicate = PredicateBuilder.True<BS__EMS_USER>();
            predicate = predicate.And(a => a.USERID == userId);
            var user = QueryUsers(predicate, userId).FirstOrDefault();
            return user;
        }

        [Transaction]
        public int? GetUserIdByFederationId(int providerId, string federationId)
        {
            var type = new UserManagementTranslator().TranslateSsoFederationMapFieldType(SSOFederationMapFieldType.LoginID);
            var federationMap = context.EMS_SSO_FEDERATIONID_MAP.FirstOrDefault(x => (x.PROVIDERID == providerId) && (x.FEDERATIONID == federationId) && (x.IDTYPE == type));
            if (federationMap != null)
            {
                var user = context.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID == federationMap.FIELDVALUE);
                if (user != null)
                {
                    return user.USERID.ToInt();
                }
            }
            return null;
        }

        /// <summary>
        /// add a user
        /// </summary>
        /// <param name="user"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult CreateUser(User user, int userId)
        {
            var result = new SaveResult();

            try
            {
                result = PersistUser(user, userId, true);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save a user");
                Log.WithPii().Error(ex, "Failed to save a user : {LoginId}", user.LoginId);
                
                result.Errors.Add("Database error during save operation.");
                #if DEBUG
                    result.Errors.Add(ex.Message);
                #endif
                throw;
            }

            return result;
        }

        /// <summary>
        /// update a user
        /// </summary>
        /// <param name="user"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult UpdateUser(User user, int userId)
        {
            var result = new SaveResult();

            try
            {
                result = PersistUser(user, userId, false);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save a user: {UserId}", user.Id);
                Log.WithPii().Error(ex, "Failed to save a user: {UserId} ({LoginId})", user.Id, user.LoginId);
                
                result.Errors.Add("Database error during save operation.");
                #if DEBUG
                    result.Errors.Add(ex.Message);
                #endif
                throw;
            }

            return result;
        }

        /// <summary>
        /// delete an existing user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult DeleteUser(int userId)
        {
            var result = new SaveResult();

            var user = context.BS__EMS_USERS.FirstOrDefault(a => a.USERID == userId);
            if (user == null)
            {
                result.AddError("Cannot find the user deleted");
                return result;
            }

            var type = new UserManagementTranslator().TranslateSsoFederationMapFieldType(SSOFederationMapFieldType.LoginID);
            var federationMaps = context.EMS_SSO_FEDERATIONID_MAP.Where(x => x.IDTYPE == type && x.FIELDVALUE == user.LOGINID);
            context.EMS_SSO_FEDERATIONID_MAP.RemoveRange(federationMaps);

            var companyRoleUsers = context.BS__EMS_COMPANY_ROLE_USERS.Where(a => a.USERID == userId);
            context.BS__EMS_COMPANY_ROLE_USERS.RemoveRange(companyRoleUsers);

            var userRoles = context.BS__EMS_USER_ROLES.Where(a => a.USERID == userId);
            context.BS__EMS_USER_ROLES.RemoveRange(userRoles);

            var userSessions = context.BS__EMS_WEB_SITE_SESSIONS.Where(a => a.USERID == userId);
            context.BS__EMS_WEB_SITE_SESSIONS.RemoveRange(userSessions);

            context.BS__EMS_USERS.Remove(user);

            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to delete the user - {UserId}", user.USERID);
                    result.AddError($"Unable to delete the user - {user}");
                    trans.Rollback();
                } 
            }

            return result;
        }

        /// <summary>
        /// assign role to the company
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="companyId"></param>
        /// <param name="lastModUser"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult AssignRoleToCompany(int roleId, int companyId, int? lastModUser = null)
        {
            var result = new SaveResult();

            var role = context.BS__EMS_ROLES.FirstOrDefault(a => a.ROLEID == roleId);
            if (role == null)
            {
                result.AddError("Invalid role. Role does not exists.");
                return result;
            }

            var company = context.BS__EMS_COMPANIES.FirstOrDefault(a => a.COMPANYID == companyId);
            if (company == null)
            {
                result.AddError("Invalid company. Company does not exists.");
                return result;
            }

            var companyRole =
                context.BS__EMS_COMPANY_ROLES.FirstOrDefault(a => a.ROLEID == roleId && a.COMPANYID == companyId);
            if (companyRole != null)
            {
                result.AddError("Role is already assigned to the company");
                return result;
            }

            companyRole = new BS__EMS_COMPANY_ROLE();
            companyRole.ROLEID = roleId;
            companyRole.COMPANYID = companyId;
            companyRole.LASTMODDATETIME = DateTime.Now;
            companyRole.LASTMODUSERID = lastModUser;
            companyRole.USENEWUX = "Y";

            using (var trans = context.Database.BeginTransaction())
            {
                context.BS__EMS_COMPANY_ROLES.Add(companyRole);
                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to assign the role - {RoleName} to the company - {CompanyName}", role.ROLENAME, company.COMPANYNAME);
                    result.AddError("Unable to assign the role to the company");
                    trans.Rollback();
                }
            }

            return result;
        }

        /// <summary>
        /// assign user to role
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <param name="lastModUser"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult AssignUserToRole(int userId, int roleId, int? lastModUser = null)
        {
            var result = new SaveResult();
            var role = context.BS__EMS_ROLES.FirstOrDefault(a => a.ROLEID == roleId);
            if (role == null)
            {
                result.AddError("Invalid role. Role does not exists.");
                return result;
            }

            var user = context.BS__EMS_USERS.FirstOrDefault(a => a.USERID == userId);
            if (user == null)
            {
                result.AddError("Invalid user. User does not exists.");
                return result;
            }

            var userRole = context.BS__EMS_USER_ROLES.FirstOrDefault(a => a.ROLEID == roleId && a.USERID == userId);
            if (userRole != null)
            {
                result.AddError("Role is already assigned to this user");
                return result;
            }
            
            userRole = new BS__EMS_USER_ROLE();
            userRole.USERID = userId;
            userRole.ROLEID = roleId;
            userRole.LASTMODDATETIME = DateTime.Now;
            userRole.LASTMODUSERID = lastModUser;

            using (var trans = context.Database.BeginTransaction())
            {
                context.BS__EMS_USER_ROLES.Add(userRole);
                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to assign the role - {RoleName} to the user - {UserId}", role.ROLENAME, user.USERID);
                    result.AddError("Unable to assign the role to the user");
                    trans.Rollback();
                }
            }

            return result;
        }

        /// <summary>
        /// assign user and role to a company
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <param name="companyId"></param>
        /// <param name="isReadOnly"></param>
        /// <param name="lastModUser"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult AssignUserAndRoleToCompany(int userId, int roleId, int companyId,
            bool isReadOnly = true, int? lastModUser = null)
        {
            var result = new SaveResult();

            var company = context.BS__EMS_COMPANIES.FirstOrDefault(a => a.COMPANYID == companyId);
            if (company == null)
            {
                result.AddError("Invalid company. Company does not exists.");
                return result;
            }

            var role = context.BS__EMS_ROLES.FirstOrDefault(a => a.ROLEID == roleId);
            if (role == null)
            {
                result.AddError("Invalid role. Role does not exists.");
                return result;
            }

            var user = context.BS__EMS_USERS.FirstOrDefault(a => a.USERID == userId);
            if (user == null)
            {
                result.AddError("Invalid user. User does not exists.");
                return result;
            }

            var companyRoleUser = context.BS__EMS_COMPANY_ROLE_USERS.FirstOrDefault(a =>
                a.COMPANYID == companyId && a.ROLEID == roleId && a.USERID == userId);

            if (companyRoleUser != null)
            {
                result.AddError("The user and role are already assigned to the company");
                return result;
            }

            var userRole = context.BS__EMS_USER_ROLES.FirstOrDefault(a => a.ROLEID == roleId && a.USERID == userId);
            if (userRole == null)
            {
                result = (SaveResult) AssignUserToRole(userId, roleId, lastModUser);
                if (!result.Successful) return result;
                result = new SaveResult();
            }

            var companyRole =
                context.BS__EMS_COMPANY_ROLES.FirstOrDefault(a => a.COMPANYID == companyId && a.ROLEID == roleId);
            if (companyRole == null)
            {
                result = (SaveResult) AssignRoleToCompany(roleId, companyId, lastModUser);
                if (!result.Successful) return result;
                result = new SaveResult();
            }

            var securityLevel = isReadOnly ? LegacySecurityLevel.Read : LegacySecurityLevel.ReadWrite;

            companyRoleUser = new BS__EMS_COMPANY_ROLE_USER();
            companyRoleUser.USERID = userId;
            companyRoleUser.ROLEID = roleId;
            companyRoleUser.COMPANYID = companyId;
            companyRoleUser.SECURITYLEVEL = (int) securityLevel;
            companyRoleUser.LASTMODDATETIME = DateTime.Now;
            companyRoleUser.LASTMODUSERID = lastModUser;

            using (var trans = context.Database.BeginTransaction())
            {
                context.BS__EMS_COMPANY_ROLE_USERS.Add(companyRoleUser);
                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to assign the role - {RoleName} and the user - {UserId} to the company - {CompanyName}", role.ROLENAME, userId, company.COMPANYNAME);
                    result.AddError($"Unable to assign the role and the user to the company. {ex.GetBaseException().Message}");
                    trans.Rollback();
                }
            }

            return result;
        }

        /// <summary>
        /// remove role and company association
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult RemoveRoleAndCompanyAssociation(int roleId, int companyId)
        {
            var result = new SaveResult();
            var entity =
                context.BS__EMS_COMPANY_ROLES.FirstOrDefault(a => a.ROLEID == roleId && a.COMPANYID == companyId);
            if (entity == null)
            {
                Log.Error("Role with roleId - {RoleId} and company with companyId - {CompanyId} are not associated", roleId, companyId);
                result.AddError("Role and company are not associated.");
                return result;
            }

            context.BS__EMS_COMPANY_ROLES.Remove(entity);

            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to remove the association between Role with roleId - {RoleId} and company with companyId - {CompanyId}", roleId, companyId);
                result.AddError("Unable to remove the association between Role and the company.");
            }

            return result;
        }

        /// <summary>
        /// remove user associaton
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult RemoveUserAssociation(int userId, int? roleId = null)
        {
            var result = (SaveResult) RemoveCompanyAssociation(userId, roleId);
            if (!result.Successful)
            {
                Log.Error("Unable to remove company association while removing user association for a user with userId - {UserId} and roleId - {RoleId}", userId, roleId);
                result.Errors.Clear();
                result.AddError("Unable to remove company association while remove user association.");
                return result;
            };
            result = new SaveResult();
            var predicate = PredicateBuilder.True<BS__EMS_USER_ROLE>();
            predicate = predicate.And(a => a.USERID == userId);
            if (roleId.HasValue) predicate = predicate.And(a => a.ROLEID == roleId);
            var entities = context.BS__EMS_USER_ROLES.AsExpandable().Where(predicate);
            context.BS__EMS_USER_ROLES.RemoveRange(entities);
            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to remove user association for a user with userId - {UserId} and roleId - {RoleId}", userId, roleId);
                result.AddError("Unable to remove user association");
            }
            return result;
        }

        /// <summary>
        /// remove a company for User and role
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult RemoveCompanyAssociation(int userId, int? roleId = null, int? companyId = null)
        {
            var result = new SaveResult();
            var predicate = PredicateBuilder.True<BS__EMS_COMPANY_ROLE_USER>();
            predicate = predicate.And(a => a.USERID == userId);
            if(roleId.HasValue) predicate = predicate.And(a => a.ROLEID == roleId);
            if (companyId.HasValue) predicate = predicate.And(a => a.COMPANYID == companyId);
            var entities = context.BS__EMS_COMPANY_ROLE_USERS.AsExpandable().Where(predicate);
            context.BS__EMS_COMPANY_ROLE_USERS.RemoveRange(entities);

            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to remove company association for a user with userId - {UserId} and roleId - {RoleId}", userId, roleId);
                result.AddError("Unable to remove company association");
            }

            return result;
        }

        [Transaction]
        public int? FindSsoMapIdByEquityHolder(int equityHolderId, int companyId, int providerId)
        {
            var equityHolderCode = context.EMS_EQUITYHOLDERS.FirstOrDefault(x => (x.EQUITYHOLDERID == equityHolderId)
                && (x.COMPANYID == companyId) && x.EQUITYHOLDERCODE != null)?.EQUITYHOLDERCODE;
            if (!string.IsNullOrWhiteSpace(equityHolderCode))
            {
                var type = new UserManagementTranslator().TranslateSsoFederationMapFieldType(SSOFederationMapFieldType.EquityholderCode);
                return context.EMS_SSO_FEDERATIONID_MAP.FirstOrDefault(x => (x.PROVIDERID == providerId) && (x.COMPANYID == companyId)
                    && (x.FIELDVALUE == equityHolderCode) && (x.IDTYPE == type))?.SSOMAPID.ToInt();
            }
            return null;
        }

        /// <summary>
        /// get user
        /// </summary>
        /// <param name="ssoMapId"></param>
        /// <returns>FederationMap</returns>
        [Transaction]
        public FederationMap GetFederationMap(int ssoMapId)
        {
            FederationMap federationMap = null;
            var entity = context.EMS_SSO_FEDERATIONID_MAP.FirstOrDefault(x => x.SSOMAPID == ssoMapId);
            if (entity != null)
            {
                var translator = new UserManagementTranslator();
                federationMap = new FederationMap()
                {
                    CompanyId = entity.COMPANYID?.ToInt(),
                    FederationId = entity.FEDERATIONID,
                    FieldValue = entity.FIELDVALUE,
                    Id = entity.SSOMAPID.ToInt(),
                    MapFieldType = translator.TranslateSsoFederationMapFieldType(entity.IDTYPE),
                    ProviderId = entity.PROVIDERID.ToInt()
                };
            }
            return federationMap;
        }

        [Transaction]
        public ISaveResult CreateFederationMap(FederationMap federationMap, int lastModUserId)
        {
            var result = new SaveResult();
            int? userId = null;

            if (federationMap == null)
            {
                throw new ArgumentNullException(nameof(federationMap));
            }
            if (string.IsNullOrWhiteSpace(federationMap.FederationId))
            {
                Log.Error("Unable to create Federation Map (Provider ID - {ProviderId}). Federation ID is null or white space", federationMap.ProviderId);
                result.AddError("Unable to create Federation Map. Federation ID is null or white space.");
                return result;
            }

            var provider = context.BS__EMS_COMPANIES.FirstOrDefault(a => a.COMPANYID == federationMap.ProviderId);
            if (provider == null)
            {
                Log.Error("Unable to create Federation Map for federationId - {FederationId} to the provider - {ProviderId}. Cannot find a company for provider Id", federationMap.FederationId, federationMap.ProviderId);
                result.AddError("Unable to create Federation Map. Cannot find a company for the provider.");
                return result;
            }

            //if (!federationMap.MapFieldType.HasValue || string.IsNullOrWhiteSpace(federationMap.FieldValue))
            if ((federationMap.MapFieldType == SSOFederationMapFieldType.Unknown) || string.IsNullOrWhiteSpace(federationMap.FieldValue))
            {
                Log.Error("Unable to create Federation Map for federationId - {FederationId} to the provider - {ProviderId}. Field Type and Field Value must be specified", federationMap.FederationId, federationMap.ProviderId);
                result.AddError("Unable to update Federation Map. Field Type and Field Value must be specified.");
                return result;
            }

            if (federationMap.CompanyId.HasValue)
            {
                var company = context.BS__EMS_COMPANIES.FirstOrDefault(a => a.COMPANYID == federationMap.CompanyId.Value);
                if (company == null)
                {
                    Log.Error("Unable to create Federation Map for federationId - {FederationId} to the provider - {ProviderId}. Cannot find a company for company Id - {CompanyId}", federationMap.FederationId, federationMap.ProviderId, federationMap.CompanyId.Value);
                    result.AddError("Unable to create Federation Map. Cannot find the company.");
                    return result;
                }

                if (company.EMS_SSO_PROVIDER1.All(x => x.COMPANYID != provider.COMPANYID))
                {
                    Log.Error("Unable to update Federation Map for federationId - {FederationId} to the provider - {ProviderId}. Cannot find a company provider relationship", federationMap.FederationId, federationMap.ProviderId);
                    result.AddError("Unable to update Federation Map. Cannot find a company provider relationship.");
                    return result;
                }
            }

            var trimmed = federationMap.FieldValue.Trim();
            if (federationMap.MapFieldType == SSOFederationMapFieldType.EquityholderCode)
            {
                if (!federationMap.CompanyId.HasValue)
                {
                    Log.Error("Unable to create Federation Map for federationId - {FederationId} to the provider - {ProviderId}. Unable to qualify equity holder code since company ID is null", federationMap.FederationId, federationMap.ProviderId);
                    result.AddError("Unable to create Federation Map. Unable to qualify equity holder code since company ID is null.");
                    return result;
                }
                var equityHolder = context.EMS_EQUITYHOLDERS.FirstOrDefault(x => x.COMPANYID == federationMap.CompanyId.Value
                    && x.EQUITYHOLDERCODE != null && x.EQUITYHOLDERCODE.Trim().Equals(trimmed));
                if (equityHolder == null)
                {
                    Log.Error("Unable to create Federation Map for federationId - {FederationId} to the provider - {ProviderId}. Equity holder not found", federationMap.FederationId, federationMap.ProviderId);
                    result.AddError("Unable to create Federation Map. Equity holder not found.");
                    return result;
                }
                userId = equityHolder.BS__EMS_USER?.USERID.ToInt();
            }
            else if (federationMap.MapFieldType == SSOFederationMapFieldType.LoginID)
            {
                userId = context.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID.Trim().Equals(trimmed, StringComparison.InvariantCultureIgnoreCase))?.USERID.ToInt();
                if (!userId.HasValue)
                {
                    Log.Error("Unable to create Federation Map for federationId - {FederationId} to the provider - {ProviderId}. User not found", federationMap.FederationId, federationMap.ProviderId);
                    result.AddError("Unable to create Federation Map. User not found.");
                    return result;
                }
            }
            else
            {
                throw new NotImplementedException();
            }

            var existingEntity = context.EMS_SSO_FEDERATIONID_MAP.FirstOrDefault(a => a.FEDERATIONID == federationMap.FederationId && a.PROVIDERID == federationMap.ProviderId);

            if (existingEntity != null)
            {
                context.EMS_SSO_FEDERATIONID_MAP.Remove(existingEntity);
            }

            var translator = new UserManagementTranslator();

            var key = context.Database.SqlQuery<long>("select SEQ_EMS_SSO_FEDID_MAP.NEXTVAL from dual").First().ToInt();

            var entity = new EMS_SSO_FEDERATIONID_MAP();
            entity.SSOMAPID = key;
            entity.FEDERATIONID = federationMap.FederationId;
            entity.PROVIDERID = federationMap.ProviderId;
            if (federationMap.CompanyId.HasValue)
            {
                entity.COMPANYID = federationMap.CompanyId;
            }
            entity.IDTYPE = translator.TranslateSsoFederationMapFieldType(federationMap.MapFieldType);
            entity.TABLENAME = federationMap.TableName;
            entity.FIELDNAME = federationMap.FieldName;
            entity.FIELDVALUE = federationMap.FieldValue;
            entity.LASTMODDATETIME = DateTime.Now;
            entity.LASTMODUSERID = lastModUserId;

            context.EMS_SSO_FEDERATIONID_MAP.Add(entity);

            //Enable SSO for user
            if (userId.HasValue)
            {
                var userEntity = context.BS__EMS_USERS.FirstOrDefault(x => x.USERID == userId.Value);
                if (userEntity != null)
                {
                    userEntity.SSOENABLED = "Y";
                }
            }

            try
            {
                result.RecordsChanged += context.SaveChanges();
                result.CreatedIds.Add(entity.SSOMAPID.ToInt());
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to create Federation Map for federationId - {FederationId} to the provider - {ProviderId}. This is the federation object - {@FederationMap}", federationMap.FederationId, federationMap.ProviderId, federationMap);
                result.AddError($"Unable to create Federation Map. {ex.GetBaseException().Message}");
            }

            return result;
        }

        [Transaction]
        public ISaveResult UpdateFederationMap(FederationMap federationMap, int lastModUserId)
        {
            var result = new SaveResult();

            var provider = context.BS__EMS_COMPANIES.FirstOrDefault(a => a.COMPANYID == federationMap.ProviderId);
            if (provider == null)
            {

                Log.Error("Unable to update Federation Map for federationId - {FederationId} to the provider - {ProviderId}. Cannot find a company for provider Id", federationMap.FederationId, federationMap.ProviderId);
                result.AddError("Unable to update Federation Map. Cannot find a company for the provider.");
                return result;
            }

            if (federationMap.CompanyId.HasValue)
            {
                var company = context.BS__EMS_COMPANIES.FirstOrDefault(a => a.COMPANYID == federationMap.CompanyId.Value);
                if (company == null)
                {
                    Log.Error("Unable to update Federation Map for federationId - {FederationId} to the provider - {ProviderId}. Cannot find a company for company Id - {CompanyId}", federationMap.FederationId, federationMap.ProviderId, federationMap.CompanyId);
                    result.AddError("Unable to update Federation Map. Cannot find the company.");
                    return result;
                }

                if (company.EMS_SSO_PROVIDER1.All(x => x.COMPANYID != provider.COMPANYID))
                {
                    Log.Error("Unable to update Federation Map for federationId - {FederationId} to the provider - {ProviderId}. Cannot find a company provider relationship", federationMap.FederationId, federationMap.ProviderId);
                    result.AddError("Unable to update Federation Map. Cannot find a company provider relationship.");
                    return result;
                }
            }

            //if ((federationMap.MapFieldType.HasValue || federationMap.FieldValue != null) &&
            //    (!federationMap.MapFieldType.HasValue || federationMap.FieldValue == null))
            if (((federationMap.MapFieldType != SSOFederationMapFieldType.Unknown) || federationMap.FieldValue != null) &&
                ((federationMap.MapFieldType == SSOFederationMapFieldType.Unknown) || federationMap.FieldValue == null))
            {
                Log.Error("Unable to update Federation Map for federationId - {FederationId} to the provider - {ProviderId}. Field Type or Field Value are missing. Must specify both or neither", federationMap.FederationId, federationMap.ProviderId);
                result.AddError("Unable to update Federation Map. Field Type or Field Value are missing. Must specify both or neither.");
                return result;
            }

            var existingEntity = context.EMS_SSO_FEDERATIONID_MAP.FirstOrDefault(a => a.FEDERATIONID == federationMap.FederationId && a.PROVIDERID == federationMap.ProviderId);

            if (existingEntity == null)
            {
                Log.Error("Unable to update Federation Map for federationId - {FederationId} to the provider - {ProviderId}. Cannot find the federated map to update", federationMap.FederationId, federationMap.ProviderId);
                result.AddError("Unable to update Federation Map. Cannot find the federated map to update.");
                return result;
            }

            var translator = new UserManagementTranslator();

            if (federationMap.CompanyId.HasValue)
            {
                existingEntity.COMPANYID = federationMap.CompanyId;
            }

            //if (federationMap.MapFieldType.HasValue && federationMap.FieldValue != null)
            if ((federationMap.MapFieldType != SSOFederationMapFieldType.Unknown) && federationMap.FieldValue != null)
            {
                existingEntity.IDTYPE = translator.TranslateSsoFederationMapFieldType(federationMap.MapFieldType);
                existingEntity.TABLENAME = federationMap.TableName;
                existingEntity.FIELDNAME = federationMap.FieldName;
                existingEntity.FIELDVALUE = federationMap.FieldValue;
            }

            existingEntity.LASTMODDATETIME = DateTime.Now;
            existingEntity.LASTMODUSERID = lastModUserId;

            try
            {
                result.RecordsChanged += context.SaveChanges();
                result.CreatedIds.Add(existingEntity.SSOMAPID.ToInt());
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to update Federation Map for federationId - {FederationId} to the provider - {ProviderId}. This is the federation object - {@FederationMap}", federationMap.FederationId, federationMap.ProviderId, federationMap);
                result.AddError($"Unable to update Federation Map. {ex.GetBaseException().Message}");
            }

            return result;
        }

        /// <summary>
        /// query users
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        private List<User> QueryUsers(Expression<Func<BS__EMS_USER, bool>> predicate, int? userId)
        {
            var entities = from emsUser in context.BS__EMS_USERS.AsExpandable().Where(predicate)
                join contactInfo in context.BS__EMS_CONTACT_INFO on emsUser.CONTACTINFOID equals contactInfo
                    .CONTACTINFOID
                select new
                {
                    Id = emsUser.USERID,
                    FirstName = contactInfo.FIRSTNAME,
                    LastName = contactInfo.LASTNAME,
                    Email = contactInfo.EMAILADDRESS,
                    OfficePhone = contactInfo.OFFICEPHONE,
                    LoginId = emsUser.LOGINID
                };

            var materializedEntities = entities.ToList();
            var users = new List<User>();
            materializedEntities.ForEach(entity=>users.Add(new User
            {
                Id = entity.Id.ToInt(),
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                Email = entity.Email,
                OfficePhone = entity.OfficePhone,
                LoginId = entity.LoginId
            }));

            return users;
        }

        /// <summary>
        /// add or update a user
        /// </summary>
        /// <param name="user"></param>
        /// <param name="userId"></param>
        /// <param name="createNew"></param>
        /// <returns></returns>
        [Trace]
        private SaveResult PersistUser(User user, int userId, bool createNew)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                BS__EMS_CONTACT_INFO contactInfo;
                BS__EMS_USER emsUser;
                if (createNew)
                {

                    contactInfo = new BS__EMS_CONTACT_INFO();
                    var contactKey =
                        context.Database.SqlQuery<Int64>(
                            "select seq_bs__ems_contact_info.NextVal from dual").FirstOrDefault();

                    contactInfo.CONTACTINFOID = contactKey;

                    emsUser = new BS__EMS_USER();
                    var userKey = context.Database.SqlQuery<Int64>("select seq_bs__ems_user.NextVal from dual")
                        .FirstOrDefault();

                    emsUser.USERID = userKey;

                    //generate login id
                    var loginId = $"{user.FirstName.Substring(0, 1).Trim().ToUpper()}{user.LastName.Trim().ToUpper()}";
                    emsUser.LOGINID = context.Database.SqlQuery<string>("select f_ems_user_loginid_unique(:loginId) from dual", new OracleParameter("loginId", loginId)).FirstOrDefault();

                    //generate password
                    //Generate a random password(3 uppercase letters + 3 lowercase letters + 2 numbers)
                    var sql = @"select crypt(chr(65 + trunc(dbms_random.value * 26)) || chr(65 + trunc(dbms_random.value * 26)) || chr(65 + trunc(dbms_random.value * 26)) ||
                                         chr(97 + trunc(dbms_random.value * 26)) || chr(97 + trunc(dbms_random.value * 26)) || chr(97 + trunc(dbms_random.value * 26)) ||
                                         chr(48 + trunc(dbms_random.value * 10)) || chr(48 + trunc(dbms_random.value * 10)))
                              from dual";

                    var password = context.Database.SqlQuery<string>(sql).FirstOrDefault();
                    emsUser.PASSWORD = SoapHexBinary.Parse(password).Value;
                    emsUser.CONTACTINFOID = contactInfo.CONTACTINFOID;
                    emsUser.PASSWORDMUSTCHANGE = "N";
                    emsUser.LASTMODDATETIME = DateTime.Now;
                    emsUser.LASTMODUSERID = userId;
                    emsUser.PASSWORDCANNOTCHANGE = "N";
                    emsUser.PASSWORDNEVEREXPIRES = "Y";
                    emsUser.PASSWORDVALIDFORDAYS = 90;
                    emsUser.ACCOUNTDISABLED = "N";
                    emsUser.ACCOUNTPERMANENTDISABLED = "N";
                    emsUser.PASSWORDRESTRICTEDFLAG = "N";
                    emsUser.SSOENABLED = "Y";
                    emsUser.NEWDEVICELOGINCHALLENGE = "N";
                    emsUser.NEWDEVICELOGINNOTIFY = "N";
                }
                else
                {
                    emsUser = context.BS__EMS_USERS.FirstOrDefault(a => a.USERID == user.Id);
                    if (emsUser == null)
                    {
                        result.Errors.Add($"Cannot find the user - {user}");
                        return result;
                    }

                    contactInfo = context.BS__EMS_CONTACT_INFO.FirstOrDefault(a => a.CONTACTINFOID == emsUser.CONTACTINFOID);
                    if (contactInfo == null)
                    {
                        result.Errors.Add($"Cannot find the contact information for the user - {user}");
                        return result;
                    }
                }

                contactInfo.FIRSTNAME = user.FirstName;
                contactInfo.LASTNAME = user.LastName;
                contactInfo.EMAILADDRESS = user.Email;
                contactInfo.OFFICEPHONE = user.OfficePhone;
                contactInfo.LASTMODDATETIME = DateTime.Now;
                contactInfo.LASTMODUSERID = userId;


                if (createNew)
                {
                    context.BS__EMS_CONTACT_INFO.Add(contactInfo);
                    try
                    {
                        result.RecordsChanged += context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Cannot create contact information for the user - {UserId}", emsUser.USERID);
                        result.Errors.Add($"Cannot create contact information for the user - {user}");
                        trans.Rollback();
                        return result;
                    }

                    context.BS__EMS_USERS.Add(emsUser);
                    try
                    {
                        result.RecordsChanged += context.SaveChanges();
                        result.CreatedIds.Add(emsUser.USERID.ToInt());
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Cannot create the user - {UserId}", emsUser.USERID);
                        result.Errors.Add($"Cannot create the user - {user}");
                        trans.Rollback();
                        return result;
                    }
                }
                else
                {
                    try
                    {
                        result.RecordsChanged += context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Unable to update the user information for the user - {UserId}", emsUser.USERID);
                        result.Errors.Add($"Unable to update the user information for the user - {user}");
                        trans.Rollback();
                        return result;
                    }
                }
                trans.Commit();
            }
            return result;
        }
    }
}