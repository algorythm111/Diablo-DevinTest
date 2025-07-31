using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Lookup;
using EM.DTO.Documents.Enums;
using EM.Entities.Companies;
using EM.Entities.Enums;
using EM.Entities.Lookups;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using Z.EntityFramework.Plus;

namespace EM.Entities.Repositories
{
    public class LookupRepository : SessionInfoRepository, ILookupRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<LookupRepository>();

        private readonly IDocumentManagementRepository _documentManagementRepository;
        private readonly IFeatureRepository _featureRepository;

        /// <summary>
        /// constructor
        /// </summary>
        /// <param name="dbContext"></param>
        /// <param name="documentManagementRepository"></param>
        /// <param name="featureRepository"></param>
        public LookupRepository(
            IOracleContext dbContext,
            IDocumentManagementRepository documentManagementRepository,
            IFeatureRepository featureRepository
            ) : base(dbContext)
        {
            _documentManagementRepository = documentManagementRepository;
            _featureRepository = featureRepository;
        }

        /// <summary>
        /// get all lookups with lookup category for the company
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [Trace]
        public IList<LookupCategoryDomain> GetLookups(int companyId, int userId, int roleId)
        {
            bool isEnableTaxGroup = _featureRepository.IsFeatureEnabled(FeatureCode.EnableTaxGroup, companyId).Enabled;

            using (var trans = context.Database.BeginTransaction())
            {
                var companyCategory =
                context.BS__COMPANY_LOOKUP_CATEGORIES.FirstOrDefault(
                    a => a.COMPANYID == companyId && a.LOOKUPCATEGORYID == 21);
                if (companyCategory == null)
                {
                    context.BS__COMPANY_LOOKUP_CATEGORIES.Add(new BS__COMPANY_LOOKUP_CATEGORY
                    {
                        COMPANYID = companyId,
                        LOOKUPCATEGORYID = 21,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = userId
                    });
                }

                foreach (var country in context.BS__LOOKUP_VALUES.Where(
                    country =>
                        country.COMPANYID == companyId && country.LOOKUPCATEGORYID == 6 &&
                        !context.BS__LOOKUP_VALUES.Any(
                            currency =>
                                currency.LOOKUPCATEGORYID == 21 && currency.COMPANYID == companyId &&
                                currency.VALUE == country.VALUE)))
                {

                    var defaultCountry =
                        context.BS__LOOKUP_VALUES.FirstOrDefault(
                            a => a.COMPANYID == null && a.LOOKUPCATEGORYID == 21 && a.VALUE == country.VALUE);

                    var key =
                        context.Database.SqlQuery<long>("SELECT SEQ_BS__LOOKUP_VALUE.NextVal FROM DUAL")
                            .FirstOrDefault();

                    var entity = new BS__LOOKUP_VALUE
                    {
                        LOOKUPID = key,
                        COMPANYID = companyId,
                        LOOKUPCATEGORYID = 21,
                        VALUE = country.VALUE,
                        DESCRIPTION = defaultCountry?.DESCRIPTION,
                        PARENTLOOKUPID = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = userId
                    };
                    context.BS__LOOKUP_VALUES.Add(entity);

                }

                context.SaveChanges();

                trans.Commit();
            }

            //Check if user has permissions to SOA role
            var userHasSOA = context.BS__EMS_COMPANY_ROLE_USERS.Where(x => x.USERID == userId && x.COMPANYID == companyId && x.ROLEID == (int)RoleEnum.Stock_Option_Admin).FirstOrDefault();

            //Check if current role is ESPP the company has SOA role.

            if (roleId == (int)RoleEnum.ESPP_Plan_Admin)
            {
                //if user doesn't have SOA role,  do not show the following look up categories.                                                       
                //AwardLabel, GrantPackageCode, ExercisePackageCode, CertificateLocation
                if (userHasSOA == null)
                {
                    var predicateLookupCategory = PredicateBuilder.True<BS__LOOKUP_CATEGORY>()
                       .And(x => x.COMPANYSPECIFICFLAG == "Y")
                       .And(x => x.LOOKUPCATEGORYID != (int)LookupCategory.AwardLabel)
                       .And(x => x.LOOKUPCATEGORYID != (int)LookupCategory.GrantPackageCode)
                       .And(x => x.LOOKUPCATEGORYID != (int)LookupCategory.ExercisePackageCode)
                       .And(x => x.LOOKUPCATEGORYID != (int)LookupCategory.CertificateLocation);

                    if (!isEnableTaxGroup && !IsLookUpValuesExist(companyId))
                    {
                        predicateLookupCategory = predicateLookupCategory.And(x => x.LOOKUPCATEGORYID != (int)LookupCategory.TaxGroup);
                    }

                    var esppLookup = context.BS__LOOKUP_CATEGORIES.AsExpandable().Where(predicateLookupCategory).Select(a => new
                    {
                        Id = (int)a.LOOKUPCATEGORYID,
                        Category = a.LOOKUPCATEGORY,
                        ParentCategories = a.BS__LOOKUP_CATEGORY1.ToList(),
                        ParentCategory = a.BS__LOOKUP_CATEGORY2,
                    });
                    var esppCategories = new List<LookupCategoryDomain>();

                    foreach (var a in esppLookup.OrderBy(a => a.Category))
                    {
                        esppCategories.Add(new LookupCategoryDomain
                        {
                            Id = a.Id,
                            Category = a.Category,
                            ParentLookupCategory =
                            a.ParentCategory == null
                                ? null
                                : new LookupCategoryDomain
                                {
                                    Id = (int)a.ParentCategory.LOOKUPCATEGORYID,
                                    Category = a.ParentCategory.LOOKUPCATEGORY
                                },
                            LookupValues = new List<LookupValueDomain>()
                        });
                    }

                    return esppCategories;
                }
            }

            var predicateLC = PredicateBuilder.True<BS__LOOKUP_CATEGORY>()
                  .And(x => x.COMPANYSPECIFICFLAG == "Y");

            if (!isEnableTaxGroup && !IsLookUpValuesExist(companyId))
            {
                predicateLC = predicateLC.And(x => x.LOOKUPCATEGORYID != (int)LookupCategory.TaxGroup);
            }

            var lookup = context.BS__LOOKUP_CATEGORIES.AsExpandable().Where(predicateLC).Select(a => new
            {
                Id = (int)a.LOOKUPCATEGORYID,
                Category = a.LOOKUPCATEGORY,
                ParentCategories = a.BS__LOOKUP_CATEGORY1.ToList(),
                ParentCategory = a.BS__LOOKUP_CATEGORY2,
            });
            var categories = new List<LookupCategoryDomain>();

            foreach (var a in lookup.OrderBy(a => a.Category))
            {
                categories.Add(new LookupCategoryDomain
                {
                    Id = a.Id,
                    Category = a.Category,
                    ParentLookupCategory =
                    a.ParentCategory == null
                        ? null
                        : new LookupCategoryDomain
                        {
                            Id = (int)a.ParentCategory.LOOKUPCATEGORYID,
                            Category = a.ParentCategory.LOOKUPCATEGORY
                        },
                    LookupValues = new List<LookupValueDomain>()
                });
            }

            return categories;

        }


