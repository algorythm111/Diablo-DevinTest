using EM.BusinessLogic.Merge.Tags;
using Syncfusion.DocIO.DLS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace EM.BusinessLogic.Merge
{
    public class Merger
    {
        private static readonly string beginMarker = "[[";
        private static readonly string endMarker = "]]";
        private static readonly string beginMarkerEscaped = Regex.Escape(beginMarker);
        private static readonly string endMarkerEscaped = Regex.Escape(endMarker);
        private static readonly string pattern = $@"{beginMarkerEscaped}.*?{endMarkerEscaped}";
        private static readonly Regex regex = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<Merger>();

        private List<MergeTag> Tags { get; }

        public Merger(MergeContext context)
        {
            Tags = new List<MergeTag>();
            if (context.CustomTags.Count > 0)
            {
                Tags.AddRange(context.CustomTags);
            }
            Tags.AddRange(CreateMergeTags(context));
            Log.Verbose("Created Merger with {numberOfTags} tags", Tags.Count);
        }

        public IEnumerable<MergeToken> GetMergeTokens(string input, params string[] keys)
        {
            var mergeTokens = regex.Matches(input)
                .Cast<Match>()
                .Select(x => ParseMergeToken(x.Value))
                .Where(x => x.MergeTag != null);

            if (keys.Any())
            {
                return mergeTokens.Where(x => keys.Any(k => x.MergeTag.MatchesKey(k)));
            }

            return mergeTokens;
        }

        public IEnumerable<MergeToken> GetMergeTokens<T>(string input) where T : MergeTag
        {
            return GetMergeTokens(input).Where(x => x.MergeTag.GetType() == typeof(T));
        }

        public string Text(string input)
        {
            var output = regex.Replace(input, match => ReplaceTokenWithTagValue(match.Value, false));
            return output;
        }

        public string Html(string html)
        {
            var output = regex.Replace(html, match => ReplaceTokenWithTagValue(match.Value, true));
            return output;
        }

        public void WordDocument(WordDocument input)
        {
            var selections = input.FindAll(regex);

            foreach (var textSelection in selections)
            {
                var tag = textSelection.SelectedText;
                var replacement = ReplaceTokenWithTagValue(tag, false);
                input.Replace(tag, replacement, false, true);
            }
        }

        private string ReplaceTokenWithTagValue(string token, bool htmlEncode)
        {
            var mergeToken = ParseMergeToken(token);

            if (mergeToken.MergeTag == null)
            {
                // do not replace if tag not found
                return token;
            }

            try
            {
                var value = mergeToken.MergeTag.Resolve(mergeToken.Parameters);
                if (value != null)
                {
                    if (htmlEncode && mergeToken.MergeTag.RequireHtmlEncoding)
                    {
                        value = HttpUtility.HtmlEncode(value);
                    }

                    return value;
                }
            }
            catch (Exception e)
            {
                Log.Error(e, "Error replacing tag: {tag}", token);
                return mergeToken.DefaultValue ?? token;
            }

            return mergeToken.DefaultValue ?? string.Empty;
        }

        /// <summary>
        /// Parses a tag.
        /// </summary>
        /// <param name="token">A string representation of a tag in the following format: [[tagName:param1:param2|defaultValue]]</param>
        /// <returns></returns>
        /// <example>
        /// [[FirstNAME]]
        /// [[FULLNAME]]
        /// [[Partner:PhoneNumberStockPlanServicesTeam|800-598-2635]]
        /// [[HexToken:64:2:444|#]]
        /// [[DigitToken:6|#]]
        /// </example>
        private MergeToken ParseMergeToken(string token)
        {
            MergeTag mergeTag = null;
            string defaultValue = null;
            List<string> parameters = new List<string>();

            if (!string.IsNullOrWhiteSpace(token))
            {
                if (token.StartsWith(beginMarker)) token = token.Substring(beginMarker.Length);
                if (token.EndsWith(endMarker)) token = token.Substring(0, token.Length - endMarker.Length);

                var a = token.Split('|');

                if (a.Length > 1)
                {
                    defaultValue = a[1];
                }

                var b = a[0].Split(':');

                if (b.Length > 1)
                {
                    parameters = b.Skip(1).ToList();
                }

                var key = b[0];
                var endingNumber = Regex.Match(key, @"\d+$").Value;
                var indexedKey = string.IsNullOrWhiteSpace(endingNumber)
                    ? key
                    : key.Substring(0, key.Length - endingNumber.Length);

                mergeTag = Tags.FirstOrDefault(
                    x => (x.MatchesKey(key) && !x.Indexed) || (x.MatchesKey(indexedKey) && x.Indexed));

                if (mergeTag != null && mergeTag.Indexed) parameters = parameters.Prepend(endingNumber).ToList();
            }

            return new MergeToken(mergeTag, defaultValue, parameters.ToArray());
        }

        private static List<MergeTag> CreateMergeTags(MergeContext context)
        {
            return new List<MergeTag>()
            {
                new AddressLineTag(context),
                new AddressTag(context),
                new AllVestSegsTag(context),
                new AnnualSumSegsTag(context),
                new BranchTag(context),
                new CertificateNumberTag(context),
                new CityTag(context),
                new CompanyLogoTag(context),
                new CompanyNameTag(context),
                new CompanyTaxIdTag(context),
                new CopyrightYearTag(context),
                new CountryCodeTag(context),
                new CountryTag(context),
                new CurrentDateTag(context),
                new CusipTag(context),
                new DateOfBirthTag(context),
                new DepartmentTag(context),
                new DigitTokenTag(context),
                new DisplayNameTag(context),
                new DistrictTag(context),
                new EmailAddressTag(context),
                new EnvelopeCodeTag(context),
                new EquityHolderCodeTag(context),
                new ExerciseDateTag(context),
                new FaxTag(context),
                new FirstNameTag(context),
                new FixTickerSymbolTag(context),
                new FmvAtExerciseTag(context),
                new FullNameAndAddressTag(context),
                new GrantActionSetupTag(context),
                new GrantCodeTag(context),
                new GrantCommentTag(context),
                new GrantDateTag(context),
                new GrantDateWordsTag(context),
                new GrantExpirationDateTag(context),
                new GrantNumberTag(context),
                new GrantPriceTag(context),
                new GrantTypeTag(context),
                new HexTokenTag(context),
                new HireDateTag(context),
                new HomeCountryTag(context),
                new HostCountryTag(context),
                new IssueDateTag(context),
                new IssuerCorporationTag(context),
                new LastNameTag(context),
                new MarketPriceAtAwardTag(context),
                new MarketPriceAtAwardWordsTag(context),
                new MaxSharesTag(context),
                new MaxSharesWordsTag(context),
                new MiddleNameTag(context),
                new NickNameTag(context),
                new NumberOfSharesTag(context),
                new NumberOfSharesWordsTag(context),
                new OwnerNameTag(context),
                new PackageDescriptionTag(context),
                new PackageNameTag(context),
                new PartnerTag(context),
                new PhoneTag(context),
                new PostalCodeTag(context),
                new PrincipalIssuedTag(context),
                new RecipientRoleTag(context),
                new ReferenceFieldTag(context),
                new RegisteredNameTag(context),
                new RelationshipTag(context),
                new RetirementEligibilityDateTag(context),
                new SectionTag(context),
                new SecurityNameTag(context),
                new SeedCapitalIdNumberTag(context),
                new SeedIssueDateTag(context),
                new SharesExercisedTag(context),
                new SharesGrantedTag(context),
                new SharesGrantedWordsTag(context),
                new SharesUnvestedTag(context),
                new SharesVestedTag(context),
                new StateTag(context),
                new StockOptionPlanNameTag(context),
                new SubsidiaryTag(context),
                new TaxIdTag(context),
                new TitleTag(context),
                new TotalCostTag(context),
                new TransferAgentAccountNumberTag(context),
                new UserCodeTag(context),
                new VestingStartDateTag(context),
                new VestingTemplateDescTag(context),
                new VestingTemplateNameTag(context),
                new WorkAddressLineTag(context),
                new WorkCityTag(context),
                new WorkCountryCodeTag(context),
                new WorkCountryTag(context),
                new WorkDistrictTag(context),
                new WorkPostalCodeTag(context),
                new WorkStateTag(context),
            };
        }
    }
}
