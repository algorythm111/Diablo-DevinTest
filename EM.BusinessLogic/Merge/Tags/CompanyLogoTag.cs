using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace EM.BusinessLogic.Merge.Tags
{
    public class CompanyLogoTag : MergeTag
    {
        private const string template = "<img src=\"{0}\" alt=\"Company logo\" />";

        public CompanyLogoTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override bool RequireHtmlEncoding => false;

        protected override string GetValue(params string[] parameters)
        {
            var bytes = Context.Company.Value.ParticipantPortalConfiguration.CompanyLogo;

            using (var stream = new MemoryStream(bytes))
            using (var image = Image.FromStream(stream))
            {
                image.Save(stream, ImageFormat.Png);
                var b64String = Convert.ToBase64String(stream.ToArray());
                var dataUrl = "data:image/png;base64," + b64String;
                return string.Format(template, dataUrl);
            }
        }
    }
}