        /// <summary>
        /// get all ESPP lookups with lookup category for the company
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        public IList<LookupCategoryDomain> GetEsppLookups(int companyId, int userId)
        {

            var lookup = context.BS__LOOKUP_CATEGORIES.Where(a => a.COMPANYSPECIFICFLAG == "Y" && (a.LOOKUPCATEGORYID == 29 || a.LOOKUPCATEGORYID == 33)).Select(a => new
            {
                Id = (int)a.LOOKUPCATEGORYID,
                Category = a.LOOKUPCATEGORYID == 29 ? "ESPP Subscription Agreement Code" : a.LOOKUPCATEGORY,
                ParentCategories = a.BS__LOOKUP_CATEGORY1.ToList(),
                ParentCategory = a.BS__LOOKUP_CATEGORY2,
            });

            var categories = new List<LookupCategoryDomain>();

            foreach (var a in lookup.OrderBy(a => a.Category))
            {
                categories.Add(new LookupCategoryDomain
                {
                    Id = a.Id,
                    Category = a.Category,
                    ParentLookupCategory =
                    a.ParentCategory == null
                        ? null
                        : new LookupCategoryDomain
                        {
                            Id = (int)a.ParentCategory.LOOKUPCATEGORYID,
                            Category = a.ParentCategory.LOOKUPCATEGORY
                        },
                    LookupValues = new List<LookupValueDomain>()
                });
            }

            return categories;
        }
        /// <summary>
        /// get lookup all categories and lookup values for a category
        /// </summary>
        /// <param name="lookupCategoryId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public LookupCategoryDomain GetEsppLookupCategoriesByLookupId(int lookupCategoryId, int companyId)
        {
            if (lookupCategoryId == 29)
            {
                var lookup =
                    context.BS__LOOKUP_CATEGORIES.Where(x => x.LOOKUPCATEGORYID == lookupCategoryId).Select(a => new
                    {
                        Id = (int)a.LOOKUPCATEGORYID,
                        Category = a.LOOKUPCATEGORY,
                        ParentCategories = a.BS__LOOKUP_CATEGORY1.ToList(),
                        ParentCategory = a.BS__LOOKUP_CATEGORY2,
                        LookupValues = (from v in context.BS__LOOKUP_VALUES
                                        join ct in context.EMS_LOOKUP_CATEGORY_TYPES on v.LOOKUPID equals ct.LOOKUPID
                                        where v.LOOKUPCATEGORYID == lookupCategoryId && v.COMPANYID == companyId && ct.TYPE == "ESPP"
                                        select new
                                        {
                                            LOOKUPID = v.LOOKUPID,
                                            VALUE = v.VALUE,
                                            DESCRIPTION = v.DESCRIPTION,
                                            //parent = v.BS__LOOKUP_VALUE2,
                                            parentLOOKUPID = v.BS__LOOKUP_VALUE2 == null ? 0 : v.BS__LOOKUP_VALUE2.LOOKUPID,
                                            parentVALUE = v.BS__LOOKUP_VALUE2.VALUE,
                                            parentDESCRIPTION = v.BS__LOOKUP_VALUE2.DESCRIPTION

                                        }
                                        ).ToList()
                    }).First();
                var category = lookup == null
                ? new LookupCategoryDomain()
                : new LookupCategoryDomain
                {
                    Id = lookup.Id,
                    Category = lookup.Category,
                    ParentLookupCategory = lookup.ParentCategory == null
                        ? null
                        : new LookupCategoryDomain
                        {
                            Id = (int)lookup.ParentCategory.LOOKUPCATEGORYID,
                            Category = lookup.ParentCategory.LOOKUPCATEGORY
                        },
                    LookupValues =
                        lookup.LookupValues == null || !lookup.LookupValues.Any()
                            ? new List<LookupValueDomain>()
                            : lookup.LookupValues.Select(
                                b =>
                                    new LookupValueDomain
                                    {
                                        Id = (int)b.LOOKUPID,
                                        Value = b.VALUE,
                                        Description = b.DESCRIPTION,
                                        ParentLookupValue = b.parentLOOKUPID == 0
                                            ? null
                                            : new LookupValueDomain
                                            {
                                                Id = b.parentLOOKUPID.ToInt(),
                                                Value = b.parentVALUE,
                                                Description = b.parentDESCRIPTION
                                            }
                                    }).ToList()
                };

                return category;
            }
            else if (lookupCategoryId == 33)
            {
                var lookup =
                    context.BS__LOOKUP_CATEGORIES.Where(x => x.LOOKUPCATEGORYID == lookupCategoryId).Select(a => new
                    {
                        Id = (int)a.LOOKUPCATEGORYID,
                        Category = a.LOOKUPCATEGORY,
                        ParentCategories = a.BS__LOOKUP_CATEGORY1.ToList(),
                        ParentCategory = a.BS__LOOKUP_CATEGORY2,
                        LookupValues = a.BS__LOOKUP_VALUE.Where(b => b.COMPANYID == companyId).ToList(),
                    }).First();

                var category = lookup == null
                ? new LookupCategoryDomain()
                : new LookupCategoryDomain
                {
                    Id = lookup.Id,
                    Category = lookup.Category,
                    ParentLookupCategory = lookup.ParentCategory == null
                        ? null
                        : new LookupCategoryDomain
                        {
                            Id = (int)lookup.ParentCategory.LOOKUPCATEGORYID,
                            Category = lookup.ParentCategory.LOOKUPCATEGORY
                        },
                    LookupValues =
                        lookup.LookupValues == null || !lookup.LookupValues.Any()
                            ? new List<LookupValueDomain>()
                            : lookup.LookupValues.Select(
                                b =>
                                    new LookupValueDomain
                                    {
                                        Id = (int)b.LOOKUPID,
                                        Value = b.VALUE,
                                        Description = b.DESCRIPTION,
                                        ParentLookupValue = b.BS__LOOKUP_VALUE2 == null
                                            ? null
                                            : new LookupValueDomain
                                            {
                                                Id = (int)b.BS__LOOKUP_VALUE2.LOOKUPID,
                                                Value = b.BS__LOOKUP_VALUE2.VALUE,
                                                Description = b.BS__LOOKUP_VALUE2.DESCRIPTION
                                            }
                                    }).ToList()
                };

                return category;
            }
            else
            {
                return new LookupCategoryDomain();
            }

        }


        /// <summary>
        /// get lookup all categories and lookup values for a category
        /// </summary>
        /// <param name="lookupCategoryId"></param>
        /// <param name="companyId"></param>
        /// <param name="searchText"></param>
        /// <param name="limit"></param>
        /// <param name="exclude"></param>
        /// <returns></returns>
        [Trace]
        public LookupCategoryDomain GetLookupCategoriesByLookupId(int lookupCategoryId, int companyId, string searchText = null, int? limit = null, int[] exclude = null)
        {
            var lookup = context.BS__LOOKUP_CATEGORIES
                .Where(x => x.LOOKUPCATEGORYID == lookupCategoryId)
                .Select(a => new
                {
                    Id = (int)a.LOOKUPCATEGORYID,
                    Category = a.LOOKUPCATEGORY,
                    ParentCategory = a.BS__LOOKUP_CATEGORY2,
                }).FirstOrDefault(); // materialize

            if (lookup == null) return null;

            // Check if the lookup category requires a company filter
            bool requiresCompanyFilter = CompanyRequired(lookupCategoryId);

            // Build query
            var predicate = PredicateBuilder.True<BS__LOOKUP_VALUE>()
                .And(x => x.LOOKUPCATEGORYID == lookupCategoryId);

            if (requiresCompanyFilter)
            {
                predicate = predicate.And(x => x.COMPANYID == companyId);
            }

            if (searchText != null)
            {
                searchText = searchText.ToUpperInvariant();
                string likeExpression = $"%{searchText}%";
                predicate = predicate.And(x => DbFunctions.Like(x.VALUE.ToUpper(), likeExpression));
            }

            if (exclude != null)
            {
                predicate = predicate.And(x => !exclude.Contains((int)x.LOOKUPID));
            }

            var query = context.BS__LOOKUP_VALUES.AsExpandable().Where(predicate);

            if (limit.HasValue)
            {
                query = query.OrderByDescending(x => x.LOOKUPID).Take(limit.Value);
            }

            // materialize
            var lookupValues = query.ToList();

            var category = new LookupCategoryDomain()
            {
                Id = lookup.Id,
                Category = lookup.Category,
                ParentLookupCategory = lookup.ParentCategory == null
                    ? null
                    : new LookupCategoryDomain
                    {
                        Id = (int)lookup.ParentCategory.LOOKUPCATEGORYID,
                        Category = lookup.ParentCategory.LOOKUPCATEGORY
                    },
                LookupValues = lookupValues.Select(b => new LookupValueDomain()
                {
                    Id = (int)b.LOOKUPID,
                    Value = b.VALUE,
                    Description = b.DESCRIPTION,
                    ParentLookupValue = b.BS__LOOKUP_VALUE2 == null
                        ? null
                        : new LookupValueDomain()
                        {
                            Id = (int)b.BS__LOOKUP_VALUE2.LOOKUPID,
                            Value = b.BS__LOOKUP_VALUE2.VALUE,
                            Description = b.BS__LOOKUP_VALUE2.DESCRIPTION
                        }
                }).ToList(),
            };

            return category;
        }

        /// <summary>
        /// get a lookup category and look up value domain for a lookup value id
        /// </summary>
        /// <param name="lookupValueId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public LookupCategoryValueDomain GetLookupCategoryValueDomainByLookupValueId(int lookupValueId, int companyId)
        {

            var lookup =
                context.BS__LOOKUP_VALUES.FirstOrDefault(a => a.LOOKUPID == lookupValueId && a.COMPANYID == companyId);

            if (lookup == null) return new LookupCategoryValueDomain();

            var lookValue = new LookupCategoryValueDomain
            {
                Id = (int)lookup.LOOKUPCATEGORYID,
                Category = lookup.BS__LOOKUP_CATEGORY.LOOKUPCATEGORY,
                LookupValueId = (int?)lookup.LOOKUPID,
                Value = lookup.VALUE,
                Description = lookup.DESCRIPTION,
                ParentLookupValueId = (int?)lookup.PARENTLOOKUPID,
                ParentLookupValue = lookup.BS__LOOKUP_VALUE2?.VALUE,
                CountryDescription = (int)lookup.LOOKUPCATEGORYID == (int)LookupCategory.CountryCurrency ? context.BS__LOOKUP_VALUES.FirstOrDefault(x => x.VALUE == lookup.VALUE && x.LOOKUPCATEGORYID == (int)LookupCategory.Country && x.COMPANYID == companyId)?.DESCRIPTION : string.Empty
            };

            return lookValue;

        }

