using System;
using System.Configuration;
using System.IO;
using System.Reflection;
using NUnit.Framework;

namespace EM.Tests.Core.Configuration
{
    public class EnvironmentManager
    {
        private static EnvironmentManager instance;

        private EnvironmentManager()
        {
            var section = TestingEnvironmentsSection.FromAppConfiguration();
            var testingDataSourcesSection = TestingDataSourcesSection.FromAppConfiguration();
            var environmentName = GetTestParameter("TargetEnv") ?? section.DefaultTestingEnvironmentName;
            TestingEnvironment = section.TestingEnvironments[environmentName];
            TestingDataSource = testingDataSourcesSection.TestingDataSources[TestingEnvironment.TestingDataSource];

            LogsFolder = GetParam("LogsFolder");
            Browser = GetParam("Browser");
            BrowserMode = GetParam("BrowserMode");
        }

        public TestingEnvironment TestingEnvironment { get; private set; }
        public TestingDataSource TestingDataSource { get; private set; }

        public string BaseUrl => GetTestParameter("BaseUrl") ?? TestingEnvironment.BaseUrl;
        public string BaseApiUrl => GetTestParameter("BaseApiUrl") ?? BaseUrl;
        public string AppServerUrl => string.IsNullOrEmpty(TestingEnvironment.AppServerUrl) ? BaseUrl : TestingEnvironment.AppServerUrl;

        public TestingEnvironmentUser MultipleRolesRW => TestingEnvironment.Users[TestingEnvironmentUserId.MultipleRolesRW];
        public TestingEnvironmentUser MultipleRolesRO => TestingEnvironment.Users[TestingEnvironmentUserId.MultipleRolesRO];
        public TestingEnvironmentUser StockOptionAdminRO => TestingEnvironment.Users[TestingEnvironmentUserId.StockOptionAdminRO];
        public TestingEnvironmentUser SecurityAdmin => TestingEnvironment.Users[TestingEnvironmentUserId.SecurityAdmin];

        public string Browser { get; }
        public string BrowserMode { get; }
        public string LogsFolder { get; }
        public string Company => TestingDataSource.Company;
        public int CompanyId => TestingDataSource.CompanyId;
        public string Company2 => TestingDataSource.Company2;
        public int Company2Id => TestingDataSource.Company2Id;
        public string Company3 => TestingDataSource.Company3;
        public int Company3Id => TestingDataSource.Company3Id;

        public bool IsBaml => TestingEnvironment.TestingDataSource == "baml";

        private static string GetParam(string key)
        {
            return GetTestParameter(key) ?? GetAppSetting(key);
        }

        private static string GetTestParameter(string key)
        {
            if (TestContext.Parameters.Exists(key))
            {
                return TestContext.Parameters.Get(key);
            }
            return Environment.GetEnvironmentVariable(key);
        }

        private static string GetAppSetting(string key)
        {
            string settingValue = string.Empty;
            try
            {
                settingValue = ConfigurationManager.AppSettings.GetValues(key)[0];
            }
            catch (Exception)
            {
            }

            return settingValue;
        }

        public string CurrentDirectory
        {
            get
            {
                Assembly executingAssembly = Assembly.GetExecutingAssembly();
                string assemblyLocation = executingAssembly.Location;

                // If we're shadow copying,. fiddle with 
                // the codebase instead 
                if (AppDomain.CurrentDomain.ShadowCopyFiles)
                {
                    var uri = new Uri(executingAssembly.CodeBase);
                    assemblyLocation = uri.LocalPath;
                }

                if (assemblyLocation == null)
                    assemblyLocation = Assembly.GetAssembly(typeof(EnvironmentManager)).Location;

                string currentDirectory = Path.GetDirectoryName(assemblyLocation);
                return currentDirectory;
            }
        }

        public string GetInputFile(string fileName)
        {
            return Path.Combine(CurrentDirectory, "InputFiles", fileName);
        }

        public string GetNewDownloadDirectory()
        {
            var path = Path.Combine(CurrentDirectory, "Downloads", Path.GetRandomFileName());
            return path;
        }

        public void ChangeEnvironment(string environmentName)
        {
            var section = TestingEnvironmentsSection.FromAppConfiguration();
            TestingEnvironment = section.TestingEnvironments[environmentName];

            var testingDataSourcesSection = TestingDataSourcesSection.FromAppConfiguration();
            TestingDataSource = testingDataSourcesSection.TestingDataSources[TestingEnvironment.TestingDataSource];
        }

        public static EnvironmentManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new EnvironmentManager();
                }
                return instance;
            }
        }
    }
}
