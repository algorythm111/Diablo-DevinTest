using EM.BusinessLogic.Lookup;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.WebApi;

namespace EM.Tests.UI.Api
{
    [Category(TestCategory.Smoke)]
    [Category(TestCategory.BamlAndNonBaml)]
    public class LookupControllerTest : BaseWebDriverTest
    {
        public LookupControllerTest()
            : base(EnvironmentManager.Instance.CompanyId)
        {
        }

        [Test]
        public void Api_LookupController_GetLookupOptions()
        {
            var lookupOptions = ApiClient.GetLookupOptions();
            Assert.That(lookupOptions, Is.Not.Null);
        }

        [Test]
        public void Api_LookupController_CreateChangeAndDeleteLookup()
        {
            string value = "TestApiClient_" + StaticRandom.GetString();
            string updatedValue = "TestApiClient_" + StaticRandom.GetString();
            string categoryName = "Award Labels";

            var categories = ApiClient.GetLookupCategories();
            var category = categories.Find(c => c.Category == categoryName);
            Assert.That(category, Is.Not.Null);
            Assert.That(category.Category, Is.EqualTo(categoryName));
            var categoryId = category.Id;

            var lookup = new LookupCategoryValueDomain
            {
                Id = categoryId,
                Category = categoryName,
                Value = value,
                Description = value + " - Description"
            };
            var creationResult = ApiClient.SaveLookup(lookup);
            creationResult.CheckSuccess();
            var lookupId = creationResult.CreatedIds.Single();

            var receivedLookup = ApiClient.GetLookup(lookupId);
            Assert.That(receivedLookup.Category, Is.EqualTo(lookup.Category));
            Assert.That(receivedLookup.Value, Is.EqualTo(lookup.Value));
            Assert.That(receivedLookup.Description, Is.EqualTo(lookup.Description));

            category = ApiClient.GetLookupCategory(categoryId);
            var lookupValues = category.LookupValues.Select(l => l.Value);
            Assert.That(category.Category, Is.EqualTo(categoryName));
            Assert.That(lookupValues, Does.Contain(value));

            var updatedLookup = new LookupCategoryValueDomain
            {
                Id = categoryId,
                Category = categoryName,
                Value = updatedValue,
                Description = updatedValue + " - Description",
                LookupValueId = lookupId
            };
            var updateResult = ApiClient.SaveLookup(updatedLookup);
            updateResult.CheckSuccess();

            category = ApiClient.GetLookupCategory(categoryId);
            lookupValues = category.LookupValues.Select(l => l.Value);
            Assert.That(category.Category, Is.EqualTo(categoryName));
            Assert.That(lookupValues, Does.Not.Contain(value));
            Assert.That(lookupValues, Does.Contain(updatedValue));

            ApiClient.DeleteLookup(lookupId).CheckSuccess();

            category = ApiClient.GetLookupCategory(categoryId);
            lookupValues = category.LookupValues.Select(l => l.Value);
            Assert.That(lookupValues, Does.Not.Contain(value));
            Assert.That(lookupValues, Does.Not.Contain(updatedValue));
        }
    }
}