        /// <summary>
        /// get look up options
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [Trace]
        public LookupOptions GetLookupOptions(int companyId, int userId, int roleId)
        {
            var futures = new
            {
                Categories = GetCategories(companyId, userId, roleId),
                Countries = GetCountries(companyId),
                CountryCurrenyCountries = GetCountryCurrencyCountries(companyId),
                LookupState = GetStates(companyId),
                DistrictStateCountries = GetStatesAndCountriesForDistrictRegion(companyId),
                StockExchanges = GetStockExchange(companyId),
            };

            var options = new LookupOptions
            {
                Categories = futures.Categories.ToDictionary(a => (int)a.LOOKUPCATEGORYID, a => a.LOOKUPCATEGORY),
                Countries = futures.Countries.ToDictionary(a => a.VALUE, a => a.DESCRIPTION),
                CountryCurrenyCountries = futures.CountryCurrenyCountries.ToDictionary(a => a.VALUE, a => a.DESCRIPTION),
                LookupState = new LookupState { States = futures.LookupState.Item1.ToDictionary(a => a.VALUE, a => a.DESCRIPTION), Countries = futures.LookupState.Item2.ToDictionary(a => (int)a.LOOKUPID, a => a.DESCRIPTION) },
                DistrictStateCountries = futures.DistrictStateCountries.ToDictionary(a => (int)a.LOOKUPID, a => $"{(string.IsNullOrEmpty(a.VALUE.Trim()) ? "- None -" : a.DESCRIPTION)}, {a.BS__LOOKUP_VALUE2.DESCRIPTION}"),
                StockExchanges = futures.StockExchanges.ToDictionary(a => a.VALUE, a => a.DESCRIPTION)
            };

            return options;
        }

        /// <summary>
        /// Get Exchange Rate options
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public ExchangeRateOptions GetExhcangeRateOptions(int companyId)
        {

            var options = new ExchangeRateOptions
            {
                CountryCurrencies = GetCountryCurrency(companyId)
            };

            return options;
        }

        /// <summary>
        /// Save exchange rates
        /// </summary>
        /// <param name="exchangeRates"></param>
        /// <param name="compnayId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult SaveExchangeRates(LookupExchangeRateChanges exchangeRates, int compnayId, int userId)
        {
            var result = new SaveResult();

            if (exchangeRates.State.Equals("new"))
            {
                using (var trans = context.Database.BeginTransaction())
                {

                    context.EMS_CURRENCY_EXCHANGE_RATES.AddRange(
                        exchangeRates.Data.Where(a => a.ExchangeRate.HasValue)
                            .Select(a => new EMS_CURRENCY_EXCHANGE_RATE
                            {
                                ASOFDATE = a.AsOf.Date,
                                COMPANYID = compnayId,
                                COUNTRYCODE = a.CountryCode,
                                EXCHANGERATE = a.ExchangeRate.GetValueOrDefault(),
                                LASTMODDATETIME = DateTime.Now,
                                LASTMODUSERID = userId
                            }));

                    try
                    {
                        result.RecordsChanged += context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Database error saving Exchange Rates");
                        result.Errors.Add("Error while saving Exchange Rates");
                        trans.Rollback();
                        return result;
                    }
                    trans.Commit();
                }
            }
            else
            {
                using (var trans = context.Database.BeginTransaction())
                {

                    foreach (var invalidRate in exchangeRates.Data.Where(a => !a.ExchangeRate.HasValue))
                    {
                        var entity =
                            context.EMS_CURRENCY_EXCHANGE_RATES.FirstOrDefault(
                                currency =>
                                    currency.COMPANYID == compnayId &&
                                    currency.COUNTRYCODE == invalidRate.CountryCode &&
                                    currency.ASOFDATE == invalidRate.AsOf);

                        if (entity == null) continue;
                        context.EMS_CURRENCY_EXCHANGE_RATES.Remove(entity);
                    }

                    foreach (var rate in exchangeRates.Data.Where(a => a.ExchangeRate.HasValue))
                    {
                        var entity =
                            context.EMS_CURRENCY_EXCHANGE_RATES.FirstOrDefault(
                                currency =>
                                    currency.COMPANYID == compnayId && currency.COUNTRYCODE == rate.CountryCode &&
                                    currency.ASOFDATE == rate.AsOf);

                        if (entity == null)
                        {
                            context.EMS_CURRENCY_EXCHANGE_RATES.Add(new EMS_CURRENCY_EXCHANGE_RATE
                            {
                                ASOFDATE = rate.AsOf.Date,
                                COMPANYID = compnayId,
                                COUNTRYCODE = rate.CountryCode,
                                EXCHANGERATE = rate.ExchangeRate.GetValueOrDefault(),
                                LASTMODDATETIME = DateTime.Now,
                                LASTMODUSERID = userId

                            });
                            continue;
                        }
                        if (entity.EXCHANGERATE == rate.ExchangeRate.GetValueOrDefault()) continue;
                        entity.EXCHANGERATE = rate.ExchangeRate.GetValueOrDefault();
                        entity.LASTMODDATETIME = DateTime.Now;
                        entity.LASTMODUSERID = userId;
                    }

                    try
                    {
                        result.RecordsChanged += context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Database error saving Exchange Rates");
                        result.Errors.Add("Error while saving Exchange Rates");
                        trans.Rollback();
                        return result;
                    }
                    trans.Commit();
                }
            }
            return result;
        }

