using EM.BusinessLogic.Merge.Abstractions;
using EM.BusinessLogic.Merge.Tags;
using EM.BusinessLogic.Notifications;
using NewRelic.Api.Agent;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using System;
using System.Collections.Generic;
using System.IO;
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
            Log.Information("Created Merger with {numberOfTags} tags", Tags.Count);
        }

        [Transaction]
        public IEnumerable<MergeToken> GetMergeTokens(string input, params string[] keys)
        {
            var mergeTokens = regex.Matches(input)
                .Cast<Match>()
                .Select(x => GetMergeToken(x.Value, Tags))
                .Where(x => x.MergeTag != null);

            if (keys.Any())
            {
                return mergeTokens.Where(x => keys.Any(k => x.MergeTag.MatchesKey(k)));
            }

            return mergeTokens;
        }

        [Transaction]
        public IEnumerable<MergeToken> GetMergeTokens<T>(string input) where T : MergeTag
        {
            return GetMergeTokens(input).Where(x => x.MergeTag.GetType() == typeof(T));
        }

        [Transaction]
        public string Text(string input)
        {
            var output = regex.Replace(input, match =>
            {
                if (TryResolveTag(match.Value, out TagValue value))
                {
                    return value.Text;
                }

                return match.Value;
            });

            return output;
        }

        [Transaction]
        public string Html(string html)
        {
            var output = regex.Replace(html, match =>
            {
                if (TryResolveTag(match.Value, out TagValue value))
                {
                    // replace image
                    if (value.HasImage)
                    {
                        const string template = "<img alt=\"{0}\" src=\"data:{1};base64,{2}\"/>";
                        string b64String = Convert.ToBase64String(value.ImageBytes);
                        return string.Format(template, value.HtmlEncodedText.Value, value.MediaType, b64String);
                    }

                    // replace text
                    else if (value.HasText)
                    {
                        return value.HtmlEncodedText.Value;
                    }
                }

                return match.Value;
            });

            return output;
        }

        [Transaction]
        public string Email(string htmlBody, out IList<EmailAttachment> inlineAttachments)
        {
            var attachments = new List<EmailAttachment>();

            var output = regex.Replace(htmlBody, match =>
            {
                if (TryResolveTag(match.Value, out TagValue value))
                {
                    // replace image
                    if (value.HasImage)
                    {
                        const string template = "<img alt=\"{0}\" src=\"cid:{1}\"/>";
                        string id = Guid.NewGuid().ToString().ToUpper().Replace("-", ".");
                        string fileName = RemoveInvalidFileNameChars(StripMarkers(match.Value)) + ".png";
                        string contentId = fileName + "@" + id;

                        var attachment = attachments.FirstOrDefault(x => x.Content.SequenceEqual(value.ImageBytes));
                        if (attachment == null)
                        {
                            attachments.Add(new EmailAttachment
                            {
                                ContentId = contentId,
                                MediaType = value.MediaType,
                                Content = value.ImageBytes,
                                FileName = fileName,
                            });
                        }
                        else
                        {
                            contentId = attachment.ContentId;
                        }

                        return string.Format(template, value.HtmlEncodedText.Value, contentId);
                    }

                    // replace text
                    else if (value.HasText)
                    {
                        return value.HtmlEncodedText.Value;
                    }
                }

                return match.Value;
            });

            inlineAttachments = new List<EmailAttachment>(attachments);

            return output;
        }

        [Transaction]
        public void WordDocument(WordDocument input)
        {
            var selections = input.FindAll(regex);

            foreach (var textSelection in selections)
            {
                var token = textSelection.SelectedText;

                if (TryResolveTag(token, out TagValue value))
                {
                    // replace image
                    if (value.HasImage)
                    {
                        WParagraph paragraph = new WParagraph(input);
                        TextBodyPart textBodyPart = new TextBodyPart(input);

                        WPicture picture = (WPicture)paragraph.AppendPicture(value.ImageBytes);
                        if (value.HasText)
                        {
                            picture.AddCaption(value.Text, CaptionNumberingFormat.Roman, CaptionPosition.AboveImage);
                        }
                        textBodyPart.BodyItems.Add(paragraph);

                        input.Replace(token, textBodyPart, false, true);
                    }

                    // replace text
                    else if (value.HasText)
                    {
                        input.Replace(token, value.Text, false, true);
                    }
                }
            }
        }

        [Trace]
        private bool TryResolveTag(string token, out TagValue result)
        {
            var mergeToken = GetMergeToken(token, Tags);

            if (mergeToken.MergeTag == null)
            {
                result = TagValue.Null;
                return false; // tag not found
            }

            try
            {
                result = mergeToken.MergeTag.Resolve(mergeToken.Parameters);
                if (result.HasValue)
                {
                    return true; // success with tag value
                }
            }
            catch (Exception e)
            {
                Log.Error(e, "Error replacing tag: {tag}", token);
                result = new TagValue(e);
                return false; // tag error
            }

            result = TagValue.Default(mergeToken.DefaultValue);
            if (result.HasText)
            {
                return true; // success with default value 
            }

            result = TagValue.Empty;
            return true; // success with empty value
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
        [Trace]
        private static MergeToken GetMergeToken(string token, IEnumerable<MergeTag> tags)
        {
            MergeTag mergeTag = null;
            string defaultValue = null;
            List<string> parameters = new List<string>();

            if (!string.IsNullOrWhiteSpace(token))
            {
                token = StripMarkers(token);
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

                mergeTag = tags.FirstOrDefault(
                    x => (x.MatchesKey(key) && !x.Indexed) || (x.MatchesKey(indexedKey) && x.Indexed));

                if (mergeTag != null && mergeTag.Indexed) parameters = parameters.Prepend(endingNumber).ToList();
            }

            return new MergeToken(mergeTag, defaultValue, parameters.ToArray());
        }

        [Trace]
        private static string StripMarkers(string token)
        {
            if (token.StartsWith(beginMarker)) token = token.Substring(beginMarker.Length);
            if (token.EndsWith(endMarker)) token = token.Substring(0, token.Length - endMarker.Length);
            return token;
        }

        [Trace]
        private static string RemoveInvalidFileNameChars(string filename)
        {
            return string.Concat(filename.Split(Path.GetInvalidFileNameChars()));
        }

        [Trace]
        private static IList<MergeTag> CreateMergeTags(MergeContext context)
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
                new CompanyLogoEmbeddedTag(context),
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
                new ViewEnvelopeLinkTag(context),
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
