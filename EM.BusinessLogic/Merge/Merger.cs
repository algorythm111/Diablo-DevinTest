using EM.BusinessLogic.Merge.Tags;
using Syncfusion.DocIO.DLS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace EM.BusinessLogic.Merge
{
    public class Merger
    {
        private static readonly string beginMarker = "[[";
        private static readonly string endMarker = "]]";
        private static readonly string beginMarkerEscaped = Regex.Escape(beginMarker);
        private static readonly string endMarkerEscaped = Regex.Escape(endMarker);
        private static readonly string pattern = $@"{beginMarkerEscaped}[a-zA-Z0-9#_\:\|\-]+{endMarkerEscaped}";
        private static readonly Regex regex = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<Merger>();

        private List<MergeTag> Tags { get; }

        public Merger(MergeContext context)
        {
            Tags = new List<MergeTag>();
            Tags.AddRange(context.ContextParams.MergeTags);
            Tags.AddRange(CreateMergeTags(context));
            Log.Verbose("Created Merger with {numberOfTags} tags", Tags.Count);
        }

        public string Merge(string input)
        {
            var output = regex.Replace(input, match => ReplaceTag(match.Value));
            return output;
        }

        public void Merge(WordDocument input)
        {
            var selections = input.FindAll(regex);

            foreach (var textSelection in selections)
            {
                var tag = textSelection.SelectedText;
                input.Replace(tag, ReplaceTag(tag), false, true);
            }
        }

        private string ReplaceTag(string tag)
        {
            var (key, parameters, defaultValue) = ParseTag(tag);
            var mergeTag = Tags.FirstOrDefault(x => x.Keys.Contains(key));

            if (mergeTag != null)
            {
                try
                {
                    return mergeTag.GetValue(parameters) ?? defaultValue;
                }
                catch (Exception e)
                {
                    Log.Error(e, "Error replacing tag: {tag}", tag);
                }
            }

            return tag;
        }

        // [[FirstNAME]]
        // [[FULLNAME]]
        // [[Partner:PhoneNumberStockPlanServicesTeam|800-598-2635]]
        // [[HexToken:64:2:444|#]]
        // [[DigitToken:6|#]]
        private (string key, string[] parameters, string defaultValue) ParseTag(string tag)
        {
            string key = null;
            string defaultValue = null;
            List<string> parameters = new List<string>();

            if (!string.IsNullOrWhiteSpace(tag))
            {
                if (tag.StartsWith(beginMarker)) tag = tag.Substring(beginMarker.Length);
                if (tag.EndsWith(endMarker)) tag = tag.Substring(0, tag.Length - endMarker.Length);

                var a = tag.Split('|');

                if (a.Length > 1)
                {
                    defaultValue = a[1];
                }

                var b = a[0].Split(':');

                if (b.Length > 1)
                {
                    parameters = b.Skip(1).ToList();
                }

                key = b[0];

                var endingNumber = Regex.Match(key, @"\d+$").Value;
                if (!string.IsNullOrWhiteSpace(endingNumber))
                {
                    key = key.Substring(0, key.Length - endingNumber.Length);
                    parameters = parameters.Prepend(endingNumber).ToList();
                }
            }

            return (key, parameters.ToArray(), defaultValue);
        }

        public static string Replace(string input, MergeContextParams mergeContextParams, MergeContextFactory MergeContextFactory)
        {
            var mergeContext = MergeContextFactory.Create(mergeContextParams);
            var merger = new Merger(mergeContext);
            var merged = merger.Merge(input);

            return merged;
        }

        private static List<MergeTag> CreateMergeTags(MergeContext context)
        {
            return new List<MergeTag>()
            {
                new AddressLineTag(context),
                new AddressTag(context),
                new CityTag(context),
                new CompanyNameTag(context),
                new CopyrightYearTag(context),
                new CountryTag(context),
                new CusipTag(context),
                new DateOfBirthTag(context),
                new DigitTokenTag(context),
                new DisplayNameTag(context),
                new DistrictTag(context),
                new EmailAddressTag(context),
                new EnvelopeCodeTag(context),
                new EquityHolderCodeTag(context),
                new FaxTag(context),
                new FirstNameTag(context),
                new FixTickerSymbolTag(context),
                new FullNameAndAddressTag(context),
                new GrantActionSetupTag(context),
                new GrantCodeTag(context),
                new GrantDateTag(context),
                new GrantDateWordsTag(context),
                new GrantExpirationDateTag(context),
                new GrantNumberTag(context),
                new GrantPriceTag(context),
                new GrantTypeTag(context),
                new HexTokenTag(context),
                new HireDateTag(context),
                new LastNameTag(context),
                new MarketPriceAtAwardTag(context),
                new MarketPriceAtAwardWordsTag(context),
                new MiddleNameTag(context),
                new NickNameTag(context),
                new OwnerNameTag(context),
                new PackageDescriptionTag(context),
                new PackageNameTag(context),
                new PartnerTag(context),
                new PhoneTag(context),
                new PostalCodeTag(context),
                new PrincipalIssuedTag(context),
                new RecipientRoleTag(context),
                new ReferenceFieldTag(context),
                new RetirementEligibilityDateTag(context),
                new SeedCapitalIdNumberTag(context),
                new SeedIssueDateTag(context),
                new SharesGrantedTag(context),
                new SharesGrantedWordsTag(context),
                new StateTag(context),
                new StockOptionPlanNameTag(context),
                new UserCodeTag(context),
                new VestingStartDateTag(context),
            };
        }
    }
}
