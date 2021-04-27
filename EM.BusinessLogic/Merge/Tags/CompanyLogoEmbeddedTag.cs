namespace EM.BusinessLogic.Merge.Tags
{
    public class CompanyLogoEmbeddedTag : ImageTag
    {
        private readonly CompanyNameTag companyNameTag;

        public CompanyLogoEmbeddedTag(MergeContext mergeContext)
            : base(mergeContext)
        {
            companyNameTag = new CompanyNameTag(mergeContext);
        }

        protected override ImageTagValue GetValue(params string[] parameters)
        {
            var companyName = companyNameTag.Resolve();
            var desc = $"{companyName} Logo";
            var bytes = Context.Company.Value.ParticipantPortalConfiguration.CompanyLogo;

            return new ImageTagValue()
            {
                ImageData = bytes,
                ImageDescription = desc,
            };
        }
    }
}
