using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Queries;
using EM.BusinessLogic.com.netsuite.webservices;
using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.DTO.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Equityholders.Queries;
using EM.BusinessLogic.Exercises.Queries;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Plans.Queries;
using EM.BusinessLogic.Services;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.Queries;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.DTO.Documents.Envelopes;
using EM.Entities.Helpers;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EM.Tests.BusinessLogicTests.Documents
{
    public static class DocumentManagementServiceTestData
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
                            },
                            RecipientType = RecipientType.EquityHolder,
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
                                },
                                Id = 20
                            },
                            RecipientType = RecipientType.CompanyContact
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
                                },
                                Id = 20
                            },
                            RecipientType = RecipientType.CompanyContact
                        }, expectation
                };
            }
        }

        public static IEnumerable<object[]> SelectLinkedEquityHolderData()
        {
            var nowOffset = DateTimeOffset.Now;

            yield return data(PackageType.Distribution, nowOffset.AddDays(-1), false, true, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, EnvelopeStatus.Released, nowOffset.AddDays(-1));
            yield return data(PackageType.Distribution, nowOffset.AddDays(1), true, false, false, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, EnvelopeStatus.Pending, null);

            // If invalid package recipient, envelope should be invalid
            yield return data(PackageType.Signature, null, false, true, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, EnvelopeStatus.Pending, null);
            yield return data(PackageType.Signature, null, true, true, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, EnvelopeStatus.Invalid, null);

            // Linked equity holder must be portal regardless of default auth with valid email
            yield return data(PackageType.Signature, null, false, false, false, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, EnvelopeStatus.Invalid, null);
            yield return data(PackageType.Signature, null, false, false, true, RecipientAuth.Portal, null, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, null, EnvelopeStatus.Pending, null);
            yield return data(PackageType.Signature, null, false, true, false, RecipientAuth.Portal, null, RecipientAuth.SmsTwoFactor, RecipientRole.Signer, null, EnvelopeStatus.Invalid, null);
            yield return data(PackageType.Signature, null, false, true, true, RecipientAuth.Portal, null, RecipientAuth.None, RecipientRole.Signer, null, EnvelopeStatus.Pending, null);

            // Envelope status should trump derived status
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.Portal, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, nowOffset.AddDays(-3), EnvelopeStatus.WaitingForOthers, nowOffset.AddDays(-3));
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.EmailTwoFactor, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, nowOffset.AddDays(-3), EnvelopeStatus.WaitingForOthers, nowOffset.AddDays(-3));
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.SmsTwoFactor, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, nowOffset.AddDays(-3), EnvelopeStatus.WaitingForOthers, nowOffset.AddDays(-3));
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.None, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, nowOffset.AddDays(-3), EnvelopeStatus.WaitingForOthers, nowOffset.AddDays(-3));

            object[] data(PackageType packageType,
                DateTimeOffset? effectiveDate,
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

        public static IEnumerable<object[]> SelectLinkedCompanyContactData()
        {
            var nowOffset = DateTimeOffset.Now;

            yield return data(PackageType.Distribution, nowOffset.AddDays(-1), false, true, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, EnvelopeStatus.Released, nowOffset.AddDays(-1));
            yield return data(PackageType.Distribution, nowOffset.AddDays(1), true, false, false, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, EnvelopeStatus.Pending, null);

            // If invalid package recipient, envelope should be invalid
            yield return data(PackageType.Signature, null, false, true, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, EnvelopeStatus.Pending, null);
            yield return data(PackageType.Signature, null, true, true, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, EnvelopeStatus.Invalid, null);

            // Linked equity holder must be portal regardless of default auth with valid email
            yield return data(PackageType.Signature, null, false, false, false, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, EnvelopeStatus.Invalid, null);
            yield return data(PackageType.Signature, null, false, false, true, RecipientAuth.Portal, null, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, null, EnvelopeStatus.Pending, null);
            yield return data(PackageType.Signature, null, false, true, false, RecipientAuth.Portal, null, RecipientAuth.SmsTwoFactor, RecipientRole.Signer, null, EnvelopeStatus.Invalid, null);
            yield return data(PackageType.Signature, null, false, true, true, RecipientAuth.Portal, null, RecipientAuth.None, RecipientRole.Signer, null, EnvelopeStatus.Pending, null);

            // Envelope status should trump derived status
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.Portal, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, nowOffset.AddDays(-3), EnvelopeStatus.WaitingForOthers, nowOffset.AddDays(-3));
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.EmailTwoFactor, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, nowOffset.AddDays(-3), EnvelopeStatus.WaitingForOthers, nowOffset.AddDays(-3));
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.SmsTwoFactor, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, nowOffset.AddDays(-3), EnvelopeStatus.WaitingForOthers, nowOffset.AddDays(-3));
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.None, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, nowOffset.AddDays(-3), EnvelopeStatus.WaitingForOthers, nowOffset.AddDays(-3));

            object[] data(PackageType packageType,
                DateTimeOffset? effectiveDate,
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

            yield return data(PackageType.Distribution, nowOffset.AddDays(-1), false, true, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.Released, nowOffset.AddDays(-1), GrantStatus.Active);
            yield return data(PackageType.Distribution, nowOffset.AddDays(1), true, false, false, RecipientAuth.Portal, null, null, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.Pending, null, GrantStatus.Active);

            // If invalid package recipient, envelope should be invalid
            yield return data(PackageType.Signature, null, false, true, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.Pending, null, GrantStatus.Active);
            yield return data(PackageType.Signature, null, true, true, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.Invalid, null, GrantStatus.Active);

            // Linked equity holder must be portal regardless of default auth with valid email
            yield return data(PackageType.Signature, null, false, false, false, RecipientAuth.Portal, null, null, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.Invalid, null, GrantStatus.Active);
            yield return data(PackageType.Signature, null, false, false, true, RecipientAuth.Portal, null, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.Pending, null, GrantStatus.Active);
            yield return data(PackageType.Signature, null, false, true, false, RecipientAuth.Portal, null, RecipientAuth.SmsTwoFactor, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.Invalid, null, GrantStatus.Active);
            yield return data(PackageType.Signature, null, false, true, true, RecipientAuth.Portal, null, RecipientAuth.None, RecipientRole.Signer, "A", 1, null, EnvelopeStatus.Pending, null, GrantStatus.Active);

            // Envelope status should trump derived status
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.Portal, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, "A", 1, nowOffset.AddDays(-2), EnvelopeStatus.WaitingForOthers, nowOffset.AddDays(-2), GrantStatus.Active);
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.EmailTwoFactor, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, "A", 1, nowOffset.AddDays(-2), EnvelopeStatus.WaitingForOthers, nowOffset.AddDays(-2), GrantStatus.Active);
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.SmsTwoFactor, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, "A", 1, nowOffset.AddDays(-2), EnvelopeStatus.WaitingForOthers, nowOffset.AddDays(-2), GrantStatus.Active);
            yield return data(PackageType.Signature, null, true, false, false, RecipientAuth.None, EnvelopeStatus.WaitingForOthers, null, RecipientRole.Signer, "A", 1, nowOffset.AddDays(-2), EnvelopeStatus.WaitingForOthers, nowOffset.AddDays(-2), GrantStatus.Active);

            object[] data(PackageType packageType,
                DateTimeOffset? effectiveDate,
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

        public static IEnumerable<object[]> SelectReleaseLinkedEquityHolderRecipientData()
        {
            var nowOffset = DateTimeOffset.Now;

            yield return data(PackageType.Distribution, nowOffset.AddDays(-1), false, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, true);
            yield return data(PackageType.Distribution, nowOffset.AddDays(1), false, false, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, true);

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
            yield return data(PackageType.ExerciseAgreement, null, true, true, RecipientAuth.None, EnvelopeStatus.Declined, RecipientAuth.None, RecipientRole.CarbonCopy, nowOffset.AddDays(-1), false);
            yield return data(PackageType.GrantAcceptance, null, true, true, RecipientAuth.Portal, EnvelopeStatus.Error, RecipientAuth.Portal, RecipientRole.Reviewer, nowOffset.AddDays(-1), true);
            yield return data(PackageType.CertificateRepresentation, null, true, true, RecipientAuth.EmailTwoFactor, EnvelopeStatus.Pending, RecipientAuth.SmsTwoFactor, RecipientRole.Signer, nowOffset.AddDays(-1), false);
            yield return data(PackageType.SeedCapitalAcceptance, null, true, true, RecipientAuth.Portal, EnvelopeStatus.Created, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, nowOffset.AddDays(-1), true);
            yield return data(PackageType.Signature, null, true, true, RecipientAuth.Portal, EnvelopeStatus.Released, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, nowOffset.AddDays(-1), true);
            yield return data(PackageType.Signature, null, true, true, RecipientAuth.Portal, EnvelopeStatus.Voided, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, nowOffset.AddDays(-1), true);
            yield return data(PackageType.Signature, null, true, true, RecipientAuth.Portal, EnvelopeStatus.WaitingForOthers, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, nowOffset.AddDays(-1), true);

            object[] data(PackageType packageType,
                DateTimeOffset? effectiveDate,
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

        public static IEnumerable<object[]> SelectReleaseLinkedCompanyContactRecipientData()
        {
            var nowOffset = DateTimeOffset.Now;

            yield return data(PackageType.Distribution, nowOffset.AddDays(-1), false, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, true);
            yield return data(PackageType.Distribution, nowOffset.AddDays(1), false, false, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, true);

            // Linked company contact is valid if auth type is valid
            yield return data(PackageType.Signature, null, false, false, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, false);
            yield return data(PackageType.Signature, null, false, true, RecipientAuth.Portal, null, null, RecipientRole.Signer, null, true);
            yield return data(PackageType.Signature, null, false, false, RecipientAuth.EmailTwoFactor, null, null, RecipientRole.Signer, null, false);
            yield return data(PackageType.Signature, null, false, true, RecipientAuth.EmailTwoFactor, null, null, RecipientRole.Signer, null, true);
            yield return data(PackageType.Signature, null, false, false, RecipientAuth.SmsTwoFactor, null, null, RecipientRole.Signer, null, false);
            yield return data(PackageType.Signature, null, false, true, RecipientAuth.SmsTwoFactor, null, null, RecipientRole.Signer, null, true);
            yield return data(PackageType.Signature, null, true, false, RecipientAuth.SmsTwoFactor, null, null, RecipientRole.Signer, null, false);
            yield return data(PackageType.Signature, null, true, true, RecipientAuth.SmsTwoFactor, null, null, RecipientRole.Signer, null, true);
            yield return data(PackageType.Signature, null, false, false, RecipientAuth.None, null, null, RecipientRole.Signer, null, false);
            yield return data(PackageType.Signature, null, false, true, RecipientAuth.None, null, null, RecipientRole.Signer, null, true);
            yield return data(PackageType.Signature, null, true, false, RecipientAuth.None, null, null, RecipientRole.Signer, null, false);
            yield return data(PackageType.Signature, null, true, true, RecipientAuth.None, null, null, RecipientRole.Signer, null, true);

            yield return data(PackageType.Signature, null, false, false, RecipientAuth.None, null, RecipientAuth.Portal, RecipientRole.Signer, null, false);
            yield return data(PackageType.Signature, null, false, true, RecipientAuth.None, null, RecipientAuth.Portal, RecipientRole.Signer, null, true);
            yield return data(PackageType.Signature, null, false, false, RecipientAuth.None, null, RecipientAuth.None, RecipientRole.Signer, null, false);
            yield return data(PackageType.Signature, null, false, true, RecipientAuth.None, null, RecipientAuth.None, RecipientRole.Signer, null, true);
            yield return data(PackageType.Signature, null, false, false, RecipientAuth.None, null, RecipientAuth.SmsTwoFactor, RecipientRole.Signer, null, false);
            yield return data(PackageType.Signature, null, false, true, RecipientAuth.None, null, RecipientAuth.SmsTwoFactor, RecipientRole.Signer, null, false);
            yield return data(PackageType.Signature, null, true, false, RecipientAuth.None, null, RecipientAuth.SmsTwoFactor, RecipientRole.Signer, null, false);
            yield return data(PackageType.Signature, null, true, true, RecipientAuth.None, null, RecipientAuth.SmsTwoFactor, RecipientRole.Signer, null, true);
            yield return data(PackageType.Signature, null, false, false, RecipientAuth.None, null, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, null, false);
            yield return data(PackageType.Signature, null, false, true, RecipientAuth.None, null, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, null, true);
            yield return data(PackageType.Signature, null, true, false, RecipientAuth.None, null, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, null, false);
            yield return data(PackageType.Signature, null, true, true, RecipientAuth.None, null, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, null, true);

            // All properties map
            yield return data(PackageType.Signature, null, true, true, RecipientAuth.EmailTwoFactor, EnvelopeStatus.Completed, RecipientAuth.EmailTwoFactor, RecipientRole.Approver, nowOffset.AddDays(-1), true);
            yield return data(PackageType.ExerciseAgreement, null, true, true, RecipientAuth.None, EnvelopeStatus.Declined, RecipientAuth.None, RecipientRole.CarbonCopy, nowOffset.AddDays(-1), true);
            yield return data(PackageType.GrantAcceptance, null, true, true, RecipientAuth.Portal, EnvelopeStatus.Error, RecipientAuth.Portal, RecipientRole.Reviewer, nowOffset.AddDays(-1), true);
            yield return data(PackageType.CertificateRepresentation, null, true, true, RecipientAuth.EmailTwoFactor, EnvelopeStatus.Pending, RecipientAuth.SmsTwoFactor, RecipientRole.Signer, nowOffset.AddDays(-1), true);
            yield return data(PackageType.SeedCapitalAcceptance, null, true, true, RecipientAuth.Portal, EnvelopeStatus.Created, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, nowOffset.AddDays(-1), true);
            yield return data(PackageType.Signature, null, true, true, RecipientAuth.Portal, EnvelopeStatus.Released, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, nowOffset.AddDays(-1), true);
            yield return data(PackageType.Signature, null, true, true, RecipientAuth.Portal, EnvelopeStatus.Voided, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, nowOffset.AddDays(-1), true);
            yield return data(PackageType.Signature, null, true, true, RecipientAuth.Portal, EnvelopeStatus.WaitingForOthers, RecipientAuth.EmailTwoFactor, RecipientRole.Signer, nowOffset.AddDays(-1), true);

            object[] data(PackageType packageType,
                DateTimeOffset? effectiveDate,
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

        public static IEnumerable<object[]> LinkedEnvelopePackageRecipientValidationData()
        {
            return data().Select(d => new object[] { d.recipientQuery, d.validationDTOs });

            IEnumerable<(DocumentManagementService.RecipientQuery recipientQuery, List<LinkedEnvelopeValidationDTO> validationDTOs)> data()
            {
                string firstName = "recipient fname";
                string lastName = "recipient lname";
                int recipientIndex = 30;
                RecipientRole recipientRole = RecipientRole.Approver;
                int signOrder = 40;

                foreach (var recipientType in Enums<RecipientType>().Where(r => r != RecipientType.EquityHolder && r != RecipientType.Dynamic))
                {
                    yield return (new DocumentManagementService.RecipientQuery()
                    {
                        AuthType = RecipientAuth.EmailTwoFactor,
                        RecipientIndex = recipientIndex,
                        FistName = firstName,
                        LastName = lastName,
                        RecipientRole = recipientRole,
                        Cell = null,
                        Email = null,
                        Id = 10,
                        LinkedType = null,
                        RecipientType = recipientType,
                        SignOrder = signOrder
                    }, new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.EmailTwoFactor}."
                        }
                    });

                    yield return (new DocumentManagementService.RecipientQuery()
                    {
                        AuthType = RecipientAuth.None,
                        RecipientIndex = recipientIndex,
                        FistName = firstName,
                        LastName = lastName,
                        RecipientRole = recipientRole,
                        Cell = null,
                        Email = null,
                        Id = 10,
                        LinkedType = null,
                        RecipientType = recipientType,
                        SignOrder = signOrder
                    }, new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.None}."
                        }
                    });

                    yield return (new DocumentManagementService.RecipientQuery()
                    {
                        AuthType = RecipientAuth.Portal,
                        RecipientIndex = recipientIndex,
                        FistName = firstName,
                        LastName = lastName,
                        RecipientRole = recipientRole,
                        Cell = null,
                        Email = null,
                        Id = 10,
                        LinkedType = null,
                        RecipientType = recipientType,
                        SignOrder = signOrder
                    }, new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.Portal}."
                        }
                    });

                    yield return (new DocumentManagementService.RecipientQuery()
                    {
                        AuthType = RecipientAuth.SmsTwoFactor,
                        RecipientIndex = recipientIndex,
                        FistName = firstName,
                        LastName = lastName,
                        RecipientRole = recipientRole,
                        Cell = null,
                        Email = null,
                        Id = 10,
                        LinkedType = null,
                        RecipientType = recipientType,
                        SignOrder = signOrder
                    }, new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.SmsTwoFactor}."
                        },
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid mobile phone. Valid mobile phone required for {RecipientAuth.SmsTwoFactor}."
                        }
                    });

                }

                yield return (new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    RecipientIndex = recipientIndex,
                    FistName = firstName,
                    LastName = lastName,
                    RecipientRole = recipientRole,
                    Cell = null,
                    Email = "valid@email.com",
                    Id = 10,
                    LinkedType = null,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = signOrder
                }, new List<LinkedEnvelopeValidationDTO>()
                {
                });

                yield return (new DocumentManagementService.RecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    RecipientIndex = recipientIndex,
                    FistName = firstName,
                    LastName = lastName,
                    RecipientRole = recipientRole,
                    Cell = null,
                    Email = "nonvalidemail.com",
                    Id = 10,
                    LinkedType = null,
                    RecipientType = RecipientType.EquityHolder,
                    SignOrder = signOrder
                }, new List<LinkedEnvelopeValidationDTO>()
                {
                    new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{lastName}, {firstName}",
                        RecipientIndex = recipientIndex,
                        RecipientRole = recipientRole.ToString(),
                        SignOrder = signOrder,
                        ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.Portal}."
                    }
                });

                foreach (var auth in Enums<RecipientAuth>().Where(a => a != RecipientAuth.Portal))
                {
                    yield return (new DocumentManagementService.RecipientQuery()
                    {
                        AuthType = auth,
                        RecipientIndex = recipientIndex,
                        FistName = firstName,
                        LastName = lastName,
                        RecipientRole = recipientRole,
                        Cell = null,
                        Email = "valid@email.com",
                        Id = 10,
                        LinkedType = null,
                        RecipientType = RecipientType.EquityHolder,
                        SignOrder = signOrder
                    }, new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid authentication type. Participant Portal must be used for this recipient."
                        }
                    });
                }
            }
        }

        public static class GetDocumentPackages
        {
            public static IEnumerable<object[]> GetPackageNameValidationData()
            {
                yield return new object[] {
                    new DistributionPackage()
                    {
                        Description = "The description 2",
                        Documents = new List<Document>(),
                        CompanyId = 0,
                        Id = 2,
                        Name = "Test package name too long more than the 100 character limit, should throw an error and not allow this.",
                        Recipients = new List<IRecipient> {
                            new DynamicRecipient
                            {
                                Links = new List<ILink> {
                                    new EquityHolderLink
                                    {
                                        Id = 1
                                    }
                                }
                            }
                        },
                        Status = PackageStatus.Released,
                        EffectiveDate = DateTime.Today.AddDays(7),
                        PublicToParticipantPortal = false
                    }
                };
            }

            public static IEnumerable<object[]> GetDistributionPackageData()
            {
                yield return new object[] {
                    new DistributionPackage()
                    {
                        Description = "The description 1",
                        Documents = new List<Document>(),
                        CompanyId = 0,
                        Id = 2,
                        Name = "Dist Name Invalid",
                        Recipients = new List<IRecipient> {
                            new DynamicRecipient
                            {
                                Links = new List<ILink> {
                                    new EquityHolderLink
                                    {
                                        Id = 1
                                    }
                                }
                            }
                        },
                        Status = PackageStatus.Released,
                        EffectiveDate = DateTime.Today.AddDays(7),
                        PublicToParticipantPortal = false
                    }
                };
            }

            public static IEnumerable<object[]> GetExercisePackageData()
            {
                yield return new object[] {
                    new ExerciseAgreementPackage()
                    {
                        Description = "The description 1",
                        CompanyId = 0,
                        Id = 2,
                        Name = "Dist Name Invalid",
                        Recipients = new List<IRecipient> {
                            new DynamicRecipient
                            {
                                Links = new List<ILink> {
                                    new GrantPackageCodeLink
                                    {
                                        Id = 0,
                                        GrantPackageCodeId = 1
                                    }
                                },
                                DynamicType = RecipientDynamicType.LinkedGrantPackageCodes
                            }
                        },
                        Documents = new List<Document> {
                            new Document
                            {
                                UseMergeTags = false,
                                Id = 5,
                                FileName = "test.docx",
                                Name = "test",
                                DocumentIndex = 1
                            }
                        },
                        Status = PackageStatus.Released
                    }
                };
            }

            public static IEnumerable<object[]> GetGrantPackageData()
            {
                yield return new object[] {
                    new GrantAcceptancePackage()
                    {
                        Description = "The description 1",
                        CompanyId = 0,
                        Id = 2,
                        Name = "Dist Name Invalid",
                        Recipients = new List<IRecipient> {
                            new DynamicRecipient
                            {
                                Links = new List<ILink> {
                                    new GrantPackageCodeLink
                                    {
                                        Id = 0,
                                        GrantPackageCodeId = 1
                                    }
                                },
                                DynamicType = RecipientDynamicType.LinkedGrantPackageCodes
                            }
                        },
                        Documents = new List<Document> {
                            new Document
                            {
                                UseMergeTags = false,
                                Id = 5,
                                FileName = "test.docx",
                                Name = "test",
                                DocumentIndex = 1
                            }
                        },
                        Status = PackageStatus.Released
                    }
                };
            }

            public static IEnumerable<object[]> GetCertificatePackageData()
            {
                yield return new object[] {
                    new CertificateRepresentationPackage()
                    {
                        Description = "The description 1",
                        CompanyId = 0,
                        Id = 2,
                        Name = "Dist Name Invalid",
                        Recipients = new List<IRecipient> {
                            new DynamicRecipient
                            {
                                Links = new List<ILink> {
                                    new SecurityLink
                                    {
                                        Id = 0,
                                        SecurityId = 2
                                    }
                                }
                            }
                        },
                        Status = PackageStatus.Released,
                        EffectiveDate = DateTime.Today.AddDays(7),
                        Documents = new List<Document> {
                            new Document
                            {
                                UseMergeTags = false,
                                Id = 5,
                                FileName = "test.docx",
                                Name = "test",
                                DocumentIndex = 1
                            }
                        }
                    }
                };
            }

            public static IEnumerable<object[]> GetSignaturePackageData()
            {
                yield return new object[] {
                    new SignaturePackage()
                    {
                        Description = "The description 1",
                        Documents = new List<Document>(),
                        CompanyId = 0,
                        Id = 2,
                        Name = "Dist Name Invalid",
                        Recipients = new List<IRecipient> {
                            new DynamicRecipient
                            {
                                Links = new List<ILink> {
                                    new EquityHolderLink
                                    {
                                        Id = 1
                                    }
                                }
                            }
                        },
                        Status = PackageStatus.Released,
                    }
                };
            }

            public static IEnumerable<object[]> GetSeedCaptialPackageData()
            {
                yield return new object[] {
                    new SeedCapitalAcceptancePackage()
                    {
                        Description = "The description 1",
                        Documents = new List<Document>(),
                        CompanyId = 0,
                        Id = 2,
                        Name = "Dist Name Invalid",
                        Recipients = new List<IRecipient> {
                            new DynamicRecipient
                            {
                                Links = new List<ILink> {
                                    new EquityHolderLink
                                    {
                                        Id = 1
                                    }
                                }
                            }
                        },
                        Status = PackageStatus.Released,
                    }
                };
            }
        }

        public static class GetPackageTemplate
        {
            public static IEnumerable<object[]> PackageDetailSelector()
            {
                yield return new object[] {
                    new PackageDtoQuery
                    {
                        CompanyId = 1,
                        Name = "Test Grant Package",
                        PackageType = PackageType.GrantAcceptance,
                        Status = PackageStatus.Released,
                        Id = 10029,
                    },
                    new List<Document>
                    {
                        new Document
                        {
                            CategoryId = 1,
                            ContentLength = 10,
                            Data = Encoding.ASCII.GetBytes("Testing 10"),
                            DocumentIndex = 1,
                            FileName = "Test",
                            Id = 104732,
                            Name = "T1",
                            UseMergeTags = true,
                        }
                    },
                    new List<DocumentManagementService.RecipientQuery>
                    {
                        new DocumentManagementService.RecipientQuery
                        {
                            AuthType = RecipientAuth.Portal,
                            LinkedType = RecipientDynamicType.LinkedGrantPackageCodes,
                            EntityId = 1,
                            FistName = "PARTICIPANT SIGNER",
                            Id = 10049,
                            RecipientIndex = 1,
                            RecipientRole = RecipientRole.Signer,
                            SignOrder = 2,
                            RecipientType = RecipientType.Dynamic
                        },
                        new DocumentManagementService.RecipientQuery
                        {
                            AuthType = RecipientAuth.Portal,
                            LinkedType = RecipientDynamicType.LinkedGrantPackageCodes,
                            EntityId = 2,
                            FistName = "J101349",
                            Id = 10058,
                            RecipientIndex = 2,
                            RecipientRole = RecipientRole.Signer,
                            SignOrder = 1,
                            RecipientType = RecipientType.EquityHolder
                        }
                    },
                    new PackageDetailDTO
                    {
                        CompanyId = 1,
                        Id = 0,
                        Name = "Test Grant Package - Copy",
                        PackageType = "GrantAcceptance",
                        Status = "PendingRelease",
                        Recipients = new List<RecipientDTO>
                        {
                            new RecipientDTO
                            {
                                Authentication = "Portal",
                                DynamicType = "LinkedGrantPackageCodes",
                                EntityId = 1,
                                FirstName = "PARTICIPANT SIGNER",
                                Id = 0,
                                RecipientIndex = 1,
                                Role = "Signer",
                                SignOrder = 2,
                                Type = "Dynamic",
                                Links = null
                            },
                            new RecipientDTO
                            {
                                Authentication = "Portal",
                                DynamicType = "LinkedGrantPackageCodes",
                                EntityId = 2,
                                FirstName = "J101349",
                                Id = 0,
                                RecipientIndex = 2,
                                Role = "Signer",
                                SignOrder = 1,
                                Type = "EquityHolder",
                                Links = null
                            }
                        },
                        Documents = new List<DocumentDTO>
                        {
                            new DocumentDTO
                            {
                                CategoryId = 1,
                                ContentLength = 10,
                                Data = Encoding.ASCII.GetBytes("Testing 10"),
                                DocumentIndex = 1,
                                FileName = "Test",
                                Id = null,
                                Name = "T1",
                                UseMergeTags = true
                            }
                        }
                    },
                };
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
                    EffectiveDate = DateTimeOffset.Now.AddDays(1),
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
                    EffectiveDate = DateTimeOffset.Now.AddDays(-1),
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
            public static IEnumerable<object[]> SecurityIssueSelectorData()
            {
                yield return GetDocumentPackageDataSelector(new CertificateRepresentationPackageQuery()
                {
                    Description = "The description 2",
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                    LinkedType = RecipientDynamicType.LinkedSecurities,
                    TotalCompleted = 1,
                    TotalEnvelopes = 55,
                    TotalErrors = 0,
                    TotalReleased = 0,
                    TotalVoided = 30,
                }, PackageType.CertificateRepresentation);
            }
            public static IEnumerable<object[]> ExerciseAgreementSelectorData() => GetDocumentPackageSelectorData(PackageType.ExerciseAgreement);
            public static IEnumerable<object[]> GrantAcceptanceSelectorData() => GetDocumentPackageSelectorData(PackageType.GrantAcceptance);
            public static IEnumerable<object[]> SeedCapitalSelectorData() => GetDocumentPackageSelectorData(PackageType.SeedCapitalAcceptance);
            public static IEnumerable<object[]> SignatureSelectorData() => GetDocumentPackageSelectorData(PackageType.Signature);
            public static IEnumerable<object[]> FilterData()
            {
                DateTimeOffset now = DateTimeOffset.Now;
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Effective Date 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.EffectiveDate).FormatCamelCase(),  new List<string>(){SerializeDateTime( now.AddDays(-1)), ""}}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(-2)},
                            new PackageDtoQuery(){Id= 2, EffectiveDate = now.AddDays(-1)},
                            new PackageDtoQuery(){Id= 3, EffectiveDate = now},
                            new PackageDtoQuery(){Id= 4, EffectiveDate = now.AddDays(1)},
                            new PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(2)},
                            new PackageDtoQuery(){Id= 5, EffectiveDate = null},
                        },
                        Expected = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id= 2, EffectiveDate = now.AddDays(-1)},
                            new PackageDtoQuery(){Id= 3, EffectiveDate = now},
                            new PackageDtoQuery(){Id= 4, EffectiveDate = now.AddDays(1)},
                            new PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(2)},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Effective Date 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.EffectiveDate).FormatCamelCase(), new List<string>(){"", SerializeDateTime( now.AddDays(1))}}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(-2)},
                            new PackageDtoQuery(){Id= 2, EffectiveDate = now.AddDays(-1)},
                            new PackageDtoQuery(){Id= 3, EffectiveDate = now},
                            new PackageDtoQuery(){Id= 4, EffectiveDate = now.AddDays(1)},
                            new PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(2)},
                            new PackageDtoQuery(){Id= 5, EffectiveDate = null},
                        },
                        Expected = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(-2)},
                            new PackageDtoQuery(){Id= 2, EffectiveDate = now.AddDays(-1)},
                            new PackageDtoQuery(){Id= 3, EffectiveDate = now},
                            new PackageDtoQuery(){Id= 4, EffectiveDate = now.AddDays(1)},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Effective Date 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.EffectiveDate).FormatCamelCase(), new List<string>(){ SerializeDateTime(now.AddDays(-1)), SerializeDateTime(now.AddDays(1))}}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(-2)},
                            new PackageDtoQuery(){Id= 2, EffectiveDate = now.AddDays(-1)},
                            new PackageDtoQuery(){Id= 3, EffectiveDate = now},
                            new PackageDtoQuery(){Id= 4, EffectiveDate = now.AddDays(1)},
                            new PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(2)},
                            new PackageDtoQuery(){Id= 5, EffectiveDate = null},
                        },
                        Expected = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id= 2, EffectiveDate = now.AddDays(-1)},
                            new PackageDtoQuery(){Id= 3, EffectiveDate = now},
                            new PackageDtoQuery(){Id= 4, EffectiveDate = now.AddDays(1)},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Linked Type 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedEquityHolders.ToString() }}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Linked Type 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedGrantPackageCodes.ToString() }}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Linked Type 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedGrants.ToString() }}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Linked Type 4",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedPlans.ToString() }}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Linked Type 5",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedSecurities.ToString() }}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Linked Type 6",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedSecurityIssues.ToString() }}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Linked Type 7",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedSeedCapitalIssues.ToString() }}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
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
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Linked Type 9",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){
                            RecipientDynamicType.LinkedGrantPackageCodes.ToString(),
                            RecipientDynamicType.LinkedPlans.ToString(),
                            RecipientDynamicType.LinkedSecurityIssues.ToString(),
                        }}},
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Name 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.Name).FormatCamelCase(), new List<string>(){"aname" }}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, Name = "ANAME" },
                            new PackageDtoQuery(){Id = 2, Name = "aname" },
                            new PackageDtoQuery(){Id = 3, Name = "ANAE" },
                            new PackageDtoQuery(){Id = 4, Name = "AnamE" },
                            new PackageDtoQuery(){Id = 5, Name = "ANAME with extra" },
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, Name = "ANAME" },
                            new PackageDtoQuery(){Id = 2, Name = "aname" },
                            new PackageDtoQuery(){Id = 4, Name = "AnamE" },
                            new PackageDtoQuery(){Id = 5, Name = "ANAME with extra" },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Name 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.Name).FormatCamelCase(), new List<string>(){"ANAME" }}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, Name = "ANAME" },
                            new PackageDtoQuery(){Id = 2, Name = "aname" },
                            new PackageDtoQuery(){Id = 3, Name = "ANAE" },
                            new PackageDtoQuery(){Id = 4, Name = "AnamE" },
                            new PackageDtoQuery(){Id = 5, Name = "ANAME with extra" },
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, Name = "ANAME" },
                            new PackageDtoQuery(){Id = 2, Name = "aname" },
                            new PackageDtoQuery(){Id = 4, Name = "AnamE" },
                            new PackageDtoQuery(){Id = 5, Name = "ANAME with extra" },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Name 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.Name).FormatCamelCase(), new List<string>(){"AnamE" }}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, Name = "ANAME" },
                            new PackageDtoQuery(){Id = 2, Name = "aname" },
                            new PackageDtoQuery(){Id = 3, Name = "ANAE" },
                            new PackageDtoQuery(){Id = 4, Name = "AnamE" },
                            new PackageDtoQuery(){Id = 5, Name = "ANAME with extra" },
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, Name = "ANAME" },
                            new PackageDtoQuery(){Id = 2, Name = "aname" },
                            new PackageDtoQuery(){Id = 4, Name = "AnamE" },
                            new PackageDtoQuery(){Id = 5, Name = "ANAME with extra" },
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Package Type 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){PackageType.Distribution.ToString() }}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAgreement },
                            new PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new PackageDtoQuery(){Id = 4, PackageType = PackageType.CertificateRepresentation },
                            new PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Package Type 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){PackageType.ExerciseAgreement.ToString() }}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAgreement },
                            new PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new PackageDtoQuery(){Id = 4, PackageType = PackageType.CertificateRepresentation },
                            new PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAgreement },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Package Type 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){PackageType.GrantAcceptance.ToString() }}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAgreement },
                            new PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new PackageDtoQuery(){Id = 4, PackageType = PackageType.CertificateRepresentation },
                            new PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Package Type 4",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){PackageType.CertificateRepresentation.ToString() }}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAgreement },
                            new PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new PackageDtoQuery(){Id = 4, PackageType = PackageType.CertificateRepresentation },
                            new PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 4, PackageType = PackageType.CertificateRepresentation },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Package Type 5",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){PackageType.SeedCapitalAcceptance.ToString() }}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAgreement },
                            new PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new PackageDtoQuery(){Id = 4, PackageType = PackageType.CertificateRepresentation },
                            new PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Package Type 6",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){PackageType.Signature.ToString() }}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAgreement },
                            new PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new PackageDtoQuery(){Id = 4, PackageType = PackageType.CertificateRepresentation },
                            new PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Package Type 7",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){
                            PackageType.Distribution.ToString(),
                            PackageType.GrantAcceptance.ToString(),
                            PackageType.SeedCapitalAcceptance.ToString()
                        }}},
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAgreement },
                            new PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new PackageDtoQuery(){Id = 4, PackageType = PackageType.CertificateRepresentation },
                            new PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Package Type 8",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){
                            PackageType.ExerciseAgreement.ToString(),
                            PackageType.CertificateRepresentation.ToString(),
                            PackageType.Signature.ToString()
                        }}},
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAgreement },
                            new PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new PackageDtoQuery(){Id = 4, PackageType = PackageType.CertificateRepresentation },
                            new PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAgreement },
                            new PackageDtoQuery(){Id = 4, PackageType = PackageType.CertificateRepresentation },
                            new PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Status 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.Status).FormatCamelCase(), new List<string>(){
                            PackageStatus.PendingRelease.ToString()
                        }}                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, Status = PackageStatus.PendingRelease},
                            new PackageDtoQuery(){Id = 2, Status = PackageStatus.Released},
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, Status = PackageStatus.PendingRelease},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Status 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.Status).FormatCamelCase(),  new List<string>(){
                            PackageStatus.Released.ToString()
                        }}},
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, Status = PackageStatus.PendingRelease},
                            new PackageDtoQuery(){Id = 2, Status = PackageStatus.Released},
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 2, Status = PackageStatus.Released},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "Status 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.Status).FormatCamelCase(), new List<string>(){PackageStatus.PendingRelease.ToString(),PackageStatus.Released.ToString()}}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, Status = PackageStatus.PendingRelease},
                            new PackageDtoQuery(){Id = 2, Status = PackageStatus.Released},
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, Status = PackageStatus.PendingRelease},
                            new PackageDtoQuery(){Id = 2, Status = PackageStatus.Released},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "TotalCompleted 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalCompleted).FormatCamelCase(), new List<string>(){"2"}}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, TotalCompleted = 0},
                            new PackageDtoQuery(){Id = 2, TotalCompleted = 2},
                            new PackageDtoQuery(){Id = 3, TotalCompleted = 4},
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 2, TotalCompleted = 2},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "TotalCompleted 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalCompleted).FormatCamelCase(), new List<string>(){"a"}}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, TotalCompleted = 0},
                            new PackageDtoQuery(){Id = 2, TotalCompleted = 2},
                            new PackageDtoQuery(){Id = 3, TotalCompleted = 4},
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, TotalCompleted = 0},
                            new PackageDtoQuery(){Id = 2, TotalCompleted = 2},
                            new PackageDtoQuery(){Id = 3, TotalCompleted = 4},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "TotalErrors 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalErrors).FormatCamelCase(), new List<string>(){"2"}}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, TotalErrors = 0},
                            new PackageDtoQuery(){Id = 2, TotalErrors = 2},
                            new PackageDtoQuery(){Id = 3, TotalErrors = 4},
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 2, TotalErrors = 2},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "TotalErrors 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalErrors).FormatCamelCase(), new List<string>(){"3"}}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, TotalErrors = 0},
                            new PackageDtoQuery(){Id = 2, TotalErrors = 2},
                            new PackageDtoQuery(){Id = 3, TotalErrors = 4},
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "TotalReleased 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalReleased).FormatCamelCase(),  new List<string>(){"2"}}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, TotalReleased = 0},
                            new PackageDtoQuery(){Id = 2, TotalReleased = 2},
                            new PackageDtoQuery(){Id = 3, TotalReleased = 4},
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 2, TotalReleased = 2},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "TotalReleased 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalReleased).FormatCamelCase(), new List<string>(){"3"}}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, TotalReleased = 0},
                            new PackageDtoQuery(){Id = 2, TotalReleased = 2},
                            new PackageDtoQuery(){Id = 3, TotalReleased = 4},
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<PackageDtoQuery>()
                    {
                        TestName = "TemplateDocumentCounts 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalReleased).FormatCamelCase(),  new List<string>(){"a"}}
                        },
                        Data = new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, TotalReleased = 0},
                            new PackageDtoQuery(){Id = 2, TotalReleased = 2},
                            new PackageDtoQuery(){Id = 3, TotalReleased = 4},
                        },
                        Expected =  new List<PackageDtoQuery>()
                        {
                            new PackageDtoQuery(){Id = 1, TotalReleased = 0},
                            new PackageDtoQuery(){Id = 2, TotalReleased = 2},
                            new PackageDtoQuery(){Id = 3, TotalReleased = 4},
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

                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 2",
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                    LinkedType = RecipientDynamicType.LinkedSecurities,
                    TotalCompleted = 1,
                    TotalEnvelopes = 55,
                    TotalErrors = 0,
                    TotalReleased = 0,
                    TotalVoided = 30,
                }, packageType);
            }
        }

        public static class GetLinkedEquityHoldersEnvelopes
        {
            public static IEnumerable<object[]> FilterLinkedEquityHolderData()
            {
                foreach (FilterData<LinkedEquityHolderRecipientEnvelopeQuery> data in GetCommonFilterData<LinkedEquityHolderRecipientEnvelopeQuery>(i => new LinkedEquityHolderRecipientEnvelopeQuery() { EquityHolder = new EquityHolderQuery() { Id = i } }))
                {
                    // Need to add default sort for sort function.
                    data.Data.ForEach(d => d.EquityHolder = d.EquityHolder ?? new EquityHolderQuery() { Id = 0 });
                    data.Expected.ForEach(d => d.EquityHolder = d.EquityHolder ?? new EquityHolderQuery() { Id = 0 });
                    yield return new object[] { data };
                }
            }

            public static IEnumerable<object[]> SortLinkedEquityHolderData()
            {
                foreach ((SortDTO, List<LinkedEquityHolderRecipientEnvelopeQuery>, List<LinkedEquityHolderRecipientEnvelopeQuery>) data in GetCommonSortData<LinkedEquityHolderRecipientEnvelopeQuery>())
                {
                    yield return new object[] { data.Item1, data.Item2, data.Item3 };
                }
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
                    StatusDate = DateTimeOffset.Now.AddDays(-10),
                    Subsidiary = "the sub",
                    TerminationDate = DateTime.Now.AddDays(10),
                    EnvelopeSequenceNumber = 15,
                    EnvelopeId = 98,
                    LinkType = RecipientLinkType.StockOption,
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
                    StatusDate = DateTimeOffset.Now.AddDays(-10),
                    Subsidiary = "the sub",
                    TerminationDate = DateTime.Now.AddDays(10),
                    EnvelopeSequenceNumber = null,
                    EnvelopeId = 98,
                    LinkType = RecipientLinkType.RsAward,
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
                                EntityId = linkedEquityHolderDtoQuery.EquityHolderId,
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
                                EnvelopeCode =linkedEquityHolderDtoQuery.EnvelopeSequenceNumber.HasValue ? $"ENV-{linkedEquityHolderDtoQuery.EnvelopeSequenceNumber}" : null,
                                EnvelopeId = linkedEquityHolderDtoQuery.EnvelopeId,
                                LinkType = linkedEquityHolderDtoQuery.LinkType.ToString()
                            }
                        }
                    };
                }
            }
        }

        public static class GetLinkedAwardEnvelopes
        {

            public static IEnumerable<object[]> FilterLinkedData()
            {
                foreach (FilterData<LinkedAwardRecipientEnvelopeQuery> data in GetCommonFilterData<LinkedAwardRecipientEnvelopeQuery>(i => new LinkedAwardRecipientEnvelopeQuery() { GrantQuery = new GrantQuery() { Id = i } }))
                {
                    var now = DateTime.Now;
                    data.Data.ForEach(d => d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now });
                    data.Expected.ForEach(d => d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now });
                    yield return new object[] { data };
                }

                foreach (FilterData<LinkedAwardRecipientEnvelopeQuery> data in GetCommonGrantFilterData<LinkedAwardRecipientEnvelopeQuery>())
                {
                    var now = DateTime.Now;
                    data.Data.ForEach(d => d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now });
                    data.Expected.ForEach(d => d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now });
                    yield return new object[] { data };
                }
            }

            public static IEnumerable<object[]> SortLinkedData()
            {
                foreach ((SortDTO, List<LinkedAwardRecipientEnvelopeQuery>, List<LinkedAwardRecipientEnvelopeQuery>) data in GetCommonSortData<LinkedAwardRecipientEnvelopeQuery>())
                {
                    yield return new object[] { data.Item1, data.Item2, data.Item3 };
                }

                foreach ((SortDTO, List<LinkedAwardRecipientEnvelopeQuery>, List<LinkedAwardRecipientEnvelopeQuery>) data in GetCommonGrantSortData<LinkedAwardRecipientEnvelopeQuery>())
                {
                    yield return new object[] { data.Item1, data.Item2, data.Item3 };
                }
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
                        StatusDate = DateTimeOffset.Now.AddDays(-10),
                        GrantDate = DateTime.Now.AddDays(-20),
                        GrantId = 4,
                        GrantNumber = "award number 1",
                        GrantType = awardEnumTranslator.TranslateAwardType(at),
                        GrantPackageCode = "the grant package code",
                        PlanName = "the plan name",
                        GrantStatus = GrantStatus.Active,
                        EnvelopeSequenceNumber = 15,
                        EnvelopeId = 98,
                        LinkType = RecipientLinkType.StockOption,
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
                        StatusDate = DateTimeOffset.Now.AddDays(-10),
                        GrantDate = DateTime.Now.AddDays(-20),
                        GrantId = 4,
                        GrantNumber = "award number 1",
                        GrantType = awardEnumTranslator.TranslateAwardType(AwardType.ISO),
                        GrantPackageCode = "the grant package code",
                        PlanName = "the plan name",
                        GrantStatus = gs,
                        EnvelopeSequenceNumber = 15,
                        EnvelopeId = 98,
                        LinkType = RecipientLinkType.RsAward,
                    }, AwardType.ISO);
                }

                yield return MapQueryToDTODataInternal(new DocumentManagementService.LinkedAwardDtoQuery()
                {
                    EquityHolderCode = "the code",
                    FirstName = "the first name",
                    LastName = "the last name",
                    MiddleName = "the middle name",
                    Status = EnvelopeStatus.Completed,
                    StatusDate = DateTimeOffset.Now.AddDays(-10),
                    GrantDate = DateTime.Now.AddDays(-20),
                    GrantId = 4,
                    GrantNumber = "award number 1",
                    GrantType = awardEnumTranslator.TranslateAwardType(AwardType.ISO),
                    GrantPackageCode = "the grant package code",
                    PlanName = "the plan name",
                    GrantStatus = GrantStatus.Active,
                    EnvelopeSequenceNumber = null,
                    EnvelopeId = 98,
                    LinkType = RecipientLinkType.StockOption,
                }, AwardType.ISO);

                object[] MapQueryToDTODataInternal(DocumentManagementService.LinkedAwardDtoQuery linkedAwardDtoQuery, AwardType awardType)
                {
                    return new object[] {
                        new List<DocumentManagementService.LinkedAwardDtoQuery>(){ linkedAwardDtoQuery },
                        new List<LinkedGrantEnvelopeDTO>()
                        {
                            new LinkedGrantEnvelopeDTO()
                            {
                                DisplayName = $"{linkedAwardDtoQuery.LastName}, {linkedAwardDtoQuery.FirstName} {linkedAwardDtoQuery.MiddleName}",
                                EquityHolderCode  = linkedAwardDtoQuery.EquityHolderCode,
                                FirstName = linkedAwardDtoQuery.FirstName,
                                LastName = linkedAwardDtoQuery.LastName,
                                MiddleName = linkedAwardDtoQuery.MiddleName,
                                Status =  linkedAwardDtoQuery.Status.ToString(),
                                StatusDate = linkedAwardDtoQuery.StatusDate,
                                GrantDate = linkedAwardDtoQuery.GrantDate,
                                GrantType = awardType.ToString(),
                                GrantNumber = linkedAwardDtoQuery.GrantNumber,
                                GrantPackageCode = linkedAwardDtoQuery.GrantPackageCode,
                                PlanName = linkedAwardDtoQuery.PlanName,
                                EntityId = linkedAwardDtoQuery.GrantId,
                                GrantStatus = linkedAwardDtoQuery.GrantStatus.ToString(),
                                EnvelopeCode =linkedAwardDtoQuery.EnvelopeSequenceNumber.HasValue ? $"ENV-{linkedAwardDtoQuery.EnvelopeSequenceNumber}" : null,
                                EnvelopeId = linkedAwardDtoQuery.EnvelopeId,
                                LinkType  =linkedAwardDtoQuery.LinkType.ToString()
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
                DateTimeOffset now = DateTimeOffset.Now;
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
                DateTimeOffset now = DateTimeOffset.Now;
                return GetDataCollection().Select(d => new object[] { d.Item1, d.Item2, d.Item3 });

                IEnumerable<(List<LinkedEquityHolderEnvelopeDTO>, List<LinkedEquityHolderRecipientEnvelopeQuery>, List<LinkedEquityHolderRecipientEnvelopeQuery>)> GetDataCollection()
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

                (List<LinkedEquityHolderEnvelopeDTO>, List<LinkedEquityHolderRecipientEnvelopeQuery>, List<LinkedEquityHolderRecipientEnvelopeQuery>)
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
                            EntityId = id,
                            EquityHolderStatus = null,
                            ExperienceGroup = null,
                            HireDate = null,
                            JobTitle = null,
                            RelationshipToCompany = null,
                            Subsidiary = null,
                            TerminationDate = null
                        }).ToList(),
                        data.Select(d => new LinkedEquityHolderRecipientEnvelopeQuery()
                        {
                            CompanyContactQuery = null,
                            PackageEnvelope = d.envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = d.envelopeStatus.Value,
                                EnvelopeStatusLastModDateTime = now.AddDays(-2),
                                SequenceNumber = 345
                            } : null,
                            PackageEnvelopeRecipient = d.envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                            {
                                AuthType = RecipientAuth.Portal,
                                RecipientIndex = 5,
                                RecipientRole = RecipientRole.Approver,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = 2
                            } : null,
                            PackageEnvelopeRecipientLink = d.envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.EquityHolder
                            } : null,
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                AuthType = RecipientAuth.Portal,
                                PackageRecipientId = 10,
                                RecipientIndex = 4,
                                RecipientRole = RecipientRole.Signer,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = 1,
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.EquityHolder,
                                PackageRecipientLinkId = 34,
                            },

                            EquityHolder = new EquityHolderQuery()
                            {
                                Id = d.id,
                                HomeCellPhone = "1234567890",
                                Email = "email@email.com",
                                FirstName = "first name",
                                LastName = "last name",
                            },
                        }).ToList(),
                        expectedResults.Select(er => new LinkedEquityHolderRecipientEnvelopeQuery()
                        {
                            CompanyContactQuery = null,
                            PackageEnvelope = er.envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = er.envelopeStatus.Value,
                                EnvelopeStatusLastModDateTime = now.AddDays(-2),
                                SequenceNumber = 345
                            } : null,
                            PackageEnvelopeRecipient = er.envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                            {
                                AuthType = RecipientAuth.Portal,
                                RecipientIndex = 5,
                                RecipientRole = RecipientRole.Approver,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = 2
                            } : null,
                            PackageEnvelopeRecipientLink = er.envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.EquityHolder
                            } : null,
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                AuthType = RecipientAuth.Portal,
                                PackageRecipientId = 10,
                                RecipientIndex = 4,
                                RecipientRole = RecipientRole.Signer,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = 1,
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.EquityHolder,
                                PackageRecipientLinkId = 34,
                            },

                            EquityHolder = new EquityHolderQuery()
                            {
                                Id = er.id,
                                HomeCellPhone = "1234567890",
                                Email = "email@email.com",
                                FirstName = "first name",
                                LastName = "last name",
                            },
                        }).ToList());
                }
            }
        }

        public static class ReleaseAwardEnvelopes
        {
            public static IEnumerable<object[]> FilterReleaseLinkedRecipientData()
            {
                DateTime now = DateTime.Now;
                DateTimeOffset nowOffset = DateTimeOffset.Now;
                var grantEnumTranslator = new AwardEnumTranslator();
                return GetDataCollection().Select(d => new object[] { d.Item1, d.Item2, d.Item3 });

                IEnumerable<(List<LinkedGrantEnvelopeDTO>, List<LinkedAwardRecipientEnvelopeQuery>, List<LinkedAwardRecipientEnvelopeQuery>)> GetDataCollection()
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

                (List<LinkedGrantEnvelopeDTO>, List<LinkedAwardRecipientEnvelopeQuery>, List<LinkedAwardRecipientEnvelopeQuery>)
                    GetData(List<(int id, AwardType awardType)> dtos,
                        List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)> data,
                        List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)> expectedResults)
                {
                    return (
                        dtos.Select(dto => new LinkedGrantEnvelopeDTO()
                        {
                            GrantDate = now.AddDays(-1),
                            EntityId = dto.id,
                            GrantNumber = "awd num",
                            GrantType = dto.awardType.ToString(),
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
                        data.Select(d => new LinkedAwardRecipientEnvelopeQuery()
                        {
                            CompanyContactQuery = null,
                            PackageEnvelope = d.envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = d.envelopeStatus.Value,
                                EnvelopeStatusLastModDateTime = nowOffset.AddDays(-2),
                                SequenceNumber = 5643
                            } : null,
                            PackageEnvelopeRecipient = d.envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                            {
                                AuthType = RecipientAuth.Portal,
                                RecipientIndex = 1,
                                RecipientRole = RecipientRole.Signer,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = 1,
                            } : null,
                            PackageEnvelopeRecipientLink = d.envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                            } : null,
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                PackageRecipientId = 9,
                                AuthType = RecipientAuth.Portal,
                                RecipientRole = RecipientRole.Signer,
                                RecipientIndex = 1,
                                SignOrder = 1,
                                RecipientType = RecipientType.Dynamic,
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                                PackageRecipientLinkId = 789
                            },
                            EquityHolder = new EquityHolderQuery()
                            {
                                HomeCellPhone = "1234567890",
                                Email = "email@email.com",
                                FirstName = "first name",
                                LastName = "last name",
                            },
                            GrantQuery = new GrantQuery()
                            {
                                Id = d.id,
                                GrantType = d.awardType.ToString(),
                            },
                        }).ToList(),
                        expectedResults.Select(er => new LinkedAwardRecipientEnvelopeQuery()
                        {
                            CompanyContactQuery = null,
                            PackageEnvelope = er.envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = er.envelopeStatus.Value,
                                EnvelopeStatusLastModDateTime = nowOffset.AddDays(-2),
                                SequenceNumber = 5643
                            } : null,
                            PackageEnvelopeRecipient = er.envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                            {
                                AuthType = RecipientAuth.Portal,
                                RecipientIndex = 1,
                                RecipientRole = RecipientRole.Signer,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = 1,
                            } : null,
                            PackageEnvelopeRecipientLink = er.envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                            } : null,
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                PackageRecipientId = 9,
                                AuthType = RecipientAuth.Portal,
                                RecipientRole = RecipientRole.Signer,
                                RecipientIndex = 1,
                                SignOrder = 1,
                                RecipientType = RecipientType.Dynamic,
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                                PackageRecipientLinkId = 789
                            },
                            EquityHolder = new EquityHolderQuery()
                            {
                                HomeCellPhone = "1234567890",
                                Email = "email@email.com",
                                FirstName = "first name",
                                LastName = "last name",
                            },
                            GrantQuery = new GrantQuery()
                            {
                                Id = er.id,
                                GrantType = er.awardType.ToString(),
                            },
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
                foreach (FilterData<LinkedPlanRecipientEnvelopeQuery> data in GetCommonFilterData<LinkedPlanRecipientEnvelopeQuery>(i => new LinkedPlanRecipientEnvelopeQuery() { GrantQuery = new GrantQuery() { Id = i } }))
                {
                    var now = DateTime.Now;
                    data.Data.ForEach(d => d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now });
                    data.Expected.ForEach(d => d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now });
                    yield return new object[] { data };
                }

                foreach (FilterData<LinkedPlanRecipientEnvelopeQuery> data in GetCommonGrantFilterData<LinkedPlanRecipientEnvelopeQuery>())
                {
                    var now = DateTime.Now;
                    data.Data.ForEach(d => d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now });
                    data.Expected.ForEach(d => d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now });
                    yield return new object[] { data };
                }

                int id = 0;
                yield return new object[] { SimpleFilter_Decimal<LinkedPlanRecipientEnvelopeQuery>(nameof(FilterLinkedData) + " " + ++id, nameof(LinkedPlanEnvelopeDTO.SequenceNumber), v => new LinkedPlanRecipientEnvelopeQuery() { PlanQuery = new PlanQuery() { SequenceNumber = v }, GrantQuery = new GrantQuery() }) };
            }

            public static IEnumerable<object[]> FilterLinkedDataForExerciseAgreement()
            {
                foreach (FilterData<LinkedTransactionRecipientEnvelopeQuery> data in GetCommonFilterData<LinkedTransactionRecipientEnvelopeQuery>(i => new LinkedTransactionRecipientEnvelopeQuery()
                {
                    GrantQuery = new GrantQuery() { Id = i },
                    PackageEnvelope = new PackageEnvelopeQuery(),
                    TransactionQuery = new TransactionQuery(),
                    EquityHolder = new EquityHolderQuery(),
                    PlanQuery = new PlanQuery(),
                    PackageEnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery() { LinkType = RecipientLinkType.Exercise }
                }))
                {
                    var now = DateTime.Now;
                    data.Data.ForEach(d =>
                    {
                        d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now };
                        d.PackageEnvelope = d.PackageEnvelope ?? new PackageEnvelopeQuery();
                        d.TransactionQuery = d.TransactionQuery ?? new TransactionQuery();
                        d.EquityHolder = d.EquityHolder ?? new EquityHolderQuery();
                        d.PlanQuery = d.PlanQuery ?? new PlanQuery();
                        d.PackageEnvelopeRecipientLink = d.PackageEnvelopeRecipientLink ?? new PackageEnvelopeRecipientLinkQuery() { LinkType = RecipientLinkType.Exercise };
                    });
                    data.Expected.ForEach(d =>
                    {
                        d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now };
                        d.PackageEnvelope = d.PackageEnvelope ?? new PackageEnvelopeQuery();
                        d.TransactionQuery = d.TransactionQuery ?? new TransactionQuery();
                        d.EquityHolder = d.EquityHolder ?? new EquityHolderQuery();
                        d.PlanQuery = d.PlanQuery ?? new PlanQuery();
                        d.PackageEnvelopeRecipientLink = d.PackageEnvelopeRecipientLink ?? new PackageEnvelopeRecipientLinkQuery() { LinkType = RecipientLinkType.Exercise };
                    });
                    yield return new object[] { data };
                }

                foreach (FilterData<LinkedTransactionRecipientEnvelopeQuery> data in GetCommonGrantFilterData<LinkedTransactionRecipientEnvelopeQuery>())
                {
                    var now = DateTime.Now;
                    data.Data.ForEach(d =>
                    {
                        d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now };
                        d.PackageEnvelope = d.PackageEnvelope ?? new PackageEnvelopeQuery();
                        d.TransactionQuery = d.TransactionQuery ?? new TransactionQuery();
                        d.EquityHolder = d.EquityHolder ?? new EquityHolderQuery();
                        d.PlanQuery = d.PlanQuery ?? new PlanQuery();
                        d.PackageEnvelopeRecipientLink = d.PackageEnvelopeRecipientLink ?? new PackageEnvelopeRecipientLinkQuery() { LinkType = RecipientLinkType.Exercise };
                    });
                    data.Expected.ForEach(d =>
                    {
                        d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now };
                        d.PackageEnvelope = d.PackageEnvelope ?? new PackageEnvelopeQuery();
                        d.TransactionQuery = d.TransactionQuery ?? new TransactionQuery();
                        d.EquityHolder = d.EquityHolder ?? new EquityHolderQuery();
                        d.PlanQuery = d.PlanQuery ?? new PlanQuery();
                        d.PackageEnvelopeRecipientLink = d.PackageEnvelopeRecipientLink ?? new PackageEnvelopeRecipientLinkQuery() { LinkType = RecipientLinkType.Exercise };
                    });
                    yield return new object[] { data };
                }

                int id = 0;
                yield return new object[]{ SimpleFilter_Decimal<LinkedTransactionRecipientEnvelopeQuery>(nameof(FilterLinkedData) + " " + ++id, nameof(LinkedTransactionEnvelopeDTO.PlanSequenceNumber), v => new LinkedTransactionRecipientEnvelopeQuery()
                    {
                        PlanQuery = new PlanQuery() { SequenceNumber = v },
                        GrantQuery = new GrantQuery(),
                        PackageEnvelope = new PackageEnvelopeQuery(),
                        TransactionQuery = new TransactionQuery(),
                        EquityHolder = new EquityHolderQuery(),
                        PackageEnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery() { LinkType = RecipientLinkType.Exercise }
                    })
                };
            }

            public static IEnumerable<object[]> SortLinkedData()
            {
                foreach ((SortDTO, List<LinkedPlanRecipientEnvelopeQuery>, List<LinkedPlanRecipientEnvelopeQuery>) data in GetCommonSortData<LinkedPlanRecipientEnvelopeQuery>())
                {
                    yield return new object[] { data.Item1, data.Item2, data.Item3 };
                }

                foreach ((SortDTO, List<LinkedPlanRecipientEnvelopeQuery>, List<LinkedPlanRecipientEnvelopeQuery>) data in GetCommonGrantSortData<LinkedPlanRecipientEnvelopeQuery>())
                {
                    yield return new object[] { data.Item1, data.Item2, data.Item3 };
                }

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedPlanEnvelopeDTO.SequenceNumber).FormatCamelCase(), SortDescending = true},
                    new List<LinkedPlanRecipientEnvelopeQuery>()
                    {
                        new LinkedPlanRecipientEnvelopeQuery(){PlanQuery = new PlanQuery(){ SequenceNumber = 1 } },
                        new LinkedPlanRecipientEnvelopeQuery(){PlanQuery = new PlanQuery(){ SequenceNumber = 3 } },
                        new LinkedPlanRecipientEnvelopeQuery(){PlanQuery = new PlanQuery(){ SequenceNumber = 2 } },
                    },
                    new List<LinkedPlanRecipientEnvelopeQuery>()
                    {
                        new LinkedPlanRecipientEnvelopeQuery(){PlanQuery = new PlanQuery(){ SequenceNumber = 3 } },
                        new LinkedPlanRecipientEnvelopeQuery(){PlanQuery = new PlanQuery(){ SequenceNumber = 2 } },
                        new LinkedPlanRecipientEnvelopeQuery(){PlanQuery = new PlanQuery(){ SequenceNumber = 1 } },
                    }
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedPlanEnvelopeDTO.SequenceNumber).FormatCamelCase(), SortDescending = false},
                    new List<LinkedPlanRecipientEnvelopeQuery>()
                    {
                        new LinkedPlanRecipientEnvelopeQuery(){PlanQuery = new PlanQuery(){SequenceNumber = 1 } },
                        new LinkedPlanRecipientEnvelopeQuery(){PlanQuery = new PlanQuery(){SequenceNumber = 3 } },
                        new LinkedPlanRecipientEnvelopeQuery(){PlanQuery = new PlanQuery(){SequenceNumber = 2 } },
                    },
                    new List<LinkedPlanRecipientEnvelopeQuery>()
                    {
                        new LinkedPlanRecipientEnvelopeQuery(){PlanQuery = new PlanQuery(){SequenceNumber = 1 } },
                        new LinkedPlanRecipientEnvelopeQuery(){PlanQuery = new PlanQuery(){SequenceNumber = 2 }},
                        new LinkedPlanRecipientEnvelopeQuery(){PlanQuery = new PlanQuery(){SequenceNumber = 3 }},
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
                        StatusDate = DateTimeOffset.Now.AddDays(-10),
                        GrantDate = DateTime.Now.AddDays(-20),
                        GrantId = 4,
                        GrantNumber = "award number 1",
                        GrantType = awardEnumTranslator.TranslateAwardType(at),
                        PlanName = "the plan name",
                        GrantStatus = GrantStatus.Active,
                        EnvelopeSequenceNumber = 15,
                        PlanId = 20,
                        PlanSequenceNumber = 35,
                        EnvelopeId = 98,
                        GrantPackageCode = "gpc code",
                        LinkType = RecipientLinkType.StockOption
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
                        StatusDate = DateTimeOffset.Now.AddDays(-10),
                        GrantDate = DateTime.Now.AddDays(-20),
                        GrantId = 4,
                        GrantNumber = "award number 1",
                        GrantType = awardEnumTranslator.TranslateAwardType(AwardType.ISO),
                        PlanName = "the plan name",
                        GrantStatus = gs,
                        EnvelopeSequenceNumber = null,
                        PlanId = 20,
                        PlanSequenceNumber = 35,
                        EnvelopeId = 98,
                        GrantPackageCode = "gpc code",
                        LinkType = RecipientLinkType.RsAward
                    }, AwardType.ISO);
                }

                yield return MapQueryToDTODataInternal(new DocumentManagementService.LinkedPlanDtoQuery()
                {
                    EquityHolderCode = "the code",
                    FirstName = "the first name",
                    LastName = "the last name",
                    MiddleName = "the middle name",
                    Status = EnvelopeStatus.Completed,
                    StatusDate = DateTimeOffset.Now.AddDays(-10),
                    GrantDate = DateTime.Now.AddDays(-20),
                    GrantId = 4,
                    GrantNumber = "award number 1",
                    GrantType = awardEnumTranslator.TranslateAwardType(AwardType.ISO),
                    PlanName = "the plan name",
                    GrantStatus = GrantStatus.Active,
                    EnvelopeSequenceNumber = null,
                    PlanId = 20,
                    PlanSequenceNumber = null,
                    EnvelopeId = 98,
                    GrantPackageCode = "gpc code",
                    LinkType = RecipientLinkType.StockOption
                }, AwardType.ISO);

                object[] MapQueryToDTODataInternal(DocumentManagementService.LinkedPlanDtoQuery LinkedPlanDtoQuery, AwardType awardType)
                {
                    return new object[] {
                        new List<DocumentManagementService.LinkedPlanDtoQuery>(){ LinkedPlanDtoQuery },
                        new List<LinkedPlanEnvelopeDTO>()
                        {
                            new LinkedPlanEnvelopeDTO()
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
                                EntityId = LinkedPlanDtoQuery.GrantId,
                                GrantStatus = LinkedPlanDtoQuery.GrantStatus.ToString(),
                                EnvelopeCode =LinkedPlanDtoQuery.EnvelopeSequenceNumber.HasValue ? $"ENV-{LinkedPlanDtoQuery.EnvelopeSequenceNumber}": null,
                                SequenceNumber = LinkedPlanDtoQuery.PlanSequenceNumber,
                                EnvelopeId = LinkedPlanDtoQuery.EnvelopeId,
                                GrantPackageCode = LinkedPlanDtoQuery.GrantPackageCode,
                                LinkType = LinkedPlanDtoQuery.LinkType.ToString()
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
                DateTimeOffset nowOffset = DateTimeOffset.Now;
                return GetDataCollection().Select(d => new object[] { d.Item1, d.Item2, d.Item3 });

                IEnumerable<(List<LinkedPlanEnvelopeDTO>, List<LinkedPlanRecipientEnvelopeQuery>, List<LinkedPlanRecipientEnvelopeQuery>)> GetDataCollection()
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

                (List<LinkedPlanEnvelopeDTO>, List<LinkedPlanRecipientEnvelopeQuery>, List<LinkedPlanRecipientEnvelopeQuery>)
                    GetData(List<(int id, AwardType grantType)> dtos,
                        List<(int id, AwardType grantType, EnvelopeStatus? envelopeStatus)> data,
                        List<(int id, AwardType grantType, EnvelopeStatus? envelopeStatus)> expectedResults)
                {
                    return (
                        dtos.Select(dto => new LinkedPlanEnvelopeDTO()
                        {
                            GrantDate = now.AddDays(-1),
                            EntityId = dto.id,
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
                        data.Select(d => new LinkedPlanRecipientEnvelopeQuery()
                        {
                            CompanyContactQuery = null,
                            PackageEnvelope = d.envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = d.envelopeStatus.Value,
                                EnvelopeStatusLastModDateTime = nowOffset.AddDays(-2),
                                SequenceNumber = 5643
                            } : null,
                            PackageEnvelopeRecipient = d.envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                            {
                                AuthType = RecipientAuth.Portal,
                                RecipientIndex = 1,
                                RecipientRole = RecipientRole.Signer,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = 1,
                            } : null,
                            PackageEnvelopeRecipientLink = d.envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                            } : null,
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                PackageRecipientId = 9,
                                AuthType = RecipientAuth.Portal,
                                RecipientRole = RecipientRole.Signer,
                                RecipientIndex = 1,
                                SignOrder = 1,
                                RecipientType = RecipientType.Dynamic,
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                                PackageRecipientLinkId = 789
                            },
                            EquityHolder = new EquityHolderQuery()
                            {
                                HomeCellPhone = "1234567890",
                                Email = "email@email.com",
                                FirstName = "first name",
                                LastName = "last name",
                            },
                            GrantQuery = new GrantQuery()
                            {
                                Id = d.id,
                                GrantType = d.grantType.ToString(),
                            },
                            PlanQuery = new PlanQuery()
                            {
                                EffectiveDate = now.AddYears(-2),
                                Id = 879,
                                PlanName = "plan name",
                                SecurityName = "sec name",
                                SequenceNumber = 1209
                            }
                        }).ToList(),
                        expectedResults.Select(er => new LinkedPlanRecipientEnvelopeQuery()
                        {
                            CompanyContactQuery = null,
                            PackageEnvelope = er.envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = er.envelopeStatus.Value,
                                EnvelopeStatusLastModDateTime = now.AddDays(-2),
                                SequenceNumber = 5643
                            } : null,
                            PackageEnvelopeRecipient = er.envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                            {
                                AuthType = RecipientAuth.Portal,
                                RecipientIndex = 1,
                                RecipientRole = RecipientRole.Signer,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = 1,
                            } : null,
                            PackageEnvelopeRecipientLink = er.envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                            } : null,
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                PackageRecipientId = 9,
                                AuthType = RecipientAuth.Portal,
                                RecipientRole = RecipientRole.Signer,
                                RecipientIndex = 1,
                                SignOrder = 1,
                                RecipientType = RecipientType.Dynamic,
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                                PackageRecipientLinkId = 789
                            },
                            EquityHolder = new EquityHolderQuery()
                            {
                                HomeCellPhone = "1234567890",
                                Email = "email@email.com",
                                FirstName = "first name",
                                LastName = "last name",
                            },
                            GrantQuery = new GrantQuery()
                            {
                                Id = er.id,
                                GrantType = er.grantType.ToString(),
                            },
                            PlanQuery = new PlanQuery()
                            {
                                EffectiveDate = now.AddYears(-2),
                                Id = 879,
                                PlanName = "plan name",
                                SecurityName = "sec name",
                                SequenceNumber = 1209
                            }
                        }).ToList());
                }
            }
        }

        public static class GetLinkedGrantPackageCodeEnvelopes
        {

            public static IEnumerable<object[]> FilterLinkedData()
            {
                foreach (FilterData<LinkedGrantPackageCodeRecipientEnvelopeQuery> data in GetCommonFilterData<LinkedGrantPackageCodeRecipientEnvelopeQuery>(i => new LinkedGrantPackageCodeRecipientEnvelopeQuery() { GrantQuery = new GrantQuery() { Id = i } }))
                {
                    var now = DateTime.Now;
                    data.Data.ForEach(d => d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now });
                    data.Expected.ForEach(d => d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now });
                    yield return new object[] { data };
                }

                foreach (FilterData<LinkedGrantPackageCodeRecipientEnvelopeQuery> data in GetCommonGrantFilterData<LinkedGrantPackageCodeRecipientEnvelopeQuery>())
                {
                    var now = DateTime.Now;
                    data.Data.ForEach(d => d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now });
                    data.Expected.ForEach(d => d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now });
                    yield return new object[] { data };
                }
            }

            public static IEnumerable<object[]> FilterLinkedDataForExerciseAgreement()
            {
                foreach (FilterData<LinkedTransactionRecipientEnvelopeQuery> data in GetCommonFilterData<LinkedTransactionRecipientEnvelopeQuery>(i => new LinkedTransactionRecipientEnvelopeQuery()
                {
                    TransactionQuery = new TransactionQuery() { Id = i },
                }))
                {
                    var now = DateTime.Now;
                    data.Data.ForEach(d =>
                    {
                        d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now };
                        d.PackageEnvelope = d.PackageEnvelope ?? new PackageEnvelopeQuery();
                        d.EquityHolder = d.EquityHolder ?? new EquityHolderQuery();
                        d.PlanQuery = d.PlanQuery ?? new PlanQuery();
                        d.PackageRecipientLink = d.PackageRecipientLink ?? new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.Exercise };
                    });
                    data.Expected.ForEach(d =>
                    {
                        d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now };
                        d.PackageEnvelope = d.PackageEnvelope ?? new PackageEnvelopeQuery();
                        d.EquityHolder = d.EquityHolder ?? new EquityHolderQuery();
                        d.PlanQuery = d.PlanQuery ?? new PlanQuery();
                        d.PackageRecipientLink = d.PackageRecipientLink ?? new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.Exercise };
                    });
                    yield return new object[] { data };
                }

                foreach (FilterData<LinkedTransactionRecipientEnvelopeQuery> data in GetCommonGrantFilterData<LinkedTransactionRecipientEnvelopeQuery>())
                {
                    var now = DateTime.Now;
                    data.Data.ForEach(d =>
                    {
                        d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now };
                        d.PackageEnvelope = d.PackageEnvelope ?? new PackageEnvelopeQuery();
                        d.TransactionQuery = d.TransactionQuery ?? new TransactionQuery();
                        d.EquityHolder = d.EquityHolder ?? new EquityHolderQuery();
                        d.PlanQuery = d.PlanQuery ?? new PlanQuery();
                        d.PackageRecipientLink = d.PackageRecipientLink ?? new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.Exercise };
                    });
                    data.Expected.ForEach(d =>
                    {
                        d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now };
                        d.PackageEnvelope = d.PackageEnvelope ?? new PackageEnvelopeQuery();
                        d.TransactionQuery = d.TransactionQuery ?? new TransactionQuery();
                        d.EquityHolder = d.EquityHolder ?? new EquityHolderQuery();
                        d.PlanQuery = d.PlanQuery ?? new PlanQuery();
                        d.PackageRecipientLink = d.PackageRecipientLink ?? new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.Exercise };
                    });
                    yield return new object[] { data };
                }

                int id = 0;
                yield return new object[]{ SimpleFilter_Decimal<LinkedTransactionRecipientEnvelopeQuery>(nameof(FilterLinkedData) + " " + ++id, nameof(LinkedTransactionEnvelopeDTO.PlanSequenceNumber), v => new LinkedTransactionRecipientEnvelopeQuery()
                    {
                        PlanQuery = new PlanQuery() { SequenceNumber = v },
                        GrantQuery = new GrantQuery(),
                        PackageEnvelope = new PackageEnvelopeQuery(),
                        TransactionQuery = new TransactionQuery(),
                        EquityHolder = new EquityHolderQuery(),
                        PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.Exercise }
                    })
                };
            }

            public static IEnumerable<object[]> SortLinkedData()
            {
                foreach ((SortDTO, List<LinkedGrantPackageCodeRecipientEnvelopeQuery>, List<LinkedGrantPackageCodeRecipientEnvelopeQuery>) data in GetCommonSortData<LinkedGrantPackageCodeRecipientEnvelopeQuery>())
                {
                    yield return new object[] { data.Item1, data.Item2, data.Item3 };
                }

                foreach ((SortDTO, List<LinkedGrantPackageCodeRecipientEnvelopeQuery>, List<LinkedGrantPackageCodeRecipientEnvelopeQuery>) data in GetCommonGrantSortData<LinkedGrantPackageCodeRecipientEnvelopeQuery>())
                {
                    yield return new object[] { data.Item1, data.Item2, data.Item3 };
                }
            }

            public static IEnumerable<object[]> MapQueryToDTOData()
            {
                var awardEnumTranslator = new AwardEnumTranslator();
                foreach (AwardType at in Enum.GetValues(typeof(AwardType)).OfType<AwardType>().Where(t => _supportedAwardTypes.Contains(t)))
                {
                    yield return MapQueryToDTODataInternal(new DocumentManagementService.LinkedGrantPackageCodeDtoQuery()
                    {
                        EquityHolderCode = "the code",
                        FirstName = "the first name",
                        LastName = "the last name",
                        MiddleName = "the middle name",
                        Status = EnvelopeStatus.Completed,
                        StatusDate = DateTimeOffset.Now.AddDays(-10),
                        GrantDate = DateTime.Now.AddDays(-20),
                        GrantId = 4,
                        GrantNumber = "award number 1",
                        GrantType = awardEnumTranslator.TranslateAwardType(at),
                        GrantPackageCode = "the grant package code",
                        PlanName = "the plan name",
                        GrantStatus = GrantStatus.Active,
                        EnvelopeSequenceNumber = 15,
                        EnvelopeId = 98,
                        LinkType = RecipientLinkType.StockOption,
                    }, at);
                }

                foreach (GrantStatus gs in Enum.GetValues(typeof(GrantStatus)).OfType<GrantStatus>())
                {
                    yield return MapQueryToDTODataInternal(new DocumentManagementService.LinkedGrantPackageCodeDtoQuery()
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
                        EnvelopeId = 98,
                        LinkType = RecipientLinkType.RsAward,
                    }, AwardType.ISO);
                }

                yield return MapQueryToDTODataInternal(new DocumentManagementService.LinkedGrantPackageCodeDtoQuery()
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
                    EnvelopeId = 98,
                    LinkType = RecipientLinkType.StockOption,
                }, AwardType.ISO);

                object[] MapQueryToDTODataInternal(DocumentManagementService.LinkedGrantPackageCodeDtoQuery LinkedGrantPackageCodeDtoQuery, AwardType awardType)
                {
                    return new object[] {
                        new List<DocumentManagementService.LinkedGrantPackageCodeDtoQuery>(){ LinkedGrantPackageCodeDtoQuery },
                        new List<LinkedGrantPackageCodeEnvelopeDTO>()
                        {
                            new LinkedGrantPackageCodeEnvelopeDTO()
                            {
                                DisplayName = $"{LinkedGrantPackageCodeDtoQuery.LastName}, {LinkedGrantPackageCodeDtoQuery.FirstName} {LinkedGrantPackageCodeDtoQuery.MiddleName}",
                                EquityHolderCode  = LinkedGrantPackageCodeDtoQuery.EquityHolderCode,
                                FirstName = LinkedGrantPackageCodeDtoQuery.FirstName,
                                LastName = LinkedGrantPackageCodeDtoQuery.LastName,
                                MiddleName = LinkedGrantPackageCodeDtoQuery.MiddleName,
                                Status =  LinkedGrantPackageCodeDtoQuery.Status.ToString(),
                                StatusDate = LinkedGrantPackageCodeDtoQuery.StatusDate,
                                GrantDate = LinkedGrantPackageCodeDtoQuery.GrantDate,
                                GrantType = awardType.ToString(),
                                GrantNumber = LinkedGrantPackageCodeDtoQuery.GrantNumber,
                                GrantPackageCode = LinkedGrantPackageCodeDtoQuery.GrantPackageCode,
                                PlanName = LinkedGrantPackageCodeDtoQuery.PlanName,
                                EntityId = LinkedGrantPackageCodeDtoQuery.GrantId,
                                GrantStatus = LinkedGrantPackageCodeDtoQuery.GrantStatus.ToString(),
                                EnvelopeCode =LinkedGrantPackageCodeDtoQuery.EnvelopeSequenceNumber.HasValue ? $"ENV-{LinkedGrantPackageCodeDtoQuery.EnvelopeSequenceNumber}" : null,
                                EnvelopeId = LinkedGrantPackageCodeDtoQuery.EnvelopeId,
                                LinkType  =LinkedGrantPackageCodeDtoQuery.LinkType.ToString()
                            }
                        }
                    };
                }
            }
        }

        public static class ReleaseGrantPackageCodeEnvelopes
        {
            public static IEnumerable<object[]> FilterReleaseLinkedRecipientData()
            {
                DateTime now = DateTime.Now;
                var grantEnumTranslator = new AwardEnumTranslator();
                return GetDataCollection().Select(d => new object[] { d.Item1, d.Item2, d.Item3 });

                IEnumerable<(List<LinkedGrantPackageCodeEnvelopeDTO>, List<LinkedGrantPackageCodeRecipientEnvelopeQuery>, List<LinkedGrantPackageCodeRecipientEnvelopeQuery>)> GetDataCollection()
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

                (List<LinkedGrantPackageCodeEnvelopeDTO>, List<LinkedGrantPackageCodeRecipientEnvelopeQuery>, List<LinkedGrantPackageCodeRecipientEnvelopeQuery>)
                    GetData(List<(int id, AwardType awardType)> dtos,
                        List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)> data,
                        List<(int id, AwardType awardType, EnvelopeStatus? envelopeStatus)> expectedResults)
                {
                    return (
                        dtos.Select(dto => new LinkedGrantPackageCodeEnvelopeDTO()
                        {
                            GrantDate = now.AddDays(-1),
                            EntityId = dto.id,
                            GrantNumber = "awd num",
                            GrantType = dto.awardType.ToString(),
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
                        data.Select(d => new LinkedGrantPackageCodeRecipientEnvelopeQuery()
                        {
                            CompanyContactQuery = null,
                            PackageEnvelope = d.envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = d.envelopeStatus.Value,
                                EnvelopeStatusLastModDateTime = now.AddDays(-2),
                                SequenceNumber = 5643
                            } : null,
                            PackageEnvelopeRecipient = d.envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                            {
                                AuthType = RecipientAuth.Portal,
                                RecipientIndex = 1,
                                RecipientRole = RecipientRole.Signer,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = 1,
                            } : null,
                            PackageEnvelopeRecipientLink = d.envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                            } : null,
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                PackageRecipientId = 9,
                                AuthType = RecipientAuth.Portal,
                                RecipientRole = RecipientRole.Signer,
                                RecipientIndex = 1,
                                SignOrder = 1,
                                RecipientType = RecipientType.Dynamic,
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                                PackageRecipientLinkId = 789
                            },
                            EquityHolder = new EquityHolderQuery()
                            {
                                HomeCellPhone = "1234567890",
                                Email = "email@email.com",
                                FirstName = "first name",
                                LastName = "last name",
                            },
                            GrantQuery = new GrantQuery()
                            {
                                Id = d.id,
                                GrantType = d.awardType.ToString(),
                            },
                        }).ToList(),
                        expectedResults.Select(er => new LinkedGrantPackageCodeRecipientEnvelopeQuery()
                        {
                            CompanyContactQuery = null,
                            PackageEnvelope = er.envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = er.envelopeStatus.Value,
                                EnvelopeStatusLastModDateTime = now.AddDays(-2),
                                SequenceNumber = 5643
                            } : null,
                            PackageEnvelopeRecipient = er.envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                            {
                                AuthType = RecipientAuth.Portal,
                                RecipientIndex = 1,
                                RecipientRole = RecipientRole.Signer,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = 1,
                            } : null,
                            PackageEnvelopeRecipientLink = er.envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                            } : null,
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                PackageRecipientId = 9,
                                AuthType = RecipientAuth.Portal,
                                RecipientRole = RecipientRole.Signer,
                                RecipientIndex = 1,
                                SignOrder = 1,
                                RecipientType = RecipientType.Dynamic,
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                                PackageRecipientLinkId = 789
                            },
                            EquityHolder = new EquityHolderQuery()
                            {
                                HomeCellPhone = "1234567890",
                                Email = "email@email.com",
                                FirstName = "first name",
                                LastName = "last name",
                            },
                            GrantQuery = new GrantQuery()
                            {
                                Id = er.id,
                                GrantType = er.awardType.ToString(),
                            },
                        }).ToList());
                }
            }
        }

        public static class GetLinkedDistributionGroupEnvelopes
        {
            public static IEnumerable<object[]> FilterLinkedData()
            {
                foreach (FilterData<LinkedDistributionGroupEnvelopeRecipientQuery> data in GetCommonFilterData<LinkedDistributionGroupEnvelopeRecipientQuery>(i => new LinkedDistributionGroupEnvelopeRecipientQuery() { CompanyContactQuery = new CompanyContactQuery() { Id = i } }))
                {
                    DateTime now = DateTime.Now;
                    data.Data.ForEach(d => d.CompanyContactQuery = d.CompanyContactQuery ?? new CompanyContactQuery() { EquityHolderQuery = d.EquityHolder });
                    data.Expected.ForEach(d => d.CompanyContactQuery = d.CompanyContactQuery ?? new CompanyContactQuery() { EquityHolderQuery = d.EquityHolder });
                    yield return new object[] { data };
                }

                int id = 0;
                {
                    // Title
                    yield return new object[] {
                        StringEnumFilter<LinkedDistributionGroupEnvelopeRecipientQuery>(nameof(FilterLinkedData) + (++id).ToString(), nameof(LinkedDistributionGroupEnvelopeDTO.Title),
                        s => new LinkedDistributionGroupEnvelopeRecipientQuery() { CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery() { Title = s } } })
                    };
                    yield return new object[] {
                        StringEnumFilter<LinkedDistributionGroupEnvelopeRecipientQuery>(nameof(FilterLinkedData) + (++id).ToString(), nameof(LinkedDistributionGroupEnvelopeDTO.Title),
                        s => new LinkedDistributionGroupEnvelopeRecipientQuery() { CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery() { JobTitle = s } }, EquityHolder = new EquityHolderQuery(){ JobTitle = s } })
                    };
                }

                {
                    // Company Name
                    yield return new object[] {
                        SimpleFilter_String<LinkedDistributionGroupEnvelopeRecipientQuery>(nameof(FilterLinkedData) + (++id).ToString(), nameof(LinkedDistributionGroupEnvelopeDTO.CompanyName),
                        s => new LinkedDistributionGroupEnvelopeRecipientQuery() { CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery() { CompanyName = s } } })
                    };
                    yield return new object[] {
                        SimpleFilter_String<LinkedDistributionGroupEnvelopeRecipientQuery>(nameof(FilterLinkedData) + (++id).ToString(), nameof(LinkedDistributionGroupEnvelopeDTO.CompanyName),
                        s => new LinkedDistributionGroupEnvelopeRecipientQuery() { CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery() { CompanyName = s } }, EquityHolder = new EquityHolderQuery(){ CompanyName = s } })
                    };
                }
            }

            public static IEnumerable<object[]> SortLinkedData()
            {
                foreach ((SortDTO, List<LinkedDistributionGroupEnvelopeRecipientQuery>, List<LinkedDistributionGroupEnvelopeRecipientQuery>) data in GetCommonSortData<LinkedDistributionGroupEnvelopeRecipientQuery>())
                {
                    data.Item2.ForEach(d => d.CompanyContactQuery = d.CompanyContactQuery ?? new CompanyContactQuery() { EquityHolderQuery = d.EquityHolder });
                    data.Item3.ForEach(d => d.CompanyContactQuery = d.CompanyContactQuery ?? new CompanyContactQuery() { EquityHolderQuery = d.EquityHolder });
                    yield return new object[] { data.Item1, data.Item2, data.Item3 };
                }

                yield return new object[]
                {
                   new SortDTO() { SortColumn = nameof(LinkedDistributionGroupEnvelopeDTO.Title).FormatCamelCase(), SortDescending = true },
                   new List<LinkedDistributionGroupEnvelopeRecipientQuery>()
                   {
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ Title = "B" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ Title = "C" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ Title = "E" } } },

                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ JobTitle = "A" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ JobTitle = "D" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ JobTitle = "F" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" } },
                   },
                   new List<LinkedDistributionGroupEnvelopeRecipientQuery>()
                   {
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ JobTitle = "F" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ Title = "E" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ JobTitle = "D" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ Title = "C" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ Title = "B" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ JobTitle = "A" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                   }
                };

                yield return new object[]
                {
                   new SortDTO() { SortColumn = nameof(LinkedDistributionGroupEnvelopeDTO.Title).FormatCamelCase(), SortDescending = false },
                   new List<LinkedDistributionGroupEnvelopeRecipientQuery>()
                   {
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ Title = "B" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ Title = "C" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ Title = "E" } } },

                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ JobTitle = "A" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ JobTitle = "D" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ JobTitle = "F" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                   },
                   new List<LinkedDistributionGroupEnvelopeRecipientQuery>()
                   {
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ JobTitle = "A" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ Title = "B" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ Title = "C" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ JobTitle = "D" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ Title = "E" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ JobTitle = "F" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                   }
                };

                yield return new object[]
                {
                   new SortDTO() { SortColumn = nameof(LinkedDistributionGroupEnvelopeDTO.CompanyName).FormatCamelCase(), SortDescending = true },
                   new List<LinkedDistributionGroupEnvelopeRecipientQuery>()
                   {
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ CompanyName = "B" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ CompanyName = "C" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ CompanyName = "E" } } },

                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ CompanyName = "A" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ CompanyName = "D" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ CompanyName = "F" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                   },
                   new List<LinkedDistributionGroupEnvelopeRecipientQuery>()
                   {
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ CompanyName = "F" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ CompanyName = "E" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ CompanyName = "D" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ CompanyName = "C" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ CompanyName = "B" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ CompanyName = "A" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                   }
                };

                yield return new object[]
                {
                   new SortDTO() { SortColumn = nameof(LinkedDistributionGroupEnvelopeDTO.CompanyName).FormatCamelCase(), SortDescending = false },
                   new List<LinkedDistributionGroupEnvelopeRecipientQuery>()
                   {
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ CompanyName = "B" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ CompanyName = "C" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ CompanyName = "E" } } },

                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ CompanyName = "A" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ CompanyName = "D" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ CompanyName = "F" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                   },
                   new List<LinkedDistributionGroupEnvelopeRecipientQuery>()
                   {
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ CompanyName = "A" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ CompanyName = "B" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ CompanyName = "C" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ CompanyName = "D" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery(){ CompanyName = "E" } } },
                        new LinkedDistributionGroupEnvelopeRecipientQuery(){CompanyContactQuery = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery(){ CompanyName = "F" } }, EquityHolder = new EquityHolderQuery(){ JobTitle = "F" }  },
                   }
                };
            }

            public static IEnumerable<object[]> MapQueryToDTOData()
            {
                yield return MapQueryToDTODataInternal(new DocumentManagementService.LinkedDistributionGroupDtoQuery()
                {
                    EquityHolderCode = "the code",
                    FirstName = "the first name",
                    LastName = "the last name",
                    MiddleName = "the middle name",
                    Status = EnvelopeStatus.Completed,
                    StatusDate = DateTime.Now.AddDays(-10),
                    EnvelopeSequenceNumber = 15,
                    EnvelopeId = 98,
                    LinkType = RecipientLinkType.CompanyContact,
                    CompanyContactId = 789,
                    CompanyName = "comp name",
                    Title = "the title"
                });

                object[] MapQueryToDTODataInternal(DocumentManagementService.LinkedDistributionGroupDtoQuery LinkedGrantPackageCodeDtoQuery)
                {
                    return new object[] {
                        new List<DocumentManagementService.LinkedDistributionGroupDtoQuery>(){ LinkedGrantPackageCodeDtoQuery },
                        new List<LinkedDistributionGroupEnvelopeDTO>()
                        {
                            new LinkedDistributionGroupEnvelopeDTO()
                            {
                                DisplayName = $"{LinkedGrantPackageCodeDtoQuery.LastName}, {LinkedGrantPackageCodeDtoQuery.FirstName} {LinkedGrantPackageCodeDtoQuery.MiddleName}",
                                EquityHolderCode  = LinkedGrantPackageCodeDtoQuery.EquityHolderCode,
                                FirstName = LinkedGrantPackageCodeDtoQuery.FirstName,
                                LastName = LinkedGrantPackageCodeDtoQuery.LastName,
                                MiddleName = LinkedGrantPackageCodeDtoQuery.MiddleName,
                                Status =  LinkedGrantPackageCodeDtoQuery.Status.ToString(),
                                StatusDate = LinkedGrantPackageCodeDtoQuery.StatusDate,
                                EnvelopeCode =LinkedGrantPackageCodeDtoQuery.EnvelopeSequenceNumber.HasValue ? $"ENV-{LinkedGrantPackageCodeDtoQuery.EnvelopeSequenceNumber}" : null,
                                EnvelopeId = LinkedGrantPackageCodeDtoQuery.EnvelopeId,
                                LinkType  =LinkedGrantPackageCodeDtoQuery.LinkType.ToString(),
                                CompanyName = LinkedGrantPackageCodeDtoQuery.CompanyName,
                                EntityId = LinkedGrantPackageCodeDtoQuery.CompanyContactId,
                                Title = LinkedGrantPackageCodeDtoQuery.Title
                            }
                        }
                    };
                }
            }
        }

        public static class ReleaseDistributionGroupEnvelopes
        {
            public static IEnumerable<object[]> FilterReleaseLinkedRecipientData()
            {
                DateTime now = DateTime.Now;
                var grantEnumTranslator = new AwardEnumTranslator();
                return GetDataCollection().Select(d => new object[] { d.Item1, d.Item2, d.Item3 });

                IEnumerable<(List<LinkedDistributionGroupEnvelopeDTO>, List<LinkedDistributionGroupEnvelopeRecipientQuery>, List<LinkedDistributionGroupEnvelopeRecipientQuery>)> GetDataCollection()
                {
                    var eqh = new EquityHolderQuery()
                    {
                        FirstName = "eqh fname",
                        Email = "eqh email",
                        HomeCellPhone = "eqh phone",
                        LastName = "eqh lname",
                    };
                    var contactInfo = new CompanyContactInfoQuery()
                    {
                        CellPhone = "ci phone",
                        EmailAddress = "ci email",
                        FirstName = "ci fname",
                        LastName = "ci lname"
                    };

                    yield return GetData(
                        new List<int>() { (1) },
                        new List<(int id, EnvelopeStatus? envelopeStatus, EquityHolderQuery equityHolder, CompanyContactInfoQuery contactInfo)>() { (1, null, eqh, null) },
                        new List<(int id, EnvelopeStatus? envelopeStatus, EquityHolderQuery equityHolder, CompanyContactInfoQuery contactInfo)>() { (1, null, eqh, null) });

                    yield return GetData(
                        new List<int>() { (1) },
                        new List<(int id, EnvelopeStatus? envelopeStatus, EquityHolderQuery equityHolder, CompanyContactInfoQuery contactInfo)>() { (1, EnvelopeStatus.Voided, eqh, null), (1, null, eqh, null) },
                        new List<(int id, EnvelopeStatus? envelopeStatus, EquityHolderQuery equityHolder, CompanyContactInfoQuery contactInfo)>() { (1, null, eqh, null) });

                    yield return GetData(
                        new List<int>() { (1) },
                        new List<(int id, EnvelopeStatus? envelopeStatus, EquityHolderQuery equityHolder, CompanyContactInfoQuery contactInfo)>() { (1, null, null, contactInfo) },
                        new List<(int id, EnvelopeStatus? envelopeStatus, EquityHolderQuery equityHolder, CompanyContactInfoQuery contactInfo)>() { (1, null, null, contactInfo) });

                    yield return GetData(
                        new List<int>() { (1) },
                        new List<(int id, EnvelopeStatus? envelopeStatus, EquityHolderQuery equityHolder, CompanyContactInfoQuery contactInfo)>() { (1, EnvelopeStatus.Voided, null, contactInfo), (1, null, null, contactInfo) },
                        new List<(int id, EnvelopeStatus? envelopeStatus, EquityHolderQuery equityHolder, CompanyContactInfoQuery contactInfo)>() { (1, null, null, contactInfo) });
                }

                (List<LinkedDistributionGroupEnvelopeDTO>, List<LinkedDistributionGroupEnvelopeRecipientQuery>, List<LinkedDistributionGroupEnvelopeRecipientQuery>)
                    GetData(List<int> dtos,
                        List<(int id, EnvelopeStatus? envelopeStatus, EquityHolderQuery equityHolder, CompanyContactInfoQuery contactInfo)> data,
                        List<(int id, EnvelopeStatus? envelopeStatus, EquityHolderQuery equityHolder, CompanyContactInfoQuery contactInfo)> expectedResults)
                {
                    return (
                        dtos.Select(dto => new LinkedDistributionGroupEnvelopeDTO()
                        {
                            EntityId = dto,
                            DisplayName = "display name",
                            EquityHolderCode = "eqh code",
                            FirstName = "first name",
                            LastName = "last name",
                            MiddleName = "middle name",
                            Status = null,
                            StatusDate = null,
                            EnvelopeCode = null,
                            EnvelopeId = null,
                            CompanyName = null,
                            LinkType = null,
                            Title = null
                        }).ToList(),
                        data.Select(d => new LinkedDistributionGroupEnvelopeRecipientQuery()
                        {
                            CompanyContactQuery = new CompanyContactQuery()
                            {
                                Id = d.id,
                                EquityHolderQuery = d.equityHolder,
                                CompanyContactInfoQuery = d.contactInfo
                            },
                            PackageEnvelope = d.envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = d.envelopeStatus.Value,
                                EnvelopeStatusLastModDateTime = now.AddDays(-2),
                                SequenceNumber = 5643
                            } : null,
                            PackageEnvelopeRecipient = d.envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                            {
                                AuthType = RecipientAuth.Portal,
                                RecipientIndex = 1,
                                RecipientRole = RecipientRole.Signer,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = 1,
                            } : null,
                            PackageEnvelopeRecipientLink = d.envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                            } : null,
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                PackageRecipientId = 9,
                                AuthType = RecipientAuth.Portal,
                                RecipientRole = RecipientRole.Signer,
                                RecipientIndex = 1,
                                SignOrder = 1,
                                RecipientType = RecipientType.Dynamic,
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                                PackageRecipientLinkId = 789
                            },
                            EquityHolder = d.equityHolder
                        }).ToList(),
                        expectedResults.Select(er => new LinkedDistributionGroupEnvelopeRecipientQuery()
                        {
                            CompanyContactQuery = new CompanyContactQuery()
                            {
                                Id = er.id,
                                EquityHolderQuery = er.equityHolder,
                                CompanyContactInfoQuery = er.contactInfo
                            },
                            PackageEnvelope = er.envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = er.envelopeStatus.Value,
                                EnvelopeStatusLastModDateTime = now.AddDays(-2),
                                SequenceNumber = 5643
                            } : null,
                            PackageEnvelopeRecipient = er.envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                            {
                                AuthType = RecipientAuth.Portal,
                                RecipientIndex = 1,
                                RecipientRole = RecipientRole.Signer,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = 1,
                            } : null,
                            PackageEnvelopeRecipientLink = er.envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                            } : null,
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                PackageRecipientId = 9,
                                AuthType = RecipientAuth.Portal,
                                RecipientRole = RecipientRole.Signer,
                                RecipientIndex = 1,
                                SignOrder = 1,
                                RecipientType = RecipientType.Dynamic,
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                                PackageRecipientLinkId = 789
                            },
                            EquityHolder = er.equityHolder
                        }).ToList());
                }
            }
        }

        public static class GetLinkedEquityHolderEnvelopeValidations
        {
            public static IEnumerable<object[]> ValidateLinkedRecipientData()
            {
                string firstName = "eqh fname";
                string lastName = "eqh lname";
                int recipientIndex = 30;
                RecipientRole recipientRole = RecipientRole.Approver;
                int signOrder = 40;
                RecipientAuth recipientAuth = RecipientAuth.Portal;
                yield return data(
                    new LinkedEquityHolderRecipientEnvelopeQuery()
                    {
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid@email.com",
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.EquityHolder,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                    }
                );
                yield return data(
                    new LinkedEquityHolderRecipientEnvelopeQuery()
                    {
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "notvalidemail.com",
                            Id = 10,
                            FirstName = firstName,
                            LastName = lastName
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.EquityHolder,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {recipientAuth}."
                        }
                    }
                );
                foreach (var auth in Enums<RecipientAuth>().Where(a => a != RecipientAuth.Portal))
                {
                    yield return data(
                        new LinkedEquityHolderRecipientEnvelopeQuery()
                        {
                            EquityHolder = new EquityHolderQuery()
                            {
                                Email = "valid@email.com",
                                Id = 10,
                                FirstName = firstName,
                                LastName = lastName
                            },
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                AuthType = auth,
                                PackageRecipientId = 20,
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = signOrder
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.EquityHolder,
                                PackageRecipientLinkId = 50
                            }
                        },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = $"{lastName}, {firstName}",
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole.ToString(),
                                SignOrder = signOrder,
                                ValidationMessage = $"Invalid authentication type. Participant Portal must be used for this recipient."
                            }
                        }
                    );
                }

                object[] data(LinkedEquityHolderRecipientEnvelopeQuery linkedEquityHolderRecipientEnvelopeQuery, List<LinkedEnvelopeValidationDTO> linkedEnvelopeValidationDTOs)
                {
                    return new object[] { linkedEquityHolderRecipientEnvelopeQuery, linkedEnvelopeValidationDTOs };
                }
            }
        }

        public static class GetLinkedAwardEnvelopeValidations
        {
            public static IEnumerable<object[]> ValidateLinkedRecipientData()
            {
                string firstName = "eqh fname";
                string lastName = "eqh lname";
                int recipientIndex = 30;
                RecipientRole recipientRole = RecipientRole.Approver;
                int signOrder = 40;
                RecipientAuth recipientAuth = RecipientAuth.Portal;
                yield return data(
                    new LinkedAwardRecipientEnvelopeQuery()
                    {
                        GrantQuery = new GrantQuery()
                        {
                            Id = 5
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid@email.com",
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.StockOption,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                    }
                );
                yield return data(
                    new LinkedAwardRecipientEnvelopeQuery()
                    {
                        GrantQuery = new GrantQuery()
                        {
                            Id = 5
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid@email.com",
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.RsAward,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                    }
                );
                yield return data(
                    new LinkedAwardRecipientEnvelopeQuery()
                    {
                        GrantQuery = new GrantQuery()
                        {
                            Id = 5
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "notvalidemail.com",
                            Id = 10,
                            FirstName = firstName,
                            LastName = lastName
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.StockOption,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {recipientAuth}."
                        }
                    }
                );
                yield return data(
                    new LinkedAwardRecipientEnvelopeQuery()
                    {
                        GrantQuery = new GrantQuery()
                        {
                            Id = 5
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "notvalidemail.com",
                            Id = 10,
                            FirstName = firstName,
                            LastName = lastName
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.RsAward,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {recipientAuth}."
                        }
                    }
                );
                foreach (var auth in Enums<RecipientAuth>().Where(a => a != RecipientAuth.Portal))
                {
                    yield return data(
                        new LinkedAwardRecipientEnvelopeQuery()
                        {
                            GrantQuery = new GrantQuery()
                            {
                                Id = 5
                            },
                            EquityHolder = new EquityHolderQuery()
                            {
                                Email = "valid@email.com",
                                Id = 10,
                                FirstName = firstName,
                                LastName = lastName
                            },
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                AuthType = auth,
                                PackageRecipientId = 20,
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = signOrder
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.RsAward,
                                PackageRecipientLinkId = 50
                            }
                        },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = $"{lastName}, {firstName}",
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole.ToString(),
                                SignOrder = signOrder,
                                ValidationMessage = $"Invalid authentication type. Participant Portal must be used for this recipient."
                            }
                        }
                    );
                    yield return data(
                        new LinkedAwardRecipientEnvelopeQuery()
                        {
                            GrantQuery = new GrantQuery()
                            {
                                Id = 5
                            },
                            EquityHolder = new EquityHolderQuery()
                            {
                                Email = "valid@email.com",
                                Id = 10,
                                FirstName = firstName,
                                LastName = lastName
                            },
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                AuthType = auth,
                                PackageRecipientId = 20,
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = signOrder
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                                PackageRecipientLinkId = 50
                            }
                        },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = $"{lastName}, {firstName}",
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole.ToString(),
                                SignOrder = signOrder,
                                ValidationMessage = $"Invalid authentication type. Participant Portal must be used for this recipient."
                            }
                        }
                    );
                }

                object[] data(LinkedAwardRecipientEnvelopeQuery LinkedAwardRecipientEnvelopeQuery, List<LinkedEnvelopeValidationDTO> linkedEnvelopeValidationDTOs)
                {
                    return new object[] { LinkedAwardRecipientEnvelopeQuery, linkedEnvelopeValidationDTOs };
                }
            }
        }

        public static class GetLinkedPlanEnvelopeValidations
        {
            public static IEnumerable<object[]> ValidateLinkedRecipientData()
            {
                string firstName = "eqh fname";
                string lastName = "eqh lname";
                int recipientIndex = 30;
                RecipientRole recipientRole = RecipientRole.Approver;
                int signOrder = 40;
                RecipientAuth recipientAuth = RecipientAuth.Portal;
                yield return data(
                    new LinkedPlanRecipientEnvelopeQuery()
                    {
                        GrantQuery = new GrantQuery()
                        {
                            Id = 5
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid@email.com",
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.StockOption,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                    }
                );
                yield return data(
                    new LinkedPlanRecipientEnvelopeQuery()
                    {
                        GrantQuery = new GrantQuery()
                        {
                            Id = 5
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid@email.com",
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.RsAward,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                    }
                );
                yield return data(
                    new LinkedPlanRecipientEnvelopeQuery()
                    {
                        GrantQuery = new GrantQuery()
                        {
                            Id = 5
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "notvalidemail.com",
                            Id = 10,
                            FirstName = firstName,
                            LastName = lastName
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.StockOption,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {recipientAuth}."
                        }
                    }
                );
                yield return data(
                    new LinkedPlanRecipientEnvelopeQuery()
                    {
                        GrantQuery = new GrantQuery()
                        {
                            Id = 5
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "notvalidemail.com",
                            Id = 10,
                            FirstName = firstName,
                            LastName = lastName
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.RsAward,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {recipientAuth}."
                        }
                    }
                );
                foreach (var auth in Enums<RecipientAuth>().Where(a => a != RecipientAuth.Portal))
                {
                    yield return data(
                        new LinkedPlanRecipientEnvelopeQuery()
                        {
                            GrantQuery = new GrantQuery()
                            {
                                Id = 5
                            },
                            EquityHolder = new EquityHolderQuery()
                            {
                                Email = "valid@email.com",
                                Id = 10,
                                FirstName = firstName,
                                LastName = lastName
                            },
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                AuthType = auth,
                                PackageRecipientId = 20,
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = signOrder
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.RsAward,
                                PackageRecipientLinkId = 50
                            }
                        },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = $"{lastName}, {firstName}",
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole.ToString(),
                                SignOrder = signOrder,
                                ValidationMessage = $"Invalid authentication type. Participant Portal must be used for this recipient."
                            }
                        }
                    );
                    yield return data(
                        new LinkedPlanRecipientEnvelopeQuery()
                        {
                            GrantQuery = new GrantQuery()
                            {
                                Id = 5
                            },
                            EquityHolder = new EquityHolderQuery()
                            {
                                Email = "valid@email.com",
                                Id = 10,
                                FirstName = firstName,
                                LastName = lastName
                            },
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                AuthType = auth,
                                PackageRecipientId = 20,
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = signOrder
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                                PackageRecipientLinkId = 50
                            }
                        },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = $"{lastName}, {firstName}",
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole.ToString(),
                                SignOrder = signOrder,
                                ValidationMessage = $"Invalid authentication type. Participant Portal must be used for this recipient."
                            }
                        }
                    );
                }

                object[] data(LinkedPlanRecipientEnvelopeQuery LinkedPlanRecipientEnvelopeQuery, List<LinkedEnvelopeValidationDTO> linkedEnvelopeValidationDTOs)
                {
                    return new object[] { LinkedPlanRecipientEnvelopeQuery, linkedEnvelopeValidationDTOs };
                }
            }
        }

        public static class GetLinkedGrantPackageCodeEnvelopeValidations
        {
            public static IEnumerable<object[]> ValidateLinkedRecipientData()
            {
                string firstName = "eqh fname";
                string lastName = "eqh lname";
                int recipientIndex = 30;
                RecipientRole recipientRole = RecipientRole.Approver;
                int signOrder = 40;
                RecipientAuth recipientAuth = RecipientAuth.Portal;
                yield return data(
                    new LinkedGrantPackageCodeRecipientEnvelopeQuery()
                    {
                        GrantQuery = new GrantQuery()
                        {
                            Id = 5
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid@email.com",
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.StockOption,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                    }
                );
                yield return data(
                    new LinkedGrantPackageCodeRecipientEnvelopeQuery()
                    {
                        GrantQuery = new GrantQuery()
                        {
                            Id = 5
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid@email.com",
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.RsAward,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                    }
                );
                yield return data(
                    new LinkedGrantPackageCodeRecipientEnvelopeQuery()
                    {
                        GrantQuery = new GrantQuery()
                        {
                            Id = 5
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "notvalidemail.com",
                            Id = 10,
                            FirstName = firstName,
                            LastName = lastName
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.StockOption,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {recipientAuth}."
                        }
                    }
                );
                yield return data(
                    new LinkedGrantPackageCodeRecipientEnvelopeQuery()
                    {
                        GrantQuery = new GrantQuery()
                        {
                            Id = 5
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "notvalidemail.com",
                            Id = 10,
                            FirstName = firstName,
                            LastName = lastName
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.RsAward,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {recipientAuth}."
                        }
                    }
                );
                foreach (var auth in Enums<RecipientAuth>().Where(a => a != RecipientAuth.Portal))
                {
                    yield return data(
                        new LinkedGrantPackageCodeRecipientEnvelopeQuery()
                        {
                            GrantQuery = new GrantQuery()
                            {
                                Id = 5
                            },
                            EquityHolder = new EquityHolderQuery()
                            {
                                Email = "valid@email.com",
                                Id = 10,
                                FirstName = firstName,
                                LastName = lastName
                            },
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                AuthType = auth,
                                PackageRecipientId = 20,
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = signOrder
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.RsAward,
                                PackageRecipientLinkId = 50
                            }
                        },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = $"{lastName}, {firstName}",
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole.ToString(),
                                SignOrder = signOrder,
                                ValidationMessage = $"Invalid authentication type. Participant Portal must be used for this recipient."
                            }
                        }
                    );
                    yield return data(
                        new LinkedGrantPackageCodeRecipientEnvelopeQuery()
                        {
                            GrantQuery = new GrantQuery()
                            {
                                Id = 5
                            },
                            EquityHolder = new EquityHolderQuery()
                            {
                                Email = "valid@email.com",
                                Id = 10,
                                FirstName = firstName,
                                LastName = lastName
                            },
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                AuthType = auth,
                                PackageRecipientId = 20,
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = signOrder
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                                PackageRecipientLinkId = 50
                            }
                        },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = $"{lastName}, {firstName}",
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole.ToString(),
                                SignOrder = signOrder,
                                ValidationMessage = $"Invalid authentication type. Participant Portal must be used for this recipient."
                            }
                        }
                    );
                }

                object[] data(LinkedGrantPackageCodeRecipientEnvelopeQuery LinkedGrantPackageCodeRecipientEnvelopeQuery, List<LinkedEnvelopeValidationDTO> linkedEnvelopeValidationDTOs)
                {
                    return new object[] { LinkedGrantPackageCodeRecipientEnvelopeQuery, linkedEnvelopeValidationDTOs };
                }
            }
        }

        public static class GetLinkedDistributionGroupEnvelopeValidations
        {
            public static IEnumerable<object[]> ValidateLinkedRecipientData()
            {
                string firstName = "eqh fname";
                string lastName = "eqh lname";
                int recipientIndex = 30;
                RecipientRole recipientRole = RecipientRole.Approver;
                int signOrder = 40;
                yield return data(
                    new LinkedDistributionGroupEnvelopeRecipientQuery()
                    {
                        CompanyContactQuery = new CompanyContactQuery()
                        {
                            Id = 5,
                            RecipientAuth = RecipientAuth.EmailTwoFactor,
                            EquityHolderQuery = new EquityHolderQuery()
                            {
                                Email = "valid@email.com",
                                HomeCellPhone = null,
                                FirstName = firstName,
                                LastName = lastName,
                                Id = 10,
                            }
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid@email.com",
                            HomeCellPhone = null,
                            FirstName = firstName,
                            LastName = lastName,
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = default,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.CompanyContact,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                    }
                );
                yield return data(
                    new LinkedDistributionGroupEnvelopeRecipientQuery()
                    {
                        CompanyContactQuery = new CompanyContactQuery()
                        {
                            Id = 5,
                            RecipientAuth = RecipientAuth.EmailTwoFactor,
                            EquityHolderQuery = new EquityHolderQuery()
                            {
                                Email = "novalidemail.com",
                                HomeCellPhone = null,
                                FirstName = firstName,
                                LastName = lastName,
                                Id = 10,
                            }
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "novalidemail.com",
                            HomeCellPhone = null,
                            FirstName = firstName,
                            LastName = lastName,
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = default,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.CompanyContact,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.EmailTwoFactor}."
                        }
                    }
                );

                yield return data(
                    new LinkedDistributionGroupEnvelopeRecipientQuery()
                    {
                        CompanyContactQuery = new CompanyContactQuery()
                        {
                            Id = 5,
                            RecipientAuth = RecipientAuth.SmsTwoFactor,
                            EquityHolderQuery = new EquityHolderQuery()
                            {
                                Email = "valid@email.com",
                                HomeCellPhone = "1234567890",
                                FirstName = firstName,
                                LastName = lastName,
                                Id = 10,
                            }
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid@email.com",
                            HomeCellPhone = "1234567890",
                            FirstName = firstName,
                            LastName = lastName,
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = default,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.CompanyContact,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                    }
                );
                yield return data(
                    new LinkedDistributionGroupEnvelopeRecipientQuery()
                    {
                        CompanyContactQuery = new CompanyContactQuery()
                        {
                            Id = 5,
                            RecipientAuth = RecipientAuth.SmsTwoFactor,
                            EquityHolderQuery = new EquityHolderQuery()
                            {
                                Email = "novalidemail.com",
                                HomeCellPhone = "1234567890",
                                FirstName = firstName,
                                LastName = lastName,
                                Id = 10,
                            }
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "novalidemail.com",
                            HomeCellPhone = "1234567890",
                            FirstName = firstName,
                            LastName = lastName,
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = default,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.CompanyContact,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.SmsTwoFactor}."
                        }
                    }
                );
                yield return data(
                    new LinkedDistributionGroupEnvelopeRecipientQuery()
                    {
                        CompanyContactQuery = new CompanyContactQuery()
                        {
                            Id = 5,
                            RecipientAuth = RecipientAuth.SmsTwoFactor,
                            EquityHolderQuery = new EquityHolderQuery()
                            {
                                Email = "valid@email.com",
                                HomeCellPhone = "phone",
                                FirstName = firstName,
                                LastName = lastName,
                                Id = 10,
                            }
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid@email.com",
                            HomeCellPhone = "phone",
                            FirstName = firstName,
                            LastName = lastName,
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = default,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.CompanyContact,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid mobile phone. Valid mobile phone required for {RecipientAuth.SmsTwoFactor}."
                        }
                    }
                );

                yield return data(
                    new LinkedDistributionGroupEnvelopeRecipientQuery()
                    {
                        CompanyContactQuery = new CompanyContactQuery()
                        {
                            Id = 5,
                            RecipientAuth = RecipientAuth.Portal,
                            EquityHolderQuery = new EquityHolderQuery()
                            {
                                Email = "valid@email.com",
                                HomeCellPhone = null,
                                FirstName = firstName,
                                LastName = lastName,
                                Id = 10,
                            }
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid@email.com",
                            HomeCellPhone = null,
                            FirstName = firstName,
                            LastName = lastName,
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = default,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.CompanyContact,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                    }
                );
                yield return data(
                    new LinkedDistributionGroupEnvelopeRecipientQuery()
                    {
                        CompanyContactQuery = new CompanyContactQuery()
                        {
                            Id = 5,
                            RecipientAuth = RecipientAuth.Portal,
                            EquityHolderQuery = new EquityHolderQuery()
                            {
                                Email = "novalidemail.com",
                                HomeCellPhone = null,
                                FirstName = firstName,
                                LastName = lastName,
                                Id = 10,
                            }
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "novalidemail.com",
                            HomeCellPhone = null,
                            FirstName = firstName,
                            LastName = lastName,
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = default,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.CompanyContact,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.Portal}."
                        }
                    }
                );

                yield return data(
                    new LinkedDistributionGroupEnvelopeRecipientQuery()
                    {
                        CompanyContactQuery = new CompanyContactQuery()
                        {
                            Id = 5,
                            RecipientAuth = RecipientAuth.None,
                            EquityHolderQuery = new EquityHolderQuery()
                            {
                                Email = "novalidemail.com",
                                HomeCellPhone = null,
                                FirstName = firstName,
                                LastName = lastName,
                                Id = 10,
                            }
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "novalidemail.com",
                            HomeCellPhone = null,
                            FirstName = firstName,
                            LastName = lastName,
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = default,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.CompanyContact,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.None}."
                        }
                    }
                );
                yield return data(
                    new LinkedDistributionGroupEnvelopeRecipientQuery()
                    {
                        CompanyContactQuery = new CompanyContactQuery()
                        {
                            Id = 5,
                            RecipientAuth = RecipientAuth.None,
                            EquityHolderQuery = new EquityHolderQuery()
                            {
                                Email = "valid@email.com",
                                HomeCellPhone = null,
                                FirstName = firstName,
                                LastName = lastName,
                                Id = 10,
                            }
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid@email.com",
                            HomeCellPhone = null,
                            FirstName = firstName,
                            LastName = lastName,
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = default,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.CompanyContact,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                    }
                );

                // Contact info
                yield return data(
                    new LinkedDistributionGroupEnvelopeRecipientQuery()
                    {
                        CompanyContactQuery = new CompanyContactQuery()
                        {
                            Id = 5,
                            RecipientAuth = RecipientAuth.EmailTwoFactor,
                            CompanyContactInfoQuery = new CompanyContactInfoQuery()
                            {
                                EmailAddress = "valid@email.com",
                                FirstName = firstName,
                                LastName = lastName,
                                CellPhone = null
                            }
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = default,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.CompanyContact,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                    }
                );
                yield return data(
                    new LinkedDistributionGroupEnvelopeRecipientQuery()
                    {
                        CompanyContactQuery = new CompanyContactQuery()
                        {
                            Id = 5,
                            RecipientAuth = RecipientAuth.EmailTwoFactor,
                            CompanyContactInfoQuery = new CompanyContactInfoQuery()
                            {
                                EmailAddress = "notvalidemail.com",
                                FirstName = firstName,
                                LastName = lastName,
                                CellPhone = null
                            }
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = default,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.CompanyContact,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.EmailTwoFactor}."
                        }
                    }
                );

                yield return data(
                    new LinkedDistributionGroupEnvelopeRecipientQuery()
                    {
                        CompanyContactQuery = new CompanyContactQuery()
                        {
                            Id = 5,
                            RecipientAuth = RecipientAuth.SmsTwoFactor,
                            CompanyContactInfoQuery = new CompanyContactInfoQuery()
                            {
                                EmailAddress = "valid@email.com",
                                FirstName = firstName,
                                LastName = lastName,
                                CellPhone = "1234567890"
                            }
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = default,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.CompanyContact,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                    }
                );
                yield return data(
                    new LinkedDistributionGroupEnvelopeRecipientQuery()
                    {
                        CompanyContactQuery = new CompanyContactQuery()
                        {
                            Id = 5,
                            RecipientAuth = RecipientAuth.SmsTwoFactor,
                            CompanyContactInfoQuery = new CompanyContactInfoQuery()
                            {
                                EmailAddress = "novalidemail.com",
                                FirstName = firstName,
                                LastName = lastName,
                                CellPhone = "1234567890"
                            }
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = default,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.CompanyContact,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.SmsTwoFactor}."
                        }
                    }
                );
                yield return data(
                    new LinkedDistributionGroupEnvelopeRecipientQuery()
                    {
                        CompanyContactQuery = new CompanyContactQuery()
                        {
                            Id = 5,
                            RecipientAuth = RecipientAuth.SmsTwoFactor,
                            CompanyContactInfoQuery = new CompanyContactInfoQuery()
                            {
                                EmailAddress = "valid@email.com",
                                FirstName = firstName,
                                LastName = lastName,
                                CellPhone = "phone"
                            }
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = default,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.CompanyContact,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid mobile phone. Valid mobile phone required for {RecipientAuth.SmsTwoFactor}."
                        }
                    }
                );

                yield return data(
                    new LinkedDistributionGroupEnvelopeRecipientQuery()
                    {
                        CompanyContactQuery = new CompanyContactQuery()
                        {
                            Id = 5,
                            RecipientAuth = RecipientAuth.Portal,
                            CompanyContactInfoQuery = new CompanyContactInfoQuery()
                            {
                                EmailAddress = "valid@email.com",
                                FirstName = firstName,
                                LastName = lastName,
                                CellPhone = null
                            }
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = default,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.CompanyContact,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                    }
                );
                yield return data(
                    new LinkedDistributionGroupEnvelopeRecipientQuery()
                    {
                        CompanyContactQuery = new CompanyContactQuery()
                        {
                            Id = 5,
                            RecipientAuth = RecipientAuth.Portal,
                            CompanyContactInfoQuery = new CompanyContactInfoQuery()
                            {
                                EmailAddress = "novalidemail.com",
                                FirstName = firstName,
                                LastName = lastName,
                                CellPhone = null
                            }
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = default,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.CompanyContact,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.Portal}."
                        }
                    }
                );

                yield return data(
                    new LinkedDistributionGroupEnvelopeRecipientQuery()
                    {
                        CompanyContactQuery = new CompanyContactQuery()
                        {
                            Id = 5,
                            RecipientAuth = RecipientAuth.None,
                            CompanyContactInfoQuery = new CompanyContactInfoQuery()
                            {
                                EmailAddress = "novalidemail.com",
                                FirstName = firstName,
                                LastName = lastName,
                                CellPhone = null
                            }
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = default,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.CompanyContact,
                            PackageRecipientLinkId = 50
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.None}."
                        }
                    }
                );

                object[] data(LinkedDistributionGroupEnvelopeRecipientQuery LinkedDistributionGroupEnvelopeRecipientQuery, List<LinkedEnvelopeValidationDTO> linkedEnvelopeValidationDTOs)
                {
                    return new object[] { LinkedDistributionGroupEnvelopeRecipientQuery, linkedEnvelopeValidationDTOs };
                }
            }
        }

        public static class GetDocumentLibraryList
        {
            public static IEnumerable<object[]> Should_Filter_Data()
            {
                return data().Select(d => new object[] { d });
                IEnumerable<FilterData<DocumentLibraryDocumentQuery>> data()
                {
                    int id = 0;
                    var attachData = new (string, string)[] { ("abc", "def"), ("ABC", "DEF"), ("def", "abc"), ("DEF", "ABC"), ("ghi", "def"), ("GHI", "DEF") }.Select(s => new DocumentLibraryDocumentQuery()
                    {
                        CompanyContact = new CompanyContactQuery() { EquityHolderQuery = new EquityHolderQuery() { FirstName = s.Item1, LastName = s.Item2 } },
                        DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery()
                        {
                            EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery() { LinkType = RecipientLinkType.CompanyContact },
                            EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery() { SignedDoc = new DocumentQuery() { Id = 1 } }
                        },
                        PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }
                    })
                    .Concat(new (string, string)[] { ("abc", "def"), ("ABC", "DEF"), ("def", "abc"), ("DEF", "ABC"), ("ghi", "def"), ("GHI", "DEF") }
                    .Select(s => new DocumentLibraryDocumentQuery()
                    {
                        CompanyContact = new CompanyContactQuery() { CompanyContactInfoQuery = new CompanyContactInfoQuery() { FirstName = s.Item1, LastName = s.Item2 } },
                        DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery()
                        {
                            EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery() { LinkType = RecipientLinkType.CompanyContact },
                            EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery() { SignedDoc = new DocumentQuery() { Id = 1 } }
                        },
                        PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }
                    }))
                    .Concat(new string[] { "abc", "ABC", "def" }.Select(s => new DocumentLibraryDocumentQuery()
                    {
                        EquityHolder = new EquityHolderQuery() { EquityHolderCode = s },
                        DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery()
                        {
                            EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery() { LinkType = RecipientLinkType.EquityHolder },
                            EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery() { SignedDoc = new DocumentQuery() { Id = 1 } }
                        },
                        PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }
                    }))
                    .Concat(new string[] { "abc", "ABC", "def" }.Select(s => new DocumentLibraryDocumentQuery()
                    {
                        EquityHolder = new EquityHolderQuery() { EquityHolderCode = s },
                        DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery()
                        {
                            PackageRecipientLinkQuery = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.EquityHolder },
                            PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery() { Id = 1 } }
                        },
                        PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }
                    }))
                    .Concat(new int[] { 1, 2, 3 }.Select(s => new DocumentLibraryDocumentQuery()
                    {
                        Exercise = new StockOptionExerciseQuery() { Id = s },
                        DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery()
                        {
                            EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery() { LinkType = RecipientLinkType.Exercise },
                            EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery() { SignedDoc = new DocumentQuery() { Id = 1 } }
                        },
                        PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }
                    }))
                    .Concat(new string[] { "abc", "ABC", "def" }.Select(s => new DocumentLibraryDocumentQuery()
                    {
                        RsAward = new GrantQuery() { GrantNumber = s },
                        DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery()
                        {
                            EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery() { LinkType = RecipientLinkType.RsAward },
                            EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery() { SignedDoc = new DocumentQuery() { Id = 1 } }
                        },
                        PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }
                    }))
                    .Concat(new string[] { "abc", "ABC", "def" }.Select(s => new DocumentLibraryDocumentQuery()
                    {
                        RsAward = new GrantQuery() { GrantNumber = s },
                        DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery()
                        {
                            PackageRecipientLinkQuery = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.RsAward },
                            PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery() { Id = 1 } }
                        },
                        PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }
                    }))
                    .Concat(new string[] { "abc", "ABC", "def" }.Select(s => new DocumentLibraryDocumentQuery()
                    {
                        StockOption = new GrantQuery() { GrantNumber = s },
                        DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery()
                        {
                            EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery() { LinkType = RecipientLinkType.StockOption },
                            EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery() { SignedDoc = new DocumentQuery() { Id = 1 } }
                        },
                        PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }
                    }))
                    .Concat(new string[] { "abc", "ABC", "def" }.Select(s => new DocumentLibraryDocumentQuery()
                    {
                        StockOption = new GrantQuery() { GrantNumber = s },
                        DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery()
                        {
                            PackageRecipientLinkQuery = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.StockOption },
                            PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery() { Id = 1 } }
                        },
                        PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }
                    }))
                    .ToList();
                    yield return new FilterData<DocumentLibraryDocumentQuery>()
                    {
                        Data = attachData,
                        Expected = attachData.Where(ad => ((ad.CompanyContact?.EquityHolderQuery != null ? ad.CompanyContact.EquityHolderQuery.FirstName + ad.CompanyContact.EquityHolderQuery.LastName : null) ??
                            (ad.CompanyContact?.CompanyContactInfoQuery != null ? ad.CompanyContact.CompanyContactInfoQuery.FirstName + ad.CompanyContact.CompanyContactInfoQuery.LastName : null) ??
                            ad.Exercise?.Id.ToString() ??
                            ad.EquityHolder?.EquityHolderCode ??
                            ad.RsAward?.GrantNumber ??
                            ad.StockOption?.GrantNumber).ToUpper().Contains("B")).ToList(),
                        Filter = new Dictionary<string, List<string>>() { { nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), new List<string>() { "b" } } },
                        TestName = $"Filter {++id}"
                    };
                    yield return new FilterData<DocumentLibraryDocumentQuery>()
                    {
                        Data = attachData,
                        Expected = attachData.Where(ad => ((ad.CompanyContact?.EquityHolderQuery != null ? ad.CompanyContact.EquityHolderQuery.FirstName + ad.CompanyContact.EquityHolderQuery.LastName : null) ??
                            (ad.CompanyContact?.CompanyContactInfoQuery != null ? ad.CompanyContact.CompanyContactInfoQuery.FirstName + ad.CompanyContact.CompanyContactInfoQuery.LastName : null) ??
                            ad.Exercise?.Id.ToString() ??
                            ad.EquityHolder?.EquityHolderCode ??
                            ad.RsAward?.GrantNumber ??
                            ad.StockOption?.GrantNumber).ToUpper().Contains("B")).ToList(),
                        Filter = new Dictionary<string, List<string>>() { { nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), new List<string>() { "B" } } },
                        TestName = $"Filter {++id}"
                    };

                    foreach (RecipientLinkType e in Enums<RecipientLinkType>())
                    {
                        yield return new FilterData<DocumentLibraryDocumentQuery>()
                        {
                            Data = attachData,
                            Expected = attachData.Where(ad => ad.DocumentLibraryEnvelopeDocumentQuery?.EnvelopeRecipientLink.LinkType == e || ad.DocumentLibraryPackageDocumentQuery?.PackageRecipientLinkQuery.LinkType == e).ToList(),
                            Filter = new Dictionary<string, List<string>>() { { nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), new List<string>() { e.ToString() } } },
                            TestName = $"Filter {++id}"
                        };
                    }

                    foreach (RecipientLinkType e in Enums<RecipientLinkType>())
                    {
                        yield return new FilterData<DocumentLibraryDocumentQuery>()
                        {
                            Data = attachData,
                            Expected = attachData.Where(ad => ad.DocumentLibraryEnvelopeDocumentQuery?.EnvelopeRecipientLink.LinkType == e ||
                                ad.DocumentLibraryPackageDocumentQuery?.PackageRecipientLinkQuery.LinkType == e ||
                                ((ad.CompanyContact?.EquityHolderQuery != null ? ad.CompanyContact.EquityHolderQuery.FirstName + ad.CompanyContact.EquityHolderQuery.LastName : null) ??
                                (ad.CompanyContact?.CompanyContactInfoQuery != null ? ad.CompanyContact.CompanyContactInfoQuery.FirstName + ad.CompanyContact.CompanyContactInfoQuery.LastName : null) ??
                                ad.Exercise?.Id.ToString() ??
                                ad.EquityHolder?.EquityHolderCode ??
                                ad.RsAward?.GrantNumber ??
                                ad.StockOption?.GrantNumber).ToUpper().Contains("B")).ToList(),
                            Filter = new Dictionary<string, List<string>>() { { nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), new List<string>() { e.ToString(), "b" } } },
                            TestName = $"Filter {++id}"
                        };
                    }

                    yield return new FilterData<DocumentLibraryDocumentQuery>()
                    {
                        Data = attachData,
                        Expected = attachData,
                        Filter = new Dictionary<string, List<string>>() { { nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), Enums<RecipientLinkType>().Select(e => e.ToString()).ToList() } },
                        TestName = $"Filter {++id}"
                    };

                    yield return SimpleFilter_String<DocumentLibraryDocumentQuery>($"Filter {++id}", nameof(EnvelopeDocumentLibraryDTO.Category),
                        s => new DocumentLibraryDocumentQuery()
                        {
                            DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery()
                            {
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery() { SignedDoc = new DocumentQuery() { Category = s, Id = 1 } }
                            },
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }
                        });

                    yield return SimpleFilter_String<DocumentLibraryDocumentQuery>($"Filter {++id}", nameof(EnvelopeDocumentLibraryDTO.Category),
                        s => new DocumentLibraryDocumentQuery()
                        {
                            DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery()
                            {
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery() { Category = s, Id = 1 } }
                            },
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }
                        });

                    yield return new FilterData<DocumentLibraryDocumentQuery>()
                    {
                        Data = new List<DocumentLibraryDocumentQuery>()
                        {
                            new DocumentLibraryDocumentQuery() { DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery() { SignedDoc = new DocumentQuery() { Prefix = "abc", Code = 1, Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery() { DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery() { SignedDoc = new DocumentQuery() { Prefix = "ABC", Code = 1, Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery() { DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery() { SignedDoc = new DocumentQuery() { Prefix = "def", Code = 1 , Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery() { Prefix = "abc", Code = 1 , Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }},
                            new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery() { Prefix = "ABC", Code = 1, Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }},
                            new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery() { Prefix = "def", Code = 1 , Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }},
                        },
                        Expected = new List<DocumentLibraryDocumentQuery>()
                        {
                            new DocumentLibraryDocumentQuery() { DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery() { SignedDoc = new DocumentQuery() { Prefix = "abc", Code = 1, Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery() { DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery() { SignedDoc = new DocumentQuery() { Prefix = "ABC", Code = 1, Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery() { Prefix = "abc", Code = 1 , Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }},
                            new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery() { Prefix = "ABC", Code = 1, Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }},
                        },
                        Filter = new Dictionary<string, List<string>>() { { nameof(EnvelopeDocumentLibraryDTO.DocumentCode).FormatCamelCase(), new List<string>() { "b" } } },
                        TestName = $"Filter {++id}"
                    };
                    yield return new FilterData<DocumentLibraryDocumentQuery>()
                    {
                        Data = new List<DocumentLibraryDocumentQuery>()
                        {
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "abc", Code = 1, Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "ABC", Code = 2 , Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "def", Code = 1 , Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery(){ Prefix = "abc", Code = 1, Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }},
                            new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery(){ Prefix = "ABC", Code = 2 , Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }},
                            new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery(){ Prefix = "def", Code = 1 , Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }},
                        },
                        Expected = new List<DocumentLibraryDocumentQuery>()
                        {
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery= new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "abc", Code = 1, Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery= new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "def", Code = 1, Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature } },
                            new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery(){ Prefix = "abc", Code = 1 , Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }},
                            new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery(){ Prefix = "def", Code = 1, Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }},
                        },
                        Filter = new Dictionary<string, List<string>>() { { nameof(EnvelopeDocumentLibraryDTO.DocumentCode).FormatCamelCase(), new List<string>() { "1" } } },
                        TestName = $"Filter {++id}"
                    };
                    yield return new FilterData<DocumentLibraryDocumentQuery>()
                    {
                        Data = new List<DocumentLibraryDocumentQuery>()
                        {
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new  DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "abc", Code = 1, Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new  DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "ABC", Code = 2, Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new  DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "def", Code = 1, Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature } },

                            new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery(){ Prefix = "abc", Code = 1 , Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }},
                            new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery(){ Prefix = "ABC", Code = 2, Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }},
                            new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery(){ Prefix = "def", Code = 1, Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone } },
                        },
                        Expected = new List<DocumentLibraryDocumentQuery>()
                        {
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "abc", Code = 1 , Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},

                            new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery(){ Prefix = "abc", Code = 1, Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }},
                        },
                        Filter = new Dictionary<string, List<string>>() { { nameof(EnvelopeDocumentLibraryDTO.DocumentCode).FormatCamelCase(), new List<string>() { "abc00000001" } } },
                        TestName = $"Filter {++id}"
                    };
                    yield return new FilterData<DocumentLibraryDocumentQuery>()
                    {
                        Data = new List<DocumentLibraryDocumentQuery>()
                        {
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "abc", Code = 1 , Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "ABC", Code = 2 , Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature } },
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "def", Code = 1 , Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature } },

                            new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery(){ Prefix = "abc", Code = 1 , Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone } },
                            new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery(){ Prefix = "ABC", Code = 2, Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone } },
                            new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery(){ Prefix = "def", Code = 1 , Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone } },
                        },
                        Expected = new List<DocumentLibraryDocumentQuery>()
                        {
                        },
                        Filter = new Dictionary<string, List<string>>() { { nameof(EnvelopeDocumentLibraryDTO.DocumentCode).FormatCamelCase(), new List<string>() { "abc000000001" } } },
                        TestName = $"Filter {++id}"
                    };

                    yield return SimpleFilter_String<DocumentLibraryDocumentQuery>($"Filter {++id}", nameof(EnvelopeDocumentLibraryDTO.DocumentFriendlyName),
                        s => new DocumentLibraryDocumentQuery()
                        {
                            DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery()
                            {
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery() { SignedDoc = new DocumentQuery() { Title = s, Id = 1 } }
                            },
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }
                        });
                    yield return SimpleFilter_String<DocumentLibraryDocumentQuery>($"Filter {++id}", nameof(EnvelopeDocumentLibraryDTO.DocumentFriendlyName),
                        s => new DocumentLibraryDocumentQuery()
                        {
                            DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery()
                            {
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery() { Title = s, Id = 1 } }
                            },
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }
                        });


                    yield return new FilterData<DocumentLibraryDocumentQuery>()
                    {
                        Data = new List<DocumentLibraryDocumentQuery>()
                        {
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 1 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 2 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 3 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery(){ Id = 1 } } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }},
                        },
                        Expected = new List<DocumentLibraryDocumentQuery>()
                        {
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 2 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature } },
                        },
                        Filter = new Dictionary<string, List<string>>() { { nameof(EnvelopeDocumentLibraryDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "2" } } },
                        TestName = $"Filter {++id}"
                    };
                    yield return new FilterData<DocumentLibraryDocumentQuery>()
                    {
                        Data = new List<DocumentLibraryDocumentQuery>()
                        {
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 1 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 2 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 3 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery(){ Id = 1 } } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }},
                        },
                        Expected = new List<DocumentLibraryDocumentQuery>()
                        {
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 1 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 2 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature } },
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 3 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature } },
                        },
                        Filter = new Dictionary<string, List<string>>() { { nameof(EnvelopeDocumentLibraryDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "en" } } },
                        TestName = $"Filter {++id}"
                    };
                    yield return new FilterData<DocumentLibraryDocumentQuery>()
                    {
                        Data = new List<DocumentLibraryDocumentQuery>()
                        {
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 1 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 2 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 3 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature } },
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery(){ Id = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone } },
                        },
                        Expected = new List<DocumentLibraryDocumentQuery>()
                        {
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery=new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 1 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature } },
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery=new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 2 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature } },
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery=new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 3 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature } },
                        },
                        Filter = new Dictionary<string, List<string>>() { { nameof(EnvelopeDocumentLibraryDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "env-" } } },
                        TestName = $"Filter {++id}"
                    };
                    yield return new FilterData<DocumentLibraryDocumentQuery>()
                    {
                        Data = new List<DocumentLibraryDocumentQuery>()
                        {
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 1 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 2 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature } },
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 3 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature } },
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery(){ Id = 1 } } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }},
                        },
                        Expected = new List<DocumentLibraryDocumentQuery>()
                        {
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 3 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature } },
                        },
                        Filter = new Dictionary<string, List<string>>() { { nameof(EnvelopeDocumentLibraryDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "env-3" } } },
                        TestName = $"Filter {++id}"
                    };
                    yield return new FilterData<DocumentLibraryDocumentQuery>()
                    {
                        Data = new List<DocumentLibraryDocumentQuery>()
                        {
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 1 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature } },
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 2 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 3 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery(){ Id = 1 } } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }},
                        },
                        Expected = new List<DocumentLibraryDocumentQuery>()
                        {
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 3 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                        },
                        Filter = new Dictionary<string, List<string>>() { { nameof(EnvelopeDocumentLibraryDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "ENV-3" } } },
                        TestName = $"Filter {++id}"
                    };
                    yield return new FilterData<DocumentLibraryDocumentQuery>()
                    {
                        Data = new List<DocumentLibraryDocumentQuery>()
                        {
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 1 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 2 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){
                                EnvelopeQuery = new PackageEnvelopeQuery(){SequenceNumber = 3 }, EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){Id  = 1 } } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature } },
                            new DocumentLibraryDocumentQuery(){ DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery(){
                                PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery(){ Id = 1 } } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }},
                        },
                        Expected = new List<DocumentLibraryDocumentQuery>()
                        {
                        },
                        Filter = new Dictionary<string, List<string>>() { { nameof(EnvelopeDocumentLibraryDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "enve-3" } } },
                        TestName = $"Filter {++id}"
                    };

                    foreach (var testCase in EnumFilter<DocumentLibraryDocumentQuery, EnvelopeStatus>($"Filter {++id}", nameof(EnvelopeDocumentLibraryDTO.EnvelopeStatus),
                        s => new DocumentLibraryDocumentQuery()
                        {
                            DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery()
                            {
                                EnvelopeQuery = new PackageEnvelopeQuery() { EnvelopeStatus = s },
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery() { SignedDoc = new DocumentQuery() { Id = 1 } }
                            },
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }
                        }))
                    {
                        yield return testCase;
                    }

                    foreach (var testCase in DateFilter<DocumentLibraryDocumentQuery>(nameof(EnvelopeDocumentLibraryDTO.EnvelopeStatusDate),
                        s => new DocumentLibraryDocumentQuery()
                        {
                            DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery()
                            {
                                EnvelopeQuery = new PackageEnvelopeQuery() { EnvelopeStatusLastModDateTime = s },
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery() { SignedDoc = new DocumentQuery() { Id = 1 } }
                            },
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }
                        }, $"Filter {++id} - "))
                    {
                        yield return testCase;
                    }

                    yield return SimpleFilter_String<DocumentLibraryDocumentQuery>($"Filter {++id}", nameof(EnvelopeDocumentLibraryDTO.PackageName),
                        s => new DocumentLibraryDocumentQuery()
                        {
                            PackageQuery = new DocumentPackageQuery() { Name = s, PackageType = PackageType.Signature },
                            DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery()
                            {
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery() { SignedDoc = new DocumentQuery() { Id = 1 } }
                            }
                        });

                    foreach (var testCase in EnumFilter<DocumentLibraryDocumentQuery, PackageType>($"Filter {++id}", nameof(EnvelopeDocumentLibraryDTO.PackageType),
                        s => new DocumentLibraryDocumentQuery()
                        {
                            PackageQuery = new DocumentPackageQuery() { PackageType = s },
                            DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery()
                            {
                                EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery() { SignedDoc = new DocumentQuery() { Id = 1 } }
                            }
                        }))
                    {
                        yield return testCase;
                    }
                }
            }

            public static IEnumerable<object[]> Should_Sort_Data()
            {
                return data().Select(d => new object[] { d });
                IEnumerable<SortData<DocumentLibraryDocumentQuery>> data()
                {
                    return SortData<DocumentLibraryDocumentQuery>(nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier),
                        d => (d.DocumentLibraryEnvelopeDocumentQuery?.EnvelopeRecipientLink.LinkType ?? d.DocumentLibraryPackageDocumentQuery?.PackageRecipientLinkQuery.LinkType,
                        d.CompanyContact?.EquityHolderQuery != null ? d.CompanyContact.EquityHolderQuery.LastName + d.CompanyContact.EquityHolderQuery.FirstName :
                             d.CompanyContact?.CompanyContactInfoQuery != null ? d.CompanyContact.CompanyContactInfoQuery.LastName + d.CompanyContact.CompanyContactInfoQuery.FirstName :
                             d.EquityHolder != null ? d.EquityHolder.EquityHolderCode :
                             d.Exercise != null ? d.Exercise.Id.ToString() :
                             d.RsAward != null ? d.RsAward.GrantNumber :
                             d.StockOption != null ? d.StockOption.GrantNumber :
                               null),
                        new List<DocumentLibraryDocumentQuery>()
                        {
                            new DocumentLibraryDocumentQuery(){CompanyContact = new CompanyContactQuery(){ EquityHolderQuery = new EquityHolderQuery(){EquityHolderCode = "b"}},
                                DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery(){ LinkType = RecipientLinkType.CompanyContact } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){CompanyContact = new CompanyContactQuery(){ EquityHolderQuery = new EquityHolderQuery(){EquityHolderCode = "a"}},
                                DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery(){ LinkType = RecipientLinkType.CompanyContact } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){CompanyContact = new CompanyContactQuery(){ EquityHolderQuery = new EquityHolderQuery(){EquityHolderCode = "c"}},
                               DocumentLibraryEnvelopeDocumentQuery=new DocumentLibraryEnvelopeDocumentQuery(){ EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery(){ LinkType = RecipientLinkType.CompanyContact } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){CompanyContact = new CompanyContactQuery(){CompanyContactInfoQuery = new CompanyContactInfoQuery(){ FirstName = "b", LastName = "b" } },
                                DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery(){ LinkType = RecipientLinkType.CompanyContact } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){CompanyContact = new CompanyContactQuery(){CompanyContactInfoQuery = new CompanyContactInfoQuery(){ FirstName = "b", LastName = "a" } },
                                DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery(){ LinkType = RecipientLinkType.CompanyContact } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){CompanyContact = new CompanyContactQuery(){CompanyContactInfoQuery = new CompanyContactInfoQuery(){ FirstName = "b", LastName = "c" } },
                                DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery(){ LinkType = RecipientLinkType.CompanyContact } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){CompanyContact = new CompanyContactQuery(){CompanyContactInfoQuery = new CompanyContactInfoQuery(){ FirstName = "a", LastName = "b" } },
                                DocumentLibraryEnvelopeDocumentQuery=new DocumentLibraryEnvelopeDocumentQuery(){EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery(){ LinkType = RecipientLinkType.CompanyContact } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){CompanyContact = new CompanyContactQuery(){CompanyContactInfoQuery = new CompanyContactInfoQuery(){ FirstName = "a", LastName = "a" } },
                                DocumentLibraryEnvelopeDocumentQuery = new  DocumentLibraryEnvelopeDocumentQuery(){EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery(){ LinkType = RecipientLinkType.CompanyContact } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){CompanyContact = new CompanyContactQuery(){CompanyContactInfoQuery = new CompanyContactInfoQuery(){ FirstName = "a", LastName = "c" } },
                                DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery(){ LinkType = RecipientLinkType.CompanyContact } },
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){CompanyContact = new CompanyContactQuery(){CompanyContactInfoQuery = new CompanyContactInfoQuery(){ FirstName = "c", LastName = "b" } },
                                DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery(){ LinkType = RecipientLinkType.CompanyContact } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){CompanyContact = new CompanyContactQuery(){CompanyContactInfoQuery = new CompanyContactInfoQuery(){ FirstName = "c", LastName = "a" } },
                                DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery(){EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery(){ LinkType = RecipientLinkType.CompanyContact } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                            new DocumentLibraryDocumentQuery(){CompanyContact = new CompanyContactQuery(){CompanyContactInfoQuery = new CompanyContactInfoQuery(){ FirstName = "c", LastName = "c" } },
                                DocumentLibraryEnvelopeDocumentQuery =new DocumentLibraryEnvelopeDocumentQuery(){EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery(){ LinkType = RecipientLinkType.CompanyContact } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }},
                        }
                        .Concat(new string[] { "f", "e", "g" }.Select(s => new DocumentLibraryDocumentQuery()
                        {
                            EquityHolder = new EquityHolderQuery() { EquityHolderCode = s },
                            DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery() { EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery() { LinkType = RecipientLinkType.EquityHolder } },
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }
                        }))
                        .Concat(new string[] { "f", "e", "g" }.Select(s => new DocumentLibraryDocumentQuery()
                        {
                            EquityHolder = new EquityHolderQuery() { EquityHolderCode = s },
                            DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery() { PackageRecipientLinkQuery = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.EquityHolder } },
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }
                        }))
                        .Concat(new int[] { 3, 1, 2 }.Select(s => new DocumentLibraryDocumentQuery()
                        {
                            Exercise = new StockOptionExerciseQuery() { Id = s },
                            DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery() { EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery() { LinkType = RecipientLinkType.Exercise } },
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }
                        }))
                        .Concat(new string[] { "b", "a", "c" }.Select(s => new DocumentLibraryDocumentQuery()
                        {
                            RsAward = new GrantQuery() { GrantNumber = s },
                            DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery() { EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery() { LinkType = RecipientLinkType.RsAward } },
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }
                        }))
                        .Concat(new string[] { "b", "a", "c" }.Select(s => new DocumentLibraryDocumentQuery()
                        {
                            RsAward = new GrantQuery() { GrantNumber = s },
                            DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery() { PackageRecipientLinkQuery = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.RsAward } },
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }
                        }))
                        .Concat(new string[] { "b", "a", "c" }.Select(s => new DocumentLibraryDocumentQuery()
                        {
                            StockOption = new GrantQuery() { GrantNumber = s },
                            DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery() { EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery() { LinkType = RecipientLinkType.StockOption } },
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }
                        }))
                        .Concat(new string[] { "b", "a", "c" }.Select(s => new DocumentLibraryDocumentQuery()
                        {
                            StockOption = new GrantQuery() { GrantNumber = s },
                            DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery() { PackageRecipientLinkQuery = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.StockOption } },
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }
                        }))
                        .ToList()
                    )
                    .Concat(StringSort(nameof(EnvelopeDocumentLibraryDTO.Category), d => d.DocumentLibraryEnvelopeDocumentQuery.EnvelopeDocumentQuery.SignedDoc.Category,
                        s => new DocumentLibraryDocumentQuery()
                        {
                            DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery() { EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery() { SignedDoc = new DocumentQuery() { Category = s } } },
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }
                        }))
                    .Concat(StringSort(nameof(EnvelopeDocumentLibraryDTO.Category), d => d.DocumentLibraryPackageDocumentQuery.PackageDocumentQuery.SignedDoc.Category,
                        s => new DocumentLibraryDocumentQuery()
                        {
                            DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery() { PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery() { Category = s } } },
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }
                        }))
                    .Concat(SortData<DocumentLibraryDocumentQuery>(nameof(EnvelopeDocumentLibraryDTO.DocumentCode), d => (d.DocumentLibraryEnvelopeDocumentQuery.EnvelopeDocumentQuery.SignedDoc.Prefix, d.DocumentLibraryEnvelopeDocumentQuery.EnvelopeDocumentQuery.SignedDoc.Code), new List<DocumentLibraryDocumentQuery>()
                    {
                        new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery=new DocumentLibraryEnvelopeDocumentQuery(){EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "c", Code = 3 } } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }} ,
                        new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery=new DocumentLibraryEnvelopeDocumentQuery(){EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "c", Code = 2 } } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }} ,
                        new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery=new DocumentLibraryEnvelopeDocumentQuery(){EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "c", Code = 1 } } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }} ,
                        new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery=new DocumentLibraryEnvelopeDocumentQuery(){EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "a", Code = 3 } } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }} ,
                        new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery=new DocumentLibraryEnvelopeDocumentQuery(){EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "a", Code = 2 } } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }} ,
                        new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery=new DocumentLibraryEnvelopeDocumentQuery(){EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "a", Code = 1 } } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }} ,
                        new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery=new DocumentLibraryEnvelopeDocumentQuery(){EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "b", Code = 3 } } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }} ,
                        new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery=new DocumentLibraryEnvelopeDocumentQuery(){EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "b", Code = 2 } } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }} ,
                        new DocumentLibraryDocumentQuery(){ DocumentLibraryEnvelopeDocumentQuery=new DocumentLibraryEnvelopeDocumentQuery(){EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "b", Code = 1 } } } ,
                                PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }} ,
                    }))
                    .Concat(SortData<DocumentLibraryDocumentQuery>(nameof(EnvelopeDocumentLibraryDTO.DocumentCode), d => (d.DocumentLibraryPackageDocumentQuery.PackageDocumentQuery.SignedDoc.Prefix, d.DocumentLibraryPackageDocumentQuery.PackageDocumentQuery.SignedDoc.Code), new List<DocumentLibraryDocumentQuery>()
                    {
                        new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery() { PackageDocumentQuery = new PackageDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "c", Code = 3 } } } ,
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }} ,
                        new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery() { PackageDocumentQuery = new PackageDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "c", Code = 2 } } } ,
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }} ,
                        new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery() { PackageDocumentQuery = new PackageDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "c", Code = 1 } } } ,
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }} ,
                        new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery() { PackageDocumentQuery = new PackageDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "a", Code = 3 } } } ,
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }} ,
                        new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery() { PackageDocumentQuery = new PackageDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "a", Code = 2 } } } ,
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }} ,
                        new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery() { PackageDocumentQuery = new PackageDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "a", Code = 1 } } } ,
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }} ,
                        new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery() { PackageDocumentQuery = new PackageDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "b", Code = 3 } } } ,
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }} ,
                        new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery() { PackageDocumentQuery = new PackageDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "b", Code = 2 } } } ,
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }} ,
                        new DocumentLibraryDocumentQuery() { DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery() { PackageDocumentQuery = new PackageDocumentQuery(){ SignedDoc = new DocumentQuery(){ Prefix = "b", Code = 1 } } } ,
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }} ,
                    }))
                    .Concat(StringSort(nameof(EnvelopeDocumentLibraryDTO.DocumentFriendlyName), d => d.DocumentLibraryEnvelopeDocumentQuery.EnvelopeDocumentQuery.SignedDoc.Title,
                        s => new DocumentLibraryDocumentQuery()
                        {
                            DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery() { EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery() { SignedDoc = new DocumentQuery() { Title = s } } },
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }
                        }))
                    .Concat(StringSort(nameof(EnvelopeDocumentLibraryDTO.DocumentFriendlyName), d => d.DocumentLibraryPackageDocumentQuery.PackageDocumentQuery.SignedDoc.Title,
                        s => new DocumentLibraryDocumentQuery()
                        {
                            DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery() { PackageDocumentQuery = new PackageDocumentQuery() { SignedDoc = new DocumentQuery() { Title = s } } },
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.StandAlone }
                        }))
                    .Concat(NumberSort(nameof(EnvelopeDocumentLibraryDTO.EnvelopeCode), d => d.DocumentLibraryEnvelopeDocumentQuery.EnvelopeQuery.SequenceNumber,
                        s => new DocumentLibraryDocumentQuery()
                        {
                            DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery() { EnvelopeQuery = new PackageEnvelopeQuery() { SequenceNumber = s } },
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }
                        }))
                    .Concat(EnumSort<DocumentLibraryDocumentQuery, EnvelopeStatus>(nameof(EnvelopeDocumentLibraryDTO.EnvelopeStatus), d => d.DocumentLibraryEnvelopeDocumentQuery.EnvelopeQuery.EnvelopeStatus,
                        e => new DocumentLibraryDocumentQuery()
                        {
                            DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery() { EnvelopeQuery = new PackageEnvelopeQuery() { EnvelopeStatus = e } },
                            PackageQuery = new DocumentPackageQuery() { PackageType = PackageType.Signature }
                        }))
                    .Concat(StringSort(nameof(EnvelopeDocumentLibraryDTO.PackageName), d => d.PackageQuery.Name,
                        s => new DocumentLibraryDocumentQuery() { PackageQuery = new DocumentPackageQuery() { Name = s } }))
                    .Concat(EnumSort<DocumentLibraryDocumentQuery, PackageType>(nameof(EnvelopeDocumentLibraryDTO.PackageType), d => d.PackageQuery.PackageType,
                        e => new DocumentLibraryDocumentQuery() { PackageQuery = new DocumentPackageQuery() { PackageType = e } }))
                    ;
                }
            }

            public static IEnumerable<object[]> Should_SelectData_Data()
            {
                return data().Select(d => new object[] { d.data, d.expected });
                IEnumerable<(DocumentLibraryDocumentQuery data, DocumentManagementService.EnvelopeDocumentLibraryDtoQuery expected)> data()
                {
                    yield return Map(new DocumentLibraryDocumentQuery()
                    {
                        DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery()
                        {
                            EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery()
                            {
                                Id = 10,
                                SignedDoc = new DocumentQuery { Category = "doc cat", Code = 15, ContentType = "ct", Data = null, Id = 20, Title = "doc name", Prefix = "doc prefix" }
                            },
                            EnvelopeQuery = new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = EnvelopeStatus.Completed,
                                EnvelopeStatusLastModDateTime = DateTimeOffset.Now,
                                SequenceNumber = 25,
                            },
                            EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.CompanyContact,
                            },
                        },
                        PackageQuery = new DocumentPackageQuery()
                        {
                            Name = "pack name",
                            PackageType = PackageType.CertificateRepresentation
                        },
                        CompanyContact = new CompanyContactQuery()
                        {
                            EquityHolderQuery = new EquityHolderQuery()
                            {
                                FirstName = "fname",
                                LastName = "lname"
                            }
                        }
                    }, "lname, fname");
                    yield return Map(new DocumentLibraryDocumentQuery()
                    {
                        DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery()
                        {
                            EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery()
                            {
                                Id = 10,
                                SignedDoc = new DocumentQuery { Category = "doc cat", Code = 15, ContentType = "ct", Data = null, Id = 20, Title = "doc name", Prefix = "doc prefix" }
                            },
                            EnvelopeQuery = new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = EnvelopeStatus.Completed,
                                EnvelopeStatusLastModDateTime = DateTimeOffset.Now,
                                SequenceNumber = 25,
                            },
                            EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.CompanyContact,
                            },
                        },
                        PackageQuery = new DocumentPackageQuery()
                        {
                            Name = "pack name",
                            PackageType = PackageType.CertificateRepresentation
                        },
                        CompanyContact = new CompanyContactQuery()
                        {
                            CompanyContactInfoQuery = new CompanyContactInfoQuery()
                            {
                                FirstName = "fname",
                                LastName = "lname"
                            }
                        }
                    }, "lname, fname");
                    yield return Map(new DocumentLibraryDocumentQuery()
                    {
                        DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery()
                        {
                            EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery()
                            {
                                Id = 10,
                                SignedDoc = new DocumentQuery { Category = "doc cat", Code = 15, ContentType = "ct", Data = null, Id = 20, Title = "doc name", Prefix = "doc prefix" }
                            },
                            EnvelopeQuery = new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = EnvelopeStatus.Completed,
                                EnvelopeStatusLastModDateTime = DateTimeOffset.Now,
                                SequenceNumber = 25,
                            },
                            EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.EquityHolder,
                            },
                        },
                        PackageQuery = new DocumentPackageQuery()
                        {
                            Name = "pack name",
                            PackageType = PackageType.CertificateRepresentation
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            EquityHolderCode = "eqh code"
                        }
                    }, "eqh code");
                    yield return Map(new DocumentLibraryDocumentQuery()
                    {
                        DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery()
                        {
                            EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery()
                            {
                                Id = 10,
                                SignedDoc = new DocumentQuery { Category = "doc cat", Code = 15, ContentType = "ct", Data = null, Id = 20, Title = "doc name", Prefix = "doc prefix" }
                            },
                            EnvelopeQuery = new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = EnvelopeStatus.Completed,
                                EnvelopeStatusLastModDateTime = DateTimeOffset.Now,
                                SequenceNumber = 25,
                            },
                            EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.Exercise,
                            },
                        },
                        PackageQuery = new DocumentPackageQuery()
                        {
                            Name = "pack name",
                            PackageType = PackageType.CertificateRepresentation
                        },
                        Exercise = new StockOptionExerciseQuery()
                        {
                            Id = 35
                        }
                    }, "35");
                    yield return Map(new DocumentLibraryDocumentQuery()
                    {
                        DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery()
                        {
                            EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery()
                            {
                                Id = 10,
                                SignedDoc = new DocumentQuery { Category = "doc cat", Code = 15, ContentType = "ct", Data = null, Id = 20, Title = "doc name", Prefix = "doc prefix" }
                            },
                            EnvelopeQuery = new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = EnvelopeStatus.Completed,
                                EnvelopeStatusLastModDateTime = DateTimeOffset.Now,
                                SequenceNumber = 25,
                            },
                            EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.RsAward,
                            },
                        },
                        PackageQuery = new DocumentPackageQuery()
                        {
                            Name = "pack name",
                            PackageType = PackageType.CertificateRepresentation
                        },
                        RsAward = new GrantQuery()
                        {
                            GrantNumber = "gnumber"
                        }
                    }, "gnumber");
                    yield return Map(new DocumentLibraryDocumentQuery()
                    {
                        DocumentLibraryEnvelopeDocumentQuery = new DocumentLibraryEnvelopeDocumentQuery()
                        {
                            EnvelopeDocumentQuery = new PackageEnvelopeDocumentQuery()
                            {
                                Id = 10,
                                SignedDoc = new DocumentQuery { Category = "doc cat", Code = 15, ContentType = "ct", Data = null, Id = 20, Title = "doc name", Prefix = "doc prefix" }
                            },
                            EnvelopeQuery = new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = EnvelopeStatus.Completed,
                                EnvelopeStatusLastModDateTime = DateTimeOffset.Now,
                                SequenceNumber = 25,
                            },
                            EnvelopeRecipientLink = new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                            },
                        },
                        PackageQuery = new DocumentPackageQuery()
                        {
                            Name = "pack name",
                            PackageType = PackageType.CertificateRepresentation
                        },
                        StockOption = new GrantQuery()
                        {
                            GrantNumber = "gnumber"
                        }
                    }, "gnumber");


                    yield return Map(new DocumentLibraryDocumentQuery()
                    {
                        DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery()
                        {
                            PackageDocumentQuery = new PackageDocumentQuery()
                            {
                                Id = 10,
                                SignedDoc = new DocumentQuery { Category = "doc cat", Code = 15, ContentType = "ct", Data = null, Id = 20, Title = "doc name", Prefix = "doc prefix" }
                            },
                            PackageRecipientLinkQuery = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.CompanyContact,
                            },
                        },
                        PackageQuery = new DocumentPackageQuery()
                        {
                            Name = "pack name",
                            PackageType = PackageType.CertificateRepresentation,
                            EffectiveDate = DateTimeOffset.Now.AddDays(-7)
                        },
                        CompanyContact = new CompanyContactQuery()
                        {
                            EquityHolderQuery = new EquityHolderQuery()
                            {
                                FirstName = "fname",
                                LastName = "lname"
                            }
                        }
                    }, "lname, fname");
                    yield return Map(new DocumentLibraryDocumentQuery()
                    {
                        DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery()
                        {
                            PackageDocumentQuery = new PackageDocumentQuery()
                            {
                                Id = 10,
                                SignedDoc = new DocumentQuery { Category = "doc cat", Code = 15, ContentType = "ct", Data = null, Id = 20, Title = "doc name", Prefix = "doc prefix" }
                            },
                            PackageRecipientLinkQuery = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.CompanyContact,
                            },
                        },
                        PackageQuery = new DocumentPackageQuery()
                        {
                            Name = "pack name",
                            PackageType = PackageType.CertificateRepresentation,
                            EffectiveDate = DateTimeOffset.Now.AddDays(-7)
                        },
                        CompanyContact = new CompanyContactQuery()
                        {
                            CompanyContactInfoQuery = new CompanyContactInfoQuery()
                            {
                                FirstName = "fname",
                                LastName = "lname"
                            }
                        }
                    }, "lname, fname");
                    yield return Map(new DocumentLibraryDocumentQuery()
                    {
                        DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery()
                        {
                            PackageDocumentQuery = new PackageDocumentQuery()
                            {
                                Id = 10,
                                SignedDoc = new DocumentQuery { Category = "doc cat", Code = 15, ContentType = "ct", Data = null, Id = 20, Title = "doc name", Prefix = "doc prefix" }
                            },
                            PackageRecipientLinkQuery = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.EquityHolder,
                            },
                        },
                        PackageQuery = new DocumentPackageQuery()
                        {
                            Name = "pack name",
                            PackageType = PackageType.CertificateRepresentation,
                            EffectiveDate = DateTimeOffset.Now.AddDays(-7)
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            EquityHolderCode = "eqh code"
                        }
                    }, "eqh code");
                    yield return Map(new DocumentLibraryDocumentQuery()
                    {
                        DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery()
                        {
                            PackageDocumentQuery = new PackageDocumentQuery()
                            {
                                Id = 10,
                                SignedDoc = new DocumentQuery { Category = "doc cat", Code = 15, ContentType = "ct", Data = null, Id = 20, Title = "doc name", Prefix = "doc prefix" }
                            },
                            PackageRecipientLinkQuery = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.Exercise,
                            },
                        },
                        PackageQuery = new DocumentPackageQuery()
                        {
                            Name = "pack name",
                            PackageType = PackageType.CertificateRepresentation,
                            EffectiveDate = DateTimeOffset.Now.AddDays(-7)
                        },
                        Exercise = new StockOptionExerciseQuery()
                        {
                            Id = 35
                        }
                    }, "35");
                    yield return Map(new DocumentLibraryDocumentQuery()
                    {
                        DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery()
                        {
                            PackageDocumentQuery = new PackageDocumentQuery()
                            {
                                Id = 10,
                                SignedDoc = new DocumentQuery { Category = "doc cat", Code = 15, ContentType = "ct", Data = null, Id = 20, Title = "doc name", Prefix = "doc prefix" }
                            },
                            PackageRecipientLinkQuery = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.RsAward,
                            },
                        },
                        PackageQuery = new DocumentPackageQuery()
                        {
                            Name = "pack name",
                            PackageType = PackageType.CertificateRepresentation,
                            EffectiveDate = DateTimeOffset.Now.AddDays(-7)
                        },
                        RsAward = new GrantQuery()
                        {
                            GrantNumber = "gnumber"
                        }
                    }, "gnumber");
                    yield return Map(new DocumentLibraryDocumentQuery()
                    {
                        DocumentLibraryPackageDocumentQuery = new DocumentLibraryPackageDocumentQuery()
                        {
                            PackageDocumentQuery = new PackageDocumentQuery()
                            {
                                Id = 10,
                                SignedDoc = new DocumentQuery { Category = "doc cat", Code = 15, ContentType = "ct", Data = null, Id = 20, Title = "doc name", Prefix = "doc prefix" }
                            },
                            PackageRecipientLinkQuery = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.StockOption,
                            },
                        },
                        PackageQuery = new DocumentPackageQuery()
                        {
                            Name = "pack name",
                            PackageType = PackageType.CertificateRepresentation,
                            EffectiveDate = DateTimeOffset.Now.AddDays(-7)
                        },
                        StockOption = new GrantQuery()
                        {
                            GrantNumber = "gnumber"
                        }
                    }, "gnumber");
                }

                (DocumentLibraryDocumentQuery, DocumentManagementService.EnvelopeDocumentLibraryDtoQuery) Map(DocumentLibraryDocumentQuery envelopeDocumentListQuery, string attachedIdentifier)
                {
                    return (envelopeDocumentListQuery, new DocumentManagementService.EnvelopeDocumentLibraryDtoQuery()
                    {
                        AttachedIdentifier = attachedIdentifier,
                        Category = envelopeDocumentListQuery.DocumentLibraryEnvelopeDocumentQuery?.EnvelopeDocumentQuery.SignedDoc.Category ?? envelopeDocumentListQuery.DocumentLibraryPackageDocumentQuery.PackageDocumentQuery.SignedDoc.Category,
                        DocumentCode = envelopeDocumentListQuery.DocumentLibraryEnvelopeDocumentQuery != null ?
                            $"{envelopeDocumentListQuery.DocumentLibraryEnvelopeDocumentQuery.EnvelopeDocumentQuery.SignedDoc.Prefix}{envelopeDocumentListQuery.DocumentLibraryEnvelopeDocumentQuery.EnvelopeDocumentQuery.SignedDoc.Code:00000000}" :
                            $"{envelopeDocumentListQuery.DocumentLibraryPackageDocumentQuery.PackageDocumentQuery.SignedDoc.Prefix}{envelopeDocumentListQuery.DocumentLibraryPackageDocumentQuery.PackageDocumentQuery.SignedDoc.Code:00000000}",
                        DocumentFriendlyName = envelopeDocumentListQuery.DocumentLibraryEnvelopeDocumentQuery?.EnvelopeDocumentQuery.SignedDoc.Title ?? envelopeDocumentListQuery.DocumentLibraryPackageDocumentQuery.PackageDocumentQuery.SignedDoc.Title,
                        EnvelopeCode = envelopeDocumentListQuery.DocumentLibraryEnvelopeDocumentQuery != null ? $"ENV-{envelopeDocumentListQuery.DocumentLibraryEnvelopeDocumentQuery.EnvelopeQuery.SequenceNumber}" : null,
                        EnvelopeStatus = envelopeDocumentListQuery.DocumentLibraryEnvelopeDocumentQuery != null ? envelopeDocumentListQuery.DocumentLibraryEnvelopeDocumentQuery.EnvelopeQuery.EnvelopeStatus : EnvelopeStatus.Uploaded,
                        EnvelopeStatusDate = envelopeDocumentListQuery.DocumentLibraryEnvelopeDocumentQuery != null ? envelopeDocumentListQuery.DocumentLibraryEnvelopeDocumentQuery.EnvelopeQuery.EnvelopeStatusLastModDateTime : envelopeDocumentListQuery.PackageQuery.EffectiveDate.Value,
                        Id = envelopeDocumentListQuery.DocumentLibraryEnvelopeDocumentQuery?.EnvelopeDocumentQuery.SignedDoc.Id ?? envelopeDocumentListQuery.DocumentLibraryPackageDocumentQuery.PackageDocumentQuery.SignedDoc.Id,
                        PackageName = envelopeDocumentListQuery.PackageQuery.Name,
                        PackageType = envelopeDocumentListQuery.PackageQuery.PackageType,
                        RecipientLinkType = envelopeDocumentListQuery.DocumentLibraryEnvelopeDocumentQuery?.EnvelopeRecipientLink.LinkType ?? envelopeDocumentListQuery.DocumentLibraryPackageDocumentQuery.PackageRecipientLinkQuery.LinkType,
                        EnvelopeId = envelopeDocumentListQuery.DocumentLibraryEnvelopeDocumentQuery?.EnvelopeQuery.Id,
                        PackageId = envelopeDocumentListQuery.PackageQuery.Id,
                    });
                }
            }

            public static IEnumerable<object[]> Should_MapToDTOs_Data()
            {
                return data().Select(d => new object[] { d.data, d.expected });
                IEnumerable<(List<DocumentManagementService.EnvelopeDocumentLibraryDtoQuery> data, List<EnvelopeDocumentLibraryDTO> expected)> data()
                {
                    yield break;
                }
            }
        }

        public static class GetLinkedTransactionEnvelopes
        {
            public static IEnumerable<object[]> FilterLinkedData()
            {
                foreach (FilterData<LinkedTransactionRecipientEnvelopeQuery> data in GetCommonFilterData<LinkedTransactionRecipientEnvelopeQuery>(i => new LinkedTransactionRecipientEnvelopeQuery() { TransactionQuery = new TransactionQuery() { Id = i } }))
                {
                    var now = DateTime.Now;
                    data.Data.ForEach(d =>
                    {
                        d.EquityHolder = d.EquityHolder ?? new EquityHolderQuery();
                        d.TransactionQuery = d.TransactionQuery ?? new TransactionQuery() { EventDate = now };
                        d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now };
                        d.PlanQuery = d.PlanQuery ?? new PlanQuery();
                        d.PackageRecipient = d.PackageRecipient ?? new PackageRecipientQuery();
                    });
                    data.Expected.ForEach(d =>
                    {
                        d.EquityHolder = d.EquityHolder ?? new EquityHolderQuery();
                        d.TransactionQuery = d.TransactionQuery ?? new TransactionQuery() { EventDate = now };
                        d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now };
                        d.PlanQuery = d.PlanQuery ?? new PlanQuery();
                        d.PackageRecipient = d.PackageRecipient ?? new PackageRecipientQuery();
                    });
                    yield return new object[] { data };
                }

                foreach (FilterData<LinkedTransactionRecipientEnvelopeQuery> data in GetCommonGrantFilterData<LinkedTransactionRecipientEnvelopeQuery>())
                {
                    var now = DateTime.Now;
                    data.Data.ForEach(d =>
                    {
                        d.EquityHolder = d.EquityHolder ?? new EquityHolderQuery();
                        d.TransactionQuery = d.TransactionQuery ?? new TransactionQuery() { EventDate = now };
                        d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now };
                        d.PlanQuery = d.PlanQuery ?? new PlanQuery();
                        d.PackageRecipient = d.PackageRecipient ?? new PackageRecipientQuery();
                    });
                    data.Expected.ForEach(d =>
                    {
                        d.EquityHolder = d.EquityHolder ?? new EquityHolderQuery();
                        d.TransactionQuery = d.TransactionQuery ?? new TransactionQuery() { EventDate = now };
                        d.GrantQuery = d.GrantQuery ?? new GrantQuery() { GrantDate = now };
                        d.PlanQuery = d.PlanQuery ?? new PlanQuery();
                        d.PackageRecipient = d.PackageRecipient ?? new PackageRecipientQuery();
                    });
                    yield return new object[] { data };
                }
            }

            public static IEnumerable<object[]> SortLinkedData()
            {
                foreach ((SortDTO, List<LinkedTransactionRecipientEnvelopeQuery>, List<LinkedTransactionRecipientEnvelopeQuery>) data in GetCommonSortData<LinkedTransactionRecipientEnvelopeQuery>())
                {
                    yield return new object[] { data.Item1, data.Item2, data.Item3 };
                }

                foreach ((SortDTO, List<LinkedTransactionRecipientEnvelopeQuery>, List<LinkedTransactionRecipientEnvelopeQuery>) data in GetCommonGrantSortData<LinkedTransactionRecipientEnvelopeQuery>())
                {
                    yield return new object[] { data.Item1, data.Item2, data.Item3 };
                }
            }

            public static IEnumerable<object[]> MapQueryToDTOData()
            {
                var now = DateTime.Now;
                var nowOffset = DateTimeOffset.Now;
                yield return MapQueryToDTODataInternal(new DocumentManagementService.LinkedTransactionDtoQuery()
                {
                    EnvelopeId = 1,
                    EnvelopeSequenceNumber = 2,
                    EquityHolderCode = "3",
                    FirstName = "fname",
                    GrantDate = now.AddYears(-2),
                    GrantId = 4,
                    GrantNumber = "5",
                    GrantPackageCode = "6",
                    GrantStatus = GrantStatus.Pending,
                    GrantType = AwardType.ISO.ToString(),
                    LastName = "lname",
                    LinkType = RecipientLinkType.Exercise,
                    MiddleName = "mname",
                    PlanId = 7,
                    PlanName = "pname",
                    PlanSequenceNumber = 8,
                    Status = EnvelopeStatus.Released,
                    StatusDate = nowOffset.AddDays(-2),
                    TransactionDate = now.AddDays(-3),
                    TransactionId = 9,
                    TransactionSequenceNumber = 10,
                    TransactionShares = 11,
                    TransactionStatus = ExerciseStatus.Transacted.ToString(),
                    TransactionType = TransactionType.OptionExercise.ToString(),
                });
                yield return MapQueryToDTODataInternal(new DocumentManagementService.LinkedTransactionDtoQuery()
                {
                    EnvelopeId = 1,
                    EnvelopeSequenceNumber = 2,
                    EquityHolderCode = "3",
                    FirstName = "fname",
                    GrantDate = now.AddYears(-2),
                    GrantId = 4,
                    GrantNumber = "5",
                    GrantPackageCode = "6",
                    GrantStatus = GrantStatus.Pending,
                    GrantType = AwardType.RSA.ToString(),
                    LastName = "lname",
                    LinkType = RecipientLinkType.RsEvent,
                    MiddleName = "mname",
                    PlanId = 7,
                    PlanName = "pname",
                    PlanSequenceNumber = 8,
                    Status = EnvelopeStatus.Released,
                    StatusDate = nowOffset.AddDays(-2),
                    TransactionDate = now.AddDays(-3),
                    TransactionId = 9,
                    TransactionSequenceNumber = 10,
                    TransactionShares = 11,
                    TransactionStatus = null,
                    TransactionType = TransactionType.RSTaxAtRelease.ToString(),
                });
                yield return MapQueryToDTODataInternal(new DocumentManagementService.LinkedTransactionDtoQuery()
                {
                    EnvelopeId = 1,
                    EnvelopeSequenceNumber = 2,
                    EquityHolderCode = "3",
                    FirstName = "fname",
                    GrantDate = now.AddYears(-2),
                    GrantId = 4,
                    GrantNumber = "5",
                    GrantPackageCode = "6",
                    GrantStatus = GrantStatus.Pending,
                    GrantType = AwardType.RSA.ToString(),
                    LastName = "lname",
                    LinkType = RecipientLinkType.PIURepurchase,
                    MiddleName = "mname",
                    PlanId = 7,
                    PlanName = "pname",
                    PlanSequenceNumber = 8,
                    Status = EnvelopeStatus.Released,
                    StatusDate = nowOffset.AddDays(-2),
                    TransactionDate = now.AddDays(-3),
                    TransactionId = 9,
                    TransactionSequenceNumber = 10,
                    TransactionShares = 11,
                    TransactionStatus = null,
                    TransactionType = TransactionType.RSTaxAtRelease.ToString(),
                });

                object[] MapQueryToDTODataInternal(DocumentManagementService.LinkedTransactionDtoQuery LinkedTransactionDtoQuery)
                {
                    return new object[] {
                        new List<DocumentManagementService.LinkedTransactionDtoQuery>(){ LinkedTransactionDtoQuery },
                        new List<LinkedTransactionEnvelopeDTO>()
                        {
                            new LinkedTransactionEnvelopeDTO()
                            {
                                DisplayName = $"{LinkedTransactionDtoQuery.LastName}, {LinkedTransactionDtoQuery.FirstName} {LinkedTransactionDtoQuery.MiddleName}",
                                EquityHolderCode  = LinkedTransactionDtoQuery.EquityHolderCode,
                                FirstName = LinkedTransactionDtoQuery.FirstName,
                                LastName = LinkedTransactionDtoQuery.LastName,
                                MiddleName = LinkedTransactionDtoQuery.MiddleName,
                                Status =  LinkedTransactionDtoQuery.Status.ToString(),
                                StatusDate = LinkedTransactionDtoQuery.StatusDate,
                                GrantDate = LinkedTransactionDtoQuery.GrantDate,
                                GrantType = LinkedTransactionDtoQuery.GrantType,
                                GrantNumber = LinkedTransactionDtoQuery.GrantNumber,
                                GrantPackageCode = LinkedTransactionDtoQuery.GrantPackageCode,
                                PlanName = LinkedTransactionDtoQuery.PlanName,
                                EntityId = LinkedTransactionDtoQuery.TransactionId,
                                GrantStatus = LinkedTransactionDtoQuery.GrantStatus.ToString(),
                                EnvelopeCode =LinkedTransactionDtoQuery.EnvelopeSequenceNumber.HasValue ? $"ENV-{LinkedTransactionDtoQuery.EnvelopeSequenceNumber}" : null,
                                EnvelopeId = LinkedTransactionDtoQuery.EnvelopeId,
                                LinkType  =LinkedTransactionDtoQuery.LinkType.ToString(),
                                PlanId = LinkedTransactionDtoQuery.PlanId,
                                PlanSequenceNumber = LinkedTransactionDtoQuery.PlanSequenceNumber,
                                TransactionDate = LinkedTransactionDtoQuery.TransactionDate,
                                TransactionId = LinkedTransactionDtoQuery.TransactionId,
                                TransactionSequenceNumber = (int?)LinkedTransactionDtoQuery.TransactionSequenceNumber,
                                TransactionShares = LinkedTransactionDtoQuery.TransactionShares,
                                TransactionStatus = LinkedTransactionDtoQuery.TransactionStatus,
                                TransactionType  = LinkedTransactionDtoQuery.TransactionType
                            }
                        }
                    };
                }
            }
        }

        public static class ReleaseTransactionEnvelopes
        {
            public static IEnumerable<object[]> FilterReleaseLinkedRecipientData()
            {
                DateTime now = DateTime.Now;
                var grantEnumTranslator = new AwardEnumTranslator();
                return GetDataCollection().Select(d => new object[] { d.Item1, d.Item2, d.Item3 });

                IEnumerable<(List<LinkedTransactionEnvelopeDTO>, List<LinkedTransactionRecipientEnvelopeQuery>, List<LinkedTransactionRecipientEnvelopeQuery>)> GetDataCollection()
                {
                    yield return GetData(
                        new List<(int id, RecipientLinkType linkType)>() { (1, RecipientLinkType.Exercise) },
                        new List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)>() { (1, RecipientLinkType.Exercise, null) },
                        new List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)>() { (1, RecipientLinkType.Exercise, null) });

                    yield return GetData(
                        new List<(int id, RecipientLinkType linkType)>() { (1, RecipientLinkType.RsEvent) },
                        new List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)>() { (1, RecipientLinkType.RsEvent, null) },
                        new List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)>() { (1, RecipientLinkType.RsEvent, null) });

                    yield return GetData(
                        new List<(int id, RecipientLinkType linkType)>() { (1, RecipientLinkType.PIURepurchase) },
                        new List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)>() { (1, RecipientLinkType.PIURepurchase, null) },
                        new List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)>() { (1, RecipientLinkType.PIURepurchase, null) });

                    yield return GetData(
                        new List<(int id, RecipientLinkType linkType)>() { (1, RecipientLinkType.Exercise) },
                        new List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)>() { (1, RecipientLinkType.Exercise, null), (1, RecipientLinkType.RsEvent, null) },
                        new List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)>() { (1, RecipientLinkType.Exercise, null) });

                    yield return GetData(
                        new List<(int id, RecipientLinkType linkType)>() { (1, RecipientLinkType.RsEvent) },
                        new List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)>() { (1, RecipientLinkType.RsEvent, null), (1, RecipientLinkType.PIURepurchase, null) },
                        new List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)>() { (1, RecipientLinkType.RsEvent, null) });

                    yield return GetData(
                        new List<(int id, RecipientLinkType linkType)>() { (1, RecipientLinkType.PIURepurchase) },
                        new List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)>() { (1, RecipientLinkType.RsEvent, null), (1, RecipientLinkType.PIURepurchase, null) },
                        new List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)>() { (1, RecipientLinkType.PIURepurchase, null) });

                    yield return GetData(
                        new List<(int id, RecipientLinkType linkType)>() { (1, RecipientLinkType.Exercise) },
                        new List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)>() { (1, RecipientLinkType.Exercise, EnvelopeStatus.Voided), (1, RecipientLinkType.Exercise, null) },
                        new List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)>() { (1, RecipientLinkType.Exercise, null) });

                    yield return GetData(
                        new List<(int id, RecipientLinkType linkType)>() { (1, RecipientLinkType.RsEvent) },
                        new List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)>() { (1, RecipientLinkType.RsEvent, null), (1, RecipientLinkType.RsEvent, EnvelopeStatus.Voided) },
                        new List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)>() { (1, RecipientLinkType.RsEvent, null) });

                    yield return GetData(
                        new List<(int id, RecipientLinkType linkType)>() { (1, RecipientLinkType.PIURepurchase) },
                        new List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)>() { (1, RecipientLinkType.PIURepurchase, null), (1, RecipientLinkType.PIURepurchase, EnvelopeStatus.Voided) },
                        new List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)>() { (1, RecipientLinkType.PIURepurchase, null) });
                }

                (List<LinkedTransactionEnvelopeDTO>, List<LinkedTransactionRecipientEnvelopeQuery>, List<LinkedTransactionRecipientEnvelopeQuery>)
                    GetData(List<(int id, RecipientLinkType linkType)> dtos,
                        List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)> data,
                        List<(int id, RecipientLinkType linkType, EnvelopeStatus? envelopeStatus)> expectedResults)
                {
                    return (
                        dtos.Select(dto => new LinkedTransactionEnvelopeDTO()
                        {
                            GrantDate = now.AddDays(-1),
                            EntityId = dto.id,
                            GrantNumber = "awd num",
                            GrantType = AwardType.ISO.ToString(),
                            DisplayName = "display name",
                            EquityHolderCode = "eqh code",
                            FirstName = "first name",
                            GrantPackageCode = "gpc",
                            LastName = "last name",
                            MiddleName = "middle name",
                            PlanName = "plan name",
                            Status = null,
                            StatusDate = null,
                            EnvelopeCode = "c",
                            EnvelopeId = 1,
                            LinkType = dto.linkType.ToString(),
                            GrantStatus = GrantStatus.Active.ToString(),
                            PlanId = 2,
                            PlanSequenceNumber = 3,
                            TransactionDate = now.AddDays(-1),
                            TransactionId = dto.id,
                            TransactionSequenceNumber = 5,
                            TransactionShares = 6,
                            TransactionStatus = ExerciseStatus.Modeled.ToString(),
                            TransactionType = TransactionType.OptionExercise.ToString(),
                        }).ToList(),
                        data.Select(d => new LinkedTransactionRecipientEnvelopeQuery()
                        {
                            CompanyContactQuery = null,
                            PackageEnvelope = d.envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = d.envelopeStatus.Value,
                                EnvelopeStatusLastModDateTime = now.AddDays(-2),
                                SequenceNumber = 5643
                            } : null,
                            PackageEnvelopeRecipient = d.envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                            {
                                AuthType = RecipientAuth.Portal,
                                RecipientIndex = 1,
                                RecipientRole = RecipientRole.Signer,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = 1,
                            } : null,
                            PackageEnvelopeRecipientLink = d.envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = d.linkType,
                            } : null,
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                PackageRecipientId = 9,
                                AuthType = RecipientAuth.Portal,
                                RecipientRole = RecipientRole.Signer,
                                RecipientIndex = 1,
                                SignOrder = 1,
                                RecipientType = RecipientType.Dynamic,
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = d.linkType,
                                PackageRecipientLinkId = 789
                            },
                            EquityHolder = new EquityHolderQuery()
                            {
                                HomeCellPhone = "1234567890",
                                Email = "email@email.com",
                                FirstName = "first name",
                                LastName = "last name",
                            },
                            GrantQuery = new GrantQuery()
                            {
                                Id = 82,
                                GrantType = AwardType.ISO.ToString(),
                            },
                            PlanQuery = new PlanQuery()
                            {

                            },
                            TransactionQuery = new TransactionQuery()
                            {
                                Id = d.id
                            }
                        }).ToList(),
                        expectedResults.Select(er => new LinkedTransactionRecipientEnvelopeQuery()
                        {
                            CompanyContactQuery = null,
                            PackageEnvelope = er.envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = er.envelopeStatus.Value,
                                EnvelopeStatusLastModDateTime = now.AddDays(-2),
                                SequenceNumber = 5643
                            } : null,
                            PackageEnvelopeRecipient = er.envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                            {
                                AuthType = RecipientAuth.Portal,
                                RecipientIndex = 1,
                                RecipientRole = RecipientRole.Signer,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = 1,
                            } : null,
                            PackageEnvelopeRecipientLink = er.envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = er.linkType,
                            } : null,
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                PackageRecipientId = 9,
                                AuthType = RecipientAuth.Portal,
                                RecipientRole = RecipientRole.Signer,
                                RecipientIndex = 1,
                                SignOrder = 1,
                                RecipientType = RecipientType.Dynamic,
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = er.linkType,
                                PackageRecipientLinkId = 789
                            },
                            EquityHolder = new EquityHolderQuery()
                            {
                                HomeCellPhone = "1234567890",
                                Email = "email@email.com",
                                FirstName = "first name",
                                LastName = "last name",
                            },
                            GrantQuery = new GrantQuery()
                            {
                                Id = 82,
                                GrantType = AwardType.ISO.ToString(),
                            },
                            PlanQuery = new PlanQuery()
                            {

                            },
                            TransactionQuery = new TransactionQuery()
                            {
                                Id = er.id
                            }
                        }).ToList());
                }
            }
        }

        public static class GetLinkedTransactionEnvelopeValidations
        {
            public static IEnumerable<object[]> ValidateLinkedRecipientData()
            {
                string firstName = "eqh fname";
                string lastName = "eqh lname";
                int recipientIndex = 30;
                RecipientRole recipientRole = RecipientRole.Approver;
                int signOrder = 40;
                RecipientAuth recipientAuth = RecipientAuth.Portal;
                yield return data(
                    new LinkedTransactionRecipientEnvelopeQuery()
                    {
                        GrantQuery = new GrantQuery()
                        {
                            Id = 5
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid@email.com",
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.Exercise,
                            PackageRecipientLinkId = 50
                        },
                        TransactionQuery = new TransactionQuery()
                        {
                            Id = 25
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                    }
                );
                yield return data(
                    new LinkedTransactionRecipientEnvelopeQuery()
                    {
                        GrantQuery = new GrantQuery()
                        {
                            Id = 5
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid@email.com",
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.Exercise,
                            PackageRecipientLinkId = 50
                        },
                        TransactionQuery = new TransactionQuery()
                        {
                            Id = 25
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                    }
                );
                yield return data(
                    new LinkedTransactionRecipientEnvelopeQuery()
                    {
                        GrantQuery = new GrantQuery()
                        {
                            Id = 5
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "notvalidemail.com",
                            Id = 10,
                            FirstName = firstName,
                            LastName = lastName
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.Exercise,
                            PackageRecipientLinkId = 50
                        },
                        TransactionQuery = new TransactionQuery()
                        {
                            Id = 25
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {recipientAuth}."
                        }
                    }
                );
                yield return data(
                    new LinkedTransactionRecipientEnvelopeQuery()
                    {
                        GrantQuery = new GrantQuery()
                        {
                            Id = 5
                        },
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "notvalidemail.com",
                            Id = 10,
                            FirstName = firstName,
                            LastName = lastName
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.Exercise,
                            PackageRecipientLinkId = 50
                        },
                        TransactionQuery = new TransactionQuery()
                        {
                            Id = 25
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {recipientAuth}."
                        }
                    }
                );
                foreach (var auth in Enums<RecipientAuth>().Where(a => a != RecipientAuth.Portal))
                {
                    yield return data(
                        new LinkedTransactionRecipientEnvelopeQuery()
                        {
                            GrantQuery = new GrantQuery()
                            {
                                Id = 5
                            },
                            EquityHolder = new EquityHolderQuery()
                            {
                                Email = "valid@email.com",
                                Id = 10,
                                FirstName = firstName,
                                LastName = lastName
                            },
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                AuthType = auth,
                                PackageRecipientId = 20,
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = signOrder
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.Exercise,
                                PackageRecipientLinkId = 50
                            },
                            TransactionQuery = new TransactionQuery()
                            {
                                Id = 25
                            }
                        },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = $"{lastName}, {firstName}",
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole.ToString(),
                                SignOrder = signOrder,
                                ValidationMessage = $"Invalid authentication type. Participant Portal must be used for this recipient."
                            }
                        }
                    );
                    yield return data(
                        new LinkedTransactionRecipientEnvelopeQuery()
                        {
                            GrantQuery = new GrantQuery()
                            {
                                Id = 5
                            },
                            EquityHolder = new EquityHolderQuery()
                            {
                                Email = "valid@email.com",
                                Id = 10,
                                FirstName = firstName,
                                LastName = lastName
                            },
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                AuthType = auth,
                                PackageRecipientId = 20,
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = signOrder
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.Exercise,
                                PackageRecipientLinkId = 50
                            },
                            TransactionQuery = new TransactionQuery()
                            {
                                Id = 25
                            }
                        },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = $"{lastName}, {firstName}",
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole.ToString(),
                                SignOrder = signOrder,
                                ValidationMessage = $"Invalid authentication type. Participant Portal must be used for this recipient."
                            }
                        }
                    );
                }

                object[] data(LinkedTransactionRecipientEnvelopeQuery LinkedTransactionRecipientEnvelopeQuery, List<LinkedEnvelopeValidationDTO> linkedEnvelopeValidationDTOs)
                {
                    return new object[] { LinkedTransactionRecipientEnvelopeQuery, linkedEnvelopeValidationDTOs };
                }
            }
        }

        public static class GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes
        {
            public static IEnumerable<object[]> FilterLinkedData()
            {
                DateTime now = DateTime.Now;
                return Data().Select(d => new object[] { d });

                IEnumerable<FilterData<LinkedSeedCapitalIssueRecipientEnvelopeQuery>> Data()
                {
                    int id = 1;
                    yield return SimpleFilter_String<LinkedSeedCapitalIssueRecipientEnvelopeQuery>($"Test {id++}", nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.ConversionSecurityName), x => new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                    {
                        PackageRecipient = new PackageRecipientQuery() { },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.SeedCapitalIssue
                        },
                        EquityHolder = new EquityHolderQuery() { },
                        SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                        {
                            ConversionSecurityName = x,
                            DebtIdNumber = "1",
                            GrantActionSetup = GrantActionSetup.None,
                            DebtIssued = 0,
                            GrantPackageCode = "gpc",
                            Id = 1,
                            IssueDate = now,
                            SecurityName = "sec"
                        }
                    });
                    yield return SimpleFilter_String<LinkedSeedCapitalIssueRecipientEnvelopeQuery>($"Test {id++}", nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.DebtIdNumber), x => new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                    {
                        PackageRecipient = new PackageRecipientQuery() { },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.SeedCapitalIssue
                        },
                        EquityHolder = new EquityHolderQuery() { },
                        SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                        {
                            ConversionSecurityName = "conv",
                            DebtIdNumber = x,
                            DebtIssued = 0,
                            GrantActionSetup = GrantActionSetup.None,
                            GrantPackageCode = "gpc",
                            Id = 1,
                            IssueDate = now,
                            SecurityName = "sec"
                        }
                    });
                    yield return SimpleFilter_Decimal<LinkedSeedCapitalIssueRecipientEnvelopeQuery>($"Test {id++}", nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.DebtIssued), x => new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                    {
                        PackageRecipient = new PackageRecipientQuery() { },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.SeedCapitalIssue
                        },
                        EquityHolder = new EquityHolderQuery() { },
                        SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                        {
                            ConversionSecurityName = "conv",
                            DebtIdNumber = "1",
                            DebtIssued = x,
                            GrantActionSetup = GrantActionSetup.None,
                            GrantPackageCode = "gpc",
                            Id = 1,
                            IssueDate = now,
                            SecurityName = "sec"
                        }
                    });
                    foreach (var filter in EnumFilter<LinkedSeedCapitalIssueRecipientEnvelopeQuery, GrantActionSetup>($"Test {id++}", nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.GrantActionSetup), x => new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                    {
                        PackageRecipient = new PackageRecipientQuery() { },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.SeedCapitalIssue
                        },
                        EquityHolder = new EquityHolderQuery() { },
                        SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                        {
                            ConversionSecurityName = "conv",
                            DebtIdNumber = "1",
                            DebtIssued = 0,
                            GrantActionSetup = x,
                            GrantPackageCode = "gpc",
                            Id = 1,
                            IssueDate = now,
                            SecurityName = "sec"
                        }
                    })) yield return filter;

                    yield return StringEnumFilter<LinkedSeedCapitalIssueRecipientEnvelopeQuery>($"Test {id++}", nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.GrantPackageCode), x => new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                    {
                        PackageRecipient = new PackageRecipientQuery() { },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.SeedCapitalIssue
                        },
                        EquityHolder = new EquityHolderQuery() { },
                        SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                        {
                            ConversionSecurityName = "conv",
                            DebtIdNumber = "1",
                            DebtIssued = 0,
                            GrantActionSetup = GrantActionSetup.None,
                            GrantPackageCode = x,
                            Id = 1,
                            IssueDate = now,
                            SecurityName = "sec",
                        }
                    });
                    foreach (var filter in DateFilter<LinkedSeedCapitalIssueRecipientEnvelopeQuery>(nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.IssueDate), x => new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                    {
                        PackageRecipient = new PackageRecipientQuery() { },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.SeedCapitalIssue
                        },
                        EquityHolder = new EquityHolderQuery() { },
                        SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                        {
                            ConversionSecurityName = "conv",
                            DebtIdNumber = "1",
                            DebtIssued = 0,
                            GrantActionSetup = GrantActionSetup.None,
                            GrantPackageCode = "gpc",
                            Id = 1,
                            IssueDate = x,
                            SecurityName = "sec",
                        }
                    }, $"Test {id++}")) yield return filter;

                    yield return SimpleFilter_String<LinkedSeedCapitalIssueRecipientEnvelopeQuery>($"Test {id++}", nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.SecurityName), x => new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                    {
                        PackageRecipient = new PackageRecipientQuery() { },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.SeedCapitalIssue
                        },
                        EquityHolder = new EquityHolderQuery() { },
                        SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                        {
                            ConversionSecurityName = "conv",
                            DebtIdNumber = "1",
                            DebtIssued = 0,
                            GrantActionSetup = GrantActionSetup.None,
                            GrantPackageCode = "gpc",
                            Id = 1,
                            IssueDate = now,
                            SecurityName = x,
                        }
                    });

                    foreach (FilterData<LinkedSeedCapitalIssueRecipientEnvelopeQuery> data in GetCommonFilterData<LinkedSeedCapitalIssueRecipientEnvelopeQuery>(i => new LinkedSeedCapitalIssueRecipientEnvelopeQuery() { SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery() { Id = i } }))
                    {
                        data.Data.ForEach(d =>
                        {
                            d.SeedCapitalIssuanceQuery = d.SeedCapitalIssuanceQuery ?? new SeedCapitalIssuanceQuery()
                            {
                                ConversionSecurityName = "conv",
                                DebtIdNumber = "1",
                                DebtIssued = 0,
                                GrantActionSetup = GrantActionSetup.None,
                                GrantPackageCode = "gpc",
                                Id = 1,
                                IssueDate = now,
                                SecurityName = "sec",
                            };
                            d.EquityHolder = d.EquityHolder ?? new EquityHolderQuery();
                            d.PackageRecipient = d.PackageRecipient ?? new PackageRecipientQuery();
                        });
                        data.Expected.ForEach(d =>
                        {
                            d.SeedCapitalIssuanceQuery = d.SeedCapitalIssuanceQuery ?? new SeedCapitalIssuanceQuery()
                            {
                                ConversionSecurityName = "conv",
                                DebtIdNumber = "1",
                                DebtIssued = 0,
                                GrantActionSetup = GrantActionSetup.None,
                                GrantPackageCode = "gpc",
                                Id = 1,
                                IssueDate = now,
                                SecurityName = "sec",
                            };
                            d.EquityHolder = d.EquityHolder ?? new EquityHolderQuery();
                            d.PackageRecipient = d.PackageRecipient ?? new PackageRecipientQuery();
                        });

                        yield return data;
                    }
                }
            }

            public static IEnumerable<object[]> SortLinkedData()
            {
                return Data().Select(d => new object[] { d.Item1, d.Item2, d.Item3 });

                IEnumerable<(SortDTO, List<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, List<LinkedSeedCapitalIssueRecipientEnvelopeQuery>)> Data()
                {
                    foreach (SortData<LinkedSeedCapitalIssueRecipientEnvelopeQuery> sort in StringSort(nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.ConversionSecurityName), x => x.SeedCapitalIssuanceQuery.ConversionSecurityName, x => new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                    {
                        SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                        {
                            ConversionSecurityName = x
                        }
                    })) yield return (sort.SortDTO, sort.Data, sort.Expecation);

                    foreach (SortData<LinkedSeedCapitalIssueRecipientEnvelopeQuery> sort in StringSort(nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.DebtIdNumber), x => x.SeedCapitalIssuanceQuery.DebtIdNumber, x => new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                    {
                        SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                        {
                            DebtIdNumber = x
                        }
                    })) yield return (sort.SortDTO, sort.Data, sort.Expecation);

                    foreach (SortData<LinkedSeedCapitalIssueRecipientEnvelopeQuery> sort in NumberSort(nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.DebtIssued), x => x.SeedCapitalIssuanceQuery.DebtIssued, x => new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                    {
                        SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                        {
                            DebtIssued = x
                        }
                    })) yield return (sort.SortDTO, sort.Data, sort.Expecation);

                    foreach (SortData<LinkedSeedCapitalIssueRecipientEnvelopeQuery> sort in EnumSort(nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.GrantActionSetup), x => x.SeedCapitalIssuanceQuery.GrantActionSetup, (GrantActionSetup x) => new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                    {
                        SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                        {
                            GrantActionSetup = x
                        }
                    })) yield return (sort.SortDTO, sort.Data, sort.Expecation);

                    foreach (SortData<LinkedSeedCapitalIssueRecipientEnvelopeQuery> sort in StringSort(nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.GrantPackageCode), x => x.SeedCapitalIssuanceQuery.GrantPackageCode, x => new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                    {
                        SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                        {
                            GrantPackageCode = x
                        }
                    })) yield return (sort.SortDTO, sort.Data, sort.Expecation);

                    foreach (SortData<LinkedSeedCapitalIssueRecipientEnvelopeQuery> sort in DateSort(nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.IssueDate), DateTime.Now, x => x.SeedCapitalIssuanceQuery.IssueDate, x => new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                    {
                        SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                        {
                            IssueDate = x
                        }
                    })) yield return (sort.SortDTO, sort.Data, sort.Expecation);

                    foreach (SortData<LinkedSeedCapitalIssueRecipientEnvelopeQuery> sort in StringSort(nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.SecurityName), x => x.SeedCapitalIssuanceQuery.SecurityName, x => new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                    {
                        SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                        {
                            SecurityName = x
                        }
                    })) yield return (sort.SortDTO, sort.Data, sort.Expecation);

                    foreach ((SortDTO, List<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, List<LinkedSeedCapitalIssueRecipientEnvelopeQuery>) data in GetCommonSortData<LinkedSeedCapitalIssueRecipientEnvelopeQuery>())
                    {
                        yield return data;
                    }
                }
            }

            public static IEnumerable<object[]> MapQueryToDTOData()
            {
                var now = DateTime.Now;
                var nowOffset = DateTimeOffset.Now;
                yield return MapQueryToDTODataInternal(new DocumentManagementService.LinkedSeedCapitalIssueDtoQuery()
                {
                    EnvelopeId = 1,
                    EnvelopeSequenceNumber = 2,
                    EquityHolderCode = "3",
                    FirstName = "fname",
                    GrantPackageCode = "6",
                    LastName = "lname",
                    LinkType = RecipientLinkType.Exercise,
                    MiddleName = "mname",
                    Status = EnvelopeStatus.Released,
                    StatusDate = nowOffset.AddDays(-2),
                    ConversionSecurityName = "the conversion",
                    DebtIdNumber = "87",
                    DebtIssued = 109,
                    GrantActionSetup = GrantActionSetup.AcceptanceRequested,
                    IssueDate = DateTime.Now.AddDays(-87),
                    SecurityName = "The seed",
                    SeedCapitalIssuanceId = 786,
                });

                object[] MapQueryToDTODataInternal(DocumentManagementService.LinkedSeedCapitalIssueDtoQuery LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery)
                {
                    return new object[] {
                        new List<DocumentManagementService.LinkedSeedCapitalIssueDtoQuery>(){ LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery },
                        new List<LinkedSeedCapitalIssuanceEnvelopeDTO>()
                        {
                            new LinkedSeedCapitalIssuanceEnvelopeDTO()
                            {
                                DisplayName = $"{LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.LastName}, {LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.FirstName} {LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.MiddleName}",
                                EquityHolderCode  = LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.EquityHolderCode,
                                FirstName = LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.FirstName,
                                LastName = LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.LastName,
                                MiddleName = LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.MiddleName,
                                Status =  LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.Status.ToString(),
                                StatusDate = LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.StatusDate,
                                GrantPackageCode = LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.GrantPackageCode,
                                EnvelopeCode =LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.EnvelopeSequenceNumber.HasValue ? $"ENV-{LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.EnvelopeSequenceNumber}" : null,
                                EnvelopeId = LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.EnvelopeId,
                                LinkType  =LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.LinkType.ToString(),
                                ConversionSecurityName = LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.ConversionSecurityName,
                                SecurityName = LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.SecurityName,
                                IssueDate = LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.IssueDate,
                                GrantActionSetup = LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.GrantActionSetup.ToString(),
                                DebtIssued = LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.DebtIssued,
                                DebtIdNumber = LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.DebtIdNumber,
                                EntityId     = LinkedSeedCapitalAcceptanceGrantPackageCodeDtoQuery.SeedCapitalIssuanceId,
                            }
                        }
                    };
                }
            }
        }

        public static class ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes
        {
            public static IEnumerable<object[]> FilterReleaseLinkedRecipientData()
            {
                DateTime now = DateTime.Now;
                return GetDataCollection().Select(d => new object[] { d.Item1, d.Item2, d.Item3 });

                IEnumerable<(List<LinkedSeedCapitalIssuanceEnvelopeDTO>, List<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, List<LinkedSeedCapitalIssueRecipientEnvelopeQuery>)> GetDataCollection()
                {
                    yield return GetData(
                        new List<int>() { 1 },
                        new List<(int id, EnvelopeStatus? envelopeStatus)>() { (1, null) },
                        new List<(int id, EnvelopeStatus? envelopeStatus)>() { (1, null) });

                    yield return GetData(
                        new List<int>() { 1 },
                        new List<(int id, EnvelopeStatus? envelopeStatus)>() { (1, null), (1, null) },
                        new List<(int id, EnvelopeStatus? envelopeStatus)>() { (1, null) });

                    yield return GetData(
                        new List<int>() { 1 },
                        new List<(int id, EnvelopeStatus? envelopeStatus)>() { (1, EnvelopeStatus.Voided), (1, null) },
                        new List<(int id, EnvelopeStatus? envelopeStatus)>() { (1, null) });
                }

                (List<LinkedSeedCapitalIssuanceEnvelopeDTO>, List<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, List<LinkedSeedCapitalIssueRecipientEnvelopeQuery>)
                    GetData(List<int> dtos,
                        List<(int id, EnvelopeStatus? envelopeStatus)> data,
                        List<(int id, EnvelopeStatus? envelopeStatus)> expectedResults)
                {
                    return (
                        dtos.Select(id => new LinkedSeedCapitalIssuanceEnvelopeDTO()
                        {
                            EntityId = id,
                            DisplayName = "display name",
                            EquityHolderCode = "eqh code",
                            FirstName = "first name",
                            GrantPackageCode = "gpc",
                            LastName = "last name",
                            MiddleName = "middle name",
                            Status = null,
                            StatusDate = null,
                            EnvelopeCode = "c",
                            EnvelopeId = 1,
                            LinkType = RecipientLinkType.SeedCapitalIssue.ToString(),
                            DebtIdNumber = "987",
                            ConversionSecurityName = "the convert",
                            DebtIssued = 765,
                            GrantActionSetup = GrantActionSetup.Acknowledgement.ToString(),
                            IssueDate = DateTime.Now.AddDays(-76),
                            SecurityName = "The seed",
                        }).ToList(),
                        data.Select(d => new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                        {
                            CompanyContactQuery = null,
                            PackageEnvelope = d.envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = d.envelopeStatus.Value,
                                EnvelopeStatusLastModDateTime = now.AddDays(-2),
                                SequenceNumber = 5643
                            } : null,
                            PackageEnvelopeRecipient = d.envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                            {
                                AuthType = RecipientAuth.Portal,
                                RecipientIndex = 1,
                                RecipientRole = RecipientRole.Signer,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = 1,
                            } : null,
                            PackageEnvelopeRecipientLink = d.envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.SeedCapitalIssue
                            } : null,
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                PackageRecipientId = 9,
                                AuthType = RecipientAuth.Portal,
                                RecipientRole = RecipientRole.Signer,
                                RecipientIndex = 1,
                                SignOrder = 1,
                                RecipientType = RecipientType.Dynamic,
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.SeedCapitalIssue,
                                PackageRecipientLinkId = 789
                            },
                            EquityHolder = new EquityHolderQuery()
                            {
                                HomeCellPhone = "1234567890",
                                Email = "email@email.com",
                                FirstName = "first name",
                                LastName = "last name",
                            },
                            SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                            {
                                Id = d.id
                            }
                        }).ToList(),
                        expectedResults.Select(er => new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                        {
                            CompanyContactQuery = null,
                            PackageEnvelope = er.envelopeStatus.HasValue ? new PackageEnvelopeQuery()
                            {
                                EnvelopeStatus = er.envelopeStatus.Value,
                                EnvelopeStatusLastModDateTime = now.AddDays(-2),
                                SequenceNumber = 5643
                            } : null,
                            PackageEnvelopeRecipient = er.envelopeStatus.HasValue ? new PackageEnvelopeRecipientQuery()
                            {
                                AuthType = RecipientAuth.Portal,
                                RecipientIndex = 1,
                                RecipientRole = RecipientRole.Signer,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = 1,
                            } : null,
                            PackageEnvelopeRecipientLink = er.envelopeStatus.HasValue ? new PackageEnvelopeRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.SeedCapitalIssue
                            } : null,
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                PackageRecipientId = 9,
                                AuthType = RecipientAuth.Portal,
                                RecipientRole = RecipientRole.Signer,
                                RecipientIndex = 1,
                                SignOrder = 1,
                                RecipientType = RecipientType.Dynamic,
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.SeedCapitalIssue,
                                PackageRecipientLinkId = 789
                            },
                            EquityHolder = new EquityHolderQuery()
                            {
                                HomeCellPhone = "1234567890",
                                Email = "email@email.com",
                                FirstName = "first name",
                                LastName = "last name",
                            },
                            SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                            {
                                Id = er.id
                            }
                        }).ToList());
                }
            }
        }

        public static class GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations
        {
            public static IEnumerable<object[]> ValidateLinkedRecipientData()
            {
                string firstName = "eqh fname";
                string lastName = "eqh lname";
                int recipientIndex = 30;
                RecipientRole recipientRole = RecipientRole.Approver;
                int signOrder = 40;
                RecipientAuth recipientAuth = RecipientAuth.Portal;
                yield return data(
                    new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                    {
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid@email.com",
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.Exercise,
                            PackageRecipientLinkId = 50
                        },
                        SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                        {
                            Id = 25
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                    }
                );
                yield return data(
                    new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                    {
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "valid@email.com",
                            Id = 10,
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.Exercise,
                            PackageRecipientLinkId = 50
                        },
                        SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                        {
                            Id = 25
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                    }
                );
                yield return data(
                    new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                    {
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "notvalidemail.com",
                            Id = 10,
                            FirstName = firstName,
                            LastName = lastName
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.Exercise,
                            PackageRecipientLinkId = 50
                        },
                        SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                        {
                            Id = 25
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {recipientAuth}."
                        }
                    }
                );
                yield return data(
                    new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                    {
                        EquityHolder = new EquityHolderQuery()
                        {
                            Email = "notvalidemail.com",
                            Id = 10,
                            FirstName = firstName,
                            LastName = lastName
                        },
                        PackageRecipient = new PackageRecipientQuery()
                        {
                            AuthType = recipientAuth,
                            PackageRecipientId = 20,
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole,
                            RecipientType = RecipientType.Dynamic,
                            SignOrder = signOrder
                        },
                        PackageRecipientLink = new PackageRecipientLinkQuery()
                        {
                            LinkType = RecipientLinkType.Exercise,
                            PackageRecipientLinkId = 50
                        },
                        SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                        {
                            Id = 25
                        }
                    },
                    new List<LinkedEnvelopeValidationDTO>()
                    {
                        new LinkedEnvelopeValidationDTO()
                        {
                            DisplayName = $"{lastName}, {firstName}",
                            RecipientIndex = recipientIndex,
                            RecipientRole = recipientRole.ToString(),
                            SignOrder = signOrder,
                            ValidationMessage = $"Invalid email. Valid email required for {recipientAuth}."
                        }
                    }
                );
                foreach (var auth in Enums<RecipientAuth>().Where(a => a != RecipientAuth.Portal))
                {
                    yield return data(
                        new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                        {
                            EquityHolder = new EquityHolderQuery()
                            {
                                Email = "valid@email.com",
                                Id = 10,
                                FirstName = firstName,
                                LastName = lastName
                            },
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                AuthType = auth,
                                PackageRecipientId = 20,
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = signOrder
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.Exercise,
                                PackageRecipientLinkId = 50
                            },
                            SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                            {
                                Id = 25
                            }
                        },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = $"{lastName}, {firstName}",
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole.ToString(),
                                SignOrder = signOrder,
                                ValidationMessage = $"Invalid authentication type. Participant Portal must be used for this recipient."
                            }
                        }
                    );
                    yield return data(
                        new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                        {
                            EquityHolder = new EquityHolderQuery()
                            {
                                Email = "valid@email.com",
                                Id = 10,
                                FirstName = firstName,
                                LastName = lastName
                            },
                            PackageRecipient = new PackageRecipientQuery()
                            {
                                AuthType = auth,
                                PackageRecipientId = 20,
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole,
                                RecipientType = RecipientType.Dynamic,
                                SignOrder = signOrder
                            },
                            PackageRecipientLink = new PackageRecipientLinkQuery()
                            {
                                LinkType = RecipientLinkType.Exercise,
                                PackageRecipientLinkId = 50
                            },
                            SeedCapitalIssuanceQuery = new SeedCapitalIssuanceQuery()
                            {
                                Id = 25
                            }
                        },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = $"{lastName}, {firstName}",
                                RecipientIndex = recipientIndex,
                                RecipientRole = recipientRole.ToString(),
                                SignOrder = signOrder,
                                ValidationMessage = $"Invalid authentication type. Participant Portal must be used for this recipient."
                            }
                        }
                    );
                }

                object[] data(LinkedSeedCapitalIssueRecipientEnvelopeQuery linkedSeedCapitalIssueRecipientEnvelopeQuery, List<LinkedEnvelopeValidationDTO> linkedEnvelopeValidationDTOs)
                {
                    return new object[] { linkedSeedCapitalIssueRecipientEnvelopeQuery, linkedEnvelopeValidationDTOs };
                }
            }
        }

        private static object[] GetDistributionDataSelector(DistributionPackageQuery packageQuery)
        {
            PackageStatus packageStatus;
            if (packageQuery.EffectiveDate.HasValue)
            {
                packageStatus = packageQuery.EffectiveDate >= DateTimeOffset.Now ? PackageStatus.PendingRelease : PackageStatus.Released;
            }
            else
            {
                packageStatus = PackageStatus.PendingRelease;
            }
            return new object[]
            {
                packageQuery,
                new PackageDtoQuery()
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
                new PackageDtoQuery()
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
        private static string SerializeDateTime(DateTimeOffset dateTime)
        {
            return JsonConvert.DeserializeObject<string>(JsonConvert.SerializeObject(dateTime));
        }

        private static FilterData<T> SimpleFilter_String<T>(string testName, string propertyName, Func<string, T> propSetter)
            where T : new()
        {
            var match = propSetter("the Abc thing");
            var noMatch = propSetter("noMatch");
            return new FilterData<T>()
            {
                TestName = testName,
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { "abc" } } },
                Data = new List<T>() { match, noMatch },
                Expected = new List<T>() { match }
            };
        }

        private static FilterData<T> SimpleFilter_Decimal<T>(string testName, string propertyName, Func<decimal, T> propSetter)
            where T : new()
        {
            var match = propSetter(145);
            var noMatch = propSetter(80);
            return new FilterData<T>()
            {
                TestName = testName,
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { 145.ToString() } } },
                Data = new List<T>() { match, noMatch },
                Expected = new List<T>() { match }
            };
        }

        private static FilterData<T> StringEnumFilter<T>(string testName, string propertyName, Func<string, T> propSetter)
            where T : new()
        {
            var match = propSetter("the Abc thing");
            var noMatch = propSetter("noMatch");
            return new FilterData<T>()
            {
                TestName = testName,
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { "the Abc thing" } } },
                Data = new List<T>() { match, noMatch },
                Expected = new List<T>() { match }
            };
        }

        private static IEnumerable<FilterData<T>> DateFilter<T>(string propertyName, Func<DateTime, T> propSetter, string namePrefix = null)
            where T : new()
        {
            var now = DateTime.Now;
            var d1 = propSetter(now);
            var d2 = propSetter(now.AddDays(-2));
            var d3 = propSetter(now.AddDays(2));

            int id = 0;
            yield return new FilterData<T>()
            {
                TestName = namePrefix + nameof(DateFilter) + " " + ++id,
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { null, SerializeDateTime(now.AddDays(1)) } } },
                Data = new List<T>() { d1, d2, d3 },
                Expected = new List<T>() { d1, d2 }
            };
            yield return new FilterData<T>()
            {
                TestName = namePrefix + nameof(DateFilter) + " " + ++id,
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)) } } },
                Data = new List<T>() { d1, d2, d3 },
                Expected = new List<T>() { d1, d3 }
            };
            yield return new FilterData<T>()
            {
                TestName = namePrefix + nameof(DateFilter) + " " + ++id,
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)), SerializeDateTime(now.AddDays(1)) } } },
                Data = new List<T>() { d1, d2, d3 },
                Expected = new List<T>() { d1 }
            };
        }

        private static IEnumerable<FilterData<TFilter>> EnumFilter<TFilter, TEnum>(string testName, string propertyName, Func<TEnum, TFilter> propSetter)
            where TEnum : Enum
        {
            IEnumerable<TEnum> enums = Enums<TEnum>();
            int id = 0;
            foreach (TEnum e in enums)
            {
                yield return new FilterData<TFilter>()
                {
                    Data = enums.Select(propSetter).ToList(),
                    Expected = new List<TFilter>() { propSetter(e) },
                    Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { e.ToString() } } },
                    TestName = testName + $" enum filter {++id}"
                };
            }

            yield return new FilterData<TFilter>()
            {
                Data = enums.Select(propSetter).ToList(),
                Expected = enums.Select(propSetter).ToList(),
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), enums.Select(e => e.ToString()).ToList() } },
                TestName = testName + $" enum filter {++id}"
            };
        }

        private static IEnumerable<SortData<TSort>> StringSort<TSort>(string column, Func<TSort, object> expectedSort, Func<string, TSort> generator)
        {
            return SortData<TSort>(column, expectedSort,
                new string[] { "b", "a", "c" }.Select(generator).ToList());
        }

        private static IEnumerable<SortData<TSort>> NumberSort<TSort>(string column, Func<TSort, object> expectedSort, Func<int, TSort> generator)
        {
            return SortData<TSort>(column, expectedSort,
                new int[] { 2, 1, 3 }.Select(generator).ToList());
        }

        private static IEnumerable<SortData<TSort>> EnumSort<TSort, TEnum>(string column, Func<TSort, object> expectedSort, Func<TEnum, TSort> generator)
            where TEnum : Enum
        {
            return SortData<TSort>(column, expectedSort, Enums<TEnum>().Select(generator).ToList());
        }

        private static IEnumerable<SortData<TSort>> DateSort<TSort>(string column, DateTime reference, Func<TSort, object> expectedSort, Func<DateTime, TSort> generator)
        {
            return SortData<TSort>(column, expectedSort, new DateTime[] { reference.AddDays(-1), reference.AddDays(1), reference }.Select(generator).ToList());
        }

        private static IEnumerable<SortData<T>> SortData<T>(string column, Func<T, object> expectedSort, List<T> data)
        {
            yield return new SortData<T>()
            {
                Data = data,
                Expecation = data.OrderByDescending(expectedSort).ToList(),
                SortDTO = new SortDTO()
                {
                    SortColumn = column.FormatCamelCase(),
                    SortDescending = true
                }
            };
            yield return new SortData<T>()
            {
                Data = data,
                Expecation = data.OrderBy(expectedSort).ToList(),
                SortDTO = new SortDTO()
                {
                    SortColumn = column.FormatCamelCase(),
                    SortDescending = false
                }
            };
        }

        private static IEnumerable<FilterData<T>> GetCommonFilterData<T>(Func<int, T> entityIdSetter)
            where T : LinkedPackageRecipientQuery, new()
        {
            int id = 0;
            DateTimeOffset now = DateTimeOffset.Now;

            // Entity ID
            {
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EntityId).FormatCamelCase(), new List<string>() { "2" } } },
                    Data = new List<T>()
                        {
                            entityIdSetter(1),
                            entityIdSetter(2),
                        },
                    Expected = new List<T>()
                        {
                            entityIdSetter(2),
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EntityId).FormatCamelCase(), new List<string>() { "3" } } },
                    Data = new List<T>()
                        {
                            entityIdSetter(1),
                            entityIdSetter(2),
                        },
                    Expected = new List<T>()
                    {
                    }
                };
            }

            // Envelope Code
            {
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "2" } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "  2   " } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { " env-2  " } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { " ENV-2   " } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { " ENV   " } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "  2   " } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "3" } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                    {
                    }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "anv" } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                    {
                    }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "env-3" } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                    {
                    }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "env3" } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                    {
                    }
                };
            }

            // Equity Holder Code
            yield return SimpleFilter_String<T>(nameof(GetCommonFilterData) + " " + ++id, nameof(LinkedRecipientEnvelopeDTO.EquityHolderCode), (v) => new T() { EquityHolder = new EquityHolderQuery() { EquityHolderCode = v } });

            // Display Name
            {
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "abc" } } },
                    Data = new List<T>()
                        {
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "the Abc thing", FirstName = "", MiddleName = "" } },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "", FirstName = "the Abc thing", MiddleName = ""} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "", FirstName = "", MiddleName = "the Abc thing"} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "nomatch", FirstName = "", MiddleName = ""} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "", FirstName = "nomatch", MiddleName = ""} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "", FirstName = "", MiddleName = "nomatch"} },
                        },
                    Expected = new List<T>()
                        {
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "the Abc thing", FirstName = "", MiddleName = ""} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "", FirstName = "the Abc thing", MiddleName = ""} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "", FirstName = "", MiddleName = "the Abc thing"} },
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "abc, efg" } } },
                    Data = new List<T>()
                        {
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "match aBc", FirstName = "eFg match", MiddleName = ""} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "", FirstName = "match aBc", MiddleName = "eFg match"} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "no match abc", FirstName = "", MiddleName = "efg no match"} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "abc no match", FirstName = "efg match", MiddleName = ""} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "", FirstName = "match abc", MiddleName = "no match efg"} },
                        },
                    Expected = new List<T>()
                        {
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "match aBc", FirstName = "eFg match", MiddleName = ""} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "", FirstName = "match aBc", MiddleName = "eFg match"} },
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "abc, efg, hij" } } },
                    Data = new List<T>()
                        {
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "match aBc", FirstName = "eFg", MiddleName = "hij match"} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "match aBc", FirstName = "no match efg ", MiddleName = "hij match"} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "no match ac", FirstName = "efg", MiddleName = "hij no match"} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "no match abc", FirstName = "efg", MiddleName = "hi no match"} },
                        },
                    Expected = new List<T>()
                        {
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "match aBc", FirstName = "eFg", MiddleName = "hij match"} },
                        }
                };
            }

            // Status
            {
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Completed.ToString() } } },
                    Data = new List<T>()
                        {
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Completed } },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Declined } },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Error} },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Invalid } },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Pending } },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Created } },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Released } },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Voided } },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.WaitingForOthers } },
                        },
                    Expected = new List<T>()
                        {
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Completed } },
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Completed.ToString(), EnvelopeStatus.Voided.ToString() } } },
                    Data = new List<T>()
                        {
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Completed }       },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Declined }        },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Error}            },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Invalid }         },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Pending }         },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Created }      },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Released }        },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Voided }          },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.WaitingForOthers }},
                        },
                    Expected = new List<T>()
                        {
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatus = EnvelopeStatus.Completed } },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatus = EnvelopeStatus.Voided } },
                        }
                };
            }

            // Status Date
            {
                foreach (FilterData<T> data in DateFilter<T>(nameof(LinkedRecipientEnvelopeDTO.StatusDate), (d) => new T() { PackageEnvelope = new PackageEnvelopeQuery() { EnvelopeStatusLastModDateTime = d } }))
                {
                    yield return data;
                }
            }
        }

        private static IEnumerable<FilterData<T>> GetCommonGrantFilterData<T>()
            where T : LinkedAwardRecipientEnvelopeQuery, new()
        {
            int id = 0;

            // Grant Date
            {
                foreach (FilterData<T> data in DateFilter<T>(nameof(LinkedGrantEnvelopeDTO.GrantDate), d => new T() { GrantQuery = new GrantQuery() { GrantDate = d } }))
                {
                    yield return data;
                }
            }

            // Grant Number
            yield return SimpleFilter_String<T>(nameof(GetCommonGrantFilterData) + " " + ++id, nameof(LinkedGrantEnvelopeDTO.GrantNumber), v => new T() { GrantQuery = new GrantQuery() { GrantNumber = v } });

            // Grant Package Code
            yield return StringEnumFilter<T>(nameof(GetCommonGrantFilterData) + " " + ++id, nameof(LinkedGrantEnvelopeDTO.GrantPackageCode), v => new T() { GrantQuery = new GrantQuery() { GrantPackageCode = v } });

            // Grant Status
            {
                var awardEnumTranslator = new AwardEnumTranslator();
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonGrantFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedGrantEnvelopeDTO.GrantStatus).FormatCamelCase(), new List<string>() { GrantStatus.Active.ToString() } } },
                    Data = new string[] { "R", "P", "A", }.Select(gs => new T() { GrantQuery = new GrantQuery() { GrantStatus = gs }, PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.StockOption } }).ToList(),
                    Expected = new List<T>()
                    {
                        new T(){GrantQuery = new GrantQuery(){ GrantStatus = "A" } , PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.StockOption } },
                    }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonGrantFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedGrantEnvelopeDTO.GrantStatus).FormatCamelCase(), new List<string>() { GrantStatus.Active.ToString(), GrantStatus.Repriced.ToString() } } },
                    Data = new string[] { "R", "P", "A", }.Select(gs => new T() { GrantQuery = new GrantQuery() { GrantStatus = gs }, PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.StockOption } }).ToList(),
                    Expected = new List<T>()
                    {
                        new T(){GrantQuery = new GrantQuery(){ GrantStatus = "A" }, PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.StockOption } },
                        new T(){GrantQuery = new GrantQuery(){ GrantStatus = "R" }, PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.StockOption } },
                    }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonGrantFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedGrantEnvelopeDTO.GrantStatus).FormatCamelCase(), new List<string>() { GrantStatus.Active.ToString() } } },
                    Data = new string[] { "R", "P", "A", }.Select(gs => new T() { GrantQuery = new GrantQuery() { GrantStatus = gs }, PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.RsAward } }).ToList(),
                    Expected = new List<T>()
                    {
                        new T(){GrantQuery = new GrantQuery(){ GrantStatus = "A" }, PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.RsAward }  },
                    }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonGrantFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedGrantEnvelopeDTO.GrantStatus).FormatCamelCase(), new List<string>() { GrantStatus.Active.ToString(), GrantStatus.Repriced.ToString() } } },
                    Data = new string[] { "R", "P", "A", }.Select(gs => new T() { GrantQuery = new GrantQuery() { GrantStatus = gs }, PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.RsAward } }).ToList(),
                    Expected = new List<T>()
                    {
                        new T(){GrantQuery = new GrantQuery(){ GrantStatus = "A" }, PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.RsAward } },
                        new T(){GrantQuery = new GrantQuery(){ GrantStatus = "R" }, PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.RsAward } },
                    }
                };
            }

            // Grant Type
            {
                var awardEnumTranslator = new AwardEnumTranslator();
                var awardTypes = Enum.GetValues(typeof(AwardType))
                    .OfType<AwardType>()
                    .Where(at => _supportedAwardTypes.Contains(at));
                var awardData = awardTypes
                    .Select(at => new T() { GrantQuery = new GrantQuery() { GrantType = awardEnumTranslator.TranslateAwardType(at) } })
                    .ToList();
                foreach (AwardType at in awardTypes)
                {
                    yield return new FilterData<T>()
                    {
                        TestName = nameof(GetCommonGrantFilterData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>() { { nameof(LinkedGrantEnvelopeDTO.GrantType).FormatCamelCase(), new List<string>() { at.ToString() } } },
                        Data = awardData,
                        Expected = awardData.Where(ad => ad.GrantQuery.GrantType == awardEnumTranslator.TranslateAwardType(at)).ToList()
                    };
                }
            }

            // Plan Name
            yield return SimpleFilter_String<T>(nameof(GetCommonGrantFilterData) + " " + ++id, nameof(LinkedGrantEnvelopeDTO.PlanName), v => new T() { GrantQuery = new GrantQuery() { PlanName = v } });
        }

        private static IEnumerable<(SortDTO, List<T>, List<T>)> GetCommonSortData<T>()
            where T : LinkedPackageRecipientQuery, new()
        {
            DateTime now = DateTime.Now;
            // Envelope Code
            {
                yield return (
                    new SortDTO() { SortColumn = nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = false },
                    new List<T>()
                    {
                        new T() { PackageEnvelope = new PackageEnvelopeQuery(){SequenceNumber = 3} },
                        new T() { PackageEnvelope = new PackageEnvelopeQuery(){SequenceNumber = 1}},
                        new T() { PackageEnvelope = new PackageEnvelopeQuery(){SequenceNumber = 2}},
                    },
                    new List<T>()
                    {
                        new T() { PackageEnvelope = new PackageEnvelopeQuery(){SequenceNumber = 1} },
                        new T() { PackageEnvelope = new PackageEnvelopeQuery(){SequenceNumber = 2}},
                        new T() { PackageEnvelope = new PackageEnvelopeQuery(){SequenceNumber = 3}},
                    });
                yield return (
                    new SortDTO() { SortColumn = nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = true },
                    new List<T>()
                    {
                        new T() { PackageEnvelope = new PackageEnvelopeQuery(){SequenceNumber = 3} },
                        new T() { PackageEnvelope = new PackageEnvelopeQuery(){SequenceNumber = 1}},
                        new T() { PackageEnvelope = new PackageEnvelopeQuery(){SequenceNumber = 2}},
                    },
                    new List<T>()
                    {
                        new T() { PackageEnvelope = new PackageEnvelopeQuery(){SequenceNumber = 3} },
                        new T() { PackageEnvelope = new PackageEnvelopeQuery(){SequenceNumber = 2}},
                        new T() { PackageEnvelope = new PackageEnvelopeQuery(){SequenceNumber = 1}},
                    });
            }

            // Equity Holder Code
            {
                yield return (
                    new SortDTO() { SortColumn = nameof(LinkedRecipientEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = false },
                    new List<T>()
                    {
                        new T(){EquityHolder = new EquityHolderQuery(){ EquityHolderCode = "B"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ EquityHolderCode = "A"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ EquityHolderCode = "C"} }
                    },
                    new List<T>()
                    {
                        new T(){EquityHolder = new EquityHolderQuery(){ EquityHolderCode = "A"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ EquityHolderCode = "B"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ EquityHolderCode = "C"} },
                    });
                yield return (
                    new SortDTO() { SortColumn = nameof(LinkedRecipientEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = true },
                    new List<T>()
                    {
                        new T(){EquityHolder = new EquityHolderQuery(){ EquityHolderCode = "B"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ EquityHolderCode = "A"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ EquityHolderCode = "C"} }
                    },
                    new List<T>()
                    {
                        new T(){EquityHolder = new EquityHolderQuery(){ EquityHolderCode = "C"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ EquityHolderCode = "B"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ EquityHolderCode = "A"} },
                    });

            }

            // Display Name 
            {
                yield return (
                    new SortDTO() { SortColumn = nameof(LinkedRecipientEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = false },
                    new List<T>()
                    {
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "B", MiddleName = "D"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "B", MiddleName = "C"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "B", MiddleName = "E"} }
                    },
                    new List<T>()
                    {
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "B", MiddleName = "C"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "B", MiddleName = "D"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "B", MiddleName = "E"} },
                    });
                yield return (
                    new SortDTO() { SortColumn = nameof(LinkedRecipientEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = true },
                    new List<T>()
                    {
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "B", MiddleName = "D"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "B", MiddleName = "C"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "B", MiddleName = "E"} },
                    },
                    new List<T>()
                    {
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "B", MiddleName = "E"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "B", MiddleName = "D"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "B", MiddleName = "C"} },
                    });

                yield return (
                    new SortDTO() { SortColumn = nameof(LinkedRecipientEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = false },
                    new List<T>()
                    {
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "D", MiddleName = "B"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "C", MiddleName = "B"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "E", MiddleName = "B"} },
                    },
                    new List<T>()
                    {
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "C", MiddleName = "B"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "D", MiddleName = "B"}},
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "E", MiddleName = "B"}},
                    });
                yield return (
                    new SortDTO() { SortColumn = nameof(LinkedRecipientEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = true },
                    new List<T>()
                    {
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "D", MiddleName = "B"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "C", MiddleName = "B"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "E", MiddleName = "B"} },
                    },
                    new List<T>()
                    {
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "E", MiddleName = "B"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "D", MiddleName = "B"}},
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "A", FirstName = "C", MiddleName = "B"}},
                    });

                yield return (
                    new SortDTO() { SortColumn = nameof(LinkedRecipientEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = false },
                    new List<T>()
                    {
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "D", FirstName = "A", MiddleName = "B"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "C", FirstName = "A", MiddleName = "B"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "E", FirstName = "A", MiddleName = "B"} },
                    },
                    new List<T>()
                    {
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "C", FirstName = "A", MiddleName = "B"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "D", FirstName = "A", MiddleName = "B"}},
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "E", FirstName = "A", MiddleName = "B"}},
                    });
                yield return (
                    new SortDTO() { SortColumn = nameof(LinkedRecipientEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = true },
                    new List<T>()
                    {
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "D", FirstName = "A", MiddleName = "B"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "C", FirstName = "A", MiddleName = "B"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "E", FirstName = "A", MiddleName = "B"} },
                    },
                    new List<T>()
                    {
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "E", FirstName = "A", MiddleName = "B"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "D", FirstName = "A", MiddleName = "B"} },
                        new T(){EquityHolder = new EquityHolderQuery(){ LastName = "C", FirstName = "A", MiddleName = "B"} },
                    });

            }

            // Status
            {
                yield return (
                        new SortDTO() { SortColumn = nameof(LinkedRecipientEnvelopeDTO.Status).FormatCamelCase(), SortDescending = false },
                        new List<T>()
                        {
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatus =  EnvelopeStatus.Completed} }     ,
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatus = EnvelopeStatus.Invalid}         },
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatus = EnvelopeStatus.WaitingForOthers}},
                        },
                        new List<T>()
                        {
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatus = EnvelopeStatus.Invalid} },
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatus = EnvelopeStatus.WaitingForOthers } },
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatus =  EnvelopeStatus.Completed} },
                        });
                yield return (
                    new SortDTO() { SortColumn = nameof(LinkedRecipientEnvelopeDTO.Status).FormatCamelCase(), SortDescending = true },
                        new List<T>()
                        {
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatus =  EnvelopeStatus.Completed} },
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatus = EnvelopeStatus.Invalid} },
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatus = EnvelopeStatus.WaitingForOthers} },
                        },
                        new List<T>()
                        {
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatus =  EnvelopeStatus.Completed} },
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatus = EnvelopeStatus.WaitingForOthers} },
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatus = EnvelopeStatus.Invalid} },
                        });
            }

            // Status Date
            {
                yield return (
                        new SortDTO() { SortColumn = nameof(LinkedRecipientEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = false },
                        new List<T>()
                        {
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatusLastModDateTime = now.AddDays(1)} },
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatusLastModDateTime = now} },
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatusLastModDateTime = now.AddDays(-1)} },
                        },
                        new List<T>()
                        {
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatusLastModDateTime = now.AddDays(-1)} },
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatusLastModDateTime = now} },
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatusLastModDateTime = now.AddDays(1)} },
                        });
                yield return (
                        new SortDTO() { SortColumn = nameof(LinkedRecipientEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = true },
                        new List<T>()
                        {
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatusLastModDateTime = now.AddDays(1)} },
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatusLastModDateTime = now.AddDays(-1)} },
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatusLastModDateTime = now} },
                        },
                        new List<T>()
                        {
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatusLastModDateTime = now.AddDays(1)} },
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatusLastModDateTime = now} },
                        new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatusLastModDateTime = now.AddDays(-1)} },
                        });
            }
        }

        private static IEnumerable<(SortDTO, List<T>, List<T>)> GetCommonGrantSortData<T>()
            where T : LinkedAwardRecipientEnvelopeQuery, new()
        {
            DateTime now = DateTime.Now;

            // Grant Date
            {
                yield return (
                   new SortDTO() { SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantDate).FormatCamelCase(), SortDescending = true },
                   new List<T>()
                   {
                        new T(){GrantQuery = new GrantQuery(){ GrantDate = now.AddDays(1)} },
                        new T(){GrantQuery = new GrantQuery(){ GrantDate = now} },
                        new T(){GrantQuery = new GrantQuery(){ GrantDate = now.AddDays(-1)} },
                   },
                   new List<T>()
                   {
                        new T(){GrantQuery = new GrantQuery(){GrantDate = now.AddDays(1)} },
                        new T(){GrantQuery = new GrantQuery(){GrantDate = now} },
                        new T(){GrantQuery = new GrantQuery(){GrantDate = now.AddDays(-1)} },
                   });
                yield return (
                            new SortDTO() { SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantDate).FormatCamelCase(), SortDescending = false },
                        new List<T>()
                        {
                        new T(){GrantQuery = new GrantQuery(){GrantDate = now.AddDays(1)} },
                        new T(){GrantQuery = new GrantQuery(){GrantDate = now} },
                        new T(){GrantQuery = new GrantQuery(){GrantDate = now.AddDays(-1)} },
                        },
                        new List<T>()
                        {
                        new T(){GrantQuery = new GrantQuery(){GrantDate = now.AddDays(-1)} },
                        new T(){GrantQuery = new GrantQuery(){GrantDate = now} },
                        new T(){GrantQuery = new GrantQuery(){GrantDate = now.AddDays(1)} },
                        });
            }

            // Grant Number
            {
                yield return (
                       new SortDTO() { SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantNumber).FormatCamelCase(), SortDescending = true },
                   new List<T>()
                   {
                        new T(){GrantQuery = new GrantQuery(){GrantNumber = "B"} },
                        new T(){GrantQuery = new GrantQuery(){GrantNumber = "A"} },
                        new T(){GrantQuery = new GrantQuery(){GrantNumber = "C"} }
                   },
                   new List<T>()
                   {
                        new T(){GrantQuery = new GrantQuery(){GrantNumber = "C"} },
                        new T(){GrantQuery = new GrantQuery(){GrantNumber = "B"}},
                        new T(){GrantQuery = new GrantQuery(){GrantNumber = "A"}},
                   });
                yield return (
                            new SortDTO() { SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantNumber).FormatCamelCase(), SortDescending = false },
                        new List<T>()
                        {
                        new T(){GrantQuery = new GrantQuery(){GrantNumber = "B"} },
                        new T(){GrantQuery = new GrantQuery(){GrantNumber = "A"} },
                        new T(){GrantQuery = new GrantQuery(){GrantNumber = "C"} }
                        },
                        new List<T>()
                        {
                        new T(){GrantQuery = new GrantQuery(){GrantNumber = "A"} },
                        new T(){GrantQuery = new GrantQuery(){GrantNumber = "B"}},
                        new T(){GrantQuery = new GrantQuery(){GrantNumber = "C"}},
                        });
            }

            // Grant Package Code
            {
                yield return (
                       new SortDTO() { SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantPackageCode).FormatCamelCase(), SortDescending = true },
                   new List<T>()
                   {
                        new T(){GrantQuery = new GrantQuery(){GrantPackageCode = "B"} },
                        new T(){GrantQuery = new GrantQuery(){GrantPackageCode = "A"} },
                        new T(){GrantQuery = new GrantQuery(){GrantPackageCode = "C"} }
                   },
                   new List<T>()
                   {
                        new T(){GrantQuery = new GrantQuery(){GrantPackageCode = "C"} },
                        new T(){GrantQuery = new GrantQuery(){GrantPackageCode = "B"}},
                        new T(){GrantQuery = new GrantQuery(){GrantPackageCode = "A"}},
                   });
                yield return (
                            new SortDTO() { SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantPackageCode).FormatCamelCase(), SortDescending = false },
                        new List<T>()
                        {
                        new T(){GrantQuery = new GrantQuery(){GrantPackageCode = "B"} },
                        new T(){GrantQuery = new GrantQuery(){GrantPackageCode = "A"} },
                        new T(){GrantQuery = new GrantQuery(){GrantPackageCode = "C"} }
                        },
                        new List<T>()
                        {
                        new T(){GrantQuery = new GrantQuery(){GrantPackageCode = "A"} },
                        new T(){GrantQuery = new GrantQuery(){GrantPackageCode = "B"}},
                        new T(){GrantQuery = new GrantQuery(){GrantPackageCode = "C"}},
                        });
            }

            // Grant Status
            {
                var grantEnumTranslator = new AwardEnumTranslator();
                yield return (
                    new SortDTO() { SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantStatus).FormatCamelCase(), SortDescending = true },
                   new List<T>()
                   {
                        new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Active) }, PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.RsAward } },
                        new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Pending)}, PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.RsAward }},
                        new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Repriced)}, PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.RsAward }},
                   },
                   new List<T>()
                   {
                        new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Repriced)}, PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.RsAward }},
                        new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Active) } , PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.RsAward }},
                        new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Pending)}, PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.RsAward }},
                   });
                yield return (
                    new SortDTO() { SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantStatus).FormatCamelCase(), SortDescending = false },
                    new List<T>()
                    {
                    new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Active) } , PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.RsAward }},
                    new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Pending)}, PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.RsAward }},
                    new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Repriced)}, PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.RsAward }},
                   },
                   new List<T>()
                   {
                        new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Pending)}, PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.RsAward }},
                        new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Active) } , PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.RsAward }},
                        new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Repriced)}, PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.RsAward }},
                    });
                yield return (
                    new SortDTO() { SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantStatus).FormatCamelCase(), SortDescending = true },
                   new List<T>()
                   {
                        new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Active) }, PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.StockOption } },
                        new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Pending)}, PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.StockOption }},
                        new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Repriced)}, PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.StockOption }},
                   },
                   new List<T>()
                   {
                        new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Repriced)}, PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.StockOption }},
                        new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Active) } , PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.StockOption }},
                        new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Pending)}, PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.StockOption }},
                   });
                yield return (
                    new SortDTO() { SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantStatus).FormatCamelCase(), SortDescending = false },
                    new List<T>()
                    {
                    new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Active) } , PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.StockOption }},
                    new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Pending)}, PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.StockOption }},
                    new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Repriced)}, PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.StockOption }},
                   },
                   new List<T>()
                   {
                        new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Pending)}, PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.StockOption }},
                        new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Active) } , PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.StockOption }},
                        new T(){GrantQuery = new GrantQuery(){GrantStatus = grantEnumTranslator.TranslateGrantStatus(GrantStatus.Repriced)}, PackageRecipientLink = new PackageRecipientLinkQuery(){LinkType = RecipientLinkType.StockOption }},
                    });
            }

            // Grant Type
            {
                yield return (
                   new SortDTO() { SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantType).FormatCamelCase(), SortDescending = true },
                   new List<T>()
                   {
                            new T(){GrantQuery = new GrantQuery(){GrantType = "B"} },
                            new T(){GrantQuery = new GrantQuery(){GrantType = "A"} },
                            new T(){GrantQuery = new GrantQuery(){GrantType = "C"} }
                   },
                   new List<T>()
                   {
                            new T(){GrantQuery = new GrantQuery(){GrantType = "C"} },
                            new T(){GrantQuery = new GrantQuery(){GrantType = "B"} },
                            new T(){GrantQuery = new GrantQuery(){GrantType = "A"} },
                   });
                yield return (
                        new SortDTO() { SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantType).FormatCamelCase(), SortDescending = false },
                        new List<T>()
                        {
                        new T(){GrantQuery = new GrantQuery(){GrantType = "B"} },
                        new T(){GrantQuery = new GrantQuery(){GrantType = "A"} },
                        new T(){GrantQuery = new GrantQuery(){GrantType = "C"} }
                        },
                        new List<T>()
                        {
                        new T(){GrantQuery = new GrantQuery(){GrantType = "A"} },
                        new T(){GrantQuery = new GrantQuery(){GrantType = "B"}},
                        new T(){GrantQuery = new GrantQuery(){GrantType = "C"}}
                        });
            }

            // Plan Name
            {
                yield return (
                       new SortDTO() { SortColumn = nameof(LinkedGrantEnvelopeDTO.PlanName).FormatCamelCase(), SortDescending = true },
                   new List<T>()
                   {
                        new T(){GrantQuery = new GrantQuery(){PlanName = "B"} },
                        new T(){GrantQuery = new GrantQuery(){PlanName = "A"} },
                        new T(){GrantQuery = new GrantQuery(){PlanName = "C"} }
                   },
                   new List<T>()
                   {
                        new T(){GrantQuery = new GrantQuery(){PlanName = "C"} },
                        new T(){GrantQuery = new GrantQuery(){PlanName = "B"} },
                        new T(){GrantQuery = new GrantQuery(){PlanName = "A"} },
                   });
                yield return (
                        new SortDTO() { SortColumn = nameof(LinkedGrantEnvelopeDTO.PlanName).FormatCamelCase(), SortDescending = false },
                        new List<T>()
                        {
                        new T(){ GrantQuery = new GrantQuery(){PlanName = "B"} },
                        new T(){ GrantQuery = new GrantQuery(){PlanName = "A"} },
                        new T(){ GrantQuery = new GrantQuery(){PlanName = "C"} }
                        },
                        new List<T>()
                        {
                        new T(){GrantQuery = new GrantQuery(){ PlanName = "A"} },
                        new T(){GrantQuery = new GrantQuery(){ PlanName = "B"}},
                        new T(){GrantQuery = new GrantQuery(){ PlanName = "C"}},
                        });
            }
        }

        private static IEnumerable<T> Enums<T>() where T : Enum
        {
            return Enum.GetValues(typeof(T)).OfType<T>();
        }
    }
}