        [Trace]
        public List<LookupExchangeRateDate> GetExchangeRates(int companyId)
        {

            var rates = context.EMS_CURRENCY_EXCHANGE_RATES.Where(a => a.COMPANYID == companyId).Select(a => new
            {
                AsOf = a.ASOFDATE,
                CountryCode = a.COUNTRYCODE,
                ExchangeRate = a.EXCHANGERATE
            }).ToList();


            var lookups =
                context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == 21 && a.COMPANYID == companyId && a.VALUE != "USA" && a.DESCRIPTION != null).Where(a => a.DESCRIPTION.Length > 0)
                    .Join(context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == 6 && a.COMPANYID == companyId),
                        currency => currency.VALUE,
                        country => country.VALUE, (currency, country) => new
                        {
                            CountryCode = country.VALUE,
                            Country = country.DESCRIPTION,
                            CurrencyDescription = currency.DESCRIPTION
                        }).ToList();


            if (!rates.Any())
            {
                var date = DateTime.Now.Date;
                var dateRange =
                    date.StartOfWeek(DayOfWeek.Sunday)
                        .GetDateRangeTo(date.EndOfWeek(DayOfWeek.Saturday).AddDays(1))
                        .ToList();

                var noRatesList = new LookupExchangeRateDate()
                {
                    DisplayAsOf = $"{date.StartOfWeek(DayOfWeek.Sunday):MM/dd/yyyy} - {date.EndOfWeek(DayOfWeek.Saturday):MM/dd/yyyy}",
                    DateRange = dateRange,
                    ExchangeRates = new List<LookupExchangeRate>()
                };

                lookups.ForEach(country =>
                {
                    var countryExchangeRate = new LookupExchangeRate
                    {
                        CountryCode = country.CountryCode,
                        Country = country.Country,
                        CurrencyDescription = $"{country.CurrencyDescription.Split(new[] { "|" }, StringSplitOptions.None)[2]} ({country.Country})",
                        Sunday = new LookupExchangeRateDetail { AsOf = dateRange[0], ExchangeRate = null },
                        Monday = new LookupExchangeRateDetail { AsOf = dateRange[1], ExchangeRate = null },
                        Tuesday = new LookupExchangeRateDetail { AsOf = dateRange[2], ExchangeRate = null },
                        Wednesday = new LookupExchangeRateDetail { AsOf = dateRange[3], ExchangeRate = null },
                        Thursday = new LookupExchangeRateDetail { AsOf = dateRange[4], ExchangeRate = null },
                        Friday = new LookupExchangeRateDetail { AsOf = dateRange[5], ExchangeRate = null },
                        Saturday = new LookupExchangeRateDetail { AsOf = dateRange[6], ExchangeRate = null }
                    };

                    noRatesList.ExchangeRates.Add(countryExchangeRate);
                });

                return new List<LookupExchangeRateDate> { noRatesList };

            }

            var result1 = (from rate in rates
                           from lookup in lookups
                           select new
                           {
                               lookup.CountryCode,
                               lookup.Country,
                               CurrencyDescription = $"{lookup.CurrencyDescription.Split(new[] { "|" }, StringSplitOptions.None)[2]} ({lookup.Country})",
                               DisplayAsOf = $"{rate.AsOf.StartOfWeek(DayOfWeek.Sunday):MM/dd/yyyy} - {rate.AsOf.EndOfWeek(DayOfWeek.Saturday):MM/dd/yyyy}",
                               DateRange = rate.AsOf.StartOfWeek(DayOfWeek.Sunday).GetDateRangeTo(rate.AsOf.EndOfWeek(DayOfWeek.Saturday).AddDays(1)).ToList(),
                               rate.AsOf,
                               ExchangeRate = lookup.CountryCode == rate.CountryCode ? rate.ExchangeRate : (decimal?)null
                           }).OrderBy(a => a.DisplayAsOf).ThenBy(a => a.AsOf).ToList();


            var result2 = result1.GroupBy(a => a.DisplayAsOf).Select(a =>
            {
                var firstOrDefault = a.FirstOrDefault(b => b.DisplayAsOf == a.Key);
                if (firstOrDefault != null)
                    return new
                    {
                        DisplayAsOf = a.Key,
                        firstOrDefault.DateRange,
                        List = a.Select(b => new
                        {
                            b.CountryCode,
                            b.Country,
                            b.CurrencyDescription,
                            b.AsOf,
                            b.AsOf.DayOfWeek,
                            b.ExchangeRate
                        }).ToList()
                    };
                return null;
            }).ToList();

            var entities = result2.Select(a => new LookupExchangeRateDate
            {
                DisplayAsOf = a.DisplayAsOf,
                DateRange = a.DateRange,
                ExchangeRates = a.List.GroupBy(b => new { b.CountryCode, b.Country, b.CurrencyDescription }).Select(b =>
                   {
                       var sunday = b.Where(c => c.AsOf.DayOfWeek == DayOfWeek.Sunday).ToList();
                       DateTime sundayAsOf;
                       var sundayRate = (decimal?)null;
                       if (sunday.Any())
                       {
                           sundayAsOf = sunday.Max(c => c.AsOf);
                           sundayRate = sunday.Max(c => c.ExchangeRate);
                       }
                       else
                       {
                           sundayAsOf = a.DateRange.FirstOrDefault(c => c.Date.DayOfWeek == DayOfWeek.Sunday).Date;
                       }

                       var monday = b.Where(c => c.AsOf.DayOfWeek == DayOfWeek.Monday).ToList();
                       DateTime mondayAsOf;
                       var mondayRate = (decimal?)null;
                       if (monday.Any())
                       {
                           mondayAsOf = monday.Max(c => c.AsOf);
                           mondayRate = monday.Max(c => c.ExchangeRate);
                       }
                       else
                       {
                           mondayAsOf = a.DateRange.FirstOrDefault(c => c.Date.DayOfWeek == DayOfWeek.Monday).Date;
                       }

                       var tuesday = b.Where(c => c.AsOf.DayOfWeek == DayOfWeek.Tuesday).ToList();
                       DateTime tuesdayAsOf;
                       var tuesdayRate = (decimal?)null;
                       if (tuesday.Any())
                       {
                           tuesdayAsOf = tuesday.Max(c => c.AsOf);
                           tuesdayRate = tuesday.Max(c => c.ExchangeRate);
                       }
                       else
                       {
                           tuesdayAsOf = a.DateRange.FirstOrDefault(c => c.Date.DayOfWeek == DayOfWeek.Tuesday).Date;
                       }

                       var wednesday = b.Where(c => c.AsOf.DayOfWeek == DayOfWeek.Wednesday).ToList();
                       DateTime wednesdayAsOf;
                       var wednesdayRate = (decimal?)null;
                       if (wednesday.Any())
                       {
                           wednesdayAsOf = wednesday.Max(c => c.AsOf);
                           wednesdayRate = wednesday.Max(c => c.ExchangeRate);
                       }
                       else
                       {
                           wednesdayAsOf = a.DateRange.FirstOrDefault(c => c.Date.DayOfWeek == DayOfWeek.Wednesday).Date;
                       }

                       var thursday = b.Where(c => c.AsOf.DayOfWeek == DayOfWeek.Thursday).ToList();
                       DateTime thursdayAsOf;
                       var thursdayRate = (decimal?)null;
                       if (thursday.Any())
                       {
                           thursdayAsOf = thursday.Max(c => c.AsOf);
                           thursdayRate = thursday.Max(c => c.ExchangeRate);
                       }
                       else
                       {
                           thursdayAsOf = a.DateRange.FirstOrDefault(c => c.Date.DayOfWeek == DayOfWeek.Thursday).Date;
                       }

                       var friday = b.Where(c => c.AsOf.DayOfWeek == DayOfWeek.Friday).ToList();
                       DateTime fridayAsOf;
                       var fridayRate = (decimal?)null;
                       if (friday.Any())
                       {
                           fridayAsOf = friday.Max(c => c.AsOf);
                           fridayRate = friday.Max(c => c.ExchangeRate);
                       }
                       else
                       {
                           fridayAsOf = a.DateRange.FirstOrDefault(c => c.Date.DayOfWeek == DayOfWeek.Friday).Date;
                       }

                       var saturday = b.Where(c => c.AsOf.DayOfWeek == DayOfWeek.Saturday).ToList();
                       DateTime saturdayAsOf;
                       var saturdayRate = (decimal?)null;
                       if (saturday.Any())
                       {
                           saturdayAsOf = saturday.Max(c => c.AsOf);
                           saturdayRate = saturday.Max(c => c.ExchangeRate);
                       }
                       else
                       {
                           saturdayAsOf = a.DateRange.FirstOrDefault(c => c.Date.DayOfWeek == DayOfWeek.Saturday).Date;
                       }

                       return new LookupExchangeRate
                       {
                           CountryCode = b.Key.CountryCode,
                           Country = b.Key.Country,
                           CurrencyDescription = b.Key.CurrencyDescription,
                           Sunday = new LookupExchangeRateDetail { AsOf = sundayAsOf, ExchangeRate = sundayRate },
                           Monday = new LookupExchangeRateDetail { AsOf = mondayAsOf, ExchangeRate = mondayRate },
                           Tuesday = new LookupExchangeRateDetail { AsOf = tuesdayAsOf, ExchangeRate = tuesdayRate },
                           Wednesday = new LookupExchangeRateDetail { AsOf = wednesdayAsOf, ExchangeRate = wednesdayRate },
                           Thursday = new LookupExchangeRateDetail { AsOf = thursdayAsOf, ExchangeRate = thursdayRate },
                           Friday = new LookupExchangeRateDetail { AsOf = fridayAsOf, ExchangeRate = fridayRate },
                           Saturday = new LookupExchangeRateDetail { AsOf = saturdayAsOf, ExchangeRate = saturdayRate }
                       };
                   }).OrderBy(b => b.Country).ToList()
            }).OrderByDescending(a => a.DisplayAsOf).ToList();


            return entities;
        }

        [Trace]
        public List<LookupExchangeRateDate> GetExchangeRateDetails(DateTime date, int companyId)
        {
            var startDate = date.StartOfWeek(DayOfWeek.Sunday);
            var endDate = date.EndOfWeek(DayOfWeek.Saturday);

            var rates =
                context.EMS_CURRENCY_EXCHANGE_RATES.Where(
                    a => a.COMPANYID == companyId && a.ASOFDATE >= startDate && a.ASOFDATE <= endDate).Select(a => new
                    {
                        AsOf = a.ASOFDATE,
                        CountryCode = a.COUNTRYCODE,
                        ExchangeRate = a.EXCHANGERATE
                    }).ToList();


            var lookups =
                context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == 21 && a.COMPANYID == companyId && a.VALUE != "USA").Where(a => a.DESCRIPTION.Length > 0)
                    .Join(context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == 6 && a.COMPANYID == companyId),
                        currency => currency.VALUE,
                        country => country.VALUE, (currency, country) => new
                        {
                            CountryCode = country.VALUE,
                            Country = country.DESCRIPTION,
                            CurrencyDescription = currency.DESCRIPTION
                        }).ToList();


            if (!rates.Any())
            {
                var dateRange =
                    date.StartOfWeek(DayOfWeek.Sunday)
                        .GetDateRangeTo(date.EndOfWeek(DayOfWeek.Saturday).AddDays(1))
                        .ToList();

                var noRatesList = new LookupExchangeRateDate()
                {
                    DisplayAsOf = $"{date.StartOfWeek(DayOfWeek.Sunday):MM/dd/yyyy} - {date.EndOfWeek(DayOfWeek.Saturday):MM/dd/yyyy}",
                    DateRange = dateRange,
                    ExchangeRates = new List<LookupExchangeRate>()
                };

                lookups.ForEach(country =>
                {
                    var countryExchangeRate = new LookupExchangeRate
                    {
                        CountryCode = country.CountryCode,
                        Country = country.Country,
                        CurrencyDescription = $"{country.CurrencyDescription.Split(new[] { "|" }, StringSplitOptions.None)[2]} ({country.Country})",
                        Sunday = new LookupExchangeRateDetail { AsOf = dateRange[0], ExchangeRate = null },
                        Monday = new LookupExchangeRateDetail { AsOf = dateRange[1], ExchangeRate = null },
                        Tuesday = new LookupExchangeRateDetail { AsOf = dateRange[2], ExchangeRate = null },
                        Wednesday = new LookupExchangeRateDetail { AsOf = dateRange[3], ExchangeRate = null },
                        Thursday = new LookupExchangeRateDetail { AsOf = dateRange[4], ExchangeRate = null },
                        Friday = new LookupExchangeRateDetail { AsOf = dateRange[5], ExchangeRate = null },
                        Saturday = new LookupExchangeRateDetail { AsOf = dateRange[6], ExchangeRate = null }
                    };

                    noRatesList.ExchangeRates.Add(countryExchangeRate);
                });

                return new List<LookupExchangeRateDate> { noRatesList };

            }

            var result1 = (from rate in rates
                           from lookup in lookups
                           select new
                           {
                               lookup.CountryCode,
                               lookup.Country,
                               CurrencyDescription = $"{lookup.CurrencyDescription.Split(new[] { "|" }, StringSplitOptions.None)[2]} ({lookup.Country})",
                               DisplayAsOf = $"{rate.AsOf.StartOfWeek(DayOfWeek.Sunday):MM/dd/yyyy} - {rate.AsOf.EndOfWeek(DayOfWeek.Saturday):MM/dd/yyyy}",
                               DateRange = rate.AsOf.StartOfWeek(DayOfWeek.Sunday).GetDateRangeTo(rate.AsOf.EndOfWeek(DayOfWeek.Saturday).AddDays(1)).ToList(),
                               rate.AsOf,
                               ExchangeRate = lookup.CountryCode == rate.CountryCode ? rate.ExchangeRate : (decimal?)null
                           }).OrderBy(a => a.DisplayAsOf).ThenBy(a => a.AsOf).ToList();


            var result2 = result1.GroupBy(a => a.DisplayAsOf).Select(a =>
            {
                var firstOrDefault = a.FirstOrDefault(b => b.DisplayAsOf == a.Key);
                if (firstOrDefault != null)
                    return new
                    {
                        DisplayAsOf = a.Key,
                        firstOrDefault.DateRange,
                        List = a.Select(b => new
                        {
                            b.CountryCode,
                            b.Country,
                            b.CurrencyDescription,
                            b.AsOf,
                            b.AsOf.DayOfWeek,
                            b.ExchangeRate
                        }).ToList()
                    };
                return null;
            }).ToList();

            var entities = result2.Select(a => new LookupExchangeRateDate
            {
                DisplayAsOf = a.DisplayAsOf,
                DateRange = a.DateRange,
                ExchangeRates = a.List.GroupBy(b => new { b.CountryCode, b.Country, b.CurrencyDescription }).Select(b =>
                {
                    var sunday = b.Where(c => c.AsOf.DayOfWeek == DayOfWeek.Sunday).ToList();
                    DateTime sundayAsOf;
                    var sundayRate = (decimal?)null;
                    if (sunday.Any())
                    {
                        sundayAsOf = sunday.Max(c => c.AsOf);
                        sundayRate = sunday.Max(c => c.ExchangeRate);
                    }
                    else
                    {
                        sundayAsOf = a.DateRange.FirstOrDefault(c => c.Date.DayOfWeek == DayOfWeek.Sunday).Date;
                    }

                    var monday = b.Where(c => c.AsOf.DayOfWeek == DayOfWeek.Monday).ToList();
                    DateTime mondayAsOf;
                    var mondayRate = (decimal?)null;
                    if (monday.Any())
                    {
                        mondayAsOf = monday.Max(c => c.AsOf);
                        mondayRate = monday.Max(c => c.ExchangeRate);
                    }
                    else
                    {
                        mondayAsOf = a.DateRange.FirstOrDefault(c => c.Date.DayOfWeek == DayOfWeek.Monday).Date;
                    }

                    var tuesday = b.Where(c => c.AsOf.DayOfWeek == DayOfWeek.Tuesday).ToList();
                    DateTime tuesdayAsOf;
                    var tuesdayRate = (decimal?)null;
                    if (tuesday.Any())
                    {
                        tuesdayAsOf = tuesday.Max(c => c.AsOf);
                        tuesdayRate = tuesday.Max(c => c.ExchangeRate);
                    }
                    else
                    {
                        tuesdayAsOf = a.DateRange.FirstOrDefault(c => c.Date.DayOfWeek == DayOfWeek.Tuesday).Date;
                    }

                    var wednesday = b.Where(c => c.AsOf.DayOfWeek == DayOfWeek.Wednesday).ToList();
                    DateTime wednesdayAsOf;
                    var wednesdayRate = (decimal?)null;
                    if (wednesday.Any())
                    {
                        wednesdayAsOf = wednesday.Max(c => c.AsOf);
                        wednesdayRate = wednesday.Max(c => c.ExchangeRate);
                    }
                    else
                    {
                        wednesdayAsOf = a.DateRange.FirstOrDefault(c => c.Date.DayOfWeek == DayOfWeek.Wednesday).Date;
                    }

                    var thursday = b.Where(c => c.AsOf.DayOfWeek == DayOfWeek.Thursday).ToList();
                    DateTime thursdayAsOf;
                    var thursdayRate = (decimal?)null;
                    if (thursday.Any())
                    {
                        thursdayAsOf = thursday.Max(c => c.AsOf);
                        thursdayRate = thursday.Max(c => c.ExchangeRate);
                    }
                    else
                    {
                        thursdayAsOf = a.DateRange.FirstOrDefault(c => c.Date.DayOfWeek == DayOfWeek.Thursday).Date;
                    }

                    var friday = b.Where(c => c.AsOf.DayOfWeek == DayOfWeek.Friday).ToList();
                    DateTime fridayAsOf;
                    var fridayRate = (decimal?)null;
                    if (friday.Any())
                    {
                        fridayAsOf = friday.Max(c => c.AsOf);
                        fridayRate = friday.Max(c => c.ExchangeRate);
                    }
                    else
                    {
                        fridayAsOf = a.DateRange.FirstOrDefault(c => c.Date.DayOfWeek == DayOfWeek.Friday).Date;
                    }

                    var saturday = b.Where(c => c.AsOf.DayOfWeek == DayOfWeek.Saturday).ToList();
                    DateTime saturdayAsOf;
                    var saturdayRate = (decimal?)null;
                    if (saturday.Any())
                    {
                        saturdayAsOf = saturday.Max(c => c.AsOf);
                        saturdayRate = saturday.Max(c => c.ExchangeRate);
                    }
                    else
                    {
                        saturdayAsOf = a.DateRange.FirstOrDefault(c => c.Date.DayOfWeek == DayOfWeek.Saturday).Date;
                    }

                    return new LookupExchangeRate
                    {
                        CountryCode = b.Key.CountryCode,
                        Country = b.Key.Country,
                        CurrencyDescription = b.Key.CurrencyDescription,
                        Sunday = new LookupExchangeRateDetail { AsOf = sundayAsOf, ExchangeRate = sundayRate },
                        Monday = new LookupExchangeRateDetail { AsOf = mondayAsOf, ExchangeRate = mondayRate },
                        Tuesday = new LookupExchangeRateDetail { AsOf = tuesdayAsOf, ExchangeRate = tuesdayRate },
                        Wednesday = new LookupExchangeRateDetail { AsOf = wednesdayAsOf, ExchangeRate = wednesdayRate },
                        Thursday = new LookupExchangeRateDetail { AsOf = thursdayAsOf, ExchangeRate = thursdayRate },
                        Friday = new LookupExchangeRateDetail { AsOf = fridayAsOf, ExchangeRate = fridayRate },
                        Saturday = new LookupExchangeRateDetail { AsOf = saturdayAsOf, ExchangeRate = saturdayRate }
                    };
                }).OrderBy(b => b.Country).ToList()
            }).OrderByDescending(a => a.DisplayAsOf).ToList();


            return entities;
        }

        [Trace]
        private QueryFutureEnumerable<BS__LOOKUP_CATEGORY> GetCategories(int companyId, int userId, int roleId)
        {
            //Check if user has permissions to SOA role
            var userHasSOA = context.BS__EMS_COMPANY_ROLE_USERS.Where(x => x.USERID == userId && x.COMPANYID == companyId && x.ROLEID == (int)RoleEnum.Stock_Option_Admin).FirstOrDefault();
            bool isEnableTaxGroup = _featureRepository.IsFeatureEnabled(FeatureCode.EnableTaxGroup, companyId).Enabled;
            bool isEnhancedTerminationEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.EnhancedTermination, companyId).Enabled;
            //Check if current role is ESPP the company has SOA role.

            var predicateLookupCategory = PredicateBuilder.True<BS__LOOKUP_CATEGORY>()
                   .And(x => x.COMPANYSPECIFICFLAG == "Y");

            if (!isEnableTaxGroup)
            {
                predicateLookupCategory = predicateLookupCategory.And(x => x.LOOKUPCATEGORYID != (int)LookupCategory.TaxGroup);
            }

            if (!isEnhancedTerminationEnabled)
            {
                predicateLookupCategory = predicateLookupCategory.And(x => x.LOOKUPCATEGORYID != (int)LookupCategory.TerminationReason);
            }

            if (roleId == (int)RoleEnum.ESPP_Plan_Admin)
            {
                //if user doesn't have SOA role,  do not show the following look up categories.                                                       
                //AwardLabel, GrantPackageCode, ExercisePackageCode, CertificateLocation
                if (userHasSOA == null)
                {
                    predicateLookupCategory = predicateLookupCategory.And(x => x.LOOKUPCATEGORYID != (int)LookupCategory.AwardLabel)
                        .And(x => x.LOOKUPCATEGORYID != (int)LookupCategory.GrantPackageCode)
                        .And(x => x.LOOKUPCATEGORYID != (int)LookupCategory.ExercisePackageCode)
                        .And(x => x.LOOKUPCATEGORYID != (int)LookupCategory.CertificateLocation);

                    var esppLookup = context.BS__LOOKUP_CATEGORIES.AsExpandable().Where(predicateLookupCategory);

                    return esppLookup.Future();
                }
            }
            var categories = context.BS__LOOKUP_CATEGORIES.AsExpandable().Where(predicateLookupCategory);

            return categories.Future();
        }

        [Trace]
        private QueryFutureEnumerable<BS__LOOKUP_VALUE> GetCountries(int companyId)
        {
            var lookupCountries =
                context.BS__LOOKUP_VALUES.Where(
                    a =>
                        a.COMPANYID == null && a.LOOKUPCATEGORYID == 6 &&
                        !context.BS__LOOKUP_VALUES.Where(b => b.COMPANYID == companyId && b.LOOKUPCATEGORYID == 6)
                            .Any(b => b.VALUE == a.VALUE));

            return lookupCountries.Future();
        }

        [Trace]
        private QueryFutureEnumerable<BS__LOOKUP_VALUE> GetCountryCurrencyCountries(int companyId)
        {
            var lookupCountries =
                context.BS__LOOKUP_VALUES.Where(
                    a =>
                        a.COMPANYID == null && a.LOOKUPCATEGORYID == 6 &&
                        !context.BS__LOOKUP_VALUES.Where(b => b.COMPANYID == companyId && b.LOOKUPCATEGORYID == 21)
                            .Any(b => b.VALUE == a.VALUE));

            return lookupCountries.Future();
        }

        //private LookupState GetStates(int companyId)
        //{
        //    var lookupStates = new Dictionary<string, string>();
        //    var lookupCountries = new Dictionary<int, string>();

        //    context.BS__LOOKUP_VALUE_CATALOGS.Where(
        //        a =>
        //            a.LOOKUPCATEGORYID == 1 &&
        //            !context.BS__LOOKUP_VALUES.Where(b => b.COMPANYID == companyId && b.LOOKUPCATEGORYID == 1)
        //                .Any(b => b.VALUE == a.VALUE)).ForEach(a => lookupStates.Add(a.VALUE, a.DESCRIPTION));

        //    context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == 6 && a.COMPANYID == companyId)
        //        .ForEach(a => lookupCountries.Add((int)a.LOOKUPID, a.DESCRIPTION));

        //    var lookupState = new LookupState { States = lookupStates, Countries = lookupCountries };
        //    return lookupState;

        //}

        [Trace]
        private Tuple<QueryFutureEnumerable<BS__LOOKUP_VALUE_CATALOG>, QueryFutureEnumerable<BS__LOOKUP_VALUE>> GetStates(int companyId)
        {
            var lookupStates =
                context.BS__LOOKUP_VALUE_CATALOGS.Where(
                    a =>
                        a.LOOKUPCATEGORYID == 1 &&
                        !context.BS__LOOKUP_VALUES.Where(b => b.COMPANYID == companyId && b.LOOKUPCATEGORYID == 1)
                            .Any(b => b.VALUE == a.VALUE));

            var lookupCountries = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == 6 && a.COMPANYID == companyId);

            var lookupState = Tuple.Create(lookupStates.Future(), lookupCountries.Future());
            return lookupState;

        }

        [Trace]
        private QueryFutureEnumerable<BS__LOOKUP_VALUE> GetStatesAndCountriesForDistrictRegion(int companyId)
        {

            var statesAndCountries = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == 1 && a.COMPANYID == companyId);

            //context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == 1 && a.COMPANYID == companyId)
            //    .ForEach(
            //        a =>
            //            statesAndCountries.Add((int)a.LOOKUPID,
            //                $"{a.VALUE}, {a.BS__LOOKUP_VALUE2.DESCRIPTION}"));

            return statesAndCountries.Future();
        }

        [Trace]
        private QueryFutureEnumerable<BS__LOOKUP_VALUE> GetStockExchange(int compnayId)
        {
            var stockExchanges =
                context.BS__LOOKUP_VALUES.Where(
                    a =>
                        a.LOOKUPCATEGORYID == 16 && a.COMPANYID == null &&
                        !context.BS__LOOKUP_VALUES.Where(b => a.LOOKUPCATEGORYID == 16 && b.COMPANYID == compnayId)
                            .Any(b => b.VALUE == a.VALUE));
            return stockExchanges.Future();
        }

        /// <summary>
        /// get country currencies
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        private Dictionary<string, string> GetCountryCurrency(int companyId)
        {
            var countryCurrencies = new Dictionary<string, string>();

            var result =
                context.BS__LOOKUP_VALUES.Where(
                        a => a.LOOKUPCATEGORYID == 21 && a.COMPANYID == companyId && a.VALUE != "USA" && a.DESCRIPTION != null).Where(a => a.DESCRIPTION.Length > 0)
                    .Join(context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == 6 && a.COMPANYID == companyId),
                        currency => currency.VALUE, country => country.VALUE,
                        (currency, country) =>
                            new
                            {
                                CountryCode = currency.VALUE,
                                CountryDescription = country.DESCRIPTION,
                                CurrencyDescription = currency.DESCRIPTION,
                            }).OrderBy(a => a.CountryDescription).ToList();

            result.ForEach(a => countryCurrencies.Add(a.CountryCode, $"{a.CurrencyDescription.Split(new[] { "|" }, StringSplitOptions.None)[2]} ({a.CountryDescription})"));

            return countryCurrencies;

        }

        /// <summary>
        /// Save or update a lookup
        /// </summary>
        /// <param name="lookupValue"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [Trace]
        public async Task<ISaveResult> SaveLookupAsync(LookupCategoryValueDomain lookupValue, int companyId, int userId, int roleId, CancellationToken cancellationToken)
        {
            var result = new SaveResult();

            var companyCategory = await context.BS__COMPANY_LOOKUP_CATEGORIES.FirstOrDefaultAsync(
                    a => a.COMPANYID == companyId && a.LOOKUPCATEGORYID == lookupValue.Id, cancellationToken);

            using (var trans = context.Database.BeginTransaction())
            {
                if (companyCategory == null)
                {
                    context.BS__COMPANY_LOOKUP_CATEGORIES.Add(new BS__COMPANY_LOOKUP_CATEGORY
                    {
                        COMPANYID = companyId,
                        LOOKUPCATEGORYID = lookupValue.Id,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = userId
                    });


                    if (lookupValue.Id == 6 /* 6 = Country */)
                    {
                        var companyCategoryCurrency =
                            context.BS__COMPANY_LOOKUP_CATEGORIES.FirstOrDefault(
                                a => a.COMPANYID == companyId && a.LOOKUPCATEGORYID == 21);

                        if (companyCategoryCurrency == null)
                        {
                            context.BS__COMPANY_LOOKUP_CATEGORIES.Add(new BS__COMPANY_LOOKUP_CATEGORY
                            {
                                COMPANYID = companyId,
                                LOOKUPCATEGORYID = 21, /* 21 = CountryCurrency */
                                LASTMODDATETIME = DateTime.Now,
                                LASTMODUSERID = userId
                            });
                        }
                    }
                }

                BS__LOOKUP_VALUE entity;
                if (!lookupValue.LookupValueId.HasValue)
                {
                    var key = await context.Database.SqlQuery<long>("SELECT SEQ_BS__LOOKUP_VALUE.NextVal FROM DUAL")
                        .FirstOrDefaultAsync(cancellationToken);

                    entity = new BS__LOOKUP_VALUE
                    {
                        LOOKUPID = key,
                        COMPANYID = companyId,
                        LOOKUPCATEGORYID = lookupValue.Id
                    };
                    context.BS__LOOKUP_VALUES.Add(entity);


                    if (lookupValue.Id == 6 /* 6 = Country */)
                    {
                        var currency = await context.BS__LOOKUP_VALUES.FirstOrDefaultAsync(
                            a => a.LOOKUPCATEGORYID == 21 && a.COMPANYID == null && a.VALUE == lookupValue.Value,
                            cancellationToken);

                        if (currency != null)
                        {
                            var currencyId = await context.Database
                                .SqlQuery<long>("SELECT SEQ_BS__LOOKUP_VALUE.NextVal FROM DUAL")
                                .FirstOrDefaultAsync(cancellationToken);

                            context.BS__LOOKUP_VALUES.Add(new BS__LOOKUP_VALUE
                            {
                                LOOKUPID = currencyId,
                                COMPANYID = companyId,
                                LOOKUPCATEGORYID = 21, /* 21 = CountryCurrency */
                                VALUE = currency.VALUE,
                                DESCRIPTION = currency.DESCRIPTION,
                                LASTMODDATETIME = DateTime.Now,
                                LASTMODUSERID = userId
                            });
                        }
                        else
                        {
                            var currencySeq = await context.Database
                                .SqlQuery<long>("SELECT SEQ_BS__LOOKUP_VALUE.NextVal FROM DUAL")
                                .FirstOrDefaultAsync(cancellationToken);

                            context.BS__LOOKUP_VALUES.Add(new BS__LOOKUP_VALUE
                            {
                                LOOKUPID = currencySeq,
                                COMPANYID = companyId,
                                LOOKUPCATEGORYID = 21, /* 21 = CountryCurrency */
                                VALUE = lookupValue.Value,
                                DESCRIPTION = "",
                                LASTMODDATETIME = DateTime.Now,
                                LASTMODUSERID = userId
                            });
                        }

                    }
                    //if category id is 29, then it is role dependent and need to insert into EMS_LOOKUP_CATEGORY_TYPE 
                    else if (lookupValue.Id == 29 /* 29 = GrantPackageCode */)
                    {
                        if (roleId == 22 /* 22 = SOA */)
                        {
                            context.EMS_LOOKUP_CATEGORY_TYPES.Add(new EMS_LOOKUP_CATEGORY_TYPE
                            {
                                LOOKUPID = key,
                                LOOKUPCATEGORYID = 29,
                                TYPE = "LTIP"
                            });
                        }
                        else if (roleId == 23 /* 23 = ESPP Plan Admin */)
                        {
                            context.EMS_LOOKUP_CATEGORY_TYPES.Add(new EMS_LOOKUP_CATEGORY_TYPE
                            {
                                LOOKUPID = key,
                                LOOKUPCATEGORYID = 29,
                                TYPE = "ESPP"
                            });
                        }
                    }
                }
                else
                {
                    entity = await context.BS__LOOKUP_VALUES.FirstOrDefaultAsync(
                            a => a.LOOKUPID == lookupValue.LookupValueId && a.COMPANYID == companyId, 
                            cancellationToken);

                    if (entity == null)
                    {
                        return ResultErrorFactory.GetErrorResult("Lookup value not found.");
                    }
                }

                entity.VALUE = lookupValue.Value;
                entity.DESCRIPTION = lookupValue.Description;
                entity.PARENTLOOKUPID = lookupValue.ParentLookupValueId;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;

                result.RecordsChanged += await context.SaveChangesAsync(cancellationToken);
                result.CreatedIds.Add(entity.LOOKUPID.ToInt());

                trans.Commit();
            }

            return result;
        }

        /// <summary>
        /// Save all lookups
        /// </summary>
        /// <param name="lookupId"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult SaveLookups(int lookupId, int companyId, int userId)
        {
            var result = new SaveResult();

            var companyCategory =
                context.BS__COMPANY_LOOKUP_CATEGORIES.FirstOrDefault(
                    a => a.COMPANYID == companyId && a.LOOKUPCATEGORYID == lookupId);

            using (var trans = context.Database.BeginTransaction())
            {
                if (companyCategory == null)
                {
                    context.BS__COMPANY_LOOKUP_CATEGORIES.Add(new BS__COMPANY_LOOKUP_CATEGORY
                    {
                        COMPANYID = companyId,
                        LOOKUPCATEGORYID = lookupId,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = userId
                    });

                    if (lookupId == 6)
                    {
                        var companyCategoryCurrency =
                            context.BS__COMPANY_LOOKUP_CATEGORIES.FirstOrDefault(
                                a => a.COMPANYID == companyId && a.LOOKUPCATEGORYID == 21);

                        if (companyCategoryCurrency == null)
                        {
                            context.BS__COMPANY_LOOKUP_CATEGORIES.Add(new BS__COMPANY_LOOKUP_CATEGORY
                            {
                                COMPANYID = companyId,
                                LOOKUPCATEGORYID = 21,
                                LASTMODDATETIME = DateTime.Now,
                                LASTMODUSERID = userId
                            });
                        }
                    }

                }

                var lookupValues = context.BS__LOOKUP_VALUES.Where(
                a =>
                    a.COMPANYID == null && a.LOOKUPCATEGORYID == lookupId &&
                    !context.BS__LOOKUP_VALUES.Where(b => b.COMPANYID == companyId && b.LOOKUPCATEGORYID == lookupId)
                        .Any(b => b.VALUE == a.VALUE)).Select(a => a).ToList();


                lookupValues.ForEach(lookupValue =>
                {
                    var key =
                        context.Database.SqlQuery<long>("SELECT SEQ_BS__LOOKUP_VALUE.NextVal FROM DUAL")
                            .FirstOrDefault();
                    var entity = new BS__LOOKUP_VALUE
                    {
                        LOOKUPID = key,
                        COMPANYID = companyId,
                        LOOKUPCATEGORYID = lookupValue.LOOKUPCATEGORYID,
                        VALUE = lookupValue.VALUE,
                        DESCRIPTION = lookupValue.DESCRIPTION,
                        PARENTLOOKUPID = lookupValue.PARENTLOOKUPID,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = userId
                    };
                    context.BS__LOOKUP_VALUES.Add(entity);
                });

                if (lookupId == 6)
                {

                    var currencies =
                        context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == 21 && a.COMPANYID == null).ToList();

                    var currencyEntities = currencies.Join(lookupValues, currency => currency.VALUE,
                        country => country.VALUE, (currency, country) => new
                        {
                            Value = country.VALUE,
                            Description = currency.DESCRIPTION
                        }).ToList();

                    if (currencyEntities.Any())
                    {
                        currencyEntities.ForEach(c =>
                        {
                            var currencyKey =
                                context.Database.SqlQuery<long>("SELECT SEQ_BS__LOOKUP_VALUE.NextVal FROM DUAL")
                                    .FirstOrDefault();

                            var currencyEntity = new BS__LOOKUP_VALUE
                            {
                                LOOKUPID = currencyKey,
                                COMPANYID = companyId,
                                LOOKUPCATEGORYID = 21,
                                VALUE = c.Value,
                                DESCRIPTION = c.Description,
                                PARENTLOOKUPID = null,
                                LASTMODDATETIME = DateTime.Now,
                                LASTMODUSERID = userId
                            };

                            context.BS__LOOKUP_VALUES.Add(currencyEntity);
                        });
                    }


                    lookupValues.ForEach(country =>
                    {
                        var currencyException =
                            context.BS__LOOKUP_VALUES.FirstOrDefault(
                                a => a.LOOKUPCATEGORYID == 21 && a.COMPANYID == null && a.VALUE == country.VALUE);

                        if (currencyException == null)
                        {
                            var currencyKey =
                                context.Database.SqlQuery<long>("SELECT SEQ_BS__LOOKUP_VALUE.NextVal FROM DUAL")
                                    .FirstOrDefault();

                            var currencyEntity = new BS__LOOKUP_VALUE
                            {
                                LOOKUPID = currencyKey,
                                COMPANYID = companyId,
                                LOOKUPCATEGORYID = 21,
                                VALUE = country.VALUE,
                                DESCRIPTION = "",
                                PARENTLOOKUPID = null,
                                LASTMODDATETIME = DateTime.Now,
                                LASTMODUSERID = userId
                            };

                            context.BS__LOOKUP_VALUES.Add(currencyEntity);
                        }

                    });

                }

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Database error saving Lookup Value");
                    result.Errors.Add("Error while saving Lookup Value");
                    trans.Rollback();
                    return result;
                }
                trans.Commit();

            }

            return result;

        }

        [Trace]
        public async Task<ISaveResult> DeleteLookups(int companyId, int lookupCategoryId, int[] lookupValueIds, CancellationToken ct = default)
        {
            if (lookupValueIds == null) throw new ArgumentNullException(nameof(lookupValueIds));

            var predicate = PredicateBuilder.True<BS__LOOKUP_VALUE>()
                .And(x => x.COMPANYID == companyId)
                .And(x => x.LOOKUPCATEGORYID == lookupCategoryId)
                .And(x => lookupValueIds.Contains((int)x.LOOKUPID));
            var query = context.BS__LOOKUP_VALUES.AsExpandable().Where(predicate);

            if (lookupCategoryId == (int)LookupCategory.GrantPackageCode)
            {
                // Grant and Award grant package codes
                var any = await query.AnyAsync(x => x.GrantPackageCode.Any() || x.AwardPackageCode.Any(), ct);
                if (any)
                {
                    var message = "The selected Grant Package Code(s) you are attempting to delete are currently in use. " +
                        "To view which grants are attached to a Grant Package Code, go to Administration > COMMUNICATIONS > Online Grant Communications.";
                    return ResultErrorFactory.GetErrorResult(message);
                }
            }
            else if (lookupCategoryId == (int)LookupCategory.CountryCurrency)
            {
                if (_featureRepository.IsMulticurrencyEnabled(companyId))
                {
                    // Multicurrency list
                    var currenciesInUse = await query.Where(x => x.BS__EMS_COMPANY.EMS_COMPANY_CURRENCIES.Any(c => x.DESCRIPTION.Substring(2, 3).ToUpper().Equals(c.ISOCURRENCYSYMBOL.ToUpper())))
                    .Select(x => x.VALUE)
                    .ToListAsync(ct);
                    if (currenciesInUse.Any())
                    {
                        var message = $"The selected Currency(ies) you are attempting to delete ({string.Join(", ", currenciesInUse)}) are currently in use. " +
                            "To view the Multicurrency list, go to Setting > Company > General Settings > Multicurrency.";
                        return ResultErrorFactory.GetErrorResult(message);
                    }
                }
            }
            else if (lookupCategoryId == (int)LookupCategory.Country)
            {
                // Company country currency (aka base currency)
                var baseCountryCurrency = await query.Where(
                    x => x.BS__EMS_COMPANY.BS__LOOKUP_VALUE.Any(
                        lv => lv.LOOKUPCATEGORYID == (int)LookupCategory.BaseCurrency && lv.VALUE.ToUpper().Equals(x.VALUE.ToUpper())))
                    .Select(x => x.VALUE)
                    .Distinct()
                    .ToListAsync(ct);
                if (baseCountryCurrency.Any())
                {
                    var message = $"The selected Country you are attempting to delete ({string.Join(", ", baseCountryCurrency)}) is currently in use. " +
                        "To view the Company Country Currency, go to Settings > Company > General Settings > Company Currency.";
                    return ResultErrorFactory.GetErrorResult(message);
                }

                // Tax Item countries
                var taxItemCountries = await query.Where(x => x.EMS_TAX_ITEM.Any()).Select(x => x.VALUE).ToListAsync(ct);
                if (taxItemCountries.Any())
                {
                    var message = $"The selected Country(ies) you are attempting to delete ({string.Join(", ", taxItemCountries)}) are currently in use. " +
                        "To view the Tax Item country, go to Settings > Utilities > Tax Items > Country.";
                    return ResultErrorFactory.GetErrorResult(message);
                }

                if (_featureRepository.IsMulticurrencyEnabled(companyId))
                {
                    // Multicurrency list
                    var multicurrencyCountries = await query.Join(
                            context.BS__LOOKUP_VALUES.Where(
                                x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.CountryCurrency),
                            x => x.VALUE,
                            x => x.VALUE,
                            (country, currency) => new { country, currency })
                        .Where(x => x.country.BS__EMS_COMPANY.EMS_COMPANY_CURRENCIES.Any(
                            c => c.ISOCURRENCYSYMBOL.ToUpper().Equals(x.currency.DESCRIPTION.Substring(2, 3).ToUpper())))
                        .Select(x => x.country.DESCRIPTION)
                        .Distinct()
                        .ToListAsync(ct);
                    if (multicurrencyCountries.Any())
                    {
                        var message = $"The selected Country(ies) you are attempting to delete ({string.Join(", ", multicurrencyCountries)}) are currently in use. " +
                            "To view the Multicurrency list, go to Setting > Company > General Settings > Multicurrency.";
                        return ResultErrorFactory.GetErrorResult(message);
                    }
                }
            }
            else if (lookupCategoryId == (int)LookupCategory.TerminationReason)
            {
                // Terminated equity holders
                var termReasons = await query.Where(x => x.EMS_EQUITYHOLDER_DATA2.Any() || x.TerminationHistory.Any())
                    .Select(x => x.VALUE).Take(5).ToListAsync(ct);
                if (termReasons.Any())
                {
                    var message = $"The selected Termination Reason(s) you are attempting to delete ({string.Join(", ", termReasons)}) are currently in use. " +
                        "To view participant termination, go to Administration > Participants > Profile > Status > Termination Reason.";
                    return ResultErrorFactory.GetErrorResult(message);
                }
            }
            else if (lookupCategoryId == (int)LookupCategory.TaxGroup)
            {
                var participantTaxGroups = query.Where(x => x.EquityHolderTaxGroups.Any())
                    .Select(x => new { x.LOOKUPID, x.VALUE, tp = "equityHolder" });

                var grantTaxGroups = query.Where(x => x.AwardTaxGroups.Any() || x.OptionTaxGroups.Any())
                    .Select(x => new { x.LOOKUPID, x.VALUE, tp = "grant" });

                var taxItemTaxGroups = query.Where(x => x.TaxGroupItems.Any())
                    .Select(x => new { x.LOOKUPID, x.VALUE, tp = "taxItem" });

                var allTaxGroups = await participantTaxGroups
                    .Union(grantTaxGroups)
                    .Union(taxItemTaxGroups)
                    .ToListAsync(ct);

                if (allTaxGroups.Any())
                {
                    var groups = allTaxGroups.Distinct(x => x.LOOKUPID).Select(x => x.VALUE);
                    var message = $"The selected Tax Group(s) you are attempting to delete ({string.Join(", ", groups)}) are currently in use.";

                    if (allTaxGroups.Any(x => x.tp == "equityHolder"))
                    {
                        message += " To view participant Tax Group, go to Administration > Participants > Profile > Status > Tax Group.";
                    }

                    if (allTaxGroups.Any(x => x.tp == "grant"))
                    {
                        message += " To view grant Tax Group, go to Administration > Grants > Profile > Tax Group.";
                    }

                    if (allTaxGroups.Any(x => x.tp == "taxItem"))
                    {
                        message += " To view tax item Tax Group, go to Settings > Utilities > Tax Items > Tax Groups.";
                    }

                    return ResultErrorFactory.GetErrorResult(message);
                }
            }

            using (var tr = context.BeginTransaction())
            {
                var result = new SaveResult();

                result.RecordsChanged += await query.DeleteFromQueryAsync(ct);

                if (lookupCategoryId == (int)LookupCategory.TerminationReason)
                {
                    // no foreign keys in these tables, thus deleting manually
                    var ids = lookupValueIds.Select(Convert.ToDecimal).ToList();
                    result.RecordsChanged += await context.EMS_RS_AWARD_TERM_ACTIONS.Where(x => ids.Contains(x.TERMINATIONTYPELOOKUPID)).DeleteFromQueryAsync(ct);
                    result.RecordsChanged += await context.EMS_OPTION_TERM_ACTIONS.Where(x => ids.Contains(x.TERMINATIONTYPELOOKUPID)).DeleteFromQueryAsync(ct);
                    result.RecordsChanged += await context.EMS_PLAN_TERM_ACTIONS.Where(x => ids.Contains(x.TERMINATIONTYPELOOKUPID)).DeleteFromQueryAsync(ct);
                    result.RecordsChanged += await context.EMS_PROP_PLAN_TERM_ACTIONS.Where(x => ids.Contains(x.TERMINATIONTYPELOOKUPID)).DeleteFromQueryAsync(ct);
                }

                if (lookupCategoryId == (int)LookupCategory.GrantPackageCode)
                {
                    foreach (var lookupValueId in lookupValueIds)
                    {
                        var deleteResult = _documentManagementRepository
                            .DeleteDocumentPackageRecipientLinks(RecipientLinkType.GrantPackageCode, lookupValueId, companyId);
                        result.RecordsChanged += deleteResult;
                        Log.Information("Automatically deleted {deleteResult} document package link(s) to GrantPackageCode ID: {lookupValueId} for Company ID: {companyId}",
                            deleteResult, lookupValueId, companyId);
                    }
                }

                tr.Commit();
                return result;
            }
        }

        [Trace]
        public ISaveResult DeleteAllLookup(int lookupId, int companyId)
        {
            var result = new SaveResult();
            var lookups =
                context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == lookupId && a.COMPANYID == companyId)
                    .ToList();

            if (!lookups.Any())
            {
                result.Errors.Add("There are no lookups to delete.");
                return result;
            }
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    lookups.ForEach(lookup => context.BS__LOOKUP_VALUES.Remove(lookup));
                    result.RecordsChanged += context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error deleting the lookups");
                    result.Errors.Add("Error deleting the lookups");
                    trans.Rollback();
                    return result;
                }
                trans.Commit();
            }
            return result;
        }

        [Trace]
        private bool CompanyRequired(int lookupCategoryId)
        {
            var companyRequired =
                context.BS__LOOKUP_CATEGORIES.Where(x => x.LOOKUPCATEGORYID == lookupCategoryId)
                    .Select(x => x.COMPANYSPECIFICFLAG)
                    .FirstOrDefault() == "Y";
            return companyRequired;
        }
        private bool IsLookUpValuesExist(int companyId)
        {
            LookupCategoryDomain result = GetLookupCategoriesByLookupId((int)LookupCategory.TaxGroup, companyId);
            return result?.LookupValues?.Any() ?? false;
        }
    }
}