using System;
using System.Drawing;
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

        private readonly CompanyNameTag companyNameTag;

        public CompanyLogoEmbeddedTag(MergeContext mergeContext)
            : base(mergeContext)
        {
            companyNameTag = new CompanyNameTag(mergeContext);
        }

        protected override ImageTagValue GetValue(params string[] parameters)
        {
            var companyName = companyNameTag.Resolve();
            var bytes = Context.Company.Value.ParticipantPortalConfiguration.CompanyLogo;

            using (var stream = new MemoryStream(bytes))
            using (var image = Image.FromStream(stream))
            using (var scaledStream = new MemoryStream())
            {
                var scaledImage = ScaleImage(image, MaxWidth, MaxHeight);
                scaledImage.Save(scaledStream, ImageFormat);

                return new ImageTagValue()
                {
                    ImageData = scaledStream.ToArray(),
                    ImageDescription = $"{companyName} Logo",
                    MimeType = GetMimeType(ImageFormat),
                };
            }
        }

        private static Image ScaleImage(Image image, int maxWidth, int maxHeight)
        {
            var ratioX = (double)maxWidth / image.Width;
            var ratioY = (double)maxHeight / image.Height;
            var ratio = Math.Min(1, Math.Min(ratioX, ratioY));
            var newWidth = (int)(image.Width * ratio);
            var newHeight = (int)(image.Height * ratio);

            var newImage = new Bitmap(newWidth, newHeight);
            using (var graphics = Graphics.FromImage(newImage))
            {
                graphics.DrawImage(image, 0, 0, newWidth, newHeight);
            }

            return newImage;
        }

        private static string GetMimeType(ImageFormat imageFormat)
        {
            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();
            return codecs.First(codec => codec.FormatID == imageFormat.Guid).MimeType;
        }
    }
}
