using AutoMapper.Mappers;
using Certent.EM.DocumentManagement.Abstractions;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Queries;
using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Envelopes.Validation.Interfaces;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Equityholders.Queries;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Translators;
using EM.BusinessLogic.Plans.Queries;
using EM.BusinessLogic.Services;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.Entities.Helpers;
using EM.Tests.Helpers;
using EM.Utilities;
using EM.Utilities.Extensions;
using FluentAssertions;
using Microsoft.AspNet.Identity;
using Newtonsoft.Json;
using NSubstitute;
using NSubstitute.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.NetworkInformation;
using System.Runtime.ConstrainedExecution;
using System.ServiceModel.Configuration;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.UI.WebControls.WebParts;
using Xunit;
using Xunit.Abstractions;

namespace EM.Tests.BusinessLogicTests.Documents
{
    public class DocumentManagementServiceTests
    {
        public static IEnumerable<object[]> ValidateEquityHolderRecipientsData()
        {
            // For direct equity holders, they must be portal users and valid email
            yield return fn(RecipientAuth.EmailTwoFactor, "name1@domain", "0123456789", false);
            yield return fn(RecipientAuth.SmsTwoFactor, "name1@domain", "0123456789", false);
            yield return fn(RecipientAuth.Portal, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.Portal, "name1@domain", "notvalid", true);
            yield return fn(RecipientAuth.None, "name1@domain", "0123456789", false);

            object[] fn(RecipientAuth recipientAuth, string email, string cellphone, bool expectation)
            {
                return new object[]
                {
                        new EquityHolderRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            EquityHolder = new EquityHolderQuery()
                            {
                                Email = email,
                                HomeCellPhone = cellphone
                            }
                        }, expectation
                };
            }
        }

