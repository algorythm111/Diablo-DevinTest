using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace EM.BusinessLogic.Merge.Tags
{
    public class CompanyLogoTag : MergeTag
    {
        public CompanyLogoTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            var bytes = Context.Company.Value.ParticipantPortalConfiguration.CompanyLogo;

            var stream = new MemoryStream(bytes);
            var image = Image.FromStream(stream);
            image.Save(stream, ImageFormat.Png);
            return image;
        }
    }
}
