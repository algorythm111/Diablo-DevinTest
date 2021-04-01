using EM.Entities.Repositories.Merge.Tags;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace EM.Entities.Repositories.Merge
{
    public class Merger
    {
        private static readonly string beginMarker = "[[";
        private static readonly string endMarker = "]]";
        private static readonly string beginMarkerEscaped = Regex.Escape(beginMarker);
        private static readonly string endMarkerEscaped = Regex.Escape(endMarker);
        private static readonly string pattern = $@"{beginMarkerEscaped}[a-zA-Z0-9_\:\|]+{endMarkerEscaped}";
        private static readonly Regex regex = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<Merger>();

        private IList<MergeTag> Tags { get; }

        public Merger(MergeContext context)
        {
            Tags = new List<MergeTag>()
            {
                 new AddressLineTag(context),
                 new AddressTag(context),
                 new CityTag(context),
                 new CompanyNameTag(context),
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
                 new MarketPriceAtAwardTag(context),
                 new MarketPriceAtAwardWordsTag(context),
                 new LastNameTag(context),
                 new PartnerTag(context),
                 new UserCodeTag(context),
            };

            Log.Verbose("Created Merger with {numberOfTags} tags", Tags.Count);
        }

        public string Merge(string input)
        {
            var output = regex.Replace(input, match => ReplaceTag(match.Value));
            return output;
        }

        //public WordDocument Merge(WordDocument input)
        //{

        //}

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
    }
}
