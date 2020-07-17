using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Equityholders.Queries;
using EM.BusinessLogic.Services;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.Entities.Helpers;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.BusinessLogicTests.Documents
{
    public static class DocumentManagementServiceTestData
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

        public static class GetPackages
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
        }

        public static class GetLinkedEquityHoldersEnvelopes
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
                    TerminationDate = DateTime.Now.AddDays(10),
                    EnvelopeSequenceNumber = 15,
                }, EquityHolderStatus.Terminated, EquityHolderRelationship.Employee);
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
                    TerminationDate = DateTime.Now.AddDays(10),
                    EnvelopeSequenceNumber = null,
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
                                TerminationDate = linkedEquityHolderDtoQuery.TerminationDate,
                                EnvelopeCode =linkedEquityHolderDtoQuery.EnvelopeSequenceNumber.HasValue ? $"ENV-{linkedEquityHolderDtoQuery.EnvelopeSequenceNumber}" : null
                            }
                        }
                    };
                }
            }
        }

        public static class GetLinkedAwardEnvelopes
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
                        GrantStatus = GrantStatus.Active,
                        EnvelopeSequenceNumber = 15,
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
                        GrantStatus = gs,
                        EnvelopeSequenceNumber = 15,
                    }, AwardType.ISO);
                }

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
                    GrantStatus = GrantStatus.Active,
                    EnvelopeSequenceNumber = null,
                }, AwardType.ISO);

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
                                GrantStatus = linkedAwardDtoQuery.GrantStatus.ToString(),
                                EnvelopeCode =linkedAwardDtoQuery.EnvelopeSequenceNumber.HasValue ? $"ENV-{linkedAwardDtoQuery.EnvelopeSequenceNumber}" : null
                            }
                        }
                    };
                }
            }
        }

        public static class GetEnvelopeEvents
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
        }

        public static class ReleaseEquityHolderEnvelopes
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
        }

        public static class ReleaseAwardEnvelopes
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
        }

        public static class GetLinkedPlanEnvelopes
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
                    GrantStatus = GrantStatus.Active,
                    EnvelopeSequenceNumber = null,
                    PlanId = 20,
                    PlanSequenceNumber = null
                }, AwardType.ISO);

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
        }

        public static class ReleasePlanEnvelopes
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
