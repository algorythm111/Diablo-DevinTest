using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace EM.Tests.Core.Configuration
{
    public static class TestingEnvironmentUserId
    {
        public const string MultipleRolesRW = "";
        public const string MultipleRolesRO = "RO";
        public const string StockOptionAdminRO = "SRO";
        public const string SecurityAdmin = "SR";
        public const string Participant = "PT";
    }

    public class TestingEnvironmentUser : ConfigurationElement
    {
        [ConfigurationProperty("id", IsRequired = true)]
        public string Id => base["id"] as string;

        [ConfigurationProperty("name", IsRequired = true)]
        public string Name => base["name"] as string;

        [ConfigurationProperty("password", IsRequired = true)]
        public string Password => base["password"] as string;
    }

    public class TestingEnvironmentUsers : ConfigurationElementCollection
    {
        public new TestingEnvironmentUser this[string name] => (TestingEnvironmentUser)BaseGet(name);

        public List<TestingEnvironmentUser> AsList()
        {
            var users = from object item in this select (TestingEnvironmentUser)item;
            return users.ToList();
        }

        protected override ConfigurationElement CreateNewElement()
        {
            return new TestingEnvironmentUser();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((TestingEnvironmentUser)element).Id;
        }
    }

    public class TestingEnvironment : ConfigurationElement
    {
        [ConfigurationProperty("name", IsRequired = true)]
        public string Name => base["name"] as string;

        [ConfigurationProperty("testingDataSource", IsRequired = false, DefaultValue = "default")]
        public string TestingDataSource => base["testingDataSource"] as string;

        [ConfigurationProperty("baseUrl", IsRequired = true)]
        public string BaseUrl => base["baseUrl"] as string;

        [ConfigurationProperty("appServerUrl")]
        public string AppServerUrl => base["appServerUrl"] as string;

        [ConfigurationProperty("endpointAddress")]
        public string EndpointAddress => base["endpointAddress"] as string;

        [ConfigurationProperty("bindingConfiguration")]
        public string BindingConfiguration => base["bindingConfiguration"] as string;

        [ConfigurationProperty("defaultSchema")]
        public string DefaultSchema => base["defaultSchema"] as string;

        [ConfigurationProperty("connectionString")]
        public string ConnectionString => base["connectionString"] as string;

        [ConfigurationProperty("clientSecret")]
        public string ClientSecret => base["clientSecret"] as string;

        [ConfigurationProperty("", IsDefaultCollection = true)]
        [ConfigurationCollection(typeof(TestingEnvironments), AddItemName = "user")]
        public TestingEnvironmentUsers Users => (TestingEnvironmentUsers)base[""];
    }

    public class TestingEnvironments : ConfigurationElementCollection
    {
        public new TestingEnvironment this[string name] => (TestingEnvironment)BaseGet(name);

        protected override ConfigurationElement CreateNewElement()
        {
            return new TestingEnvironment();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((TestingEnvironment)element).Name;
        }
    }

    public class TestingEnvironmentsSection : ConfigurationSection
    {
        [ConfigurationProperty("", IsDefaultCollection = true)]
        [ConfigurationCollection(typeof(TestingEnvironments), AddItemName = "testingEnvironment")]
        public TestingEnvironments TestingEnvironments => (TestingEnvironments)base[""];

        [ConfigurationProperty("defaultTestingEnvironmentName")]
        public string DefaultTestingEnvironmentName => base["defaultTestingEnvironmentName"] as string;

        public static TestingEnvironmentsSection FromAppConfiguration()
        {
            return (TestingEnvironmentsSection)ConfigurationManager.GetSection("testingEnvironments");
        }
    }

    public class TestingDataSource : ConfigurationElement
    {
        [ConfigurationProperty("name", IsRequired = true)]
        public string Name => base["name"] as string;

        [ConfigurationProperty("company", IsRequired = true)]
        public string Company => base["company"] as string;

        [ConfigurationProperty("companyId", IsRequired = true)]
        public int CompanyId => (int)base["companyId"];

        [ConfigurationProperty("company2")]
        public string Company2 => base["company2"] as string;

        [ConfigurationProperty("company2Id")]
        public int Company2Id => (int)base["company2Id"];

        [ConfigurationProperty("company3")]
        public string Company3 => base["company3"] as string;

        [ConfigurationProperty("company3Id")]
        public int Company3Id => (int)base["company3Id"];

        [ConfigurationProperty("companyTda")]
        public string CompanyTda => base["companyTda"] as string;

        [ConfigurationProperty("companyTdaId")]
        public int CompanyTdaId => (int)base["companyTdaId"];
    }

    public class TestingDataSources : ConfigurationElementCollection
    {
        public new TestingDataSource this[string name] => (TestingDataSource)BaseGet(name);

        protected override ConfigurationElement CreateNewElement()
        {
            return new TestingDataSource();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((TestingDataSource)element).Name;
        }
    }

    public class TestingDataSourcesSection : ConfigurationSection
    {
        [ConfigurationProperty("", IsDefaultCollection = true)]
        [ConfigurationCollection(typeof(TestingDataSources), AddItemName = "testingDataSource")]
        public TestingDataSources TestingDataSources => (TestingDataSources)base[""];

        public static TestingDataSourcesSection FromAppConfiguration()
        {
            return (TestingDataSourcesSection)ConfigurationManager.GetSection("testingDataSources");
        }
    }
}
