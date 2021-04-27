using EM.BusinessLogic.Merge.Tags;
using EM.BusinessLogic.Notifications;
using Syncfusion.DocIO.DLS;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.Mime;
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
                .Select(x => GetMergeToken(x.Value, Tags))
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
            var output = regex.Replace(input, delegate (Match match)
            {
                if (TryResolveTag(match.Value, out object value, out _))
                {
                    // replace text
                    if (value is string stringValue)
                    {
                        return stringValue;
                    }
                }

                return match.Value;
            });

            return output;
        }

        public string Html(string html)
        {
            var output = regex.Replace(html, delegate (Match match)
            {
                if (TryResolveTag(match.Value, out object value, out bool isDefault))
                {
                    // replace text
                    if (value is string stringValue)
                    {
                        return isDefault ? stringValue : HttpUtility.HtmlEncode(stringValue);
                    }

                    // replace image
                    if (value is Image image)
                    {
                        const string template = "<img src=\"data:image/png;base64,{0}\" />";

                        using (MemoryStream stream = new MemoryStream())
                        {
                            image.Save(stream, ImageFormat.Png);
                            byte[] imageBytes = stream.ToArray();
                            string base64String = Convert.ToBase64String(imageBytes);
                            return string.Format(template, base64String);
                        }
                    }
                }

                return match.Value;
            });

            return output;
        }

        public string Email(string body, out IList<EmailAttachment> mergeAttachments)
        {
            var attachments = new List<EmailAttachment>();

            var output = regex.Replace(body, delegate (Match match)
            {
                if (TryResolveTag(match.Value, out object value, out bool isDefault))
                {
                    // replace text
                    if (value is string stringValue)
                    {
                        // encode replaced value, do not encode default value
                        return isDefault ? stringValue : HttpUtility.HtmlEncode(stringValue);
                    }

                    // replace image
                    if (value is Image image)
                    {
                        const string template = "<img src=\"cid:{0}\" />";
                        const string contentType = "image/png";
                        string id = Guid.NewGuid().ToString().ToUpper().Replace("-", ".");
                        string fileName = RemoveInvalidFileNameChars(StripMarkers(match.Value)) + ".png";
                        string contentId = fileName + "@" + id;

                        using (MemoryStream stream = new MemoryStream())
                        {
                            image.Save(stream, ImageFormat.Png);

                            var content = stream.ToArray();
                            var attachment = attachments.FirstOrDefault(x => x.Content.SequenceEqual(content));
                            if (attachment == null)
                            {
                                attachments.Add(new EmailAttachment
                                {
                                    ContentId = contentId,
                                    ContentType = new ContentType(contentType),
                                    Content = content,
                                    FileName = fileName,
                                });
                            }
                            else
                            {
                                contentId = attachment.ContentId;
                            }
                        }

                        return string.Format(template, contentId);
                    }
                }

                return match.Value;
            });

            mergeAttachments = new List<EmailAttachment>(attachments);

            return output;
        }

        public void WordDocument(WordDocument input)
        {
            var selections = input.FindAll(regex);

            foreach (var textSelection in selections)
            {
                var token = textSelection.SelectedText;

                if (TryResolveTag(token, out object value, out _))
                {
                    // replace text
                    if (value is string stringValue)
                    {
                        input.Replace(token, stringValue, false, true);
                    }

                    // replace image
                    else if (value is Image image)
                    {
                        WParagraph paragraph = new WParagraph(input);
                        TextBodyPart textBodyPart = new TextBodyPart(input);

                        paragraph.AppendPicture(image);
                        textBodyPart.BodyItems.Add(paragraph);

                        input.Replace(token, textBodyPart, false, true);
                    }
                }
            }
        }

        private bool TryResolveTag(string token, out object value, out bool isDefault)
        {
            value = null;
            isDefault = false;
            var mergeToken = GetMergeToken(token, Tags);

            if (mergeToken.MergeTag == null)
            {
                return false; // tag not found
            }

            try
            {
                value = mergeToken.MergeTag.Resolve(mergeToken.Parameters);
            }
            catch (Exception e)
            {
                Log.Error(e, "Error replacing tag: {tag}", token);
                return false; // tag error
            }

            if (value != null)
            {
                return true; // success with tag value
            }

            value = mergeToken.DefaultValue;
            if (value != null)
            {
                isDefault = true;
                return true; // success with default value 
            }

            value = string.Empty;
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

        private static string StripMarkers(string token)
        {
            if (token.StartsWith(beginMarker)) token = token.Substring(beginMarker.Length);
            if (token.EndsWith(endMarker)) token = token.Substring(0, token.Length - endMarker.Length);
            return token;
        }

        private static string RemoveInvalidFileNameChars(string filename)
        {
            return string.Concat(filename.Split(Path.GetInvalidFileNameChars()));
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
