using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Transactions.SeedCapital;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Entities.Securities;
using log4net;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Represents a base repository that exposes shared functionality for the storing and retreival
    /// of Seed Capital related business object types.
    /// </summary>
    /// <inheritdoc cref="IDisposable"/>
    /// <seealso cref="IDisposable"/>
    public abstract class SeedCapitalRepositoryBase : IDisposable
    {
        /// <summary>
        /// Initializes static members of the <see cref="SeedCapitalRepositoryBase"/> class.
        /// </summary>
        static SeedCapitalRepositoryBase()
        {
            SecurityTranslator = new SecurityEnumTranslator();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SeedCapitalRepositoryBase"/> class.
        /// </summary>
        /// <param name="context">The <see cref="IOracleContext"/> implementation used to query the underlying
        /// data store.</param>
        protected SeedCapitalRepositoryBase(IOracleContext context)
        {
            Context = context;
        }

        /// <summary>
        /// Gets the context used to query the underlying datastore.
        /// </summary>
        /// <value>A <see cref="IOracleContext"/> implementation used to query the underlying datastore.</value>
        protected IOracleContext Context { get; }

        /// <summary>
        /// Gets or sets the logging interface used to log messages.
        /// </summary>
        /// <value>A <see cref="ILog"/> implementation used to write messages to the configured log store.</value>
        /// <remarks>You must set this properties value in an inherited class' static constructor before this
        /// can be used without throwing a <see cref="NullReferenceException"/>.</remarks>
        protected static ILog Logger { get; set; }

        protected static SecurityEnumTranslator SecurityTranslator { get; }

        /// <inheritdoc cref="IDisposable.Dispose"/>
        [Transaction]
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Combines the content of the specified <see cref="ISaveResult"/> instances.
        /// </summary>
        /// <param name="metaResult">The <see cref="ISaveResult"/> instance to combine <paramref name="result"/>
        /// into.</param>
        /// <param name="result">The <see cref="ISaveResult"/> instance to combine into
        /// <paramref name="metaResult"/>.</param>
        /// <remarks><paramref name="metaResult"/> can be <c>null</c>. If it is, a new <see cref="ISaveResult"/>
        /// instance is created.</remarks>
        [Trace]
        protected static void Combine(ISaveResult metaResult, ISaveResult result)
        {
            if (metaResult == null) {
                metaResult = new SaveResult();
            }

            if (result == null) { return; }

            metaResult.CreatedIds.AddRange(result.CreatedIds);
            metaResult.RecordsChanged += result.RecordsChanged;

            metaResult.Errors = metaResult.Errors.Union(result.Errors).ToList();
            metaResult.Messages = metaResult.Messages.Union(result.Messages).ToList();
            metaResult.Warnings = metaResult.Warnings.Union(result.Warnings).ToList();
        }

        /// <summary>
        /// Disposes of any owned managed and unmanaged resources (if applicable).
        /// </summary>
        /// <param name="disposing"><c>true</c> if managed resources should be disposed of; <c>false</c> if
        /// only unmanaged resources should be disposed of.</param>
        /// <remarks>If overridden in a child class, this method must be called in order to property dispose
        /// of the <see cref="Context"/> object. That or dispose of <see cref="Context"/> explicitly.</remarks>
        [Trace]
        protected virtual void Dispose(bool disposing)
        {
            if (disposing) {
                Context?.Dispose();
            }
        }

        /// <summary>
        /// Utility function used to get the inner-most exception of the specified parent exception
        /// (if applicable).
        /// </summary>
        /// <param name="exception">The "parent" <see cref="Exception"/> instance to get the
        /// inner-most exception for.</param>
        /// <returns>An <see cref="Exception"/> instance representing the inner-most exception obtained
        /// by following the <see cref="Exception.InnerException"/> property.</returns>
        [Trace]
        protected static Exception GetInnermostException(Exception exception)
        {
            if (exception == null) {
                throw new ArgumentNullException(nameof(exception));
            }

            var currentException = exception;

            while (currentException.InnerException != null) {
                currentException = currentException.InnerException;
            }

            return currentException;
        }

        /// <summary>
        /// Converts the specified value to one of the <see cref="RoleEnum"/> values.
        /// </summary>
        /// <param name="roleId">An <see cref="int"/> value to convert.</param>
        /// <returns>One of the <see cref="RoleEnum"/> enumeration values if conversion was successfull;
        /// otherwise <see cref="RoleEnum.Undefined"/>.</returns>
        [Trace]
        protected static RoleEnum GetRoleFromId(int roleId)
        {
            try {
                return (RoleEnum)roleId;
            } catch {
                return RoleEnum.Undefined;
            }
        }

        /// <summary>
        /// Helper method that simply returns a save operation result for an asynchronous save operation
        /// when a cancellation notification is received prior to the save operation finishing.
        /// </summary>
        /// <param name="message">An optional <see cref="string"/> representing the message to return
        /// to the caller.</param>
        /// <returns>An <see cref="ISaveResult"/> implementation representing the task cancelled save
        /// operation.</returns>
        [Trace]
        protected static ISaveResult GetTaskCancelledSaveResult(string message = "Task was cancelled")
        {
            return new SaveResult {Warnings = new List<string> {message}};
        }

        // TODO Move Map functions to AutoMapper and injectable services
        // We don't want to duplicate logic OR inject repositories into other repositories
        // (i.e. temporal coupling). Base classes are ok but ideally we use AutoMapper
        // to map entity types to business object types and vice versa using AutoMapper
        // resolvers with injectable services
        [Trace]
        protected static SeedCapitalPayment Map(EMS_SEEDCAPITAL_PAYMENT entity)
        {
            if (entity == null) {
                return null;
            }

            return new SeedCapitalPayment
                   {
                       AmountAppliedToInterest = entity.AmountAppliedToInterest,
                       AmountAppliedToPrincipal = entity.AmountAppliedToPrincipal,
                       CompanyId = entity.CompanyId,
                       CreatedDateTime = entity.CreatedDateTime,
                       EquityHolderCode = entity.EquityHolder.EQUITYHOLDERCODE,
                       EquityHolderId = Convert.ToInt32(entity.EquityHolderId),
                       Id = entity.Id,
                       InterestStartDate = entity.Issuance.INTERESTSTARTDATE,
                       IssuanceId = Convert.ToInt32(entity.IssuanceId),
                       PaymentDate = entity.PaymentDate.Date,
                       RegisteredName = entity.Issuance.REGISTEREDNAME ?? entity.EquityHolder.OWNERNAME,
                       SeedCapitalIdNumber = entity.Issuance.DEBTIDNUMBER
                   };
        }

        /// <summary>
        /// Gets company and employee representative IDs for storing in approriate entity types.
        /// </summary>
        /// <param name="companyId">An <see cref="int"/> value representing the current company ID.</param>
        /// <param name="roleId">An <see cref="int"/> value representing the current role ID.</param>
        /// <param name="userId">An <see cref="int"/> value representing the current user ID.</param>
        /// <param name="equityHolderId">An <see cref="int"/> value representing an equity holder ID.</param>
        /// <param name="employeeRepresentativeId">When this method returns, will contain the employee
        /// representative ID.</param>
        /// <param name="companyRepresentativeId">When this method returns, will contain the company
        /// representative ID.</param>
        [Trace]
        protected static void SetRepresentativeIds(int companyId, int roleId, int userId, int equityHolderId,
            out int employeeRepresentativeId, out int companyRepresentativeId)
        {
            var role = GetRoleFromId(roleId);

            switch (role) {
                //case 2: {
                case RoleEnum.Employee: {
                    companyRepresentativeId = companyId;
                    employeeRepresentativeId = equityHolderId;
                    break;
                }
                //case 4:
                //case 22:
                case RoleEnum.Implementation_Admin:
                case RoleEnum.Stock_Option_Admin: {
                    companyRepresentativeId = 0;
                    employeeRepresentativeId = userId;
                    break;
                }
                default: {
                    companyRepresentativeId = 0;
                    employeeRepresentativeId = 0;
                    break;
                }
            }
        }
    }
}