        public static IEnumerable<object[]> ValidateCompanyContactEquityHolderRecipientsData()
        {
            // Email Auth: only email matters
            yield return fn(RecipientAuth.EmailTwoFactor, RecipientAuth.EmailTwoFactor, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.EmailTwoFactor, RecipientAuth.EmailTwoFactor, "name1@domain", "notvalid", true);
            yield return fn(RecipientAuth.EmailTwoFactor, RecipientAuth.SmsTwoFactor, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.EmailTwoFactor, RecipientAuth.SmsTwoFactor, "name1@domain", "notvalid", true);
            yield return fn(RecipientAuth.EmailTwoFactor, RecipientAuth.Portal, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.EmailTwoFactor, RecipientAuth.Portal, "name1@domain", "notvalid", true);
            yield return fn(RecipientAuth.EmailTwoFactor, RecipientAuth.None, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.EmailTwoFactor, RecipientAuth.None, "name1@domain", "notvalid", true);

            // SMS Auth: both email and phone matter
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.EmailTwoFactor, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.EmailTwoFactor, "notvalid", "0123456789", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.EmailTwoFactor, "name1@domain", "notvalid", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.EmailTwoFactor, "name1@domain", "0123456789", true);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.SmsTwoFactor, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.SmsTwoFactor, "notvalid", "0123456789", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.SmsTwoFactor, "name1@domain", "notvalid", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.SmsTwoFactor, "name1@domain", "0123456789", true);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.Portal, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.Portal, "notvalid", "0123456789", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.Portal, "name1@domain", "notvalid", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.Portal, "name1@domain", "0123456789", true);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.None, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.None, "notvalid", "0123456789", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.None, "name1@domain", "notvalid", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.None, "name1@domain", "0123456789", true);

            // Portal Auth: only email matters
            yield return fn(RecipientAuth.None, RecipientAuth.EmailTwoFactor, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.None, RecipientAuth.EmailTwoFactor, "name1@domain", "notvalid", true);
            yield return fn(RecipientAuth.None, RecipientAuth.SmsTwoFactor, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.None, RecipientAuth.SmsTwoFactor, "name1@domain", "notvalid", true);
            yield return fn(RecipientAuth.None, RecipientAuth.Portal, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.None, RecipientAuth.Portal, "name1@domain", "notvalid", true);
            yield return fn(RecipientAuth.None, RecipientAuth.None, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.None, RecipientAuth.None, "name1@domain", "notvalid", true);

            // None Auth: only email matters
            yield return fn(RecipientAuth.None, RecipientAuth.EmailTwoFactor, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.None, RecipientAuth.EmailTwoFactor, "name1@domain", "notvalid", true);
            yield return fn(RecipientAuth.None, RecipientAuth.SmsTwoFactor, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.None, RecipientAuth.SmsTwoFactor, "name1@domain", "notvalid", true);
            yield return fn(RecipientAuth.None, RecipientAuth.Portal, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.None, RecipientAuth.Portal, "name1@domain", "notvalid", true);
            yield return fn(RecipientAuth.None, RecipientAuth.None, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.None, RecipientAuth.None, "name1@domain", "notvalid", true);

            object[] fn(RecipientAuth recipientAuth, RecipientAuth defaultAuth, string email, string cellphone, bool expectation)
            {
                return new object[]
                {
                        new CompanyContactRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            CompanyContactQuery = new CompanyContactQuery()
                            {
                                RecipientAuth = defaultAuth,
                                EquityHolderQuery = new EquityHolderQuery()
                                {
                                    Email = email,
                                    HomeCellPhone = cellphone
                                }
                            }
                        }, expectation
                };
            }
        }

        public static IEnumerable<object[]> ValidateCompanyContactInfoRecipientsData()
        {
            // Email Auth: only email matters
            yield return fn(RecipientAuth.EmailTwoFactor, RecipientAuth.EmailTwoFactor, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.EmailTwoFactor, RecipientAuth.EmailTwoFactor, "name1@domain", "notvalid", true);
            yield return fn(RecipientAuth.EmailTwoFactor, RecipientAuth.SmsTwoFactor, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.EmailTwoFactor, RecipientAuth.SmsTwoFactor, "name1@domain", "notvalid", true);
            yield return fn(RecipientAuth.EmailTwoFactor, RecipientAuth.Portal, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.EmailTwoFactor, RecipientAuth.Portal, "name1@domain", "notvalid", true);
            yield return fn(RecipientAuth.EmailTwoFactor, RecipientAuth.None, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.EmailTwoFactor, RecipientAuth.None, "name1@domain", "notvalid", true);

            // SMS Auth: both email and phone matter
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.EmailTwoFactor, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.EmailTwoFactor, "notvalid", "0123456789", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.EmailTwoFactor, "name1@domain", "notvalid", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.EmailTwoFactor, "name1@domain", "0123456789", true);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.SmsTwoFactor, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.SmsTwoFactor, "notvalid", "0123456789", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.SmsTwoFactor, "name1@domain", "notvalid", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.SmsTwoFactor, "name1@domain", "0123456789", true);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.Portal, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.Portal, "notvalid", "0123456789", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.Portal, "name1@domain", "notvalid", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.Portal, "name1@domain", "0123456789", true);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.None, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.None, "notvalid", "0123456789", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.None, "name1@domain", "notvalid", false);
            yield return fn(RecipientAuth.SmsTwoFactor, RecipientAuth.None, "name1@domain", "0123456789", true);

            // Portal Auth: only email matters
            yield return fn(RecipientAuth.None, RecipientAuth.EmailTwoFactor, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.None, RecipientAuth.EmailTwoFactor, "name1@domain", "notvalid", true);
            yield return fn(RecipientAuth.None, RecipientAuth.SmsTwoFactor, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.None, RecipientAuth.SmsTwoFactor, "name1@domain", "notvalid", true);
            yield return fn(RecipientAuth.None, RecipientAuth.Portal, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.None, RecipientAuth.Portal, "name1@domain", "notvalid", true);
            yield return fn(RecipientAuth.None, RecipientAuth.None, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.None, RecipientAuth.None, "name1@domain", "notvalid", true);

            // None Auth: only email matters
            yield return fn(RecipientAuth.None, RecipientAuth.EmailTwoFactor, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.None, RecipientAuth.EmailTwoFactor, "name1@domain", "notvalid", true);
            yield return fn(RecipientAuth.None, RecipientAuth.SmsTwoFactor, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.None, RecipientAuth.SmsTwoFactor, "name1@domain", "notvalid", true);
            yield return fn(RecipientAuth.None, RecipientAuth.Portal, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.None, RecipientAuth.Portal, "name1@domain", "notvalid", true);
            yield return fn(RecipientAuth.None, RecipientAuth.None, "notvalid", "notvalid", false);
            yield return fn(RecipientAuth.None, RecipientAuth.None, "name1@domain", "notvalid", true);

            object[] fn(RecipientAuth recipientAuth, RecipientAuth defaultAuth, string email, string cellphone, bool expectation)
            {
                return new object[]
                {
                        new CompanyContactRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            CompanyContactQuery = new CompanyContactQuery()
                            {
                                RecipientAuth = defaultAuth,
                                CompanyContactInfoQuery = new CompanyContactInfoQuery()
                                {
                                    EmailAddress = email,
                                    CellPhone = cellphone
                                }
                            }
                        }, expectation
                };
            }
        }

        public static IEnumerable<object[]> SelectLinkedEquityHolderData()
        {
            var nowOffset = DateTimeOffset.Now;
            var now = DateTime.Now;

            yield return data(PackageType.Distribution, now.AddDays(-1), false, true, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, EnvelopeStatus.Released, now.AddDays(-1));
            yield return data(PackageType.Distribution, now.AddDays(1), true, false, false, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, EnvelopeStatus.Pending, null);

            // If invalid package recipient, envelope should be invalid
            yield return data(PackageType.Signature, null, false, true, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, EnvelopeStatus.Pending, null);
            yield return data(PackageType.Signature, null, true, true, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, EnvelopeStatus.Invalid, null);

            // Linked equity holder must be portal regardless of default auth with valid email
            yield return data(PackageType.Signature, null, false, false, false, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, EnvelopeStatus.Invalid, null);
            yield return data(PackageType.Signature, null, false, false, true, RecipientAuth.Portal, null, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, null, EnvelopeStatus.Pending, null);
            yield return data(PackageType.Signature, null, false, true, false, RecipientAuth.Portal, null, RecipientAuth.SmsTwoFactor, RecipientRole.Signer, null, EnvelopeStatus.Invalid, null);
            yield return data(PackageType.Signature, null, false, true, true, RecipientAuth.Portal, null, RecipientAuth.None, RecipientRole.Signer, null, EnvelopeStatus.Pending, null);

            // Envelope status should trump derived status
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.Portal, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, null, EnvelopeStatus.WaitingForOthers, null);
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.EmailTwoFactor, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, null, EnvelopeStatus.WaitingForOthers, null);
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.SmsTwoFactor, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, null, EnvelopeStatus.WaitingForOthers, null);
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.None, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, null, EnvelopeStatus.WaitingForOthers, null);

            object[] data(PackageType packageType,
                DateTime? effectiveDate,
                bool invalidStaticRecipients,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                DateTimeOffset? envelopeStatusDateTime,
                EnvelopeStatus expectedStatus,
                DateTimeOffset? expectedStatusDateTime)
            {
                return new object[] { packageType, effectiveDate, invalidStaticRecipients, phoneValid, emailValid, linkedAuth, envelopeStatus, defaultAuth, recipientRole, envelopeStatusDateTime, expectedStatus, expectedStatusDateTime };
            }
        }

        public static IEnumerable<object[]> SelectLinkedGrantData()
        {
            var nowOffset = DateTimeOffset.Now;
            var now = DateTime.Now;

            yield return data(PackageType.Distribution, now.AddDays(-1), false, true, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.Released, now.AddDays(-1), GrantStatus.Active);
            yield return data(PackageType.Distribution, now.AddDays(1), true, false, false, RecipientAuth.Portal, null, null, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.Pending, null, GrantStatus.Active);

            // If invalid package recipient, envelope should be invalid
            yield return data(PackageType.Signature, null, false, true, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.Pending, null, GrantStatus.Active);
            yield return data(PackageType.Signature, null, true, true, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.Invalid, null, GrantStatus.Active);

            // Linked equity holder must be portal regardless of default auth with valid email
            yield return data(PackageType.Signature, null, false, false, false, RecipientAuth.Portal, null, null, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.Invalid, null, GrantStatus.Active);
            yield return data(PackageType.Signature, null, false, false, true, RecipientAuth.Portal, null, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.Pending, null, GrantStatus.Active);
            yield return data(PackageType.Signature, null, false, true, false, RecipientAuth.Portal, null, RecipientAuth.SmsTwoFactor, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.Invalid, null, GrantStatus.Active);
            yield return data(PackageType.Signature, null, false, true, true, RecipientAuth.Portal, null, RecipientAuth.None, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.Pending, null, GrantStatus.Active);

            // Envelope status should trump derived status
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.Portal, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.WaitingForOthers, null, GrantStatus.Active);
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.EmailTwoFactor, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.WaitingForOthers, null, GrantStatus.Active);
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.SmsTwoFactor, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.WaitingForOthers, null, GrantStatus.Active);
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.None, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.WaitingForOthers, null, GrantStatus.Active);

            object[] data(PackageType packageType,
                DateTime? effectiveDate,
                bool invalidStaticRecipients,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                string grantStatus,
                decimal shareBalance,
                DateTimeOffset? envelopeStatusDateTime,
                EnvelopeStatus expectedStatus,
                DateTimeOffset? expectedStatusDateTime,
                GrantStatus expectedGrantStatus)
            {
                return new object[] { packageType, effectiveDate, invalidStaticRecipients, phoneValid, emailValid, linkedAuth, envelopeStatus, defaultAuth, recipientRole,
                    grantStatus, shareBalance, envelopeStatusDateTime, expectedStatus, expectedStatusDateTime, expectedGrantStatus };
            }
        }

        public static IEnumerable<object[]> SelectReleaseLinkedRecipientData()
        {
            var nowOffset = DateTimeOffset.Now;
            var now = DateTime.Now;

            yield return data(PackageType.Distribution, now.AddDays(-1), false, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, true);
            yield return data(PackageType.Distribution, now.AddDays(1), false, false, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, true);

            // Linked equity holder must be portal regardless of default auth with valid email
            yield return data(PackageType.Signature, null, false, false, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, false);
            yield return data(PackageType.Signature, null, false, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, true);
            yield return data(PackageType.Signature, null, false, false, RecipientAuth.EmailTwoFactor, null, null, RecipientRole.Signer, null, false);
            yield return data(PackageType.Signature, null, false, true, RecipientAuth.EmailTwoFactor, null, null, RecipientRole.Signer, null, false);
            yield return data(PackageType.Signature, null, false, false, RecipientAuth.SmsTwoFactor, null, null, RecipientRole.Signer, null, false);
            yield return data(PackageType.Signature, null, false, true, RecipientAuth.SmsTwoFactor, null, null, RecipientRole.Signer, null, false);
            yield return data(PackageType.Signature, null, false, false, RecipientAuth.None, null, null, RecipientRole.Signer, null, false);
            yield return data(PackageType.Signature, null, false, true, RecipientAuth.None, null, null, RecipientRole.Signer, null, false);

            // All properties map
            yield return data(PackageType.Signature, null, true, true, RecipientAuth.EmailTwoFactor, EnvelopeStatus.Completed, RecipientAuth.EmailTwoFactor, RecipientRole.Approver, nowOffset.AddDays(-1), false);
            yield return data(PackageType.ExerciseAcceptance, null, true, true, RecipientAuth.None, EnvelopeStatus.Declined, RecipientAuth.None, RecipientRole.CarbonCopy, nowOffset.AddDays(-1), false);
            yield return data(PackageType.GrantAcceptance, null, true, true, RecipientAuth.Portal, EnvelopeStatus.Error, RecipientAuth.Portal, RecipientRole.Reviewer, nowOffset.AddDays(-1), true);
            yield return data(PackageType.SecurityCertificate, null, true, true, RecipientAuth.EmailTwoFactor, EnvelopeStatus.Pending, RecipientAuth.SmsTwoFactor, RecipientRole.Signer, nowOffset.AddDays(-1), false);
            yield return data(PackageType.SeedCapitalAcceptance, null, true, true, RecipientAuth.Portal, EnvelopeStatus.Processing, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, nowOffset.AddDays(-1), true);
            yield return data(PackageType.Signature, null, true, true, RecipientAuth.Portal, EnvelopeStatus.Released, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, nowOffset.AddDays(-1), true);
            yield return data(PackageType.Signature, null, true, true, RecipientAuth.Portal, EnvelopeStatus.Voided, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, nowOffset.AddDays(-1), true);
            yield return data(PackageType.Signature, null, true, true, RecipientAuth.Portal, EnvelopeStatus.WaitingForOthers, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, nowOffset.AddDays(-1), true);

            object[] data(PackageType packageType,
                DateTime? effectiveDate,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                DateTimeOffset? envelopeStatusDateTime,
                bool expectedValid)
            {
                return new object[] { packageType, effectiveDate, phoneValid, emailValid, linkedAuth, envelopeStatus, defaultAuth, recipientRole, envelopeStatusDateTime, expectedValid };
            }
        }

        public class GetPackages
        {
            public static IEnumerable<object[]> DistributionSelectorData()
            {
                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 1",
                    LinkedType = RecipientDynamicType.LinkedCompanyContacts,
                    TotalCompleted = 20,
                    TotalEnvelopes = 170,
                    TotalErrors = 40,
                    TotalReleased = 50,
                    TotalVoided = 60,
                    EffectiveDate = DateTime.Now.AddDays(1),
                    Id = 5,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 20,
                    Name = "The name 1",
                    PublicToParticipantPortal = false,
                    CompanyId = 10
                });

                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 2",
                    LinkedType = RecipientDynamicType.LinkedCompanyContacts,
                    TotalCompleted = 20,
                    TotalEnvelopes = 170,
                    TotalErrors = 40,
                    TotalReleased = 50,
                    TotalVoided = 60,
                    EffectiveDate = DateTime.Now.AddDays(-1),
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                    PublicToParticipantPortal = true
                });

                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 2",
                    LinkedType = RecipientDynamicType.LinkedCompanyContacts,
                    TotalCompleted = 20,
                    TotalEnvelopes = 170,
                    TotalErrors = 40,
                    TotalReleased = 50,
                    TotalVoided = 60,
                    EffectiveDate = null,
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                    PublicToParticipantPortal = true
                });

                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 2",
                    EffectiveDate = null,
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                    PublicToParticipantPortal = true,
                    LinkedType = RecipientDynamicType.LinkedDistributionGroups,
                    TotalCompleted = 20,
                    TotalEnvelopes = 80,
                    TotalErrors = 0,
                    TotalReleased = 0,
                    TotalVoided = 60,
                });

                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 2",
                    EffectiveDate = null,
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                    PublicToParticipantPortal = true,
                    LinkedType = RecipientDynamicType.LinkedEquityHolders,
                    TotalCompleted = 0,
                    TotalEnvelopes = 60,
                    TotalErrors = 0,
                    TotalReleased = 0,
                    TotalVoided = 60,
                });

                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 2",
                    EffectiveDate = null,
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                    PublicToParticipantPortal = true,
                    LinkedType = RecipientDynamicType.LinkedGrantPackageCodes,
                    TotalCompleted = 0,
                    TotalEnvelopes = 70,
                    TotalErrors = 0,
                    TotalReleased = 0,
                    TotalVoided = 60,
                });
            }
            public static IEnumerable<object[]> ExerciseAcceptanceSelectorData() => GetDocumentPackageSelectorData(PackageType.ExerciseAcceptance);
            public static IEnumerable<object[]> GrantAcceptanceSelectorData() => GetDocumentPackageSelectorData(PackageType.GrantAcceptance);
            public static IEnumerable<object[]> SecurityIssueSelectorData() => GetDocumentPackageSelectorData(PackageType.SecurityCertificate);
            public static IEnumerable<object[]> SeedCapitalSelectorData() => GetDocumentPackageSelectorData(PackageType.SeedCapitalAcceptance);
            public static IEnumerable<object[]> SignatureSelectorData() => GetDocumentPackageSelectorData(PackageType.Signature);
            public static IEnumerable<object[]> FilterData()
            {
                DateTime now = DateTime.Now;
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Effective Date 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.EffectiveDate).FormatCamelCase(),  new List<string>(){SerializeDateTime( now.AddDays(-1)), ""}}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(-2)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 2, EffectiveDate = now.AddDays(-1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 3, EffectiveDate = now},
                            new DocumentManagementService.PackageDtoQuery(){Id= 4, EffectiveDate = now.AddDays(1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(2)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 5, EffectiveDate = null},
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id= 2, EffectiveDate = now.AddDays(-1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 3, EffectiveDate = now},
                            new DocumentManagementService.PackageDtoQuery(){Id= 4, EffectiveDate = now.AddDays(1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(2)},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Effective Date 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.EffectiveDate).FormatCamelCase(), new List<string>(){"", SerializeDateTime( now.AddDays(1))}}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(-2)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 2, EffectiveDate = now.AddDays(-1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 3, EffectiveDate = now},
                            new DocumentManagementService.PackageDtoQuery(){Id= 4, EffectiveDate = now.AddDays(1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(2)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 5, EffectiveDate = null},
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(-2)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 2, EffectiveDate = now.AddDays(-1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 3, EffectiveDate = now},
                            new DocumentManagementService.PackageDtoQuery(){Id= 4, EffectiveDate = now.AddDays(1)},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Effective Date 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.EffectiveDate).FormatCamelCase(), new List<string>(){ SerializeDateTime(now.AddDays(-1)), SerializeDateTime(now.AddDays(1))}}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(-2)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 2, EffectiveDate = now.AddDays(-1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 3, EffectiveDate = now},
                            new DocumentManagementService.PackageDtoQuery(){Id= 4, EffectiveDate = now.AddDays(1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(2)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 5, EffectiveDate = null},
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id= 2, EffectiveDate = now.AddDays(-1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 3, EffectiveDate = now},
                            new DocumentManagementService.PackageDtoQuery(){Id= 4, EffectiveDate = now.AddDays(1)},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Linked Type 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedEquityHolders.ToString() }}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Linked Type 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedGrantPackageCodes.ToString() }}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Linked Type 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedGrants.ToString() }}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Linked Type 4",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedPlans.ToString() }}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Linked Type 5",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedSecurities.ToString() }}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Linked Type 6",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedSecurityIssues.ToString() }}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Linked Type 7",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedSeedCapitalIssues.ToString() }}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Linked Type 8",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){
                            RecipientDynamicType.LinkedEquityHolders.ToString(),
                            RecipientDynamicType.LinkedGrants.ToString(),
                            RecipientDynamicType.LinkedSecurities.ToString(),
                            RecipientDynamicType.LinkedSeedCapitalIssues.ToString()
                        }}},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Linked Type 9",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){
                            RecipientDynamicType.LinkedGrantPackageCodes.ToString(),
                            RecipientDynamicType.LinkedPlans.ToString(),
                            RecipientDynamicType.LinkedSecurityIssues.ToString(),
                        }}},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Name 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.Name).FormatCamelCase(), new List<string>(){"aname" }}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Name = "ANAME" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Name = "aname" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, Name = "ANAE" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, Name = "AnamE" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, Name = "ANAME with extra" },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Name = "ANAME" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Name = "aname" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, Name = "AnamE" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, Name = "ANAME with extra" },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Name 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.Name).FormatCamelCase(), new List<string>(){"ANAME" }}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Name = "ANAME" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Name = "aname" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, Name = "ANAE" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, Name = "AnamE" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, Name = "ANAME with extra" },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Name = "ANAME" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Name = "aname" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, Name = "AnamE" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, Name = "ANAME with extra" },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Name 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.Name).FormatCamelCase(), new List<string>(){"AnamE" }}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Name = "ANAME" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Name = "aname" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, Name = "ANAE" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, Name = "AnamE" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, Name = "ANAME with extra" },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Name = "ANAME" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Name = "aname" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, Name = "AnamE" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, Name = "ANAME with extra" },
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Package Type 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){PackageType.Distribution.ToString() }}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Package Type 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){PackageType.ExerciseAcceptance.ToString() }}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Package Type 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){PackageType.GrantAcceptance.ToString() }}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Package Type 4",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){PackageType.SecurityCertificate.ToString() }}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Package Type 5",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){PackageType.SeedCapitalAcceptance.ToString() }}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Package Type 6",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){PackageType.Signature.ToString() }}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Package Type 7",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){
                            PackageType.Distribution.ToString(),
                            PackageType.GrantAcceptance.ToString(),
                            PackageType.SeedCapitalAcceptance.ToString()
                        }}},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Package Type 8",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){
                            PackageType.ExerciseAcceptance.ToString(),
                            PackageType.SecurityCertificate.ToString(),
                            PackageType.Signature.ToString()
                        }}},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Status 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.Status).FormatCamelCase(), new List<string>(){
                            PackageStatus.PendingRelease.ToString()
                        }}                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Status = PackageStatus.PendingRelease},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Status = PackageStatus.Released},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Status = PackageStatus.PendingRelease},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Status 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.Status).FormatCamelCase(),  new List<string>(){
                            PackageStatus.Released.ToString()
                        }}},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Status = PackageStatus.PendingRelease},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Status = PackageStatus.Released},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Status = PackageStatus.Released},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Status 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.Status).FormatCamelCase(), new List<string>(){PackageStatus.PendingRelease.ToString(),PackageStatus.Released.ToString()}}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Status = PackageStatus.PendingRelease},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Status = PackageStatus.Released},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Status = PackageStatus.PendingRelease},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Status = PackageStatus.Released},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "TotalCompleted 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalCompleted).FormatCamelCase(), new List<string>(){"2"}}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalCompleted = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalCompleted = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalCompleted = 4},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalCompleted = 2},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "TotalCompleted 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalCompleted).FormatCamelCase(), new List<string>(){"a"}}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalCompleted = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalCompleted = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalCompleted = 4},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalCompleted = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalCompleted = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalCompleted = 4},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "TotalErrors 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalErrors).FormatCamelCase(), new List<string>(){"2"}}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalErrors = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalErrors = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalErrors = 4},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalErrors = 2},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "TotalErrors 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalErrors).FormatCamelCase(), new List<string>(){"3"}}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalErrors = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalErrors = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalErrors = 4},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "TotalReleased 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalReleased).FormatCamelCase(),  new List<string>(){"2"}}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalReleased = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalReleased = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalReleased = 4},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalReleased = 2},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "TotalReleased 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalReleased).FormatCamelCase(), new List<string>(){"3"}}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalReleased = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalReleased = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalReleased = 4},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "TemplateDocumentCounts 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalReleased).FormatCamelCase(),  new List<string>(){"a"}}
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalReleased = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalReleased = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalReleased = 4},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalReleased = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalReleased = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalReleased = 4},
                        }
                    }
                };


            }
            private static IEnumerable<object[]> GetDocumentPackageSelectorData(PackageType packageType)
            {
                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 1",
                    LinkedType = RecipientDynamicType.LinkedCompanyContacts,
                    TotalCompleted = 20,
                    TotalEnvelopes = 170,
                    TotalErrors = 40,
                    TotalReleased = 50,
                    TotalVoided = 60,
                    Id = 5,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 20,
                    Name = "The name 1",
                    CompanyId = 10
                }, packageType);

                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 2",
                    LinkedType = RecipientDynamicType.LinkedCompanyContacts,
                    TotalCompleted = 20,
                    TotalEnvelopes = 170,
                    TotalErrors = 40,
                    TotalReleased = 50,
                    TotalVoided = 60,
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                }, packageType);

                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 2",
                    LinkedType = RecipientDynamicType.LinkedCompanyContacts,
                    TotalCompleted = 20,
                    TotalEnvelopes = 170,
                    TotalErrors = 40,
                    TotalReleased = 50,
                    TotalVoided = 60,
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                }, packageType);

                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 2",
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                    LinkedType = RecipientDynamicType.LinkedDistributionGroups,
                    TotalCompleted = 20,
                    TotalEnvelopes = 80,
                    TotalErrors = 0,
                    TotalReleased = 0,
                    TotalVoided = 60,
                }, packageType);

                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 2",
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                    LinkedType = RecipientDynamicType.LinkedEquityHolders,
                    TotalCompleted = 0,
                    TotalEnvelopes = 60,
                    TotalErrors = 0,
                    TotalReleased = 0,
                    TotalVoided = 60,
                }, packageType);

                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 2",
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                    LinkedType = RecipientDynamicType.LinkedGrantPackageCodes,
                    TotalCompleted = 0,
                    TotalEnvelopes = 70,
                    TotalErrors = 0,
                    TotalReleased = 0,
                    TotalVoided = 60,
                }, packageType);
            }

            [Theory]
            [MemberData(nameof(DistributionSelectorData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SelectDistributionPackages(DistributionPackageQuery packageQuery, DocumentManagementService.PackageDtoQuery expected)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDTO = null;

                Expression<Func<DistributionPackageQuery, DocumentManagementService.PackageDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Do<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>(q => selector = q.DistSelector),
                    Arg.Any<List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.PackageDtoQuery>, IQueryable<DocumentManagementService.PackageDtoQuery>>>())
                .Returns((0, new List<DocumentManagementService.PackageDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                selector.Compile()(packageQuery)
                    .Should()
                    .BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(ExerciseAcceptanceSelectorData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SelectExerciseAcceptancePackages(DocumentPackageQuery packageQuery, DocumentManagementService.PackageDtoQuery expected)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDTO = null;

                Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Do<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>(q => selector = q.ExerciseSelector),
                    Arg.Any<List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.PackageDtoQuery>, IQueryable<DocumentManagementService.PackageDtoQuery>>>())
                .Returns((0, new List<DocumentManagementService.PackageDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                selector.Compile()(packageQuery)
                    .Should()
                    .BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(GrantAcceptanceSelectorData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SelectGrantAcceptancePackages(DocumentPackageQuery packageQuery, DocumentManagementService.PackageDtoQuery expected)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDTO = null;

                Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Do<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>(q => selector = q.GrantSelector),
                    Arg.Any<List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.PackageDtoQuery>, IQueryable<DocumentManagementService.PackageDtoQuery>>>())
                .Returns((0, new List<DocumentManagementService.PackageDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                selector.Compile()(packageQuery)
                    .Should()
                    .BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(SecurityIssueSelectorData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SelectSecurityCertificatePackages(DocumentPackageQuery packageQuery, DocumentManagementService.PackageDtoQuery expected)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDTO = null;

                Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Do<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>(q => selector = q.SecurityCertificateSelector),
                    Arg.Any<List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.PackageDtoQuery>, IQueryable<DocumentManagementService.PackageDtoQuery>>>())
                .Returns((0, new List<DocumentManagementService.PackageDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                selector.Compile()(packageQuery)
                    .Should()
                    .BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(SeedCapitalSelectorData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SelectSeedCapitalAcceptancePackages(DocumentPackageQuery packageQuery, DocumentManagementService.PackageDtoQuery expected)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDTO = null;

                Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Do<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>(q => selector = q.SeedCapitalSelector),
                    Arg.Any<List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.PackageDtoQuery>, IQueryable<DocumentManagementService.PackageDtoQuery>>>())
                .Returns((0, new List<DocumentManagementService.PackageDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                selector.Compile()(packageQuery)
                    .Should()
                    .BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(SignatureSelectorData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SelectSignaturePackages(DocumentPackageQuery packageQuery, DocumentManagementService.PackageDtoQuery expected)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDTO = null;

                Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Do<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>(q => selector = q.SignatureSelector),
                    Arg.Any<List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.PackageDtoQuery>, IQueryable<DocumentManagementService.PackageDtoQuery>>>())
                .Returns((0, new List<DocumentManagementService.PackageDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                selector.Compile()(packageQuery)
                    .Should()
                    .BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(FilterData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_Filter(FilterData<DocumentManagementService.PackageDtoQuery> filterData)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                SortDTO sortDTO = null;

                List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>> filters = null;
                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>(),
                    Arg.Do<List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>>>(f => filters = f),
                    Arg.Any<Func<IQueryable<DocumentManagementService.PackageDtoQuery>, IQueryable<DocumentManagementService.PackageDtoQuery>>>())
                .Returns((0, new List<DocumentManagementService.PackageDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filterData.Filter, sortDTO);

                // Assert
                IEnumerable<DocumentManagementService.PackageDtoQuery> filteredData = filterData.Data;
                foreach (Expression<Func<DocumentManagementService.PackageDtoQuery, bool>> filterExp in filters)
                {
                    filteredData = filteredData.Where(filterExp.Compile());
                }

                filteredData.Should().BeEquivalentTo(filterData.Expected);
            }

            [Theory]
            [InlineData(nameof(PackageDTO.LinkedType), false)]
            [InlineData(nameof(PackageDTO.LinkedType), true)]
            [InlineData(nameof(PackageDTO.Name), false)]
            [InlineData(nameof(PackageDTO.Name), true)]
            [InlineData(nameof(PackageDTO.PackageType), false)]
            [InlineData(nameof(PackageDTO.PackageType), true)]
            [InlineData(nameof(PackageDTO.Status), false)]
            [InlineData(nameof(PackageDTO.Status), true)]
            [InlineData(nameof(PackageDTO.TotalCompleted), false)]
            [InlineData(nameof(PackageDTO.TotalCompleted), true)]
            [InlineData(nameof(PackageDTO.TotalErrors), false)]
            [InlineData(nameof(PackageDTO.TotalErrors), true)]
            [InlineData(nameof(PackageDTO.TotalReleased), false)]
            [InlineData(nameof(PackageDTO.TotalReleased), true)]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_Sort(string propertyName, bool desc)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                var sortDTO = new SortDTO()
                {
                    SortColumn = propertyName.FormatCamelCase(),
                    SortDescending = desc
                };

                var data = new List<DocumentManagementService.PackageDtoQuery>()
                {
                    new DocumentManagementService.PackageDtoQuery(){Id = 1, EffectiveDate = DateTime.Now},
                    new DocumentManagementService.PackageDtoQuery(){Id = 2, EffectiveDate = DateTime.Now.AddDays(1)},
                    new DocumentManagementService.PackageDtoQuery(){Id = 3, EffectiveDate = DateTime.Now.AddDays(-1)},

                    new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedEquityHolders},
                    new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                    new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedGrants},
                    new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedPlans},
                    new DocumentManagementService.PackageDtoQuery(){Id = 8, LinkType = RecipientDynamicType.LinkedSecurities},
                    new DocumentManagementService.PackageDtoQuery(){Id = 9, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                    new DocumentManagementService.PackageDtoQuery(){Id = 10, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues},
                    new DocumentManagementService.PackageDtoQuery(){Id = 11, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues},
                    new DocumentManagementService.PackageDtoQuery(){Id = 12, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                    new DocumentManagementService.PackageDtoQuery(){Id = 13, LinkType = RecipientDynamicType.LinkedSecurities},
                    new DocumentManagementService.PackageDtoQuery(){Id = 14, LinkType = RecipientDynamicType.LinkedPlans},
                    new DocumentManagementService.PackageDtoQuery(){Id = 15, LinkType = RecipientDynamicType.LinkedGrants},
                    new DocumentManagementService.PackageDtoQuery(){Id = 16, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                    new DocumentManagementService.PackageDtoQuery(){Id = 17, LinkType = RecipientDynamicType.LinkedEquityHolders},

                    new DocumentManagementService.PackageDtoQuery(){Id = 18, Name = "A12"},
                    new DocumentManagementService.PackageDtoQuery(){Id = 19, Name = "A13"},
                    new DocumentManagementService.PackageDtoQuery(){Id = 20, Name = "A11"},

                    new DocumentManagementService.PackageDtoQuery(){Id = 21, PackageType = PackageType.Distribution },
                    new DocumentManagementService.PackageDtoQuery(){Id = 22, PackageType = PackageType.ExerciseAcceptance },
                    new DocumentManagementService.PackageDtoQuery(){Id = 23, PackageType = PackageType.GrantAcceptance },
                    new DocumentManagementService.PackageDtoQuery(){Id = 24, PackageType = PackageType.SecurityCertificate },
                    new DocumentManagementService.PackageDtoQuery(){Id = 25, PackageType = PackageType.SeedCapitalAcceptance },
                    new DocumentManagementService.PackageDtoQuery(){Id = 26, PackageType = PackageType.Signature },
                    new DocumentManagementService.PackageDtoQuery(){Id = 27, PackageType = PackageType.Signature },
                    new DocumentManagementService.PackageDtoQuery(){Id = 28, PackageType = PackageType.SeedCapitalAcceptance },
                    new DocumentManagementService.PackageDtoQuery(){Id = 29, PackageType = PackageType.SecurityCertificate },
                    new DocumentManagementService.PackageDtoQuery(){Id = 30, PackageType = PackageType.GrantAcceptance },
                    new DocumentManagementService.PackageDtoQuery(){Id = 31, PackageType = PackageType.ExerciseAcceptance },
                    new DocumentManagementService.PackageDtoQuery(){Id = 32, PackageType = PackageType.Distribution },

                    new DocumentManagementService.PackageDtoQuery(){Id = 33, Status = PackageStatus.PendingRelease },
                    new DocumentManagementService.PackageDtoQuery(){Id = 34, Status = PackageStatus.Released },
                    new DocumentManagementService.PackageDtoQuery(){Id = 35, Status = PackageStatus.Released },
                    new DocumentManagementService.PackageDtoQuery(){Id = 36, Status = PackageStatus.PendingRelease },

                    new DocumentManagementService.PackageDtoQuery(){Id = 40, TotalCompleted = 1},
                    new DocumentManagementService.PackageDtoQuery(){Id = 41, TotalCompleted = 3},
                    new DocumentManagementService.PackageDtoQuery(){Id = 42, TotalCompleted = 0},

                    new DocumentManagementService.PackageDtoQuery(){Id = 43, TotalErrors = 1},
                    new DocumentManagementService.PackageDtoQuery(){Id = 44, TotalErrors = 3},
                    new DocumentManagementService.PackageDtoQuery(){Id = 45, TotalErrors = 0},

                    new DocumentManagementService.PackageDtoQuery(){Id = 46, TotalReleased = 1},
                    new DocumentManagementService.PackageDtoQuery(){Id = 47, TotalReleased = 3},
                    new DocumentManagementService.PackageDtoQuery(){Id = 48, TotalReleased = 0},
                }.AsQueryable();

                Func<IQueryable<DocumentManagementService.PackageDtoQuery>, IQueryable<DocumentManagementService.PackageDtoQuery>> sorter = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>(),
                    Arg.Any<List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>>>(),
                    Arg.Do<Func<IQueryable<DocumentManagementService.PackageDtoQuery>, IQueryable<DocumentManagementService.PackageDtoQuery>>>(s => sorter = s))
                .Returns((0, new List<DocumentManagementService.PackageDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                IQueryable<DocumentManagementService.PackageDtoQuery> sorted = sorter(data);
                if (sortDTO.SortColumn == nameof(PackageDTO.EffectiveDate).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.EffectiveDate);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.EffectiveDate);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.LinkedType).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.LinkType);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.LinkType);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.Name).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.Name);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.Name);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.PackageType).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.PackageType);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.PackageType);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.Status).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.Status);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.Status);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.TotalCompleted).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.TotalCompleted);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.TotalCompleted);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.TotalErrors).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.TotalErrors);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.TotalErrors);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.TotalReleased).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.TotalReleased);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.TotalReleased);
                }
                else
                    throw new Exception("Column not tested");
            }
        }

        public class GetLinkedEquityHoldersEnvelopes
        {
            public static IEnumerable<object[]> FilterLinkedEquityHolderData()
            {
                DateTime now = DateTime.Now;
                int id = 0;
                yield return EnumFilter(nameof(LinkedEquityHolderEnvelopeDTO.Department), (q, v) => q.Department = v);
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>(){ "abc" } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "the Abc thing", FirstName = "", MiddleName = ""},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "", FirstName = "the Abc thing", MiddleName = ""},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "", FirstName = "", MiddleName = "the Abc thing"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "nomatch", FirstName = "", MiddleName = ""},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "", FirstName = "nomatch", MiddleName = ""},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "", FirstName = "", MiddleName = "nomatch"},
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "the Abc thing", FirstName = "", MiddleName = ""},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "", FirstName = "the Abc thing", MiddleName = ""},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "", FirstName = "", MiddleName = "the Abc thing"},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>(){ "abc, efg" } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "match aBc", FirstName = "eFg match", MiddleName = ""},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "", FirstName = "match aBc", MiddleName = "eFg match"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "no match abc", FirstName = "", MiddleName = "efg no match"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "abc no match", FirstName = "efg match", MiddleName = ""},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "", FirstName = "match abc", MiddleName = "no match efg"},
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "match aBc", FirstName = "eFg match", MiddleName = ""},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "", FirstName = "match aBc", MiddleName = "eFg match"},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>(){ "abc, efg, hij" } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "match aBc", FirstName = "eFg", MiddleName = "hij match"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "match aBc", FirstName = "no match efg ", MiddleName = "hij match"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "no match ac", FirstName = "efg", MiddleName = "hij no match"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "no match abc", FirstName = "efg", MiddleName = "hi no match"},
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "match aBc", FirstName = "eFg", MiddleName = "hij match"},
                        }
                    }
                };

                yield return SimpleFilter(nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode), (dto, v) => dto.EquityHolderCode = v);

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(),
                                new List<string>(){ EquityHolderStatus.Active.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "A"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "R"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "T"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "L"},
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "A"},
                        }

                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(),
                                new List<string>(){ EquityHolderStatus.LeaveOfAbsence.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "A"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "R"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "T"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "L"},
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "L"},
                        }

                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(),
                                new List<string>(){ EquityHolderStatus.Terminated.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "A"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "R"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "L"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "T"},
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "T"},
                        }

                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(),
                                new List<string>(){ EquityHolderStatus.Transferred.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "A"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "R"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "L"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "T"},
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "R"},
                        }

                    }
                };

                yield return EnumFilter(nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup), (dto, v) => dto.ExperienceGroup = v);

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>(){ SerializeDateTime( now.AddDays(-1) )} } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(2) },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>(){ null, SerializeDateTime( now.AddDays(1) )} } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(-2) },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)), SerializeDateTime( now.AddDays(1) )} } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now },
                        }
                    }
                };

                yield return EnumFilter(nameof(LinkedEquityHolderEnvelopeDTO.JobTitle), (dto, v) => dto.JobTitle = v);

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(),
                                new List<string>() { EquityHolderRelationship.Employee.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="E" },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="N" },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="S" },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="E" },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(),
                                new List<string>() { EquityHolderRelationship.NonEmployee.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="E" },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="N" },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="S" },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="N" },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(),
                                new List<string>() { EquityHolderRelationship.Shareholder.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="E" },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="N" },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="S" },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="S" },
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Completed.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Completed },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Declined },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Error},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Invalid },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Pending },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Processing },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Released },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Voided },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.WaitingForOthers },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Completed },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Completed.ToString(), EnvelopeStatus.Voided.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Completed },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Declined },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Error},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Invalid },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Pending },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Processing },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Released },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Voided },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.WaitingForOthers },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Completed },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Voided },
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>(){ SerializeDateTime( now.AddDays(-1) )} } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(2) },
                        }
                        }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>(){ null, SerializeDateTime( now.AddDays(1) )} } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(-2) },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)), SerializeDateTime( now.AddDays(1) )} } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now },
                        }
                    }
                };

                yield return EnumFilter(nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary), (dto, v) => dto.Subsidiary = v);

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>(){ SerializeDateTime( now.AddDays(-1) )} } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(2) },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>(){ null, SerializeDateTime( now.AddDays(1) )} } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(-2) },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)), SerializeDateTime( now.AddDays(1) )} } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now },
                        }
                    }
                };

                object[] SimpleFilter(string propertyName, Action<DocumentManagementService.LinkedEquityHolderDtoQuery, string> propSetter)
                {
                    var match = new DocumentManagementService.LinkedEquityHolderDtoQuery();
                    var noMatch = new DocumentManagementService.LinkedEquityHolderDtoQuery();
                    propSetter(match, "the Abc thing");
                    propSetter(noMatch, "noMatch");
                    return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { "abc" } } },
                            Data =  new List<DocumentManagementService.LinkedEquityHolderDtoQuery>(){match, noMatch},
                            Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>(){match}
                        }
                    };
                }

                object[] EnumFilter(string propertyName, Action<DocumentManagementService.LinkedEquityHolderDtoQuery, string> propSetter)
                {
                    var match = new DocumentManagementService.LinkedEquityHolderDtoQuery();
                    var noMatch = new DocumentManagementService.LinkedEquityHolderDtoQuery();
                    propSetter(match, "the Abc thing");
                    propSetter(noMatch, "noMatch");
                    return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { "the Abc thing" } } },
                            Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>(){match, noMatch},
                            Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>(){match}
                        }
                    };
                }
            }

            public static IEnumerable<object[]> SortLinkedEquityHolderData()
            {
                DateTime now = DateTime.Now;
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "C"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "C"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "A"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "C"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "C"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "A"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "T"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "R"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "R"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "T"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "T"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "R"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "T"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "R"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "A"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "C"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "C"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "A"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(-1)},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(1)},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(-1)},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "C"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "C"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "A"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "E"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "S"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "N"},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "E"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "N"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "S"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "E"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "S"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "N"},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "S"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "N"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "E"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status =  EnvelopeStatus.Completed},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Invalid},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Invalid},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status =  EnvelopeStatus.Completed},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status =  EnvelopeStatus.Completed},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Invalid},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status =  EnvelopeStatus.Completed},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Invalid},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(-1)},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(1)},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(-1)},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "C"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "C"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "A"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(-1)},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(1)},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(-1)},
                    },
                };
            }

            public static IEnumerable<object[]> MapQueryToDTOData()
            {
                yield return MapQueryToDTODataInternal(new DocumentManagementService.LinkedEquityHolderDtoQuery()
                {
                    Department = "abc",
                    Email = "the email",
                    EquityHolderCode = "the code",
                    EquityHolderStatus = "T",
                    ExperienceGroup = "the experience group",
                    FirstName = "the first name",
                    HireDate = DateTime.Now.AddDays(-2),
                    HomeCellPhone = "the phone",
                    EquityHolderId = 5,
                    JobTitle = "the job",
                    LastName = "the last name",
                    MiddleName = "the middle name",
                    RelationshipToCompany = "E",
                    Status = EnvelopeStatus.Completed,
                    StatusDate = DateTime.Now.AddDays(-10),
                    Subsidiary = "the sub",
                    TerminationDate = DateTime.Now.AddDays(10)
                }, EquityHolderStatus.Terminated, EquityHolderRelationship.Employee);

                object[] MapQueryToDTODataInternal(DocumentManagementService.LinkedEquityHolderDtoQuery linkedEquityHolderDtoQuery,
                    EquityHolderStatus equityHolderStatus,
                    EquityHolderRelationship equityHolderRelationship)
                {
                    return new object[] {
                        new List<DocumentManagementService.LinkedEquityHolderDtoQuery>(){ linkedEquityHolderDtoQuery },
                        new List<LinkedEquityHolderEnvelopeDTO>()
                        {
                            new LinkedEquityHolderEnvelopeDTO()
                            {
                                Department = linkedEquityHolderDtoQuery.Department,
                                DisplayName = $"{linkedEquityHolderDtoQuery.LastName}, {linkedEquityHolderDtoQuery.FirstName} {linkedEquityHolderDtoQuery.MiddleName}",
                                EquityHolderCode  = linkedEquityHolderDtoQuery.EquityHolderCode,
                                EquityHolderId = linkedEquityHolderDtoQuery.EquityHolderId,
                                EquityHolderStatus =equityHolderStatus.ToString(),
                                ExperienceGroup = linkedEquityHolderDtoQuery.ExperienceGroup,
                                FirstName = linkedEquityHolderDtoQuery.FirstName,
                                HireDate = linkedEquityHolderDtoQuery.HireDate,
                                JobTitle = linkedEquityHolderDtoQuery.JobTitle,
                                LastName = linkedEquityHolderDtoQuery.LastName,
                                MiddleName = linkedEquityHolderDtoQuery.MiddleName,
                                RelationshipToCompany = equityHolderRelationship.ToString(),
                                Status =  linkedEquityHolderDtoQuery.Status.ToString(),
                                StatusDate = linkedEquityHolderDtoQuery.StatusDate,
                                Subsidiary = linkedEquityHolderDtoQuery.Subsidiary,
                                TerminationDate = linkedEquityHolderDtoQuery.TerminationDate
                            }
                        }
                    };
                }
            }

            [Theory]
            [MemberData(nameof(ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            public void Should_ValidateEquityHolderRecipients(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<EquityHolderRecipientQuery, bool>> eqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, bool>>>(e => eqhSelector = e),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                eqhSelector.Compile()(recipientQuery).Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            public void Should_ValidateCompanyContactEquityHolderRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, bool>> ccEqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, bool>>>(e => ccEqhSelector = e),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ccEqhSelector.Compile()(recipientQuery).Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            public void Should_ValidateCompanyContactInfoRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, bool>> ciSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, bool>>>(e => ciSelector = e),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ciSelector.Compile()(recipientQuery).Should().Be(expected);
            }

            [Fact]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_FilterToInvalidRecipients()
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;
                var eqhData = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "the eqh email",
                        HomeCellPhone = "the eqh phone"
                    }
                };
                var ccEqhData = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.SmsTwoFactor,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "the cc eqh email",
                        HomeCellPhone = "the cc eqh phone"
                    }
                };
                var ciData = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        CompanyContactInfoQuery = new CompanyContactInfoQuery()
                        {
                            EmailAddress = "the ci email",
                            CellPhone = "the ci phone"

                        }
                    }
                };

                Func<IQueryable<bool>, IQueryable<bool>> filterFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Do<Func<IQueryable<bool>, IQueryable<bool>>>(f => filterFunc = f))
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                filterFunc(new List<bool>() { true, false, false, true }.AsQueryable()).Should().BeEquivalentTo(new List<bool>() { false, false }.AsQueryable());
            }

            [Theory]
            [MemberData(nameof(SelectLinkedEquityHolderData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SelectLinkedEquityHolder(PackageType packageType,
                DateTime? effectiveDate,
                bool invalidStaticRecipients,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                DateTimeOffset? envelopeStatusDateTime,
                EnvelopeStatus expectedStatus,
                DateTimeOffset? expectedStatusDateTIme)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;
                DateTime now = DateTime.Now;

                Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = packageType,
                        EffectiveDate = effectiveDate,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(invalidStaticRecipients ? new List<bool>() { false } : new List<bool>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Do<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(e => selector = e),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => phoneValid);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => emailValid);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                var data = new LinkedEquityHolderRecipientQuery()
                {
                    AuthType = linkedAuth,
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EnvelopeStatus = envelopeStatus,
                    EnvelopeStatusLastModDateTime = envelopeStatusDateTime,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Department = "the dep",
                        Email = "the email",
                        EquityHolderCode = "the code",
                        EquityHolderStatus = "the status",
                        ExperienceGroup = "the group",
                        FirstName = "the firstName",
                        HireDate = now.AddYears(-1),
                        HomeCellPhone = "the phone",
                        Id = 5,
                        JobTitle = "the job",
                        LastName = "the lastName",
                        MiddleName = "the middleName",
                        RelationshipToCompany = "the relationship",
                        Subsidiary = "the sub",
                        TerminationDate = now.AddYears(1)
                    },
                    LinkType = RecipientLinkType.EquityHolder,
                    PackageRecipientId = 1,
                    RecipientIndex = 1,
                    RecipientRole = recipientRole,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = 1
                };

                var expected = new DocumentManagementService.LinkedEquityHolderDtoQuery()
                {
                    Department = data.EquityHolder.Department,
                    Email = data.EquityHolder.Email,
                    EquityHolderCode = data.EquityHolder.EquityHolderCode,
                    EquityHolderStatus = data.EquityHolder.EquityHolderStatus,
                    ExperienceGroup = data.EquityHolder.ExperienceGroup,
                    FirstName = data.EquityHolder.FirstName,
                    HireDate = data.EquityHolder.HireDate,
                    HomeCellPhone = data.EquityHolder.HomeCellPhone,
                    EquityHolderId = data.EquityHolder.Id,
                    JobTitle = data.EquityHolder.JobTitle,
                    LastName = data.EquityHolder.LastName,
                    MiddleName = data.EquityHolder.MiddleName,
                    RelationshipToCompany = data.EquityHolder.RelationshipToCompany,
                    Status = expectedStatus,
                    StatusDate = expectedStatusDateTIme,
                    Subsidiary = data.EquityHolder.Subsidiary,
                    TerminationDate = data.EquityHolder.TerminationDate
                };
                selector.Compile()(data).Should().BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(FilterLinkedEquityHolderData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_FilterLinkedEquityHolder(FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery> linkedEquityHolderFilter)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                SortDTO sortDto = null;

                Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>> filterFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>>>(f => filterFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                // Breaking UUT responsibilities here because of complexity in mapping. Want to ensure this works without mocking.
                IEquityHolderEnumTranslator equityHolderEnumTranslator = new EquityHolderEnumTranslator();

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, equityHolderEnumTranslator: equityHolderEnumTranslator, persistenceHelper: persistenceHelper);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, linkedEquityHolderFilter.Filter, sortDto);

                // Assert
                filterFunc(linkedEquityHolderFilter.Data.AsQueryable()).Should().BeEquivalentTo(linkedEquityHolderFilter.Expected.AsQueryable());
            }

            [Theory]
            [MemberData(nameof(SortLinkedEquityHolderData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SortLinkedEquityHolder(
                SortDTO sortDTO,
                List<DocumentManagementService.LinkedEquityHolderDtoQuery> data,
                List<DocumentManagementService.LinkedEquityHolderDtoQuery> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;

                Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>> filterAndSortFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>>>(f => filterAndSortFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDTO);

                // Assert
                var ordered = filterAndSortFunc(data.AsQueryable()).ToList();
                foreach ((DocumentManagementService.LinkedEquityHolderDtoQuery o, DocumentManagementService.LinkedEquityHolderDtoQuery e) in ordered.Zip(expected, (o, e) => (o, e)))
                {
                    o.Should().BeEquivalentTo(e);
                }
            }

            [Theory]
            [MemberData(nameof(MapQueryToDTOData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedEquityHolderDtoQuery> data,
                List<LinkedEquityHolderEnvelopeDTO> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((data.Count, data));

                IEquityHolderEnumTranslator equityHolderEnumTranslator = Substitute.For<IEquityHolderEnumTranslator>();
                foreach ((DocumentManagementService.LinkedEquityHolderDtoQuery d, LinkedEquityHolderEnvelopeDTO e) in data.Zip(expected, (d, z) => (d, z)))
                {
                    var equityHolderStatus = (EquityHolderStatus)Enum.Parse(typeof(EquityHolderStatus), e.EquityHolderStatus);
                    var equityHolderRelationship = (EquityHolderRelationship)Enum.Parse(typeof(EquityHolderRelationship), e.RelationshipToCompany);

                    equityHolderEnumTranslator.TranslateEquityHolderStatus(d.EquityHolderStatus)
                        .Returns(equityHolderStatus);
                    equityHolderEnumTranslator.TranslateEquityHolderRelationship(d.RelationshipToCompany).Returns(equityHolderRelationship);
                }

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper,
                    equityHolderEnumTranslator: equityHolderEnumTranslator);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                pageData.Should().BeEquivalentTo(expected);
            }
        }

        public class GetLinkedAwardEnvelopes
        {
            private static List<AwardType> _supportedAwardTypes = new List<AwardType>() {
                AwardType.SSAR,
                AwardType.ISO,
                AwardType.CSAR,
                AwardType.NQSO,
                AwardType.PNQ,
                AwardType.PIU,
                AwardType.PSS,
                AwardType.RSU,
                AwardType.CRSU,
                AwardType.RSP,
                AwardType.PSU,
                AwardType.RSA,
                AwardType.CPSU,
                AwardType.DSU
            };

            public static IEnumerable<object[]> FilterLinkedData()
            {
                DateTime now = DateTime.Now;
                int id = 0;
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.DisplayName).FormatCamelCase(), new List<string>(){ "abc" } } },
                        Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "the Abc thing", FirstName = "", MiddleName = ""},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "", FirstName = "the Abc thing", MiddleName = ""},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "", FirstName = "", MiddleName = "the Abc thing"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "nomatch", FirstName = "", MiddleName = ""},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "", FirstName = "nomatch", MiddleName = ""},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "", FirstName = "", MiddleName = "nomatch"},
                        },
                        Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "the Abc thing", FirstName = "", MiddleName = ""},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "", FirstName = "the Abc thing", MiddleName = ""},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "", FirstName = "", MiddleName = "the Abc thing"},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.DisplayName).FormatCamelCase(), new List<string>(){ "abc, efg" } } },
                        Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "match aBc", FirstName = "eFg match", MiddleName = ""},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "", FirstName = "match aBc", MiddleName = "eFg match"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "no match abc", FirstName = "", MiddleName = "efg no match"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "abc no match", FirstName = "efg match", MiddleName = ""},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "", FirstName = "match abc", MiddleName = "no match efg"},
                        },
                        Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "match aBc", FirstName = "eFg match", MiddleName = ""},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "", FirstName = "match aBc", MiddleName = "eFg match"},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.DisplayName).FormatCamelCase(), new List<string>(){ "abc, efg, hij" } } },
                        Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "match aBc", FirstName = "eFg", MiddleName = "hij match"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "match aBc", FirstName = "no match efg ", MiddleName = "hij match"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "no match ac", FirstName = "efg", MiddleName = "hij no match"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "no match abc", FirstName = "efg", MiddleName = "hi no match"},
                        },
                        Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "match aBc", FirstName = "eFg", MiddleName = "hij match"},
                        }
                    }
                };

                yield return SimpleFilter(nameof(LinkedAwardDTO.EquityHolderCode), (dto, v) => dto.EquityHolderCode = v);

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Completed.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Completed },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Declined },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Error},
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Invalid },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Pending },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Processing },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Released },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Voided },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.WaitingForOthers },
                        },
                        Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Completed },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Completed.ToString(), EnvelopeStatus.Voided.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Completed },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Declined },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Error},
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Invalid },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Pending },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Processing },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Released },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Voided },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.WaitingForOthers },
                        },
                        Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Completed },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Voided },
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.StatusDate).FormatCamelCase(), new List<string>(){ SerializeDateTime( now.AddDays(-1) )} } },
                        Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(2) },
                        }
                        }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.StatusDate).FormatCamelCase(), new List<string>(){ null, SerializeDateTime( now.AddDays(1) )} } },
                        Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(-2) },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.StatusDate).FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)), SerializeDateTime( now.AddDays(1) )} } },
                        Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now },
                        }
                    }
                };

                foreach (object[] val in DateFilter(nameof(LinkedAwardDTO.AwardDate), (q, v) => q.GrantDate = v))
                {
                    yield return val;
                }
                yield return SimpleFilter(nameof(LinkedAwardDTO.AwardNumber), (q, v) => q.GrantNumber = v);

                var awardEnumTranslator = new AwardEnumTranslator();
                var awardTypes = Enum.GetValues(typeof(AwardType))
                    .OfType<AwardType>()
                    .Where(at => _supportedAwardTypes.Contains(at));
                var awardData = awardTypes
                    .Select(at => new DocumentManagementService.LinkedAwardDtoQuery() { GrantType = awardEnumTranslator.TranslateAwardType(at) })
                    .ToList();
                foreach (AwardType at in awardTypes)
                {
                    yield return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.AwardType).FormatCamelCase(), new List<string>() { at.ToString() } } },
                            Data = awardData,
                            Expected = awardData.Where(ad => ad.GrantType == awardEnumTranslator.TranslateAwardType(at)).ToList()
                        }
                    };
                }


                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.GrantStatus).FormatCamelCase(), new List<string>() { GrantStatus.Active.ToString() } } },
                        Data = Enum.GetValues(typeof(GrantStatus)).OfType<GrantStatus>().Select(gs => new DocumentManagementService.LinkedAwardDtoQuery() {GrantStatus = gs }).ToList(),
                        Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){GrantStatus = GrantStatus.Active },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.GrantStatus).FormatCamelCase(), new List<string>() { GrantStatus.Active.ToString(), GrantStatus.Inactive.ToString() } } },
                        Data = Enum.GetValues(typeof(GrantStatus)).OfType<GrantStatus>().Select(gs => new DocumentManagementService.LinkedAwardDtoQuery() {GrantStatus = gs }).ToList(),
                        Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){GrantStatus = GrantStatus.Active },
                            new DocumentManagementService.LinkedAwardDtoQuery(){GrantStatus = GrantStatus.Inactive },
                        }
                    }
                };


                yield return EnumFilter(nameof(LinkedAwardDTO.GrantPackageCode), (q, v) => q.GrantPackageCode = v);
                yield return SimpleFilter(nameof(LinkedAwardDTO.PlanName), (q, v) => q.PlanName = v);

                IEnumerable<object[]> DateFilter(string propertyName, Action<DocumentManagementService.LinkedAwardDtoQuery, DateTime> propSetter)
                {
                    var d1 = new DocumentManagementService.LinkedAwardDtoQuery();
                    var d2 = new DocumentManagementService.LinkedAwardDtoQuery();
                    var d3 = new DocumentManagementService.LinkedAwardDtoQuery();
                    propSetter(d1, now);
                    propSetter(d2, now.AddDays(-2));
                    propSetter(d3, now.AddDays(2));

                    yield return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>(){{propertyName.FormatCamelCase(), new List<string>() { null, SerializeDateTime( now.AddDays(1) )} } },
                            Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                            {
                                d1,
                                d2,
                                d3
                            },
                            Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                            {
                                d1,
                                d2
                            }
                        }
                    };
                    yield return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>(){{ propertyName.FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1))} } },
                            Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                            {
                                d1,
                                d2,
                                d3
                            },
                            Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                            {
                                d1,
                                d3
                            }
                        }
                    };
                    yield return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>(){{ propertyName.FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)), SerializeDateTime( now.AddDays(1) )} } },
                            Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                            {
                                d1,
                                d2,
                                d3
                            },
                            Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                            {
                                d1
                            }
                        }
                    };
                }

                object[] SimpleFilter(string propertyName, Action<DocumentManagementService.LinkedAwardDtoQuery, string> propSetter)
                {
                    var match = new DocumentManagementService.LinkedAwardDtoQuery();
                    var noMatch = new DocumentManagementService.LinkedAwardDtoQuery();
                    propSetter(match, "the Abc thing");
                    propSetter(noMatch, "noMatch");
                    return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { "abc" } } },
                            Data =  new List<DocumentManagementService.LinkedAwardDtoQuery>(){match, noMatch},
                            Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>(){match}
                        }
                    };
                }

                object[] EnumFilter(string propertyName, Action<DocumentManagementService.LinkedAwardDtoQuery, string> propSetter)
                {
                    var match = new DocumentManagementService.LinkedAwardDtoQuery();
                    var noMatch = new DocumentManagementService.LinkedAwardDtoQuery();
                    propSetter(match, "the Abc thing");
                    propSetter(noMatch, "noMatch");
                    return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { "the Abc thing" } } },
                            Data = new List<DocumentManagementService.LinkedAwardDtoQuery>(){match, noMatch},
                            Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>(){match}
                        }
                    };
                }
            }

            public static IEnumerable<object[]> SortLinkedData()
            {
                DateTime now = DateTime.Now;
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.DisplayName).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.DisplayName).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.DisplayName).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.DisplayName).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.DisplayName).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.DisplayName).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.EquityHolderCode).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "C"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.EquityHolderCode).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "C"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "A"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.Status).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status =  EnvelopeStatus.Completed},
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Invalid},
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Invalid},
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status =  EnvelopeStatus.Completed},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.Status).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status =  EnvelopeStatus.Completed},
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Invalid},
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status =  EnvelopeStatus.Completed},
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Invalid},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.StatusDate).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now},
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(-1)},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now},
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(1)},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.StatusDate).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now},
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(-1)},
                    },
                };

                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedAwardDTO.AwardDate).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantDate = now},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantDate = now.AddDays(-1)},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantDate = now},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantDate = now.AddDays(-1)},
                    }
                };
                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedAwardDTO.AwardDate).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantDate = now},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantDate = now.AddDays(-1)},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantDate = now},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantDate = now.AddDays(1)},
                    }
                };

                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedAwardDTO.AwardNumber).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantNumber = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantNumber = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantNumber = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantNumber = "C"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantNumber = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantNumber = "A"},
                    }
                };
                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedAwardDTO.AwardNumber).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantNumber = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantNumber = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantNumber = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantNumber = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantNumber = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantNumber = "C"},
                    }
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.AwardType).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                            new DocumentManagementService.LinkedAwardDtoQuery(){GrantType = "B"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){GrantType = "A"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){GrantType = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                            new DocumentManagementService.LinkedAwardDtoQuery(){GrantType = "C"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){GrantType = "B"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){GrantType = "A"},
                    }
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.AwardType).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantType = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantType = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantType = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantType = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantType = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantType = "C"}
                    }
                };

                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedAwardDTO.GrantPackageCode).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "C"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "A"},
                    }
                };
                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedAwardDTO.GrantPackageCode).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "C"},
                    }
                };

                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedAwardDTO.PlanName).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "C"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "A"},
                    }
                };
                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedAwardDTO.PlanName).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "C"},
                    }
                };
            }

            public static IEnumerable<object[]> MapQueryToDTOData()
            {
                var awardEnumTranslator = new AwardEnumTranslator();
                foreach (AwardType at in Enum.GetValues(typeof(AwardType)).OfType<AwardType>().Where(t => _supportedAwardTypes.Contains(t)))
                {
                    yield return MapQueryToDTODataInternal(new DocumentManagementService.LinkedAwardDtoQuery()
                    {
                        EquityHolderCode = "the code",
                        FirstName = "the first name",
                        LastName = "the last name",
                        MiddleName = "the middle name",
                        Status = EnvelopeStatus.Completed,
                        StatusDate = DateTime.Now.AddDays(-10),
                        GrantDate = DateTime.Now.AddDays(-20),
                        GrantId = 4,
                        GrantNumber = "award number 1",
                        GrantType = awardEnumTranslator.TranslateAwardType(at),
                        GrantPackageCode = "the grant package code",
                        PlanName = "the plan name",
                        GrantStatus = GrantStatus.Active
                    }, at);
                }

                foreach (GrantStatus gs in Enum.GetValues(typeof(GrantStatus)).OfType<GrantStatus>())
                {
                    yield return MapQueryToDTODataInternal(new DocumentManagementService.LinkedAwardDtoQuery()
                    {
                        EquityHolderCode = "the code",
                        FirstName = "the first name",
                        LastName = "the last name",
                        MiddleName = "the middle name",
                        Status = EnvelopeStatus.Completed,
                        StatusDate = DateTime.Now.AddDays(-10),
                        GrantDate = DateTime.Now.AddDays(-20),
                        GrantId = 4,
                        GrantNumber = "award number 1",
                        GrantType = awardEnumTranslator.TranslateAwardType(AwardType.ISO),
                        GrantPackageCode = "the grant package code",
                        PlanName = "the plan name",
                        GrantStatus = gs
                    }, AwardType.ISO);
                }

                object[] MapQueryToDTODataInternal(DocumentManagementService.LinkedAwardDtoQuery linkedAwardDtoQuery, AwardType awardType)
                {
                    return new object[] {
                        new List<DocumentManagementService.LinkedAwardDtoQuery>(){ linkedAwardDtoQuery },
                        new List<LinkedAwardDTO>()
                        {
                            new LinkedAwardDTO()
                            {
                                DisplayName = $"{linkedAwardDtoQuery.LastName}, {linkedAwardDtoQuery.FirstName} {linkedAwardDtoQuery.MiddleName}",
                                EquityHolderCode  = linkedAwardDtoQuery.EquityHolderCode,
                                FirstName = linkedAwardDtoQuery.FirstName,
                                LastName = linkedAwardDtoQuery.LastName,
                                MiddleName = linkedAwardDtoQuery.MiddleName,
                                Status =  linkedAwardDtoQuery.Status.ToString(),
                                StatusDate = linkedAwardDtoQuery.StatusDate,
                                AwardDate = linkedAwardDtoQuery.GrantDate,
                                AwardType = awardType.ToString(),
                                AwardNumber = linkedAwardDtoQuery.GrantNumber,
                                GrantPackageCode = linkedAwardDtoQuery.GrantPackageCode,
                                PlanName = linkedAwardDtoQuery.PlanName,
                                AwardId = linkedAwardDtoQuery.GrantId,
                                GrantStatus = linkedAwardDtoQuery.GrantStatus.ToString()
                            }
                        }
                    };
                }
            }

            [Theory]
            [MemberData(nameof(ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            public void Should_ValidateEquityHolderRecipients(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<EquityHolderRecipientQuery, bool>> eqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, bool>>>(e => eqhSelector = e),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedAwards(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedAwardDtoQuery>, IQueryable<DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedAwardDTO> pageData, int totalCount) = uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                eqhSelector.Compile()(recipientQuery).Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            public void Should_ValidateCompanyContactEquityHolderRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, bool>> ccEqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, bool>>>(e => ccEqhSelector = e),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedAwards(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedAwardDtoQuery>, IQueryable<DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedAwardDTO> pageData, int totalCount) = uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ccEqhSelector.Compile()(recipientQuery).Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            public void Should_ValidateCompanyContactInfoRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, bool>> ciSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, bool>>>(e => ciSelector = e),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedAwards(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedAwardDtoQuery>, IQueryable<DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedAwardDTO> pageData, int totalCount) = uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ciSelector.Compile()(recipientQuery).Should().Be(expected);
            }

            [Fact]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_FilterToInvalidRecipients()
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;
                var eqhData = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "the eqh email",
                        HomeCellPhone = "the eqh phone"
                    }
                };
                var ccEqhData = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.SmsTwoFactor,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        EquityHolderQuery = new EquityHolderQuery()
                        {
                            Email = "the cc eqh email",
                            HomeCellPhone = "the cc eqh phone"
                        }
                    }
                };
                var ciData = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        CompanyContactInfoQuery = new CompanyContactInfoQuery()
                        {
                            EmailAddress = "the ci email",
                            CellPhone = "the ci phone"
                        }
                    }
                };

                Func<IQueryable<bool>, IQueryable<bool>> filterFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Do<Func<IQueryable<bool>, IQueryable<bool>>>(f => filterFunc = f))
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                filterFunc(new List<bool>() { false, true, true, false }.AsQueryable()).Should().BeEquivalentTo(new List<bool>() { false, false }.AsQueryable());
            }

            [Theory]
            [MemberData(nameof(SelectLinkedGrantData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SelectLinkedData(PackageType packageType,
                DateTime? effectiveDate,
                bool invalidStaticRecipients,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                string grantStatus,
                decimal shareBalance,
                DateTimeOffset? envelopeStatusDateTime,
                EnvelopeStatus expectedStatus,
                DateTimeOffset? expectedStatusDateTime,
                GrantStatus expectedGrantStatus)
            {

                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;
                DateTime now = DateTime.Now;

                Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.LinkedAwardDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = packageType,
                        EffectiveDate = effectiveDate,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(invalidStaticRecipients ? new List<bool>() { false } : new List<bool>());

                documentManagementRepository.GetPackageLinkedAwards(companyId, packageId,
                    Arg.Do<Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(e => selector = e),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedAwardDtoQuery>, IQueryable<DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => phoneValid);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => emailValid);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedAwardDTO> pageData, int totalCount) = uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                var soData = new LinkedAwardRecipientQuery()
                {
                    AuthType = linkedAuth,
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EnvelopeStatus = envelopeStatus,
                    EnvelopeStatusLastModDateTime = envelopeStatusDateTime,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Department = "the dep",
                        Email = "the email",
                        EquityHolderCode = "the code",
                        EquityHolderStatus = "the status",
                        ExperienceGroup = "the group",
                        FirstName = "the firstName",
                        HireDate = now.AddYears(-1),
                        HomeCellPhone = "the phone",
                        Id = 5,
                        JobTitle = "the job",
                        LastName = "the lastName",
                        MiddleName = "the middleName",
                        RelationshipToCompany = "the relationship",
                        Subsidiary = "the sub",
                        TerminationDate = now.AddYears(1)
                    },
                    LinkType = RecipientLinkType.StockOption,
                    PackageRecipientId = 1,
                    RecipientIndex = 1,
                    RecipientRole = recipientRole,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = 1,
                    AwardQuery = new AwardQuery()
                    {
                        AwardDate = now.AddMonths(-5),
                        AwardNumber = "award number",
                        AwardType = RecipientLinkType.StockOption.ToString(),
                        GrantPackageCode = "grant pkg code",
                        Id = 54,
                        PlanName = "plan name",
                        GrantStatus = grantStatus,
                        ShareBalance = shareBalance
                    }
                };
                var rsData = new LinkedAwardRecipientQuery()
                {
                    AuthType = linkedAuth,
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EnvelopeStatus = envelopeStatus,
                    EnvelopeStatusLastModDateTime = envelopeStatusDateTime,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Department = "the dep",
                        Email = "the email",
                        EquityHolderCode = "the code",
                        EquityHolderStatus = "the status",
                        ExperienceGroup = "the group",
                        FirstName = "the firstName",
                        HireDate = now.AddYears(-1),
                        HomeCellPhone = "the phone",
                        Id = 5,
                        JobTitle = "the job",
                        LastName = "the lastName",
                        MiddleName = "the middleName",
                        RelationshipToCompany = "the relationship",
                        Subsidiary = "the sub",
                        TerminationDate = now.AddYears(1)
                    },
                    LinkType = RecipientLinkType.RsAward,
                    PackageRecipientId = 1,
                    RecipientIndex = 1,
                    RecipientRole = recipientRole,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = 1,
                    AwardQuery = new AwardQuery()
                    {
                        AwardDate = now.AddMonths(-5),
                        AwardNumber = "award number",
                        AwardType = RecipientLinkType.RsAward.ToString(),
                        GrantPackageCode = "grant pkg code",
                        Id = 54,
                        PlanName = "plan name",
                        GrantStatus = grantStatus,
                        ShareBalance = shareBalance
                    }
                };

                var soExpected = new DocumentManagementService.LinkedAwardDtoQuery()
                {
                    EquityHolderCode = soData.EquityHolder.EquityHolderCode,
                    FirstName = soData.EquityHolder.FirstName,
                    LastName = soData.EquityHolder.LastName,
                    MiddleName = soData.EquityHolder.MiddleName,
                    Status = expectedStatus,
                    StatusDate = expectedStatusDateTime,
                    GrantDate = soData.AwardQuery.AwardDate,
                    GrantId = soData.AwardQuery.Id,
                    GrantNumber = soData.AwardQuery.AwardNumber,
                    GrantType = soData.AwardQuery.AwardType,
                    GrantPackageCode = soData.AwardQuery.GrantPackageCode,
                    PlanName = soData.AwardQuery.PlanName,
                    GrantStatus = expectedGrantStatus
                };
                var rsExpected = new DocumentManagementService.LinkedAwardDtoQuery()
                {
                    EquityHolderCode = rsData.EquityHolder.EquityHolderCode,
                    FirstName = rsData.EquityHolder.FirstName,
                    LastName = rsData.EquityHolder.LastName,
                    MiddleName = rsData.EquityHolder.MiddleName,
                    Status = expectedStatus,
                    StatusDate = expectedStatusDateTime,
                    GrantDate = rsData.AwardQuery.AwardDate,
                    GrantId = rsData.AwardQuery.Id,
                    GrantNumber = rsData.AwardQuery.AwardNumber,
                    GrantType = rsData.AwardQuery.AwardType,
                    GrantPackageCode = rsData.AwardQuery.GrantPackageCode,
                    PlanName = rsData.AwardQuery.PlanName,
                    GrantStatus = expectedGrantStatus
                };
                selector.Compile()(soData).Should().BeEquivalentTo(soExpected);
                selector.Compile()(rsData).Should().BeEquivalentTo(rsExpected);
            }

            [Theory]
            [MemberData(nameof(FilterLinkedData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_FilterLinkedData(FilterData<DocumentManagementService.LinkedAwardDtoQuery> filterData)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                SortDTO sortDto = null;

                Func<IQueryable<DocumentManagementService.LinkedAwardDtoQuery>, IQueryable<DocumentManagementService.LinkedAwardDtoQuery>> filterFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedAwards(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<DocumentManagementService.LinkedAwardDtoQuery>, IQueryable<DocumentManagementService.LinkedAwardDtoQuery>>>(f => filterFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));

                // Breaking UUT responsibilities here because of complexity in mapping. Want to ensure this works without mocking.
                IAwardEnumTranslator awardEnumTranslator = new AwardEnumTranslator();

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, awardEnumTranslator: awardEnumTranslator, persistenceHelper: persistenceHelper);
                (List<LinkedAwardDTO> pageData, int totalCount) = uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filterData.Filter, sortDto);

                // Assert
                filterFunc(filterData.Data.AsQueryable()).Should().BeEquivalentTo(filterData.Expected.AsQueryable());
            }

            [Theory]
            [MemberData(nameof(SortLinkedData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SortLinkedData(
                SortDTO sortDTO,
                List<DocumentManagementService.LinkedAwardDtoQuery> data,
                List<DocumentManagementService.LinkedAwardDtoQuery> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;

                Func<IQueryable<DocumentManagementService.LinkedAwardDtoQuery>, IQueryable<DocumentManagementService.LinkedAwardDtoQuery>> filterAndSortFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedAwards(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<DocumentManagementService.LinkedAwardDtoQuery>, IQueryable<DocumentManagementService.LinkedAwardDtoQuery>>>(f => filterAndSortFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedAwardDTO> pageData, int totalCount) = uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDTO);

                // Assert
                var ordered = filterAndSortFunc(data.AsQueryable()).ToList();
                foreach ((DocumentManagementService.LinkedAwardDtoQuery o, DocumentManagementService.LinkedAwardDtoQuery e) in ordered.Zip(expected, (o, e) => (o, e)))
                {
                    o.Should().BeEquivalentTo(e);
                }
            }

            [Theory]
            [MemberData(nameof(MapQueryToDTOData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedAwardDtoQuery> data,
                List<LinkedAwardDTO> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedAwards(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedAwardDtoQuery>, IQueryable<DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((data.Count, data));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                IAwardEnumTranslator wardEnumTranslator = new AwardEnumTranslator();
                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository,
                    awardEnumTranslator: wardEnumTranslator,
                    persistenceHelper: persistenceHelper);
                (List<LinkedAwardDTO> pageData, int totalCount) = uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                pageData.Should().BeEquivalentTo(expected);
            }
        }

        public class GetEnvelopeEvents
        {
            public static IEnumerable<object[]> FilterData()
            {
                DateTime now = DateTime.Now;
                yield return new object[]
                {
                    new FilterData<EnvelopeEvent>()
                    {
                        TestName = "Time Stamp 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(EnvelopeEvent.TimeStamp).FormatCamelCase(),  new List<string>(){SerializeDateTime(now.AddDays(-1)), ""}}
                        },
                        Data = new List<EnvelopeEvent>()
                        {
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now.AddDays(-2)},
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now.AddDays(-1)},
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now},
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now.AddDays(1)},
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now.AddDays(2)},
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = null},
                        },
                        Expected = new List<EnvelopeEvent>()
                        {
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now.AddDays(-1)},
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now},
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now.AddDays(1)},
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now.AddDays(2)}
                        }
                    }
                };
            }

            [Theory]
            [MemberData(nameof(FilterData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_Filter(FilterData<EnvelopeEvent> filterData)
            {
                // Arrange
                decimal companyId = 0;
                decimal envelopeId = 0;
                int page = 1;
                int pageSize = 0;
                SortDTO sortDTO = null;

                Func<IQueryable<EnvelopeEvent>, IQueryable<EnvelopeEvent>> filters = null;
                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetEnvelopeEvents(
                    companyId,
                    envelopeId,
                    Arg.Do<Func<IQueryable<EnvelopeEvent>, IQueryable<EnvelopeEvent>>>(f => filters = f),
                    page,
                    pageSize)
                .Returns((0, new List<EnvelopeEvent>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<EnvelopeEvent> pageData, int filterCount) = uut.GetEnvelopeEvents(companyId, envelopeId, pageSize, page, filterData.Filter, sortDTO);

                // Assert
                var filteredData = filters(filterData.Data.AsQueryable()).ToList();
                filteredData.Should().BeEquivalentTo(filterData.Expected);
            }

            [Theory]
            [InlineData(nameof(EnvelopeEvent.EventType), false)]
            [InlineData(nameof(EnvelopeEvent.EventType), true)]
            [InlineData(nameof(EnvelopeEvent.Message), false)]
            [InlineData(nameof(EnvelopeEvent.Message), true)]
            [InlineData(nameof(EnvelopeEvent.NotificationQueueId), false)]
            [InlineData(nameof(EnvelopeEvent.NotificationQueueId), true)]
            [InlineData(nameof(EnvelopeEvent.PerformedBy), false)]
            [InlineData(nameof(EnvelopeEvent.PerformedBy), true)]
            [InlineData(nameof(EnvelopeEvent.EnvelopeRecipientId), false)]
            [InlineData(nameof(EnvelopeEvent.EnvelopeRecipientId), true)]
            [InlineData(nameof(EnvelopeEvent.TimeStamp), false)]
            [InlineData(nameof(EnvelopeEvent.TimeStamp), true)]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_Sort(string propertyName, bool desc)
            {
                // Arrange
                decimal companyId = 0;
                decimal envelopeId = 0;
                int page = 1;
                int pageSize = 0;
                Dictionary<string, List<string>> filter = null;
                var sortDTO = new SortDTO()
                {
                    SortColumn = propertyName.FormatCamelCase(),
                    SortDescending = desc
                };

                var now = DateTime.Now;
                var data = new List<EnvelopeEvent>()
                {
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Created, PerformedBy = "Space Ghost", TimeStamp = now},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Queued, PerformedBy = "System", TimeStamp = now.AddDays(1)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Released, PerformedBy = "System", TimeStamp = now.AddDays(2)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.NotificationQueueIdCreated, PerformedBy = "System", TimeStamp = now.AddDays(3), NotificationQueueId = 5},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.NotificationQueueIdCreated, PerformedBy = "System", TimeStamp = now.AddDays(3), NotificationQueueId = 3},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.NotificationQueueIdCreated, PerformedBy = "System", TimeStamp = now.AddDays(3), NotificationQueueId = 7},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientViewed, PerformedBy = "Chief Bigwig", TimeStamp = now.AddDays(4), EnvelopeRecipientId = 6},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientViewed, PerformedBy = "John Doe", TimeStamp = now.AddDays(5), EnvelopeRecipientId = 4},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientViewed, PerformedBy = "Meatloaf", TimeStamp = now.AddDays(6), EnvelopeRecipientId = 10},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientSigned, PerformedBy = "John Doe", TimeStamp = now.AddDays(7), EnvelopeRecipientId = 4},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientApproved, PerformedBy = "Chief Bigwig", TimeStamp = now.AddDays(8), EnvelopeRecipientId = 6},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientDeclined, PerformedBy = "Meatloaf", TimeStamp = now.AddDays(9), EnvelopeRecipientId = 10},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now.AddDays(10)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.DeletedAtVendor, PerformedBy = "System", TimeStamp = now.AddDays(11)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Voided, PerformedBy = "Space Ghost", TimeStamp = now.AddDays(12)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientValidationError, PerformedBy = "System", TimeStamp = now.AddDays(13), EnvelopeRecipientId = 4, MessageType = EnvelopeMessageType.UnknownError, Message = "The application has encountered an unknown error." },
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Error, PerformedBy = "System", TimeStamp = now.AddDays(14), MessageType = EnvelopeMessageType.UnknownError, Message = "The application has encountered an unknown error." },
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientError, PerformedBy = "System", TimeStamp = now.AddDays(15), EnvelopeRecipientId = 10, MessageType = EnvelopeMessageType.UnknownError, Message = "The application has encountered an unknown error." }
                }.AsQueryable();

                Func<IQueryable<EnvelopeEvent>, IQueryable<EnvelopeEvent>> sorter = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetEnvelopeEvents(companyId, envelopeId,
                    Arg.Do<Func<IQueryable<EnvelopeEvent>, IQueryable<EnvelopeEvent>>>(s => sorter = s),
                    page,
                    pageSize)
                .Returns((0, new List<EnvelopeEvent>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<EnvelopeEvent> pageData, int filterCount) = uut.GetEnvelopeEvents(companyId, envelopeId, pageSize, page, filter, sortDTO);

                // Assert
                IQueryable<EnvelopeEvent> sorted = sorter(data);
                if (sortDTO.SortColumn == nameof(EnvelopeEvent.EventType).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.EventType);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.EventType);
                }
                else if (sortDTO.SortColumn == nameof(EnvelopeEvent.Message).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.Message);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.Message);
                }
                else if (sortDTO.SortColumn == nameof(EnvelopeEvent.NotificationQueueId).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.NotificationQueueId);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.NotificationQueueId);
                }
                else if (sortDTO.SortColumn == nameof(EnvelopeEvent.PerformedBy).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.PerformedBy);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.PerformedBy);
                }
                else if (sortDTO.SortColumn == nameof(EnvelopeEvent.EnvelopeRecipientId).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.EnvelopeRecipientId);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.EnvelopeRecipientId);
                }
                else if (sortDTO.SortColumn == nameof(EnvelopeEvent.TimeStamp).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.TimeStamp);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.TimeStamp);
                }
                else
                    throw new Exception("Column not tested");
            }
        }

        public class ReleaseEquityHolderEnvelopes
        {
            public static IEnumerable<object[]> FilterReleaseLinkedRecipientData()
            {
                DateTime now = DateTime.Now;
                return GetDataCollection().Select(d => new object[] { d.Item1, d.Item2, d.Item3 });

                IEnumerable<(List<LinkedEquityHolderEnvelopeDTO>, List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>, List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>)> GetDataCollection()
                {
                    yield return GetData(
                        new List<int>() { 1 },
                        new List<(int id, EnvelopeStatus? envelopeStatus)>() { (1, null) },
                        new List<(int id, EnvelopeStatus? envelopeStatus)>() { (1, null) });

                    yield return GetData(
                        new List<int>() { 1 },
                        new List<(int id, EnvelopeStatus? envelopeStatus)>() { (1, null), (2, null) },
                        new List<(int id, EnvelopeStatus? envelopeStatus)>() { (1, null) });

                    yield return GetData(
                        new List<int>() { 1 },
                        new List<(int id, EnvelopeStatus? envelopeStatus)>() { (1, null), (1, EnvelopeStatus.Voided) },
                        new List<(int id, EnvelopeStatus? envelopeStatus)>() { (1, null) });
                }

                (List<LinkedEquityHolderEnvelopeDTO>, List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>, List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>)
                    GetData(List<int> dtoIds,
                        List<(int id, EnvelopeStatus? envelopeStatus)> data,
                        List<(int id, EnvelopeStatus? envelopeStatus)> expectedResults)
                {
                    return (
                        dtoIds.Select(id => new LinkedEquityHolderEnvelopeDTO()
                        {
                            DisplayName = "display name",
                            EquityHolderCode = "eqh code",
                            FirstName = "first name",
                            LastName = "last name",
                            MiddleName = "middle name",
                            Status = null,
                            StatusDate = null,
                            Department = null,
                            EquityHolderId = id,
                            EquityHolderStatus = null,
                            ExperienceGroup = null,
                            HireDate = null,
                            JobTitle = null,
                            RelationshipToCompany = null,
                            Subsidiary = null,
                            TerminationDate = null
                        }).ToList(),
                        data.Select(d => new DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery()
                        {
                            AuthType = RecipientAuth.Portal,
                            EquityHolderId = d.id,
                            CellPhone = "phone",
                            Email = "email",
                            EnvelopeStatus = d.envelopeStatus,
                            FirstName = "first name",
                            IsValid = true,
                            LastName = "last name",
                            PackageRecipientId = 9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Signer,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1,
                        }).ToList(),
                        expectedResults.Select(er => new DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery()
                        {
                            AuthType = RecipientAuth.Portal,
                            EquityHolderId = er.id,
                            CellPhone = "phone",
                            Email = "email",
                            EnvelopeStatus = er.envelopeStatus,
                            FirstName = "first name",
                            IsValid = true,
                            LastName = "last name",
                            PackageRecipientId = 9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Signer,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }).ToList());
                }
            }

            [Theory]
            [InlineData(RecipientAuth.EmailTwoFactor, RecipientRole.Approver, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.SmsTwoFactor, RecipientRole.CarbonCopy, RecipientType.EquityHolder)]
            [InlineData(RecipientAuth.Portal, RecipientRole.Reviewer, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.None, RecipientRole.Signer, RecipientType.EquityHolder)]
            [Trait("TestCategory", "UnitTest")]
            public async Task ShouldNot_ReleaseIfInvalidRecipients(RecipientAuth recipientAuth, RecipientRole recipientRole, RecipientType recipientType)
            {
                // Arrange
                int companyId = 5;
                int packageId = 6;
                int userId = 8;
                int roleId = 10;

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimpleEmailRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimplePhoneRegexPattern));

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                    {
                        new DocumentManagementService.ReleasePackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            RecipientRole = recipientRole,
                            RecipientType = recipientType,
                            Email = "email",
                            Cell = "phone",
                            FistName = "first",
                            LastName = "last",
                            RecipientIndex = 1,
                            SignOrder = 1,
                            IsValid = false,
                        }
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, null);

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Theory]
            [MemberData(nameof(ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            public async Task Should_ValidateEquityHolderRecipient(EquityHolderRecipientQuery equityHolderRecipientQuery, bool expectation)
            {
                // Arrange
                int companyId = 5;
                int packageId = 6;
                int userId = 8;
                int roleId = 10;

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimpleEmailRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimplePhoneRegexPattern));

                Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, new List<LinkedEquityHolderEnvelopeDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(equityHolderRecipientQuery).IsValid.Should().Be(expectation);
            }

            [Theory]
            [MemberData(nameof(ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            public async Task Should_ValidateCompanyContactEquityHolderRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                // Arrange
                int companyId = 5;
                int packageId = 6;
                int userId = 8;
                int roleId = 10;

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimpleEmailRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimplePhoneRegexPattern));

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, new List<LinkedEquityHolderEnvelopeDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(companyContactRecipientQuery).IsValid.Should().Be(expectation);
            }

            [Theory]
            [MemberData(nameof(ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            public async Task Should_ValidateCompanyContactInfoRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                // Arrange
                int companyId = 5;
                int packageId = 6;
                int userId = 8;
                int roleId = 10;

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimpleEmailRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimplePhoneRegexPattern));

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, new List<LinkedEquityHolderEnvelopeDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(companyContactRecipientQuery).IsValid.Should().Be(expectation);
            }

            [Theory]
            [MemberData(nameof(SelectReleaseLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            internal async Task Should_SelectLinkedData(PackageType packageType,
                DateTime? effectiveDate,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                DateTimeOffset? envelopeStatusDateTime,
                bool expectedValid)
            {

                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                DateTime now = DateTime.Now;
                var dto = new LinkedEquityHolderEnvelopeDTO()
                {
                    EquityHolderId = 1,
                    DisplayName = null,
                    EquityHolderCode = null,
                    FirstName = null,
                    LastName = null,
                    MiddleName = null,
                    Status = null,
                    StatusDate = null,
                    Department = null,
                    EquityHolderStatus = null,
                    ExperienceGroup = null,
                    HireDate = null,
                    JobTitle = null,
                    RelationshipToCompany = null,
                    Subsidiary = null,
                    TerminationDate = null
                };

                Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = packageType,
                        EffectiveDate = effectiveDate,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Do<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(e => selector = e),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => phoneValid);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => emailValid);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator);
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, new List<LinkedEquityHolderEnvelopeDTO>() { dto });

                // Assert
                var soData = new LinkedEquityHolderRecipientQuery()
                {
                    AuthType = linkedAuth,
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EnvelopeStatus = envelopeStatus,
                    EnvelopeStatusLastModDateTime = envelopeStatusDateTime,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Department = "the dep",
                        Email = "the email",
                        EquityHolderCode = "the code",
                        EquityHolderStatus = "the status",
                        ExperienceGroup = "the group",
                        FirstName = "the firstName",
                        HireDate = now.AddYears(-1),
                        HomeCellPhone = "the phone",
                        Id = 5,
                        JobTitle = "the job",
                        LastName = "the lastName",
                        MiddleName = "the middleName",
                        RelationshipToCompany = "the relationship",
                        Subsidiary = "the sub",
                        TerminationDate = now.AddYears(1)
                    },
                    LinkType = RecipientLinkType.StockOption,
                    PackageRecipientId = 1,
                    RecipientIndex = 1,
                    RecipientRole = recipientRole,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = 1,
                    PackageRecipientLinkId = 12
                };
                var soExpected = new DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery()
                {
                    AuthType = soData.AuthType,
                    EquityHolderId = soData.EquityHolder.Id,
                    CellPhone = soData.EquityHolder.HomeCellPhone,
                    Email = soData.EquityHolder.Email,
                    EnvelopeStatus = soData.EnvelopeStatus,
                    FirstName = soData.EquityHolder.FirstName,
                    IsValid = expectedValid,
                    LastName = soData.EquityHolder.LastName,
                    PackageRecipientId = soData.PackageRecipientId,
                    RecipientIndex = soData.RecipientIndex,
                    RecipientRole = soData.RecipientRole,
                    RecipientType = soData.RecipientType,
                    SignOrder = soData.SignOrder
                };
                selector.Compile()(soData).Should().BeEquivalentTo(soExpected);
            }

            [Theory]
            [MemberData(nameof(FilterReleaseLinkedRecipientData))]
            [Trait("TestCategory", "UnitTest")]
            internal async Task Should_FilterLinkedData(List<LinkedEquityHolderEnvelopeDTO> dtos,
                List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery> data,
                List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery> expected)
            {

                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());

                var filters = new List<Func<IQueryable<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>();

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                    Arg.Do<Func<IQueryable<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(f => filters.Add(f)),
                    1,
                    1)
                    .Returns((0, data));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease());

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(new List<BusinessLogic.Documents.Document>());

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                    .Returns(saveResult);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator);
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, dtos);

                // Assert
                expected.Zip(filters, (e, f) => (e, f))
                    .ToList()
                    .ForEach(e => e.f(data.AsQueryable()).Should()
                        .ContainSingle()
                        .Which
                        .Should()
                        .BeEquivalentTo(e.e));
            }

            [Fact]
            [Trait("TestCategory", "UnitTest")]
            internal async Task ShouldNot_ReleaseIfNoMatch()
            {

                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>()));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease());

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(new List<BusinessLogic.Documents.Document>());

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                    .Returns(saveResult);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator);
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedEquityHolderEnvelopeDTO>() { new LinkedEquityHolderEnvelopeDTO() });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Theory]
            [InlineData(EnvelopeStatus.Completed)]
            [InlineData(EnvelopeStatus.Declined)]
            [InlineData(EnvelopeStatus.Error)]
            [InlineData(EnvelopeStatus.Processing)]
            [InlineData(EnvelopeStatus.Released)]
            [InlineData(EnvelopeStatus.Voided)]
            [InlineData(EnvelopeStatus.WaitingForOthers)]
            [Trait("TestCategory", "UnitTest")]
            internal async Task ShouldNot_ReleaseIfAlreadyReleased(EnvelopeStatus envelopeStatus)
            {

                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            EquityHolderId = 1,
                            CellPhone = "1234567890",
                            Email = "email@email.com",
                            EnvelopeStatus = envelopeStatus,
                            FirstName = "first",
                            IsValid = true,
                            LastName = "last",
                            PackageRecipientId =9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }
                    }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease());

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(new List<BusinessLogic.Documents.Document>());

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                    .Returns(saveResult);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator);
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedEquityHolderEnvelopeDTO>() { new LinkedEquityHolderEnvelopeDTO() });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Fact]
            [Trait("TestCategory", "UnitTest")]
            internal async Task ShouldNot_ReleaseIfInvalid()
            {

                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            EquityHolderId = 1,
                            CellPhone = "1234567890",
                            Email = "email@email.com",
                            EnvelopeStatus = EnvelopeStatus.Pending,
                            FirstName = "first",
                            IsValid = true,
                            LastName = "last",
                            PackageRecipientId =9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }
                    }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease());

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(new List<BusinessLogic.Documents.Document>());

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                    .Returns(saveResult);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator);
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedEquityHolderEnvelopeDTO>() { new LinkedEquityHolderEnvelopeDTO() });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Fact]
            [Trait("TestCategory", "UnitTest")]
            internal async Task Should_MergeDocuments()
            {
                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                int equityHolderId = 5;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());
                saveResult.Successful.Returns(true);
                var packageRecipients = new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                {
                    // Reverse order to ensure that recipient 1 tags are generated correctly
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 2,
                        IsValid = true
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 1,
                        IsValid = true
                    },
                };
                var wordDoc = new EM.BusinessLogic.Documents.Document() { DocumentIndex = 1, UseMergeTags = true, FileName = "file.docx" };
                var htmlDoc = new EM.BusinessLogic.Documents.Document() { DocumentIndex = 2, UseMergeTags = true, FileName = "file.html" };
                var pdfDoc = new EM.BusinessLogic.Documents.Document() { DocumentIndex = 3, UseMergeTags = false, FileName = "file.pdf" };
                var tagReplacements = new Dictionary<string, string>()
                {
                    {"SIGNATURE_1", "TagSignature2" },
                    {"SIGNATURE_DATE_1", "TagDateSigned2" },
                    {"SIGNATURE_INITIAL_1", "TagSignerInitials2" },
                    {"SIGNATURE_NAME_1", "TagSignerName2" },

                    {"SIGNATURE_2", "TagSignature1" },
                    {"SIGNATURE_DATE_2", "TagDateSigned1" },
                    {"SIGNATURE_INITIAL_2", "TagSignerInitials1" },
                    {"SIGNATURE_NAME_2", "TagSignerName1" },

                    {"SIGNATURE", "TagSignature2" },
                    {"SIGNATURE_DATE", "TagDateSigned2" },
                };
                var documents = new List<BusinessLogic.Documents.Document>() { wordDoc, htmlDoc, pdfDoc };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(packageRecipients);

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery()
                        {
                            IsValid = true,
                            EnvelopeStatus = null,
                            EquityHolderId = equityHolderId,
                            RecipientType = RecipientType.EquityHolder
                        }
                    }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease());

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(documents);

                int c = 1;
                foreach (DocumentManagementService.ReleasePackageRecipientQuery recipient in packageRecipients)
                {
                    var tag = Substitute.For<ITag>();
                    tag.RecipientIndex.Returns(recipient.RecipientIndex);
                    tag.TagSignature.Returns("TagSignature" + c);
                    tag.TagDateSigned.Returns("TagDateSigned" + c);
                    tag.TagSignerInitials.Returns("TagSignerInitials" + c);
                    tag.TagSignerName.Returns("TagSignerName" + c);
                    ++c;

                    docMgmtEnvelopeService.GetRecipientTags(Arg.Is<ITagSpec>(ts => ts.RecipientIndex == recipient.RecipientIndex))
                        .Returns(tag);
                }

                // Expect returned docs to be updated
                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, wordDoc, RecipientLinkType.EquityHolder, equityHolderId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])))
                    .Returns(wordDoc);
                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, htmlDoc, RecipientLinkType.EquityHolder, equityHolderId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])))
                    .Returns(htmlDoc);

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                    .Returns(saveResult);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator,
                    docMgmtEnvelopeService: docMgmtEnvelopeService);
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, new List<LinkedEquityHolderEnvelopeDTO>() {
                    new LinkedEquityHolderEnvelopeDTO(){EquityHolderId = equityHolderId } });

                // Assert

                documentManagementRepository.Received(1)
                    .GetMergedDocument(DocumentFormat.PDF, wordDoc, RecipientLinkType.EquityHolder, equityHolderId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])));
                documentManagementRepository.Received(1)
                    .GetMergedDocument(DocumentFormat.PDF, htmlDoc, RecipientLinkType.EquityHolder, equityHolderId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])));
                documentManagementRepository.Received(2)
                    .GetMergedDocument(Arg.Any<DocumentFormat>(),
                        Arg.Any<EM.BusinessLogic.Documents.Document>(),
                        Arg.Any<RecipientLinkType>(),
                        Arg.Any<int?>(),
                        Arg.Any<int>(),
                        Arg.Any<Dictionary<string, string>>());

                wordDoc.FileName.Should().Be("file.pdf");
                htmlDoc.FileName.Should().Be("file.pdf");
                pdfDoc.FileName.Should().Be("file.pdf");
            }

            [Fact]
            [Trait("TestCategory", "UnitTest")]
            internal async Task Should_PersistEnvelopeData()
            {
                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                int equityHolder1Id = 5;
                int equityHolder2Id = 15;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());
                saveResult.Successful.Returns(true);
                var packageRecipients = new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                {
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 1,
                        IsValid = true,
                        RecipientType = RecipientType.Dynamic
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 2,
                        IsValid = true,
                        RecipientType = RecipientType.CompanyContact
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 3,
                        IsValid = true,
                        RecipientType = RecipientType.EquityHolder
                    },
                };
                var documents = new List<EM.BusinessLogic.Documents.Document>()
                {
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 1, FileName = "f1", ContentType = "docx", UseMergeTags = true, DocId = 24},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 3, FileName = "f2", ContentType = "html", UseMergeTags = true, DocId = 26},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 2, FileName = "f3", ContentType = "pdf", UseMergeTags = true, DocId = 28},
                };
                var release1 = new PackageRelease() { Id = 20 };
                var release2 = new PackageRelease() { Id = 21 };
                var user = new BusinessLogic.Users.User() { Id = userId, FirstName = "first", LastName = "the last" };
                var envelope1 = new Envelope() { Id = 200, PackageId = packageId, ReleaseId = release1.Id, Status = EnvelopeStatus.Processing, ExternalId = null, VendorUrl = null };
                var envelope2 = new Envelope() { Id = 201, PackageId = packageId, ReleaseId = release2.Id, Status = EnvelopeStatus.Processing, ExternalId = null, VendorUrl = null };
                var linkedRecipient1 = new DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    Email = "email1",
                    RecipientIndex = 1,
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2,
                    EquityHolderId = equityHolder1Id
                };
                var linkedRecipient2 = new DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    Email = "email2",
                    RecipientIndex = 1,
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2,
                    EquityHolderId = equityHolder2Id
                };
                var envelopeRecipient1 = new EnvelopeRecipient() { Id = 300, Email = linkedRecipient1.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient2 = new EnvelopeRecipient() { Id = 301, RecipientIndex = 2 };
                var envelopeRecipient3 = new EnvelopeRecipient() { Id = 302, RecipientIndex = 3 };
                var envelopeRecipient4 = new EnvelopeRecipient() { Id = 303, Email = linkedRecipient2.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient5 = new EnvelopeRecipient() { Id = 304, RecipientIndex = 2 };
                var envelopeRecipient6 = new EnvelopeRecipient() { Id = 305, RecipientIndex = 3 };
                int envelopeDocumentId = 156;
                var envelopeDocuments = new List<(BusinessLogic.Documents.Document, EnvelopeDocument)>();

                ISendEnvelopeResult sendEnvelopeResult1 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient1.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };
                ISendEnvelopeResult sendEnvelopeResult2 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient2.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };

                List<Func<Task<List<decimal>>>> transactions = new List<Func<Task<List<decimal>>>>();

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IUserManagementRepository userManagementRepository = Substitute.For<IUserManagementRepository>();

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(packageRecipients);

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>>>(),
                    1,
                    1)
                    .Returns(
                        (0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>() { linkedRecipient1 }),
                        (0, new List<DocumentManagementService.ReleaseLinkedEquityHolderRecipientQuery>() { linkedRecipient2 }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(release1, release2);

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(documents);

                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>())
                    .Returns(ci =>
                    {
                        var spec = ci[0] as ITagSpec;
                        var tag = Substitute.For<ITag>();
                        tag.RecipientIndex.Returns(spec.RecipientIndex);

                        return tag;
                    });

                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF,
                    Arg.Any<BusinessLogic.Documents.Document>(),
                    Arg.Any<RecipientLinkType>(),
                    Arg.Any<int?>(),
                    companyId,
                    Arg.Any<Dictionary<string, string>>())
                    .Returns(ci => ci[1]);

                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(t => transactions.Add(t)))
                    .Returns(saveResult);

                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Processing),
                    userId)
                    .Returns(envelope1);
                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Processing),
                    userId)
                    .Returns(envelope2);

                userManagementRepository.GetUser(userId).Returns(user);

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.EquityHolderId && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient1);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient2);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient3);

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.EquityHolderId && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient4);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient5);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient6);

                foreach (BusinessLogic.Documents.Document document in documents)
                {
                    var envDoc1 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope1.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 32000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };
                    var envDoc2 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope2.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 33000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };

                    envelopeDocuments.Add((document, envDoc1));
                    envelopeDocuments.Add((document, envDoc2));
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope1.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc1);
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc2);
                }

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient1.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult1));
                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient2.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult2));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator,
                    docMgmtEnvelopeService: docMgmtEnvelopeService,
                    userManagementRepository: userManagementRepository);
                ISaveResult result = await uut.ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedEquityHolderEnvelopeDTO>() {
                        new LinkedEquityHolderEnvelopeDTO(){EquityHolderId = linkedRecipient1.EquityHolderId },
                        new LinkedEquityHolderEnvelopeDTO(){EquityHolderId= linkedRecipient2.EquityHolderId },
                    });
                transactions.Select(async t => await t()).ToList();

                // Assert
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Processing),
                    userId);
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Processing),
                    userId);
                documentManagementRepository.Received(2).CreateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>(), userId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelopeDoc.EnvelopeId,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);

                    documentManagementRepository.Received(2).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex), Arg.Any<BusinessLogic.Documents.Document>());
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Any<EnvelopeDocument>(),
                        Arg.Any<BusinessLogic.Documents.Document>());

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.EquityHolderId && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.EquityHolderId && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(6).CreateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());

                await docMgmtEnvelopeService.Received(2).SendEnvelopeAsync(Arg.Any<IEnvelope>());
                documentManagementRepository.Received(1).UpdateEnvelope(envelope1.Id, envelope1);
                envelope1.ExternalId.Should().Be(sendEnvelopeResult1.ExternalId);
                documentManagementRepository.Received(1).UpdateEnvelope(envelope2.Id, envelope2);
                envelope2.ExternalId.Should().Be(sendEnvelopeResult2.ExternalId);
                documentManagementRepository.Received(2).UpdateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>());

                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient1.Id, envelopeRecipient1);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient2.Id, envelopeRecipient2);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient3.Id, envelopeRecipient3);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient4.Id, envelopeRecipient4);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient5.Id, envelopeRecipient5);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient6.Id, envelopeRecipient6);
                documentManagementRepository.Received(6).UpdateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());
                envelopeRecipient1.ExternalId.Should().Be("ext" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.ExternalId.Should().Be("ext" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.ExternalId.Should().Be("ext" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.ExternalId.Should().Be("ext" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.ExternalId.Should().Be("ext" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.ExternalId.Should().Be("ext" + envelopeRecipient6.RecipientIndex);

                envelopeRecipient1.VendorUrl.Should().Be("vend" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.VendorUrl.Should().Be("vend" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.VendorUrl.Should().Be("vend" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.VendorUrl.Should().Be("vend" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.VendorUrl.Should().Be("vend" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.VendorUrl.Should().Be("vend" + envelopeRecipient6.RecipientIndex);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).UpdateEnvelopeDocument(envelopeDoc.Id, envelopeDoc, companyId);
                    envelopeDoc.ExternalId.Should().Be(envelopeDoc.DocumentIndex + "ext");
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).UpdateEnvelopeDocument(Arg.Any<int>(), Arg.Any<EnvelopeDocument>(), companyId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
            }
        }

        public class ReleaseAwardEnvelopes
        {
            public static IEnumerable<object[]> FilterReleaseLinkedRecipientData()
            {
                DateTime now = DateTime.Now;
                return GetDataCollection().Select(d => new object[] { d.Item1, d.Item2, d.Item3 });

                IEnumerable<(List<LinkedAwardDTO>, List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>)> GetDataCollection()
                {
                    yield return GetData(
                        new List<(int id, AwardType awardType)>() { (1, AwardType.ISO) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.ISO, null) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.ISO, null) });

                    yield return GetData(
                        new List<(int id, AwardType awardType)>() { (1, AwardType.RSA) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.RSA, null) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.RSA, null) });

                    yield return GetData(
                        new List<(int id, AwardType awardType)>() { (1, AwardType.ISO) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.ISO, null), (1, AwardType.RSA, null) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.ISO, null) });

                    yield return GetData(
                        new List<(int id, AwardType awardType)>() { (1, AwardType.RSA) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.ISO, null), (1, AwardType.RSA, null) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.RSA, null) });

                    yield return GetData(
                        new List<(int id, AwardType awardType)>() { (1, AwardType.ISO) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.ISO, EnvelopeStatus.Voided), (1, AwardType.ISO, null) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.ISO, null) });

                    yield return GetData(
                        new List<(int id, AwardType awardType)>() { (1, AwardType.RSA) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.RSA, null), (1, AwardType.RSA, EnvelopeStatus.Voided) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.RSA, null) });
                }

                (List<LinkedAwardDTO>, List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>)
                    GetData(List<(int id, AwardType awardType)> dtos,
                        List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)> data,
                        List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)> expectedResults)
                {
                    return (
                        dtos.Select(dto => new LinkedAwardDTO()
                        {
                            AwardDate = now.AddDays(-1),
                            AwardId = dto.id,
                            AwardNumber = "awd num",
                            AwardType = dto.awardType.ToString(),
                            DisplayName = "display name",
                            EquityHolderCode = "eqh code",
                            FirstName = "first name",
                            GrantPackageCode = "gpc",
                            LastName = "last name",
                            MiddleName = "middle name",
                            PlanName = "plan name",
                            Status = null,
                            StatusDate = null
                        }).ToList(),
                        data.Select(d => new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                        {
                            AuthType = RecipientAuth.Portal,
                            AwardId = d.id,
                            AwardType = d.awardType.ToString(),
                            CellPhone = "phone",
                            Email = "email",
                            EnvelopeStatus = d.envelopeStatus,
                            FirstName = "first name",
                            IsValid = true,
                            LastName = "last name",
                            LinkType = RecipientLinkType.StockOption,
                            PackageRecipientId = 9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Signer,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }).ToList(),
                        expectedResults.Select(er => new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                        {
                            AuthType = RecipientAuth.Portal,
                            AwardId = er.id,
                            AwardType = er.awardType.ToString(),
                            CellPhone = "phone",
                            Email = "email",
                            EnvelopeStatus = er.envelopeStatus,
                            FirstName = "first name",
                            IsValid = true,
                            LastName = "last name",
                            LinkType = RecipientLinkType.StockOption,
                            PackageRecipientId = 9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Signer,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }).ToList());
                }
            }

            [Theory]
            [InlineData(RecipientAuth.EmailTwoFactor, RecipientRole.Approver, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.SmsTwoFactor, RecipientRole.CarbonCopy, RecipientType.EquityHolder)]
            [InlineData(RecipientAuth.Portal, RecipientRole.Reviewer, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.None, RecipientRole.Signer, RecipientType.EquityHolder)]
            [Trait("TestCategory", "UnitTest")]
            public async Task ShouldNot_ReleaseIfInvalidRecipients(RecipientAuth recipientAuth, RecipientRole recipientRole, RecipientType recipientType)
            {
                // Arrange
                int companyId = 5;
                int packageId = 6;
                int userId = 8;
                int roleId = 10;

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimpleEmailRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimplePhoneRegexPattern));

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                    {
                        new DocumentManagementService.ReleasePackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            RecipientRole = recipientRole,
                            RecipientType = recipientType,
                            Email = "email",
                            Cell = "phone",
                            FistName = "first",
                            LastName = "last",
                            RecipientIndex = 1,
                            SignOrder = 1,
                            IsValid = false,
                        }
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, null);

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Theory]
            [MemberData(nameof(ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            public async Task Should_ValidateEquityHolderRecipient(EquityHolderRecipientQuery equityHolderRecipientQuery, bool expectation)
            {
                // Arrange
                int companyId = 5;
                int packageId = 6;
                int userId = 8;
                int roleId = 10;

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimpleEmailRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimplePhoneRegexPattern));

                Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, new List<LinkedAwardDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(equityHolderRecipientQuery).IsValid.Should().Be(expectation);
            }

            [Theory]
            [MemberData(nameof(ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            public async Task Should_ValidateCompanyContactEquityHolderRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                // Arrange
                int companyId = 5;
                int packageId = 6;
                int userId = 8;
                int roleId = 10;

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimpleEmailRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimplePhoneRegexPattern));

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, new List<LinkedAwardDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(companyContactRecipientQuery).IsValid.Should().Be(expectation);
            }

            [Theory]
            [MemberData(nameof(ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            public async Task Should_ValidateCompanyContactInfoRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                // Arrange
                int companyId = 5;
                int packageId = 6;
                int userId = 8;
                int roleId = 10;

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimpleEmailRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimplePhoneRegexPattern));

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, new List<LinkedAwardDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(companyContactRecipientQuery).IsValid.Should().Be(expectation);
            }

            [Theory]
            [MemberData(nameof(SelectReleaseLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            internal async Task Should_SelectLinkedData(PackageType packageType,
                DateTime? effectiveDate,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                DateTimeOffset? envelopeStatusDateTime,
                bool expectedValid)
            {

                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                DateTime now = DateTime.Now;
                var dto = new LinkedAwardDTO()
                {
                    AwardDate = null,
                    AwardId = 1,
                    AwardNumber = null,
                    AwardType = AwardType.ISO.ToString(),
                    DisplayName = null,
                    EquityHolderCode = null,
                    FirstName = null,
                    GrantPackageCode = null,
                    LastName = null,
                    MiddleName = null,
                    PlanName = null,
                    Status = null,
                    StatusDate = null
                };

                Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = packageType,
                        EffectiveDate = effectiveDate,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedAwards(companyId, packageId,
                    Arg.Do<Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(e => selector = e),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => phoneValid);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => emailValid);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator);
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, new List<LinkedAwardDTO>() { dto });

                // Assert
                var soData = new LinkedAwardRecipientQuery()
                {
                    AuthType = linkedAuth,
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EnvelopeStatus = envelopeStatus,
                    EnvelopeStatusLastModDateTime = envelopeStatusDateTime,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Department = "the dep",
                        Email = "the email",
                        EquityHolderCode = "the code",
                        EquityHolderStatus = "the status",
                        ExperienceGroup = "the group",
                        FirstName = "the firstName",
                        HireDate = now.AddYears(-1),
                        HomeCellPhone = "the phone",
                        Id = 5,
                        JobTitle = "the job",
                        LastName = "the lastName",
                        MiddleName = "the middleName",
                        RelationshipToCompany = "the relationship",
                        Subsidiary = "the sub",
                        TerminationDate = now.AddYears(1)
                    },
                    LinkType = RecipientLinkType.StockOption,
                    PackageRecipientId = 1,
                    RecipientIndex = 1,
                    RecipientRole = recipientRole,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = 1,
                    AwardQuery = new AwardQuery()
                    {
                        AwardDate = now.AddMonths(-5),
                        AwardNumber = "award number",
                        AwardType = RecipientLinkType.StockOption.ToString(),
                        GrantPackageCode = "grant pkg code",
                        Id = 54,
                        PlanName = "plan name"
                    }
                };
                var rsData = new LinkedAwardRecipientQuery()
                {
                    AuthType = linkedAuth,
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EnvelopeStatus = envelopeStatus,
                    EnvelopeStatusLastModDateTime = envelopeStatusDateTime,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Department = "the dep",
                        Email = "the email",
                        EquityHolderCode = "the code",
                        EquityHolderStatus = "the status",
                        ExperienceGroup = "the group",
                        FirstName = "the firstName",
                        HireDate = now.AddYears(-1),
                        HomeCellPhone = "the phone",
                        Id = 5,
                        JobTitle = "the job",
                        LastName = "the lastName",
                        MiddleName = "the middleName",
                        RelationshipToCompany = "the relationship",
                        Subsidiary = "the sub",
                        TerminationDate = now.AddYears(1)
                    },
                    LinkType = RecipientLinkType.RsAward,
                    PackageRecipientId = 1,
                    RecipientIndex = 1,
                    RecipientRole = recipientRole,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = 1,
                    AwardQuery = new AwardQuery()
                    {
                        AwardDate = now.AddMonths(-5),
                        AwardNumber = "award number",
                        AwardType = RecipientLinkType.RsAward.ToString(),
                        GrantPackageCode = "grant pkg code",
                        Id = 54,
                        PlanName = "plan name"
                    }
                };

                var soExpected = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    AuthType = soData.AuthType,
                    AwardId = soData.AwardQuery.Id,
                    AwardType = soData.AwardQuery.AwardType,
                    CellPhone = soData.EquityHolder.HomeCellPhone,
                    Email = soData.EquityHolder.Email,
                    EnvelopeStatus = soData.EnvelopeStatus,
                    FirstName = soData.EquityHolder.FirstName,
                    IsValid = expectedValid,
                    LastName = soData.EquityHolder.LastName,
                    LinkType = soData.LinkType,
                    PackageRecipientId = soData.PackageRecipientId,
                    RecipientIndex = soData.RecipientIndex,
                    RecipientRole = soData.RecipientRole,
                    RecipientType = soData.RecipientType,
                    SignOrder = soData.SignOrder
                };
                var rsExpected = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    AuthType = rsData.AuthType,
                    AwardId = rsData.AwardQuery.Id,
                    AwardType = rsData.AwardQuery.AwardType,
                    CellPhone = rsData.EquityHolder.HomeCellPhone,
                    Email = rsData.EquityHolder.Email,
                    EnvelopeStatus = rsData.EnvelopeStatus,
                    FirstName = rsData.EquityHolder.FirstName,
                    IsValid = expectedValid,
                    LastName = rsData.EquityHolder.LastName,
                    LinkType = rsData.LinkType,
                    PackageRecipientId = rsData.PackageRecipientId,
                    RecipientIndex = rsData.RecipientIndex,
                    RecipientRole = rsData.RecipientRole,
                    RecipientType = rsData.RecipientType,
                    SignOrder = rsData.SignOrder
                };
                selector.Compile()(soData).Should().BeEquivalentTo(soExpected);
                selector.Compile()(rsData).Should().BeEquivalentTo(rsExpected);
            }

            [Theory]
            [MemberData(nameof(FilterReleaseLinkedRecipientData))]
            [Trait("TestCategory", "UnitTest")]
            internal async Task Should_FilterLinkedData(List<LinkedAwardDTO> dtos,
                List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery> data,
                List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery> expected)
            {

                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());

                var filters = new List<Func<IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>();

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedAwards(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Do<Func<IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(f => filters.Add(f)),
                    1,
                    1)
                    .Returns((0, data));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease());

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(new List<BusinessLogic.Documents.Document>());

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                    .Returns(saveResult);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator);
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, dtos);

                // Assert
                expected.Zip(filters, (e, f) => (e, f))
                    .ToList()
                    .ForEach(e => e.f(data.AsQueryable()).Should()
                        .ContainSingle()
                        .Which
                        .Should()
                        .BeEquivalentTo(e.e));
            }

            [Fact]
            [Trait("TestCategory", "UnitTest")]
            internal async Task ShouldNot_ReleaseIfNoMatch()
            {

                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedAwards(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease());

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(new List<BusinessLogic.Documents.Document>());

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                    .Returns(saveResult);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator);
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, new List<LinkedAwardDTO>() { new LinkedAwardDTO()
                {AwardType = AwardType.ISO.ToString() } });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Theory]
            [InlineData(EnvelopeStatus.Completed)]
            [InlineData(EnvelopeStatus.Declined)]
            [InlineData(EnvelopeStatus.Error)]
            [InlineData(EnvelopeStatus.Processing)]
            [InlineData(EnvelopeStatus.Released)]
            [InlineData(EnvelopeStatus.Voided)]
            [InlineData(EnvelopeStatus.WaitingForOthers)]
            [Trait("TestCategory", "UnitTest")]
            internal async Task ShouldNot_ReleaseIfAlreadyReleased(EnvelopeStatus envelopeStatus)
            {

                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedAwards(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            AwardType = AwardType.ISO.ToString(),
                            AwardId = 1,
                            CellPhone = "1234567890",
                            Email = "email@email.com",
                            EnvelopeStatus = envelopeStatus,
                            FirstName = "first",
                            IsValid = true,
                            LastName = "last",
                            LinkType = new Random().Next(0, 100)% 2 == 0 ? RecipientLinkType.StockOption : RecipientLinkType.RsAward,
                            PackageRecipientId =9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }
                    }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease());

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(new List<BusinessLogic.Documents.Document>());

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                    .Returns(saveResult);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator);
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, new List<LinkedAwardDTO>() { new LinkedAwardDTO()
                {AwardType = AwardType.ISO.ToString() } });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Theory]
            [InlineData(RecipientLinkType.StockOption)]
            [InlineData(RecipientLinkType.RsAward)]
            [Trait("TestCategory", "UnitTest")]
            internal async Task ShouldNot_ReleaseIfInvalid(RecipientLinkType recipientLinkType)
            {

                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedAwards(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            AwardType = AwardType.ISO.ToString(),
                            AwardId = 1,
                            CellPhone = "1234567890",
                            Email = "email@email.com",
                            EnvelopeStatus = EnvelopeStatus.Pending,
                            FirstName = "first",
                            IsValid = true,
                            LastName = "last",
                            LinkType = recipientLinkType,
                            PackageRecipientId =9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }
                    }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease());

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(new List<BusinessLogic.Documents.Document>());

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                    .Returns(saveResult);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator);
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, new List<LinkedAwardDTO>() { new LinkedAwardDTO()
                {AwardType = AwardType.ISO.ToString() } });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Fact]
            [Trait("TestCategory", "UnitTest")]
            internal async Task Should_MergeDocuments()
            {
                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                int awardId = 5;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());
                saveResult.Successful.Returns(true);
                var packageRecipients = new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                {
                    // Reverse order to ensure that recipient 1 tags are generated correctly
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 2,
                        IsValid = true
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 1,
                        IsValid = true
                    },
                };
                var wordDoc = new EM.BusinessLogic.Documents.Document() { DocumentIndex = 1, UseMergeTags = true, FileName = "file.docx" };
                var htmlDoc = new EM.BusinessLogic.Documents.Document() { DocumentIndex = 2, UseMergeTags = true, FileName = "file.html" };
                var pdfDoc = new EM.BusinessLogic.Documents.Document() { DocumentIndex = 3, UseMergeTags = false, FileName = "file.pdf" };
                var tagReplacements = new Dictionary<string, string>()
                {
                    {"SIGNATURE_1", "TagSignature2" },
                    {"SIGNATURE_DATE_1", "TagDateSigned2" },
                    {"SIGNATURE_INITIAL_1", "TagSignerInitials2" },
                    {"SIGNATURE_NAME_1", "TagSignerName2" },

                    {"SIGNATURE_2", "TagSignature1" },
                    {"SIGNATURE_DATE_2", "TagDateSigned1" },
                    {"SIGNATURE_INITIAL_2", "TagSignerInitials1" },
                    {"SIGNATURE_NAME_2", "TagSignerName1" },

                    {"SIGNATURE", "TagSignature2" },
                    {"SIGNATURE_DATE", "TagDateSigned2" },
                };
                var documents = new List<BusinessLogic.Documents.Document>() { wordDoc, htmlDoc, pdfDoc };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(packageRecipients);

                documentManagementRepository.GetPackageLinkedAwards(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                        {
                            IsValid = true,
                            EnvelopeStatus = null,
                            LinkType = RecipientLinkType.StockOption,
                            AwardId = awardId
                        }
                    }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease());

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(documents);

                int c = 1;
                foreach (DocumentManagementService.ReleasePackageRecipientQuery recipient in packageRecipients)
                {
                    var tag = Substitute.For<ITag>();
                    tag.RecipientIndex.Returns(recipient.RecipientIndex);
                    tag.TagSignature.Returns("TagSignature" + c);
                    tag.TagDateSigned.Returns("TagDateSigned" + c);
                    tag.TagSignerInitials.Returns("TagSignerInitials" + c);
                    tag.TagSignerName.Returns("TagSignerName" + c);
                    ++c;

                    docMgmtEnvelopeService.GetRecipientTags(Arg.Is<ITagSpec>(ts => ts.RecipientIndex == recipient.RecipientIndex))
                        .Returns(tag);
                }

                // Expect returned docs to be updated
                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, wordDoc, RecipientLinkType.StockOption, awardId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])))
                    .Returns(wordDoc);
                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, htmlDoc, RecipientLinkType.StockOption, awardId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])))
                    .Returns(htmlDoc);

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                    .Returns(saveResult);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator,
                    docMgmtEnvelopeService: docMgmtEnvelopeService);
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, new List<LinkedAwardDTO>() { new LinkedAwardDTO()
                {AwardType = AwardType.ISO.ToString(), AwardId = awardId } });

                // Assert

                documentManagementRepository.Received(1)
                    .GetMergedDocument(DocumentFormat.PDF, wordDoc, RecipientLinkType.StockOption, awardId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])));
                documentManagementRepository.Received(1)
                    .GetMergedDocument(DocumentFormat.PDF, htmlDoc, RecipientLinkType.StockOption, awardId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])));
                documentManagementRepository.Received(2)
                    .GetMergedDocument(Arg.Any<DocumentFormat>(),
                        Arg.Any<EM.BusinessLogic.Documents.Document>(),
                        Arg.Any<RecipientLinkType>(),
                        Arg.Any<int?>(),
                        Arg.Any<int>(),
                        Arg.Any<Dictionary<string, string>>());

                wordDoc.FileName.Should().Be("file.pdf");
                htmlDoc.FileName.Should().Be("file.pdf");
                pdfDoc.FileName.Should().Be("file.pdf");
            }

            [Fact]
            [Trait("TestCategory", "UnitTest")]
            internal async Task Should_PersistEnvelopeData()
            {
                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                int awardId = 5;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());
                saveResult.Successful.Returns(true);
                var packageRecipients = new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                {
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 1,
                        IsValid = true,
                        RecipientType = RecipientType.Dynamic
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 2,
                        IsValid = true,
                        RecipientType = RecipientType.CompanyContact
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 3,
                        IsValid = true,
                        RecipientType = RecipientType.EquityHolder
                    },
                };
                var documents = new List<EM.BusinessLogic.Documents.Document>()
                {
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 1, FileName = "f1", ContentType = "docx", UseMergeTags = true, DocId = 24},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 3, FileName = "f2", ContentType = "html", UseMergeTags = true, DocId = 26},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 2, FileName = "f3", ContentType = "pdf", UseMergeTags = true, DocId = 28},
                };
                var release1 = new PackageRelease() { Id = 20 };
                var release2 = new PackageRelease() { Id = 21 };
                var user = new BusinessLogic.Users.User() { Id = userId, FirstName = "first", LastName = "the last" };
                var envelope1 = new Envelope() { Id = 200, PackageId = packageId, ReleaseId = release1.Id, Status = EnvelopeStatus.Processing, ExternalId = null, VendorUrl = null };
                var envelope2 = new Envelope() { Id = 201, PackageId = packageId, ReleaseId = release2.Id, Status = EnvelopeStatus.Processing, ExternalId = null, VendorUrl = null };
                var linkedRecipient1 = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    LinkType = RecipientLinkType.StockOption,
                    AwardId = awardId,
                    Email = "email1",
                    RecipientIndex = 1,
                    AwardType = AwardType.ISO.ToString(),
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2
                };
                var linkedRecipient2 = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    LinkType = RecipientLinkType.RsAward,
                    AwardId = awardId,
                    Email = "email2",
                    RecipientIndex = 1,
                    AwardType = AwardType.RS.ToString(),
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2
                };
                var envelopeRecipient1 = new EnvelopeRecipient() { Id = 300, Email = linkedRecipient1.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient2 = new EnvelopeRecipient() { Id = 301, RecipientIndex = 2 };
                var envelopeRecipient3 = new EnvelopeRecipient() { Id = 302, RecipientIndex = 3 };
                var envelopeRecipient4 = new EnvelopeRecipient() { Id = 303, Email = linkedRecipient2.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient5 = new EnvelopeRecipient() { Id = 304, RecipientIndex = 2 };
                var envelopeRecipient6 = new EnvelopeRecipient() { Id = 305, RecipientIndex = 3 };
                int envelopeDocumentId = 156;
                var envelopeDocuments = new List<(BusinessLogic.Documents.Document, EnvelopeDocument)>();

                ISendEnvelopeResult sendEnvelopeResult1 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient1.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };
                ISendEnvelopeResult sendEnvelopeResult2 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient2.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };

                List<Func<Task<List<decimal>>>> transactions = new List<Func<Task<List<decimal>>>>();

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IUserManagementRepository userManagementRepository = Substitute.For<IUserManagementRepository>();

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(packageRecipients);

                documentManagementRepository.GetPackageLinkedAwards(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    1,
                    1)
                    .Returns(
                        (0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { linkedRecipient1 }),
                        (0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { linkedRecipient2 }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(release1, release2);

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(documents);

                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>())
                    .Returns(ci =>
                    {
                        var spec = ci[0] as ITagSpec;
                        var tag = Substitute.For<ITag>();
                        tag.RecipientIndex.Returns(spec.RecipientIndex);

                        return tag;
                    });

                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF,
                    Arg.Any<BusinessLogic.Documents.Document>(),
                    Arg.Any<RecipientLinkType>(),
                    Arg.Any<int?>(),
                    companyId,
                    Arg.Any<Dictionary<string, string>>())
                    .Returns(ci => ci[1]);

                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(t => transactions.Add(t)))
                    .Returns(saveResult);

                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Processing),
                    userId)
                    .Returns(envelope1);
                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Processing),
                    userId)
                    .Returns(envelope2);

                userManagementRepository.GetUser(userId).Returns(user);

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.AwardId && er.RecipientLinkType == linkedRecipient1.LinkType && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient1);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient2);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient3);

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.AwardId && er.RecipientLinkType == linkedRecipient2.LinkType && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient4);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient5);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient6);

                foreach (BusinessLogic.Documents.Document document in documents)
                {
                    var envDoc1 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope1.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 32000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };
                    var envDoc2 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope2.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 33000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };

                    envelopeDocuments.Add((document, envDoc1));
                    envelopeDocuments.Add((document, envDoc2));
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope1.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc1);
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc2);
                }

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient1.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult1));
                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient2.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult2));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator,
                    docMgmtEnvelopeService: docMgmtEnvelopeService,
                    userManagementRepository: userManagementRepository);
                ISaveResult result = await uut.ReleaseAwardEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedAwardDTO>() {
                        new LinkedAwardDTO(){AwardType = linkedRecipient1.AwardType, AwardId = linkedRecipient1.AwardId },
                        new LinkedAwardDTO(){AwardType = linkedRecipient2.AwardType, AwardId = linkedRecipient2.AwardId },
                    });
                transactions.Select(async t => await t()).ToList();

                // Assert
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Processing),
                    userId);
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Processing),
                    userId);
                documentManagementRepository.Received(2).CreateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>(), userId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelopeDoc.EnvelopeId,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);

                    documentManagementRepository.Received(2).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex), Arg.Any<BusinessLogic.Documents.Document>());
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Any<EnvelopeDocument>(),
                        Arg.Any<BusinessLogic.Documents.Document>());

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.AwardId && er.RecipientLinkType == linkedRecipient1.LinkType && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.AwardId && er.RecipientLinkType == linkedRecipient2.LinkType && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(6).CreateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());

                await docMgmtEnvelopeService.Received(2).SendEnvelopeAsync(Arg.Any<IEnvelope>());
                documentManagementRepository.Received(1).UpdateEnvelope(envelope1.Id, envelope1);
                envelope1.ExternalId.Should().Be(sendEnvelopeResult1.ExternalId);
                documentManagementRepository.Received(1).UpdateEnvelope(envelope2.Id, envelope2);
                envelope2.ExternalId.Should().Be(sendEnvelopeResult2.ExternalId);
                documentManagementRepository.Received(2).UpdateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>());

                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient1.Id, envelopeRecipient1);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient2.Id, envelopeRecipient2);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient3.Id, envelopeRecipient3);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient4.Id, envelopeRecipient4);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient5.Id, envelopeRecipient5);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient6.Id, envelopeRecipient6);
                documentManagementRepository.Received(6).UpdateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());
                envelopeRecipient1.ExternalId.Should().Be("ext" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.ExternalId.Should().Be("ext" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.ExternalId.Should().Be("ext" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.ExternalId.Should().Be("ext" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.ExternalId.Should().Be("ext" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.ExternalId.Should().Be("ext" + envelopeRecipient6.RecipientIndex);

                envelopeRecipient1.VendorUrl.Should().Be("vend" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.VendorUrl.Should().Be("vend" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.VendorUrl.Should().Be("vend" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.VendorUrl.Should().Be("vend" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.VendorUrl.Should().Be("vend" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.VendorUrl.Should().Be("vend" + envelopeRecipient6.RecipientIndex);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).UpdateEnvelopeDocument(envelopeDoc.Id, envelopeDoc, companyId);
                    envelopeDoc.ExternalId.Should().Be(envelopeDoc.DocumentIndex + "ext");
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).UpdateEnvelopeDocument(Arg.Any<int>(), Arg.Any<EnvelopeDocument>(), companyId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
            }
        }

        public class GetLinkedPlanEnvelopes
        {
            private static List<AwardType> _supportedAwardTypes = new List<AwardType>() {
                AwardType.SSAR,
                AwardType.ISO,
                AwardType.CSAR,
                AwardType.NQSO,
                AwardType.PNQ,
                AwardType.PIU,
                AwardType.PSS,
                AwardType.RSU,
                AwardType.CRSU,
                AwardType.RSP,
                AwardType.PSU,
                AwardType.RSA,
                AwardType.CPSU,
                AwardType.DSU
            };

            public static IEnumerable<object[]> FilterLinkedData()
            {
                DateTime now = DateTime.Now;
                int id = 0;
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.DisplayName).FormatCamelCase(), new List<string>(){ "abc" } } },
                        Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "the Abc thing", FirstName = "", MiddleName = ""},
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "", FirstName = "the Abc thing", MiddleName = ""},
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "", FirstName = "", MiddleName = "the Abc thing"},
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "nomatch", FirstName = "", MiddleName = ""},
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "", FirstName = "nomatch", MiddleName = ""},
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "", FirstName = "", MiddleName = "nomatch"},
                        },
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "the Abc thing", FirstName = "", MiddleName = ""},
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "", FirstName = "the Abc thing", MiddleName = ""},
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "", FirstName = "", MiddleName = "the Abc thing"},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.DisplayName).FormatCamelCase(), new List<string>(){ "abc, efg" } } },
                        Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "match aBc", FirstName = "eFg match", MiddleName = ""},
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "", FirstName = "match aBc", MiddleName = "eFg match"},
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "no match abc", FirstName = "", MiddleName = "efg no match"},
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "abc no match", FirstName = "efg match", MiddleName = ""},
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "", FirstName = "match abc", MiddleName = "no match efg"},
                        },
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "match aBc", FirstName = "eFg match", MiddleName = ""},
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "", FirstName = "match aBc", MiddleName = "eFg match"},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.DisplayName).FormatCamelCase(), new List<string>(){ "abc, efg, hij" } } },
                        Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "match aBc", FirstName = "eFg", MiddleName = "hij match"},
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "match aBc", FirstName = "no match efg ", MiddleName = "hij match"},
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "no match ac", FirstName = "efg", MiddleName = "hij no match"},
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "no match abc", FirstName = "efg", MiddleName = "hi no match"},
                        },
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "match aBc", FirstName = "eFg", MiddleName = "hij match"},
                        }
                    }
                };

                yield return SimpleFilter_String(nameof(LinkedPlanDTO.EquityHolderCode), (dto, v) => dto.EquityHolderCode = v);

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Completed.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Completed },
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Declined },
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Error},
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Invalid },
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Pending },
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Processing },
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Released },
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Voided },
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.WaitingForOthers },
                        },
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Completed },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Completed.ToString(), EnvelopeStatus.Voided.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Completed },
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Declined },
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Error},
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Invalid },
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Pending },
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Processing },
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Released },
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Voided },
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.WaitingForOthers },
                        },
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Completed },
                            new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Voided },
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.StatusDate).FormatCamelCase(), new List<string>(){ SerializeDateTime( now.AddDays(-1) )} } },
                        Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now.AddDays(2) },
                        }
                        }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.StatusDate).FormatCamelCase(), new List<string>(){ null, SerializeDateTime( now.AddDays(1) )} } },
                        Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now.AddDays(-2) },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.StatusDate).FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)), SerializeDateTime( now.AddDays(1) )} } },
                        Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now },
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.GrantStatus).FormatCamelCase(), new List<string>() { GrantStatus.Active.ToString() } } },
                        Data = Enum.GetValues(typeof(GrantStatus)).OfType<GrantStatus>().Select(gs => new DocumentManagementService.LinkedPlanDtoQuery() {GrantStatus = gs }).ToList(),
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){GrantStatus = GrantStatus.Active },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.GrantStatus).FormatCamelCase(), new List<string>() { GrantStatus.Active.ToString(), GrantStatus.Inactive.ToString() } } },
                        Data = Enum.GetValues(typeof(GrantStatus)).OfType<GrantStatus>().Select(gs => new DocumentManagementService.LinkedPlanDtoQuery() {GrantStatus = gs }).ToList(),
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){GrantStatus = GrantStatus.Active },
                            new DocumentManagementService.LinkedPlanDtoQuery(){GrantStatus = GrantStatus.Inactive },
                        }
                    }
                };

                yield return SimpleFilter_String(nameof(LinkedPlanDTO.GrantNumber), (q, v) => q.GrantNumber = v);

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "2" }}},
                        Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 1},
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2},
                        },
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2 },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "  2   " }}},
                        Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 1},
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2},
                        },
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2 },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { " env-2  " }}},
                        Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 1},
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2},
                        },
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2 },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { " ENV-2   " }}},
                        Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 1},
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2},
                        },
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2 },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { " ENV   " }}},
                        Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 1},
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2},
                        },
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 1},
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2 },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "  2   " }}},
                        Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 1},
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2},
                        },
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2 },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "3" }}},
                        Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 1},
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2},
                        },
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "anv" }}},
                        Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 1},
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2},
                        },
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "env-3" }}},
                        Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 1},
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2},
                        },
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "env3" }}},
                        Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 1},
                            new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2},
                        },
                        Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                        }
                    }
                };

                var awardEnumTranslator = new AwardEnumTranslator();
                var awardTypes = Enum.GetValues(typeof(AwardType))
                    .OfType<AwardType>()
                    .Where(at => _supportedAwardTypes.Contains(at));
                var awardData = awardTypes
                    .Select(at => new DocumentManagementService.LinkedPlanDtoQuery() { GrantType = awardEnumTranslator.TranslateAwardType(at) })
                    .ToList();
                foreach (AwardType at in awardTypes)
                {
                    yield return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>(){{nameof(LinkedPlanDTO.GrantType).FormatCamelCase(), new List<string>() { at.ToString() } } },
                            Data = awardData,
                            Expected = awardData.Where(ad => ad.GrantType == awardEnumTranslator.TranslateAwardType(at)).ToList()
                        }
                    };
                }

                yield return SimpleFilter_String(nameof(LinkedPlanDTO.PlanName), (q, v) => q.PlanName = v);
                yield return SimpleFilter_Decimal(nameof(LinkedPlanDTO.SequenceNumber), (q, v) => q.PlanSequenceNumber = v);

                IEnumerable<object[]> DateFilter(string propertyName, Action<DocumentManagementService.LinkedPlanDtoQuery, DateTime> propSetter)
                {
                    var d1 = new DocumentManagementService.LinkedPlanDtoQuery();
                    var d2 = new DocumentManagementService.LinkedPlanDtoQuery();
                    var d3 = new DocumentManagementService.LinkedPlanDtoQuery();
                    propSetter(d1, now);
                    propSetter(d2, now.AddDays(-2));
                    propSetter(d3, now.AddDays(2));

                    yield return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>(){{propertyName.FormatCamelCase(), new List<string>() { null, SerializeDateTime( now.AddDays(1) )} } },
                            Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                            {
                                d1,
                                d2,
                                d3
                            },
                            Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                            {
                                d1,
                                d2
                            }
                        }
                    };
                    yield return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>(){{ propertyName.FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1))} } },
                            Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                            {
                                d1,
                                d2,
                                d3
                            },
                            Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                            {
                                d1,
                                d3
                            }
                        }
                    };
                    yield return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>(){{ propertyName.FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)), SerializeDateTime( now.AddDays(1) )} } },
                            Data = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                            {
                                d1,
                                d2,
                                d3
                            },
                            Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>()
                            {
                                d1
                            }
                        }
                    };
                }

                object[] SimpleFilter_String(string propertyName, Action<DocumentManagementService.LinkedPlanDtoQuery, string> propSetter)
                {
                    var match = new DocumentManagementService.LinkedPlanDtoQuery();
                    var noMatch = new DocumentManagementService.LinkedPlanDtoQuery();
                    propSetter(match, "the Abc thing");
                    propSetter(noMatch, "noMatch");
                    return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { "abc" } } },
                            Data =  new List<DocumentManagementService.LinkedPlanDtoQuery>(){match, noMatch},
                            Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>(){match}
                        }
                    };
                }

                object[] SimpleFilter_Decimal(string propertyName, Action<DocumentManagementService.LinkedPlanDtoQuery, decimal> propSetter)
                {
                    var match = new DocumentManagementService.LinkedPlanDtoQuery();
                    var noMatch = new DocumentManagementService.LinkedPlanDtoQuery();
                    propSetter(match, 145);
                    propSetter(noMatch, 80);
                    return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { 145.ToString() } } },
                            Data =  new List<DocumentManagementService.LinkedPlanDtoQuery>(){match, noMatch},
                            Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>(){match}
                        }
                    };
                }

                object[] StringEnumFilter(string propertyName, Action<DocumentManagementService.LinkedPlanDtoQuery, string> propSetter)
                {
                    var match = new DocumentManagementService.LinkedPlanDtoQuery();
                    var noMatch = new DocumentManagementService.LinkedPlanDtoQuery();
                    propSetter(match, "the Abc thing");
                    propSetter(noMatch, "noMatch");
                    return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedPlanDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { "the Abc thing" } } },
                            Data = new List<DocumentManagementService.LinkedPlanDtoQuery>(){match, noMatch},
                            Expected = new List<DocumentManagementService.LinkedPlanDtoQuery>(){match}
                        }
                    };
                }
            }

            public static IEnumerable<object[]> SortLinkedData()
            {
                DateTime now = DateTime.Now;
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedPlanDTO.DisplayName).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedPlanDTO.DisplayName).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedPlanDTO.DisplayName).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedPlanDTO.DisplayName).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedPlanDTO.DisplayName).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedPlanDTO.DisplayName).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedPlanDTO.EquityHolderCode).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){EquityHolderCode = "A"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){EquityHolderCode = "C"}
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){EquityHolderCode = "A"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){EquityHolderCode = "C"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedPlanDTO.EquityHolderCode).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){EquityHolderCode = "A"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){EquityHolderCode = "C"}
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){EquityHolderCode = "C"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){EquityHolderCode = "A"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedPlanDTO.Status).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){Status =  EnvelopeStatus.Completed},
                        new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Invalid},
                        new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Invalid},
                        new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                        new DocumentManagementService.LinkedPlanDtoQuery(){Status =  EnvelopeStatus.Completed},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedPlanDTO.Status).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){Status =  EnvelopeStatus.Completed},
                        new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Invalid},
                        new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){Status =  EnvelopeStatus.Completed},
                        new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                        new DocumentManagementService.LinkedPlanDtoQuery(){Status = EnvelopeStatus.Invalid},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedPlanDTO.StatusDate).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now},
                        new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now.AddDays(-1)},
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now},
                        new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now.AddDays(1)},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedPlanDTO.StatusDate).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now},
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now},
                        new DocumentManagementService.LinkedPlanDtoQuery(){StatusDate = now.AddDays(-1)},
                    },
                };

                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedPlanDTO.GrantDate).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantDate = now},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantDate = now.AddDays(-1)},
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantDate = now},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantDate = now.AddDays(-1)},
                    }
                };
                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedPlanDTO.GrantDate).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantDate = now},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantDate = now.AddDays(-1)},
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantDate = now},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantDate = now.AddDays(1)},
                    }
                };

                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedPlanDTO.GrantNumber).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantNumber = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantNumber = "A"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantNumber = "C"}
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantNumber = "C"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantNumber = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantNumber = "A"},
                    }
                };
                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedPlanDTO.GrantNumber).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantNumber = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantNumber = "A"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantNumber = "C"}
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantNumber = "A"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantNumber = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantNumber = "C"},
                    }
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedPlanDTO.GrantType).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                            new DocumentManagementService.LinkedPlanDtoQuery(){GrantType = "B"},
                            new DocumentManagementService.LinkedPlanDtoQuery(){GrantType = "A"},
                            new DocumentManagementService.LinkedPlanDtoQuery(){GrantType = "C"}
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                            new DocumentManagementService.LinkedPlanDtoQuery(){GrantType = "C"},
                            new DocumentManagementService.LinkedPlanDtoQuery(){GrantType = "B"},
                            new DocumentManagementService.LinkedPlanDtoQuery(){GrantType = "A"},
                    }
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedPlanDTO.GrantType).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantType = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantType = "A"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantType = "C"}
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantType = "A"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantType = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){GrantType = "C"}
                    }
                };

                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedPlanDTO.PlanName).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){PlanName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){PlanName = "A"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){PlanName = "C"}
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){PlanName = "C"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){PlanName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){PlanName = "A"},
                    }
                };
                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedPlanDTO.PlanName).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){PlanName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){PlanName = "A"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){PlanName = "C"}
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){PlanName = "A"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){PlanName = "B"},
                        new DocumentManagementService.LinkedPlanDtoQuery(){PlanName = "C"},
                    }
                };

                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedPlanDTO.EnvelopeCode).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2},
                        new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 1},
                        new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 3},
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 1},
                        new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2},
                        new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 3},
                    }
                };
                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedPlanDTO.EnvelopeCode).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2},
                        new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 1},
                        new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 3},
                    },
                    new List<DocumentManagementService.LinkedPlanDtoQuery>()
                    {
                        new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 3},
                        new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 2},
                        new DocumentManagementService.LinkedPlanDtoQuery(){EnvelopeSequenceNumber = 1},
                    }
                };
            }

            public static IEnumerable<object[]> MapQueryToDTOData()
            {
                var awardEnumTranslator = new AwardEnumTranslator();
                foreach (AwardType at in Enum.GetValues(typeof(AwardType)).OfType<AwardType>().Where(t => _supportedAwardTypes.Contains(t)))
                {
                    yield return MapQueryToDTODataInternal(new DocumentManagementService.LinkedPlanDtoQuery()
                    {
                        EquityHolderCode = "the code",
                        FirstName = "the first name",
                        LastName = "the last name",
                        MiddleName = "the middle name",
                        Status = EnvelopeStatus.Completed,
                        StatusDate = DateTime.Now.AddDays(-10),
                        GrantDate = DateTime.Now.AddDays(-20),
                        GrantId = 4,
                        GrantNumber = "award number 1",
                        GrantType = awardEnumTranslator.TranslateAwardType(at),
                        PlanName = "the plan name",
                        GrantStatus = GrantStatus.Active,
                        EnvelopeSequenceNumber = 15,
                        PlanId = 20,
                        PlanSequenceNumber = 35
                    }, at);
                }

                foreach (GrantStatus gs in Enum.GetValues(typeof(GrantStatus)).OfType<GrantStatus>())
                {
                    yield return MapQueryToDTODataInternal(new DocumentManagementService.LinkedPlanDtoQuery()
                    {
                        EquityHolderCode = "the code",
                        FirstName = "the first name",
                        LastName = "the last name",
                        MiddleName = "the middle name",
                        Status = EnvelopeStatus.Completed,
                        StatusDate = DateTime.Now.AddDays(-10),
                        GrantDate = DateTime.Now.AddDays(-20),
                        GrantId = 4,
                        GrantNumber = "award number 1",
                        GrantType = awardEnumTranslator.TranslateAwardType(AwardType.ISO),
                        PlanName = "the plan name",
                        GrantStatus = gs,
                        EnvelopeSequenceNumber = null,
                        PlanId = 20,
                        PlanSequenceNumber = 35
                    }, AwardType.ISO);
                }

                object[] MapQueryToDTODataInternal(DocumentManagementService.LinkedPlanDtoQuery LinkedPlanDtoQuery, AwardType awardType)
                {
                    return new object[] {
                        new List<DocumentManagementService.LinkedPlanDtoQuery>(){ LinkedPlanDtoQuery },
                        new List<LinkedPlanDTO>()
                        {
                            new LinkedPlanDTO()
                            {
                                DisplayName = $"{LinkedPlanDtoQuery.LastName}, {LinkedPlanDtoQuery.FirstName} {LinkedPlanDtoQuery.MiddleName}",
                                EquityHolderCode  = LinkedPlanDtoQuery.EquityHolderCode,
                                FirstName = LinkedPlanDtoQuery.FirstName,
                                LastName = LinkedPlanDtoQuery.LastName,
                                MiddleName = LinkedPlanDtoQuery.MiddleName,
                                Status =  LinkedPlanDtoQuery.Status.ToString(),
                                StatusDate = LinkedPlanDtoQuery.StatusDate,
                                GrantDate = LinkedPlanDtoQuery.GrantDate,
                                GrantType = awardType.ToString(),
                                GrantNumber = LinkedPlanDtoQuery.GrantNumber,
                                PlanName = LinkedPlanDtoQuery.PlanName,
                                GrantId = LinkedPlanDtoQuery.GrantId,
                                GrantStatus = LinkedPlanDtoQuery.GrantStatus.ToString(),
                                EnvelopeCode =LinkedPlanDtoQuery.EnvelopeSequenceNumber.HasValue ? $"ENV-{LinkedPlanDtoQuery.EnvelopeSequenceNumber}": null,
                                PlanId = LinkedPlanDtoQuery.PlanId,
                                SequenceNumber = LinkedPlanDtoQuery.PlanSequenceNumber
                            }
                        }
                    };
                }
            }

            [Theory]
            [MemberData(nameof(ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            public void Should_ValidateEquityHolderRecipients(EquityHolderRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<EquityHolderRecipientQuery, bool>> eqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, bool>>>(e => eqhSelector = e),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedPlanDtoQuery>, IQueryable<DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedPlanDTO> pageData, int totalCount) = uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                eqhSelector.Compile()(recipientQuery).Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            public void Should_ValidateCompanyContactEquityHolderRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, bool>> ccEqhSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, bool>>>(e => ccEqhSelector = e),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedPlanDtoQuery>, IQueryable<DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedPlanDTO> pageData, int totalCount) = uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ccEqhSelector.Compile()(recipientQuery).Should().Be(expected);
            }

            [Theory]
            [MemberData(nameof(ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            public void Should_ValidateCompanyContactInfoRecipients(CompanyContactRecipientQuery recipientQuery, bool expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<CompanyContactRecipientQuery, bool>> ciSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Do<Expression<Func<CompanyContactRecipientQuery, bool>>>(e => ciSelector = e),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedPlanDtoQuery>, IQueryable<DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));

                // Close approximation of PLSQL's regex matching
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => Regex.IsMatch(phone, ConstantProvider.SimplePhoneRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => Regex.IsMatch(email, ConstantProvider.SimpleEmailRegexPattern));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedPlanDTO> pageData, int totalCount) = uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                ciSelector.Compile()(recipientQuery).Should().Be(expected);
            }

            [Fact]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_FilterToInvalidRecipients()
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;
                var eqhData = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "the eqh email",
                        HomeCellPhone = "the eqh phone"
                    }
                };
                var ccEqhData = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.SmsTwoFactor,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        EquityHolderQuery = new EquityHolderQuery()
                        {
                            Email = "the cc eqh email",
                            HomeCellPhone = "the cc eqh phone"
                        }
                    }
                };
                var ciData = new CompanyContactRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    CompanyContactQuery = new CompanyContactQuery()
                    {
                        CompanyContactInfoQuery = new CompanyContactInfoQuery()
                        {
                            EmailAddress = "the ci email",
                            CellPhone = "the ci phone"
                        }
                    }
                };

                Func<IQueryable<bool>, IQueryable<bool>> filterFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Do<Func<IQueryable<bool>, IQueryable<bool>>>(f => filterFunc = f))
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                filterFunc(new List<bool>() { false, true, true, false }.AsQueryable()).Should().BeEquivalentTo(new List<bool>() { false, false }.AsQueryable());
            }

            [Theory]
            [MemberData(nameof(SelectLinkedGrantData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SelectLinkedData(PackageType packageType,
                DateTime? effectiveDate,
                bool invalidStaticRecipients,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                string grantStatus,
                decimal shareBalance,
                DateTimeOffset? envelopeStatusDateTime,
                EnvelopeStatus expectedStatus,
                DateTimeOffset? expectedStatusDateTime,
                GrantStatus expectedGrantStatus)
            {

                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;
                DateTime now = DateTime.Now;

                Expression<Func<LinkedPlanRecipientQuery, DocumentManagementService.LinkedPlanDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = packageType,
                        EffectiveDate = effectiveDate,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(invalidStaticRecipients ? new List<bool>() { false } : new List<bool>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Do<Expression<Func<LinkedPlanRecipientQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(e => selector = e),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedPlanDtoQuery>, IQueryable<DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => phoneValid);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => emailValid);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedPlanDTO> pageData, int totalCount) = uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                var soData = new LinkedPlanRecipientQuery()
                {
                    AuthType = linkedAuth,
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EnvelopeStatus = envelopeStatus,
                    EnvelopeStatusLastModDateTime = envelopeStatusDateTime,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Department = "the dep",
                        Email = "the email",
                        EquityHolderCode = "the code",
                        EquityHolderStatus = "the status",
                        ExperienceGroup = "the group",
                        FirstName = "the firstName",
                        HireDate = now.AddYears(-1),
                        HomeCellPhone = "the phone",
                        Id = 5,
                        JobTitle = "the job",
                        LastName = "the lastName",
                        MiddleName = "the middleName",
                        RelationshipToCompany = "the relationship",
                        Subsidiary = "the sub",
                        TerminationDate = now.AddYears(1)
                    },
                    LinkType = RecipientLinkType.StockOption,
                    PackageRecipientId = 1,
                    RecipientIndex = 1,
                    RecipientRole = recipientRole,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = 1,
                    AwardQuery = new AwardQuery()
                    {
                        AwardDate = now.AddMonths(-5),
                        AwardNumber = "award number",
                        AwardType = RecipientLinkType.StockOption.ToString(),
                        GrantPackageCode = "grant pkg code",
                        Id = 54,
                        PlanName = "plan name",
                        GrantStatus = grantStatus,
                        ShareBalance = shareBalance
                    },
                    PackageRecipientLinkId = 10,
                    PlanQuery = new PlanQuery()
                    {
                        EffectiveDate = now.AddYears(-10),
                        Id = 46,
                        PlanName = "the plan name",
                        SecurityName = "the security name",
                        SequenceNumber = 908
                    }
                };
                var rsData = new LinkedPlanRecipientQuery()
                {
                    AuthType = linkedAuth,
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EnvelopeStatus = envelopeStatus,
                    EnvelopeStatusLastModDateTime = envelopeStatusDateTime,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Department = "the dep",
                        Email = "the email",
                        EquityHolderCode = "the code",
                        EquityHolderStatus = "the status",
                        ExperienceGroup = "the group",
                        FirstName = "the firstName",
                        HireDate = now.AddYears(-1),
                        HomeCellPhone = "the phone",
                        Id = 5,
                        JobTitle = "the job",
                        LastName = "the lastName",
                        MiddleName = "the middleName",
                        RelationshipToCompany = "the relationship",
                        Subsidiary = "the sub",
                        TerminationDate = now.AddYears(1)
                    },
                    LinkType = RecipientLinkType.RsAward,
                    PackageRecipientId = 1,
                    RecipientIndex = 1,
                    RecipientRole = recipientRole,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = 1,
                    AwardQuery = new AwardQuery()
                    {
                        AwardDate = now.AddMonths(-5),
                        AwardNumber = "award number",
                        AwardType = RecipientLinkType.RsAward.ToString(),
                        GrantPackageCode = "grant pkg code",
                        Id = 54,
                        PlanName = "plan name",
                        GrantStatus = grantStatus,
                        ShareBalance = shareBalance
                    },
                    PackageRecipientLinkId = 10,
                    PlanQuery = new PlanQuery()
                    {
                        EffectiveDate = now.AddYears(-10),
                        Id = 46,
                        PlanName = "the plan name",
                        SecurityName = "the security name",
                        SequenceNumber = 908
                    }
                };

                var soExpected = new DocumentManagementService.LinkedPlanDtoQuery()
                {
                    EquityHolderCode = soData.EquityHolder.EquityHolderCode,
                    FirstName = soData.EquityHolder.FirstName,
                    LastName = soData.EquityHolder.LastName,
                    MiddleName = soData.EquityHolder.MiddleName,
                    Status = expectedStatus,
                    StatusDate = expectedStatusDateTime,
                    GrantDate = soData.AwardQuery.AwardDate,
                    GrantId = soData.AwardQuery.Id,
                    GrantNumber = soData.AwardQuery.AwardNumber,
                    GrantType = soData.AwardQuery.AwardType,
                    PlanName = soData.AwardQuery.PlanName,
                    GrantStatus = expectedGrantStatus,
                    PlanId = soData.PlanQuery.Id,
                    PlanSequenceNumber = soData.PlanQuery.SequenceNumber
                };
                var rsExpected = new DocumentManagementService.LinkedPlanDtoQuery()
                {
                    EquityHolderCode = rsData.EquityHolder.EquityHolderCode,
                    FirstName = rsData.EquityHolder.FirstName,
                    LastName = rsData.EquityHolder.LastName,
                    MiddleName = rsData.EquityHolder.MiddleName,
                    Status = expectedStatus,
                    StatusDate = expectedStatusDateTime,
                    GrantDate = rsData.AwardQuery.AwardDate,
                    GrantId = rsData.AwardQuery.Id,
                    GrantNumber = rsData.AwardQuery.AwardNumber,
                    GrantType = rsData.AwardQuery.AwardType,
                    PlanName = rsData.AwardQuery.PlanName,
                    GrantStatus = expectedGrantStatus,
                    PlanId = rsData.PlanQuery.Id,
                    PlanSequenceNumber = rsData.PlanQuery.SequenceNumber
                };
                selector.Compile()(soData).Should().BeEquivalentTo(soExpected);
                selector.Compile()(rsData).Should().BeEquivalentTo(rsExpected);
            }

            [Theory]
            [MemberData(nameof(FilterLinkedData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_FilterLinkedData(FilterData<DocumentManagementService.LinkedPlanDtoQuery> filterData)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                SortDTO sortDto = null;

                Func<IQueryable<DocumentManagementService.LinkedPlanDtoQuery>, IQueryable<DocumentManagementService.LinkedPlanDtoQuery>> filterFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<DocumentManagementService.LinkedPlanDtoQuery>, IQueryable<DocumentManagementService.LinkedPlanDtoQuery>>>(f => filterFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));

                // Breaking UUT responsibilities here because of complexity in mapping. Want to ensure this works without mocking.
                IAwardEnumTranslator awardEnumTranslator = new AwardEnumTranslator();

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, awardEnumTranslator: awardEnumTranslator, persistenceHelper: persistenceHelper);
                (List<LinkedPlanDTO> pageData, int totalCount) = uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filterData.Filter, sortDto);

                // Assert
                filterFunc(filterData.Data.AsQueryable()).Should().BeEquivalentTo(filterData.Expected.AsQueryable());
            }

            [Theory]
            [MemberData(nameof(SortLinkedData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SortLinkedData(
                SortDTO sortDTO,
                List<DocumentManagementService.LinkedPlanDtoQuery> data,
                List<DocumentManagementService.LinkedPlanDtoQuery> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;

                Func<IQueryable<DocumentManagementService.LinkedPlanDtoQuery>, IQueryable<DocumentManagementService.LinkedPlanDtoQuery>> filterAndSortFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<DocumentManagementService.LinkedPlanDtoQuery>, IQueryable<DocumentManagementService.LinkedPlanDtoQuery>>>(f => filterAndSortFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedPlanDtoQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, persistenceHelper: persistenceHelper);
                (List<LinkedPlanDTO> pageData, int totalCount) = uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDTO);

                // Assert
                var ordered = filterAndSortFunc(data.AsQueryable()).ToList();
                foreach ((DocumentManagementService.LinkedPlanDtoQuery o, DocumentManagementService.LinkedPlanDtoQuery e) in ordered.Zip(expected, (o, e) => (o, e)))
                {
                    o.Should().BeEquivalentTo(e);
                }
            }

            [Theory]
            [MemberData(nameof(MapQueryToDTOData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedPlanDtoQuery> data,
                List<LinkedPlanDTO> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery() { CompanyId = companyId, Id = packageId });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1,
                    Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Expression<Func<CompanyContactRecipientQuery, bool>>>(),
                    Arg.Any<Func<IQueryable<bool>, IQueryable<bool>>>())
                    .Returns(new List<bool>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientQuery, DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedPlanDtoQuery>, IQueryable<DocumentManagementService.LinkedPlanDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((data.Count, data));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();

                IAwardEnumTranslator wardEnumTranslator = new AwardEnumTranslator();
                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository,
                    awardEnumTranslator: wardEnumTranslator,
                    persistenceHelper: persistenceHelper);
                (List<LinkedPlanDTO> pageData, int totalCount) = uut.GetLinkedPlanEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                pageData.Should().BeEquivalentTo(expected);
            }
        }

        public class ReleasePlanEnvelopes
        {
            public static IEnumerable<object[]> FilterReleaseLinkedRecipientData()
            {
                DateTime now = DateTime.Now;
                return GetDataCollection().Select(d => new object[] { d.Item1, d.Item2, d.Item3 });

                IEnumerable<(List<LinkedPlanDTO>, List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>)> GetDataCollection()
                {
                    yield return GetData(
                        new List<(int id, AwardType awardType)>() { (1, AwardType.ISO) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.ISO, null) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.ISO, null) });

                    yield return GetData(
                        new List<(int id, AwardType awardType)>() { (1, AwardType.RSA) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.RSA, null) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.RSA, null) });

                    yield return GetData(
                        new List<(int id, AwardType awardType)>() { (1, AwardType.ISO) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.ISO, null), (1, AwardType.RSA, null) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.ISO, null) });

                    yield return GetData(
                        new List<(int id, AwardType awardType)>() { (1, AwardType.RSA) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.ISO, null), (1, AwardType.RSA, null) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.RSA, null) });

                    yield return GetData(
                        new List<(int id, AwardType awardType)>() { (1, AwardType.ISO) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.ISO, EnvelopeStatus.Voided), (1, AwardType.ISO, null) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.ISO, null) });

                    yield return GetData(
                        new List<(int id, AwardType awardType)>() { (1, AwardType.RSA) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.RSA, null), (1, AwardType.RSA, EnvelopeStatus.Voided) },
                        new List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)>() { (1, AwardType.RSA, null) });
                }

                (List<LinkedPlanDTO>, List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>)
                    GetData(List<(int id, AwardType grantType)> dtos,
                        List<(int id, AwardType grantType, EnvelopeStatus? envelopeStatus)> data,
                        List<(int id, AwardType grantType, EnvelopeStatus? envelopeStatus)> expectedResults)
                {
                    return (
                        dtos.Select(dto => new LinkedPlanDTO()
                        {
                            GrantDate = now.AddDays(-1),
                            GrantId = dto.id,
                            GrantNumber = "awd num",
                            GrantType = dto.grantType.ToString(),
                            DisplayName = "display name",
                            EquityHolderCode = "eqh code",
                            FirstName = "first name",
                            LastName = "last name",
                            MiddleName = "middle name",
                            PlanName = "plan name",
                            Status = null,
                            StatusDate = null
                        }).ToList(),
                        data.Select(d => new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                        {
                            AuthType = RecipientAuth.Portal,
                            AwardId = d.id,
                            AwardType = d.grantType.ToString(),
                            CellPhone = "phone",
                            Email = "email",
                            EnvelopeStatus = d.envelopeStatus,
                            FirstName = "first name",
                            IsValid = true,
                            LastName = "last name",
                            LinkType = RecipientLinkType.StockOption,
                            PackageRecipientId = 9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Signer,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }).ToList(),
                        expectedResults.Select(er => new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                        {
                            AuthType = RecipientAuth.Portal,
                            AwardId = er.id,
                            AwardType = er.grantType.ToString(),
                            CellPhone = "phone",
                            Email = "email",
                            EnvelopeStatus = er.envelopeStatus,
                            FirstName = "first name",
                            IsValid = true,
                            LastName = "last name",
                            LinkType = RecipientLinkType.StockOption,
                            PackageRecipientId = 9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Signer,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }).ToList());
                }
            }

            [Theory]
            [InlineData(RecipientAuth.EmailTwoFactor, RecipientRole.Approver, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.SmsTwoFactor, RecipientRole.CarbonCopy, RecipientType.EquityHolder)]
            [InlineData(RecipientAuth.Portal, RecipientRole.Reviewer, RecipientType.CompanyContact)]
            [InlineData(RecipientAuth.None, RecipientRole.Signer, RecipientType.EquityHolder)]
            [Trait("TestCategory", "UnitTest")]
            public async Task ShouldNot_ReleaseIfInvalidRecipients(RecipientAuth recipientAuth, RecipientRole recipientRole, RecipientType recipientType)
            {
                // Arrange
                int companyId = 5;
                int packageId = 6;
                int userId = 8;
                int roleId = 10;

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimpleEmailRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimplePhoneRegexPattern));

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                    {
                        new DocumentManagementService.ReleasePackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            RecipientRole = recipientRole,
                            RecipientType = recipientType,
                            Email = "email",
                            Cell = "phone",
                            FistName = "first",
                            LastName = "last",
                            RecipientIndex = 1,
                            SignOrder = 1,
                            IsValid = false,
                        }
                    });

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, null);

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Theory]
            [MemberData(nameof(ValidateEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            public async Task Should_ValidateEquityHolderRecipient(EquityHolderRecipientQuery equityHolderRecipientQuery, bool expectation)
            {
                // Arrange
                int companyId = 5;
                int packageId = 6;
                int userId = 8;
                int roleId = 10;

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimpleEmailRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimplePhoneRegexPattern));

                Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, new List<LinkedPlanDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(equityHolderRecipientQuery).IsValid.Should().Be(expectation);
            }

            [Theory]
            [MemberData(nameof(ValidateCompanyContactEquityHolderRecipientsData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            public async Task Should_ValidateCompanyContactEquityHolderRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                // Arrange
                int companyId = 5;
                int packageId = 6;
                int userId = 8;
                int roleId = 10;

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimpleEmailRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimplePhoneRegexPattern));

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, new List<LinkedPlanDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(companyContactRecipientQuery).IsValid.Should().Be(expectation);
            }

            [Theory]
            [MemberData(nameof(ValidateCompanyContactInfoRecipientsData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            public async Task Should_ValidateCompanyContactInfoRecipient(CompanyContactRecipientQuery companyContactRecipientQuery, bool expectation)
            {
                // Arrange
                int companyId = 5;
                int packageId = 6;
                int userId = 8;
                int roleId = 10;

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimpleEmailRegexPattern));
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(s => Regex.IsMatch(s, ConstantProvider.SimplePhoneRegexPattern));

                Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Do<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(e => selector = e),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper);
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, new List<LinkedPlanDTO>());

                // Assert
                selector.Should().NotBeNull();
                selector.Compile()(companyContactRecipientQuery).IsValid.Should().Be(expectation);
            }

            [Theory]
            [MemberData(nameof(SelectReleaseLinkedRecipientData), MemberType = typeof(DocumentManagementServiceTests))]
            [Trait("TestCategory", "UnitTest")]
            internal async Task Should_SelectLinkedData(PackageType packageType,
                DateTime? effectiveDate,
                bool phoneValid,
                bool emailValid,
                RecipientAuth linkedAuth,
                EnvelopeStatus? envelopeStatus,
                RecipientAuth? defaultAuth,
                RecipientRole recipientRole,
                DateTimeOffset? envelopeStatusDateTime,
                bool expectedValid)
            {

                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                DateTime now = DateTime.Now;
                var dto = new LinkedPlanDTO()
                {
                    GrantDate = null,
                    GrantId = 1,
                    GrantNumber = null,
                    GrantType = AwardType.ISO.ToString(),
                    DisplayName = null,
                    EquityHolderCode = null,
                    FirstName = null,
                    LastName = null,
                    MiddleName = null,
                    PlanName = null,
                    Status = null,
                    StatusDate = null
                };

                Expression<Func<LinkedPlanRecipientQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = packageType,
                        EffectiveDate = effectiveDate,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Do<Expression<Func<LinkedPlanRecipientQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(e => selector = e),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()));

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => phoneValid);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => emailValid);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator);
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, new List<LinkedPlanDTO>() { dto });

                // Assert
                var soData = new LinkedPlanRecipientQuery()
                {
                    AuthType = linkedAuth,
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EnvelopeStatus = envelopeStatus,
                    EnvelopeStatusLastModDateTime = envelopeStatusDateTime,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Department = "the dep",
                        Email = "the email",
                        EquityHolderCode = "the code",
                        EquityHolderStatus = "the status",
                        ExperienceGroup = "the group",
                        FirstName = "the firstName",
                        HireDate = now.AddYears(-1),
                        HomeCellPhone = "the phone",
                        Id = 5,
                        JobTitle = "the job",
                        LastName = "the lastName",
                        MiddleName = "the middleName",
                        RelationshipToCompany = "the relationship",
                        Subsidiary = "the sub",
                        TerminationDate = now.AddYears(1)
                    },
                    LinkType = RecipientLinkType.StockOption,
                    PackageRecipientId = 1,
                    RecipientIndex = 1,
                    RecipientRole = recipientRole,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = 1,
                    AwardQuery = new AwardQuery()
                    {
                        AwardDate = now.AddMonths(-5),
                        AwardNumber = "award number",
                        AwardType = RecipientLinkType.StockOption.ToString(),
                        GrantPackageCode = "grant pkg code",
                        Id = 54,
                        PlanName = "plan name"
                    }
                };
                var rsData = new LinkedPlanRecipientQuery()
                {
                    AuthType = linkedAuth,
                    CompanyContactQuery = defaultAuth.HasValue ? new CompanyContactQuery() { RecipientAuth = defaultAuth.Value } : null,
                    EnvelopeStatus = envelopeStatus,
                    EnvelopeStatusLastModDateTime = envelopeStatusDateTime,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Department = "the dep",
                        Email = "the email",
                        EquityHolderCode = "the code",
                        EquityHolderStatus = "the status",
                        ExperienceGroup = "the group",
                        FirstName = "the firstName",
                        HireDate = now.AddYears(-1),
                        HomeCellPhone = "the phone",
                        Id = 5,
                        JobTitle = "the job",
                        LastName = "the lastName",
                        MiddleName = "the middleName",
                        RelationshipToCompany = "the relationship",
                        Subsidiary = "the sub",
                        TerminationDate = now.AddYears(1)
                    },
                    LinkType = RecipientLinkType.RsAward,
                    PackageRecipientId = 1,
                    RecipientIndex = 1,
                    RecipientRole = recipientRole,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = 1,
                    AwardQuery = new AwardQuery()
                    {
                        AwardDate = now.AddMonths(-5),
                        AwardNumber = "award number",
                        AwardType = RecipientLinkType.RsAward.ToString(),
                        GrantPackageCode = "grant pkg code",
                        Id = 54,
                        PlanName = "plan name"
                    }
                };

                var soExpected = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    AuthType = soData.AuthType,
                    AwardId = soData.AwardQuery.Id,
                    AwardType = soData.AwardQuery.AwardType,
                    CellPhone = soData.EquityHolder.HomeCellPhone,
                    Email = soData.EquityHolder.Email,
                    EnvelopeStatus = soData.EnvelopeStatus,
                    FirstName = soData.EquityHolder.FirstName,
                    IsValid = expectedValid,
                    LastName = soData.EquityHolder.LastName,
                    LinkType = soData.LinkType,
                    PackageRecipientId = soData.PackageRecipientId,
                    RecipientIndex = soData.RecipientIndex,
                    RecipientRole = soData.RecipientRole,
                    RecipientType = soData.RecipientType,
                    SignOrder = soData.SignOrder
                };
                var rsExpected = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    AuthType = rsData.AuthType,
                    AwardId = rsData.AwardQuery.Id,
                    AwardType = rsData.AwardQuery.AwardType,
                    CellPhone = rsData.EquityHolder.HomeCellPhone,
                    Email = rsData.EquityHolder.Email,
                    EnvelopeStatus = rsData.EnvelopeStatus,
                    FirstName = rsData.EquityHolder.FirstName,
                    IsValid = expectedValid,
                    LastName = rsData.EquityHolder.LastName,
                    LinkType = rsData.LinkType,
                    PackageRecipientId = rsData.PackageRecipientId,
                    RecipientIndex = rsData.RecipientIndex,
                    RecipientRole = rsData.RecipientRole,
                    RecipientType = rsData.RecipientType,
                    SignOrder = rsData.SignOrder
                };
                selector.Compile()(soData).Should().BeEquivalentTo(soExpected);
                selector.Compile()(rsData).Should().BeEquivalentTo(rsExpected);
            }

            [Theory]
            [MemberData(nameof(FilterReleaseLinkedRecipientData))]
            [Trait("TestCategory", "UnitTest")]
            internal async Task Should_FilterLinkedData(List<LinkedPlanDTO> dtos,
                List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery> data,
                List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery> expected)
            {

                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());

                var filters = new List<Func<IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>();

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Do<Func<IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(f => filters.Add(f)),
                    1,
                    1)
                    .Returns((0, data));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease());

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(new List<BusinessLogic.Documents.Document>());

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                    .Returns(saveResult);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator);
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, dtos);

                // Assert
                expected.Zip(filters, (e, f) => (e, f))
                    .ToList()
                    .ForEach(e => e.f(data.AsQueryable()).Should()
                        .ContainSingle()
                        .Which
                        .Should()
                        .BeEquivalentTo(e.e));
            }

            [Fact]
            [Trait("TestCategory", "UnitTest")]
            internal async Task ShouldNot_ReleaseIfNoMatch()
            {

                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease());

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(new List<BusinessLogic.Documents.Document>());

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                    .Returns(saveResult);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator);
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, new List<LinkedPlanDTO>() { new LinkedPlanDTO()
                {GrantType = AwardType.ISO.ToString() } });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Theory]
            [InlineData(EnvelopeStatus.Completed)]
            [InlineData(EnvelopeStatus.Declined)]
            [InlineData(EnvelopeStatus.Error)]
            [InlineData(EnvelopeStatus.Processing)]
            [InlineData(EnvelopeStatus.Released)]
            [InlineData(EnvelopeStatus.Voided)]
            [InlineData(EnvelopeStatus.WaitingForOthers)]
            [Trait("TestCategory", "UnitTest")]
            internal async Task ShouldNot_ReleaseIfAlreadyReleased(EnvelopeStatus envelopeStatus)
            {

                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            AwardType = AwardType.ISO.ToString(),
                            AwardId = 1,
                            CellPhone = "1234567890",
                            Email = "email@email.com",
                            EnvelopeStatus = envelopeStatus,
                            FirstName = "first",
                            IsValid = true,
                            LastName = "last",
                            LinkType = new Random().Next(0, 100)% 2 == 0 ? RecipientLinkType.StockOption : RecipientLinkType.RsAward,
                            PackageRecipientId =9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }
                    }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease());

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(new List<BusinessLogic.Documents.Document>());

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                    .Returns(saveResult);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator);
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, new List<LinkedPlanDTO>() { new LinkedPlanDTO()
                {GrantType = AwardType.ISO.ToString() } });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Theory]
            [InlineData(RecipientLinkType.StockOption)]
            [InlineData(RecipientLinkType.RsAward)]
            [Trait("TestCategory", "UnitTest")]
            internal async Task ShouldNot_ReleaseIfInvalid(RecipientLinkType recipientLinkType)
            {

                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(new List<DocumentManagementService.ReleasePackageRecipientQuery>());

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            AwardType = AwardType.ISO.ToString(),
                            AwardId = 1,
                            CellPhone = "1234567890",
                            Email = "email@email.com",
                            EnvelopeStatus = EnvelopeStatus.Pending,
                            FirstName = "first",
                            IsValid = true,
                            LastName = "last",
                            LinkType = recipientLinkType,
                            PackageRecipientId =9,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Approver,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = 1
                        }
                    }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease());

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(new List<BusinessLogic.Documents.Document>());

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                    .Returns(saveResult);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator);
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, new List<LinkedPlanDTO>() { new LinkedPlanDTO()
                {GrantType = AwardType.ISO.ToString() } });

                // Assert
                result.Successful.Should().BeFalse();
            }

            [Fact]
            [Trait("TestCategory", "UnitTest")]
            internal async Task Should_MergeDocuments()
            {
                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                int awardId = 5;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());
                saveResult.Successful.Returns(true);
                var packageRecipients = new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                {
                    // Reverse order to ensure that recipient 1 tags are generated correctly
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 2,
                        IsValid = true
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 1,
                        IsValid = true
                    },
                };
                var wordDoc = new EM.BusinessLogic.Documents.Document() { DocumentIndex = 1, UseMergeTags = true, FileName = "file.docx" };
                var htmlDoc = new EM.BusinessLogic.Documents.Document() { DocumentIndex = 2, UseMergeTags = true, FileName = "file.html" };
                var pdfDoc = new EM.BusinessLogic.Documents.Document() { DocumentIndex = 3, UseMergeTags = false, FileName = "file.pdf" };
                var tagReplacements = new Dictionary<string, string>()
                {
                    {"SIGNATURE_1", "TagSignature2" },
                    {"SIGNATURE_DATE_1", "TagDateSigned2" },
                    {"SIGNATURE_INITIAL_1", "TagSignerInitials2" },
                    {"SIGNATURE_NAME_1", "TagSignerName2" },

                    {"SIGNATURE_2", "TagSignature1" },
                    {"SIGNATURE_DATE_2", "TagDateSigned1" },
                    {"SIGNATURE_INITIAL_2", "TagSignerInitials1" },
                    {"SIGNATURE_NAME_2", "TagSignerName1" },

                    {"SIGNATURE", "TagSignature2" },
                    {"SIGNATURE_DATE", "TagDateSigned2" },
                };
                var documents = new List<BusinessLogic.Documents.Document>() { wordDoc, htmlDoc, pdfDoc };

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(packageRecipients);

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    1,
                    1)
                    .Returns((0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>()
                    {
                        new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                        {
                            IsValid = true,
                            EnvelopeStatus = null,
                            LinkType = RecipientLinkType.StockOption,
                            AwardId = awardId
                        }
                    }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(new PackageRelease());

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(documents);

                int c = 1;
                foreach (DocumentManagementService.ReleasePackageRecipientQuery recipient in packageRecipients)
                {
                    var tag = Substitute.For<ITag>();
                    tag.RecipientIndex.Returns(recipient.RecipientIndex);
                    tag.TagSignature.Returns("TagSignature" + c);
                    tag.TagDateSigned.Returns("TagDateSigned" + c);
                    tag.TagSignerInitials.Returns("TagSignerInitials" + c);
                    tag.TagSignerName.Returns("TagSignerName" + c);
                    ++c;

                    docMgmtEnvelopeService.GetRecipientTags(Arg.Is<ITagSpec>(ts => ts.RecipientIndex == recipient.RecipientIndex))
                        .Returns(tag);
                }

                // Expect returned docs to be updated
                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, wordDoc, RecipientLinkType.StockOption, awardId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])))
                    .Returns(wordDoc);
                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, htmlDoc, RecipientLinkType.StockOption, awardId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])))
                    .Returns(htmlDoc);

                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Any<Func<Task<List<decimal>>>>())
                    .Returns(saveResult);

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator,
                    docMgmtEnvelopeService: docMgmtEnvelopeService);
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId, new List<LinkedPlanDTO>() { new LinkedPlanDTO()
                {GrantType = AwardType.ISO.ToString(), GrantId = awardId } });

                // Assert

                documentManagementRepository.Received(1)
                    .GetMergedDocument(DocumentFormat.PDF, wordDoc, RecipientLinkType.StockOption, awardId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])));
                documentManagementRepository.Received(1)
                    .GetMergedDocument(DocumentFormat.PDF, htmlDoc, RecipientLinkType.StockOption, awardId, companyId,
                    Arg.Is<Dictionary<string, string>>(d => tagReplacements.Keys.All(k => d[k] == tagReplacements[k])));
                documentManagementRepository.Received(2)
                    .GetMergedDocument(Arg.Any<DocumentFormat>(),
                        Arg.Any<EM.BusinessLogic.Documents.Document>(),
                        Arg.Any<RecipientLinkType>(),
                        Arg.Any<int?>(),
                        Arg.Any<int>(),
                        Arg.Any<Dictionary<string, string>>());

                wordDoc.FileName.Should().Be("file.pdf");
                htmlDoc.FileName.Should().Be("file.pdf");
                pdfDoc.FileName.Should().Be("file.pdf");
            }

            [Fact]
            [Trait("TestCategory", "UnitTest")]
            internal async Task Should_PersistEnvelopeData()
            {
                // Arrange
                int companyId = 2;
                int userId = 9;
                int roleId = 20;
                int packageId = 3;
                int awardId = 5;
                DateTime now = DateTime.Now;

                ISaveResult saveResult = Substitute.For<ISaveResult>();
                saveResult.CreatedIds.Returns(new List<int>());
                saveResult.Errors.Returns(new List<string>());
                saveResult.Messages.Returns(new List<string>());
                saveResult.RecordsChanged.Returns(0);
                saveResult.Warnings.Returns(new List<string>());
                saveResult.Successful.Returns(true);
                var packageRecipients = new List<DocumentManagementService.ReleasePackageRecipientQuery>()
                {
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 1,
                        IsValid = true,
                        RecipientType = RecipientType.Dynamic
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 2,
                        IsValid = true,
                        RecipientType = RecipientType.CompanyContact
                    },
                    new DocumentManagementService.ReleasePackageRecipientQuery()
                    {
                        RecipientIndex = 3,
                        IsValid = true,
                        RecipientType = RecipientType.EquityHolder
                    },
                };
                var documents = new List<EM.BusinessLogic.Documents.Document>()
                {
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 1, FileName = "f1", ContentType = "docx", UseMergeTags = true, DocId = 24},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 3, FileName = "f2", ContentType = "html", UseMergeTags = true, DocId = 26},
                    new EM.BusinessLogic.Documents.Document(){DocumentIndex = 2, FileName = "f3", ContentType = "pdf", UseMergeTags = true, DocId = 28},
                };
                var release1 = new PackageRelease() { Id = 20 };
                var release2 = new PackageRelease() { Id = 21 };
                var user = new BusinessLogic.Users.User() { Id = userId, FirstName = "first", LastName = "the last" };
                var envelope1 = new Envelope() { Id = 200, PackageId = packageId, ReleaseId = release1.Id, Status = EnvelopeStatus.Processing, ExternalId = null, VendorUrl = null };
                var envelope2 = new Envelope() { Id = 201, PackageId = packageId, ReleaseId = release2.Id, Status = EnvelopeStatus.Processing, ExternalId = null, VendorUrl = null };
                var linkedRecipient1 = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    LinkType = RecipientLinkType.StockOption,
                    AwardId = awardId,
                    Email = "email1",
                    RecipientIndex = 1,
                    AwardType = AwardType.ISO.ToString(),
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2
                };
                var linkedRecipient2 = new DocumentManagementService.ReleaseLinkedAwardRecipientQuery()
                {
                    IsValid = true,
                    EnvelopeStatus = null,
                    LinkType = RecipientLinkType.RsAward,
                    AwardId = awardId,
                    Email = "email2",
                    RecipientIndex = 1,
                    AwardType = AwardType.RS.ToString(),
                    RecipientType = RecipientType.Dynamic,
                    AuthType = RecipientAuth.Portal,
                    CellPhone = "",
                    FirstName = "",
                    LastName = "",
                    PackageRecipientId = 21,
                    RecipientRole = RecipientRole.Signer,
                    SignOrder = 2
                };
                var envelopeRecipient1 = new EnvelopeRecipient() { Id = 300, Email = linkedRecipient1.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient2 = new EnvelopeRecipient() { Id = 301, RecipientIndex = 2 };
                var envelopeRecipient3 = new EnvelopeRecipient() { Id = 302, RecipientIndex = 3 };
                var envelopeRecipient4 = new EnvelopeRecipient() { Id = 303, Email = linkedRecipient2.Email, RecipientIndex = linkedRecipient1.RecipientIndex };
                var envelopeRecipient5 = new EnvelopeRecipient() { Id = 304, RecipientIndex = 2 };
                var envelopeRecipient6 = new EnvelopeRecipient() { Id = 305, RecipientIndex = 3 };
                int envelopeDocumentId = 156;
                var envelopeDocuments = new List<(BusinessLogic.Documents.Document, EnvelopeDocument)>();

                ISendEnvelopeResult sendEnvelopeResult1 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient1.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };
                ISendEnvelopeResult sendEnvelopeResult2 = new Certent.EM.DocumentManagement.Abstractions.Models.SendEnvelopeResult()
                {
                    Documents = documents.Select(d => new Certent.EM.DocumentManagement.Abstractions.Models.SendDocumentResult()
                    {
                        ExternalId = d.DocumentIndex + "ext",
                        Index = d.DocumentIndex
                    } as ISendDocumentResult).ToList(),
                    ExternalId = "external",
                    Recipients = packageRecipients.Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(pr => pr.RecipientIndex)
                        .Concat(new int[] { linkedRecipient2.RecipientIndex })
                        .Select(pr => new Certent.EM.DocumentManagement.Abstractions.Models.SendRecipientResult()
                        {
                            ExternalId = "ext" + pr,
                            Index = pr,
                            VendorUrl = "vend" + pr
                        } as ISendRecipientResult).ToList()
                };

                List<Func<Task<List<decimal>>>> transactions = new List<Func<Task<List<decimal>>>>();

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                IPersistenceHelper persistenceHelper = Substitute.For<IPersistenceHelper>();
                IAwardEnumTranslator awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
                IDocMgmtEnvelopeService docMgmtEnvelopeService = Substitute.For<IDocMgmtEnvelopeService>();
                IUserManagementRepository userManagementRepository = Substitute.For<IUserManagementRepository>();

                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature,
                        EffectiveDate = null,
                        CompanyId = companyId,
                        Id = packageId
                    });

                documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                       Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Expression<Func<CompanyContactRecipientQuery, DocumentManagementService.ReleasePackageRecipientQuery>>>(),
                       Arg.Any<Func<IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>, IQueryable<DocumentManagementService.ReleasePackageRecipientQuery>>>())
                    .ReturnsForAnyArgs(packageRecipients);

                documentManagementRepository.GetPackageLinkedPlanEnvelopes(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedPlanRecipientQuery, DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>, IQueryable<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>>>(),
                    1,
                    1)
                    .Returns(
                        (0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { linkedRecipient1 }),
                        (0, new List<DocumentManagementService.ReleaseLinkedAwardRecipientQuery>() { linkedRecipient2 }));

                documentManagementRepository.CreateRelease(companyId)
                    .Returns(release1, release2);

                documentManagementRepository.GetDocuments(companyId, packageId)
                    .Returns(documents);

                docMgmtEnvelopeService.GetRecipientTags(Arg.Any<ITagSpec>())
                    .Returns(ci =>
                    {
                        var spec = ci[0] as ITagSpec;
                        var tag = Substitute.For<ITag>();
                        tag.RecipientIndex.Returns(spec.RecipientIndex);

                        return tag;
                    });

                documentManagementRepository.GetMergedDocument(DocumentFormat.PDF,
                    Arg.Any<BusinessLogic.Documents.Document>(),
                    Arg.Any<RecipientLinkType>(),
                    Arg.Any<int?>(),
                    companyId,
                    Arg.Any<Dictionary<string, string>>())
                    .Returns(ci => ci[1]);

                persistenceHelper.CreateRegexSelector(ConstantProvider.SimplePhoneRegexPattern)
                    .Returns(phone => true);
                persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern)
                    .Returns(email => true);

                awardEnumTranslator.TranslateAwardType(Arg.Any<AwardType>())
                    .Returns(ci => ci[0].ToString());

                documentManagementRepository.SaveTransaction(Arg.Do<Func<Task<List<decimal>>>>(t => transactions.Add(t)))
                    .Returns(saveResult);

                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Processing),
                    userId)
                    .Returns(envelope1);
                documentManagementRepository.CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Processing),
                    userId)
                    .Returns(envelope2);

                userManagementRepository.GetUser(userId).Returns(user);

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.AwardId && er.RecipientLinkType == linkedRecipient1.LinkType && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient1);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient2);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient3);

                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.AwardId && er.RecipientLinkType == linkedRecipient2.LinkType && er.RecipientType == RecipientType.Dynamic))
                    .Returns(envelopeRecipient4);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact))
                    .Returns(envelopeRecipient5);
                documentManagementRepository.CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder))
                    .Returns(envelopeRecipient6);

                foreach (BusinessLogic.Documents.Document document in documents)
                {
                    var envDoc1 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope1.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 32000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };
                    var envDoc2 = new EnvelopeDocument()
                    {
                        DocumentIndex = document.DocumentIndex,
                        EnvelopeId = envelope2.Id,
                        ExternalId = null,
                        Id = ++envelopeDocumentId,
                        SignedDocId = 33000 + envelopeDocumentId,
                        DocId = (int)document.DocId.Value
                    };

                    envelopeDocuments.Add((document, envDoc1));
                    envelopeDocuments.Add((document, envDoc2));
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope1.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc1);
                    documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == document.DocumentIndex && ed.DocId == document.DocId), document)
                        .Returns(envDoc2);
                }

                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient1.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult1));
                docMgmtEnvelopeService.SendEnvelopeAsync(Arg.Is<IEnvelope>(e => e.Recipients.Any(r => r.Email == linkedRecipient2.Email)))
                    .Returns(Task.FromResult(sendEnvelopeResult2));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository,
                    persistenceHelper: persistenceHelper,
                    awardEnumTranslator: awardEnumTranslator,
                    docMgmtEnvelopeService: docMgmtEnvelopeService,
                    userManagementRepository: userManagementRepository);
                ISaveResult result = await uut.ReleasePlanEnvelopes(companyId, userId, roleId, packageId,
                    new List<LinkedPlanDTO>() {
                        new LinkedPlanDTO(){GrantType = linkedRecipient1.AwardType, GrantId = linkedRecipient1.AwardId },
                        new LinkedPlanDTO(){GrantType = linkedRecipient2.AwardType, GrantId = linkedRecipient2.AwardId },
                    });
                transactions.Select(async t => await t()).ToList();

                // Assert
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release1.Id && e.Status == EnvelopeStatus.Processing),
                    userId);
                documentManagementRepository.Received(1).CreateEnvelope(
                    packageId,
                    Arg.Is<Envelope>(e => e.ReleaseId == release2.Id && e.Status == EnvelopeStatus.Processing),
                    userId);
                documentManagementRepository.Received(2).CreateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>(), userId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Created &&
                        ee.IsValid == true),
                    userId, roleId);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelopeDoc.EnvelopeId,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);
                    documentManagementRepository.Received(1).CreateEnvelopeDocument(companyId, userId, envelope2.Id,
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex && ed.DocId == envelopeDoc.DocId), doc);

                    documentManagementRepository.Received(2).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Is<EnvelopeDocument>(ed => ed.DocumentIndex == envelopeDoc.DocumentIndex), Arg.Any<BusinessLogic.Documents.Document>());
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).CreateEnvelopeDocument(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(),
                        Arg.Any<EnvelopeDocument>(),
                        Arg.Any<BusinessLogic.Documents.Document>());

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient1.AwardId && er.RecipientLinkType == linkedRecipient1.LinkType && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope1.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == linkedRecipient2.AwardId && er.RecipientLinkType == linkedRecipient2.LinkType && er.RecipientType == RecipientType.Dynamic));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.CompanyContact));
                documentManagementRepository.Received(1).CreateEnvelopeRecipient(
                    envelope2.Id,
                    Arg.Is<EnvelopeRecipient>(er => er.EntityId == null && er.RecipientType == RecipientType.EquityHolder));

                documentManagementRepository.Received(6).CreateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());

                await docMgmtEnvelopeService.Received(2).SendEnvelopeAsync(Arg.Any<IEnvelope>());
                documentManagementRepository.Received(1).UpdateEnvelope(envelope1.Id, envelope1);
                envelope1.ExternalId.Should().Be(sendEnvelopeResult1.ExternalId);
                documentManagementRepository.Received(1).UpdateEnvelope(envelope2.Id, envelope2);
                envelope2.ExternalId.Should().Be(sendEnvelopeResult2.ExternalId);
                documentManagementRepository.Received(2).UpdateEnvelope(Arg.Any<int>(), Arg.Any<Envelope>());

                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient1.Id, envelopeRecipient1);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient2.Id, envelopeRecipient2);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient3.Id, envelopeRecipient3);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient4.Id, envelopeRecipient4);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient5.Id, envelopeRecipient5);
                documentManagementRepository.Received(1).UpdateEnvelopeRecipient(envelopeRecipient6.Id, envelopeRecipient6);
                documentManagementRepository.Received(6).UpdateEnvelopeRecipient(Arg.Any<int>(), Arg.Any<EnvelopeRecipient>());
                envelopeRecipient1.ExternalId.Should().Be("ext" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.ExternalId.Should().Be("ext" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.ExternalId.Should().Be("ext" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.ExternalId.Should().Be("ext" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.ExternalId.Should().Be("ext" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.ExternalId.Should().Be("ext" + envelopeRecipient6.RecipientIndex);

                envelopeRecipient1.VendorUrl.Should().Be("vend" + envelopeRecipient1.RecipientIndex);
                envelopeRecipient2.VendorUrl.Should().Be("vend" + envelopeRecipient2.RecipientIndex);
                envelopeRecipient3.VendorUrl.Should().Be("vend" + envelopeRecipient3.RecipientIndex);
                envelopeRecipient4.VendorUrl.Should().Be("vend" + envelopeRecipient4.RecipientIndex);
                envelopeRecipient5.VendorUrl.Should().Be("vend" + envelopeRecipient5.RecipientIndex);
                envelopeRecipient6.VendorUrl.Should().Be("vend" + envelopeRecipient6.RecipientIndex);

                foreach ((BusinessLogic.Documents.Document doc, EnvelopeDocument envelopeDoc) in envelopeDocuments)
                {
                    documentManagementRepository.Received(1).UpdateEnvelopeDocument(envelopeDoc.Id, envelopeDoc, companyId);
                    envelopeDoc.ExternalId.Should().Be(envelopeDoc.DocumentIndex + "ext");
                }
                // X documents created for each linked recipient.
                documentManagementRepository.Received(envelopeDocuments.Count).UpdateEnvelopeDocument(Arg.Any<int>(), Arg.Any<EnvelopeDocument>(), companyId);

                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope1.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
                documentManagementRepository.Received(1).AddNewEnvelopeEvent(
                    Arg.Is<EnvelopeEvent>(ee => ee.CompanyId == companyId &&
                        ee.EnvelopeId == envelope2.Id &&
                        ee.EnvelopeRecipientId == null &&
                        ee.EventType == EnvelopeEventType.Released &&
                        ee.IsValid == true),
                    userId, roleId);
            }
        }

        private static DocumentManagementService CreateUUT(
            IDocumentManagementRepository documentManagementRepository = null,
            IDistributionPackageCreateValidator distributionCreateValidator = null,
            IDistributionPackageUpdateValidator distributionUpdateValidator = null,
            IEnvelopeEventValidator envelopeEventValidator = null,
            IExerciseAcceptancePackageCreateValidator exerciseAcceptanceCreateValidator = null,
            IExerciseAcceptancePackageUpdateValidator exerciseAcceptanceUpdateValidator = null,
            IGrantAcceptancePackageCreateValidator grantAcceptanceCreateValidator = null,
            IGrantAcceptancePackageUpdateValidator grantAcceptanceUpdateValidator = null,
            ISecurityCertificatePackageCreateValidator securityCertificatePackageCreateValidator = null,
            ISecurityCertificatePackageUpdateValidator securityCertificatePackageUpdateValidator = null,
            IPackageDeleteValidator packageDeleteValidator = null,
            ISeedCapitalAcceptancePackageCreateValidator seedCapitalAcceptanceCreateValidator = null,
            ISignaturePackageCreateValidator signatureCreateValidator = null,
            ISignaturePackageUpdateValidator signatureUpdateValidator = null,
            IEquityHolderEnumTranslator equityHolderEnumTranslator = null,
            IAwardEnumTranslator awardEnumTranslator = null,
            IUserManagementRepository userManagementRepository = null,
            IDocMgmtEnvelopeService docMgmtEnvelopeService = null,
            IPersistenceHelper persistenceHelper = null)
        {
            return new DocumentManagementService(
                documentManagementRepository,
                distributionCreateValidator,
                distributionUpdateValidator,
                envelopeEventValidator,
                exerciseAcceptanceCreateValidator,
                exerciseAcceptanceUpdateValidator,
                grantAcceptanceCreateValidator,
                grantAcceptanceUpdateValidator,
                securityCertificatePackageCreateValidator,
                securityCertificatePackageUpdateValidator,
                packageDeleteValidator,
                seedCapitalAcceptanceCreateValidator,
                signatureCreateValidator,
                signatureUpdateValidator,
                equityHolderEnumTranslator,
                awardEnumTranslator,
                userManagementRepository,
                docMgmtEnvelopeService,
                persistenceHelper);
        }

        private static object[] GetDistributionDataSelector(DistributionPackageQuery packageQuery)
        {
            PackageStatus packageStatus;
            if (packageQuery.EffectiveDate.HasValue)
            {
                packageStatus = packageQuery.EffectiveDate >= DateTime.Now ? PackageStatus.PendingRelease : PackageStatus.Released;
            }
            else
            {
                packageStatus = packageQuery.TotalEnvelopes > packageQuery.TotalVoided ? PackageStatus.Released : PackageStatus.PendingRelease;
            }
            return new object[]
            {
                packageQuery,
                new DocumentManagementService.PackageDtoQuery()
                {
                    Description = packageQuery.Description,
                    EffectiveDate = packageQuery.EffectiveDate,
                    Id = packageQuery.Id,
                    LastModDateTime = packageQuery.LastModDateTime,
                    LastModUserId = packageQuery.LastModUserId,
                    LinkType =packageQuery.LinkedType,
                    Name = packageQuery.Name,
                    PackageType = PackageType.Distribution,
                    Status =  packageStatus,
                    TotalCompleted = packageQuery.TotalCompleted,
                    TotalErrors = packageQuery.TotalErrors,
                    TotalReleased = packageQuery.TotalReleased,
                    CompanyId = (int)packageQuery.CompanyId,
                    TotalEnvelopeCount =packageQuery.TotalEnvelopes,
                    PublicToParticipantPortal = packageQuery.PublicToParticipantPortal
                }
            };
        }
        private static object[] GetDocumentPackageDataSelector(DocumentPackageQuery packageQuery, PackageType packageType)
        {
            return new object[]
            {
                packageQuery,
                new DocumentManagementService.PackageDtoQuery()
                {
                    Description = packageQuery.Description,
                    EffectiveDate = null,
                    Id = packageQuery.Id,
                    LastModDateTime = packageQuery.LastModDateTime,
                    LastModUserId = packageQuery.LastModUserId,
                    LinkType = packageQuery.LinkedType,
                    Name = packageQuery.Name,
                    PackageType = packageType,
                    Status = packageQuery.TotalReleased > 0 ? PackageStatus.Released : PackageStatus.PendingRelease,
                    TotalCompleted = packageQuery.TotalCompleted,
                    TotalErrors = packageQuery.TotalErrors,
                    TotalReleased = packageQuery.TotalReleased,
                    CompanyId = (int)packageQuery.CompanyId,
                    TotalEnvelopeCount =packageQuery.TotalEnvelopes
                }
            };
        }
        private static string SerializeDateTime(DateTime dateTime)
        {
            return JsonConvert.DeserializeObject<string>(JsonConvert.SerializeObject(dateTime));
        }
    }
}
