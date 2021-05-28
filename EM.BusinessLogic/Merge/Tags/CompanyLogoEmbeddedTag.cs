using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class CompanyLogoEmbeddedTag : ImageTag
    {
        private const int MaxWidth = 256;
        private const int MaxHeight = 64;

        private static readonly ImageFormat ImageFormat = ImageFormat.Png;
        private static readonly string MediaType = GetMediaType(ImageFormat);

        private readonly CompanyNameTag companyNameTag;

        public CompanyLogoEmbeddedTag(MergeContext mergeContext)
            : base(mergeContext)
        {
            companyNameTag = new CompanyNameTag(mergeContext);
        }

        public override TagGroup TagGroup => TagGroup.Company;

        protected override TagValue GetValue(params string[] parameters)
        {
            string companyName = companyNameTag.Resolve().Text;
            string description = $"{companyName} Logo";
            byte[] bytes = Context.Company.Value.ParticipantPortalConfiguration.CompanyLogo;

            using (var stream = new MemoryStream(bytes))
            using (var image = Image.FromStream(stream))
            using (var scaledStream = new MemoryStream())
            {
                var scaledImage = ScaleImage(image, MaxWidth, MaxHeight);
                scaledImage.Save(scaledStream, ImageFormat);

                return new TagValue(scaledStream.ToArray(), MediaType, description);
            }
        }

        private static Image ScaleImage(Image image, int maxWidth, int maxHeight)
        {
            var ratioX = (double)maxWidth / image.Width;
            var ratioY = (double)maxHeight / image.Height;
            var ratio = Math.Min(1, Math.Min(ratioX, ratioY));
            var newWidth = (int)Math.Round(image.Width * ratio);
            var newHeight = (int)Math.Round(image.Height * ratio);

            var newImage = new Bitmap(newWidth, newHeight);
            using (var graphics = Graphics.FromImage(newImage))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(image, 0, 0, newWidth, newHeight);
            }

            return newImage;
        }

        private static string GetMediaType(ImageFormat imageFormat)
        {
            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();
            return codecs.First(codec => codec.FormatID == imageFormat.Guid).MimeType;
        }
    }
}
