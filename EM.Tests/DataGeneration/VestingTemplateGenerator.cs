using System.Linq;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;

namespace EM.Tests.DataGeneration
{
    public class VestingTemplateGenerator
    {
        private readonly IAwardRepository _awardRepo;
        private readonly IAwardValidationRepository _awardValRepo;

        public VestingTemplateGenerator(IAwardRepository awardRepo, IAwardValidationRepository awardValRepo)
        {
            _awardRepo = awardRepo;
            _awardValRepo = awardValRepo;
        }

        public void CleanupGeneratedData(VestingTemplate template, int companyId)
        {
            _awardRepo.DeleteVestingTemplate(template.Id, companyId);
        }

        public VestingTemplate GenerateVestingTemplate(int companyId)
        {
            var template = new VestingTemplate
            {
                Description = "foo",
                IsDefault = true
            };
            template.VestingTemplateSegments.Add(new VestingTemplateSegment
            {
                SegmentNumber = 1,
                VestFrequency = VestFrequency.OnceAtEnd,
                PeriodicUnits = 90,
                PeriodicUnitType = CommonDateType.Days,
                VestingPercent = 100
            });


            var result = template.Save(_awardRepo, _awardValRepo, companyId, 0, 22, 0, false);
            template.Id = result.CreatedIds.First();
            return template;
        }
    }
}
