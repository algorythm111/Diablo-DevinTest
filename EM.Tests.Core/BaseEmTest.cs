using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.Enums;
using EM.Tests.Core.WebApi;
using log4net;
using NUnit.Framework;
using NUnit.Framework.Interfaces;

namespace EM.Tests.Core
{
    [Parallelizable(ParallelScope.Self)]
    public abstract class BaseEmTest
    {
        protected static ILog log = LogManager.GetLogger(typeof(BaseEmTest));

        protected int CompanyId { get; }
        protected readonly TemporaryCompany temporaryCompany;

        /// <summary>
        /// Stock Option Admin API client
        /// </summary>
        protected WebApiClient ApiClient => lazyApiClient.Value;

        /// <summary>
        /// ESPP Plan Admin API client
        /// </summary>
        protected WebApiClient EsppApiClient => lazyEsppApiClient.Value;
        protected DbSetup Db => lazyDbSetup.Value;
        protected TemporaryEntities FixtureTemporaryEntities => lazyFixtureTemporaryEntities.Value;
        protected TemporaryEntities EsppFixtureTemporaryEntities => lazyEsppFixtureTemporaryEntities.Value;
        protected TemporaryEntities TestTemporaryEntities => lazyTestTemporaryEntities.Value;
        protected TemporaryEntities EsppTestTemporaryEntities => lazyEsppTestTemporaryEntities.Value;
        protected EntityBin FixtureEntityBin => lazyFixtureEntityBin.Value;

        private Lazy<WebApiClient> lazyApiClient;
        private Lazy<WebApiClient> lazyEsppApiClient;
        private Lazy<DbSetup> lazyDbSetup;
        private Lazy<TemporaryEntities> lazyFixtureTemporaryEntities;
        private Lazy<TemporaryEntities> lazyEsppFixtureTemporaryEntities;
        private Lazy<TemporaryEntities> lazyTestTemporaryEntities;
        private Lazy<TemporaryEntities> lazyEsppTestTemporaryEntities;
        private Lazy<EntityBin> lazyFixtureEntityBin;

        private List<string> attachmentPaths;
        private Stopwatch currentTestStopwatch;

        protected TimeSpan CurrentTestTimeElapsed => currentTestStopwatch.Elapsed;

        protected BaseEmTest(int companyId)
        {
            CompanyId = companyId;
            lazyDbSetup = new Lazy<DbSetup>(() => new DbSetup(EnvironmentManager.Instance.TestingEnvironment.ConnectionString, EnvironmentManager.Instance.TestingEnvironment.DefaultSchema));
        }

        protected BaseEmTest(TemporaryCompany temporaryCompany) :
            this(temporaryCompany.CompanyId)
        {
            this.temporaryCompany = temporaryCompany;
        }

        [OneTimeSetUp]
        public void __baseTest_OneTimeSetUp()
        {
            log.Info($"===== Setting up test fixture: {GetType().FullName} =====");

            var user = EnvironmentManager.Instance.MultipleRolesRW;

            lazyApiClient = new Lazy<WebApiClient>(() => WebApiClient.Login(user.Name, user.Password, (int)LoginRole.StockOptionAdmin, CompanyId));
            lazyEsppApiClient = new Lazy<WebApiClient>(() => WebApiClient.Login(user.Name, user.Password, (int)LoginRole.ESPPPlanAdmin, CompanyId));
            lazyFixtureTemporaryEntities = new Lazy<TemporaryEntities>(() => new TemporaryEntities(ApiClient));
            lazyEsppFixtureTemporaryEntities = new Lazy<TemporaryEntities>(() => new TemporaryEntities(EsppApiClient));
            lazyFixtureEntityBin = new Lazy<EntityBin>(() => new EntityBin(FixtureTemporaryEntities, EsppFixtureTemporaryEntities, CompanyId));
        }

        [OneTimeTearDown]
        public void __baseTest_OneTimeTearDown()
        {
            try
            {
                if (lazyEsppFixtureTemporaryEntities.IsValueCreated) lazyEsppFixtureTemporaryEntities.Value.Dispose();
                if (lazyFixtureTemporaryEntities.IsValueCreated) lazyFixtureTemporaryEntities.Value.Dispose();
                if (lazyApiClient.IsValueCreated) lazyApiClient.Value.Dispose();
                if (lazyEsppApiClient.IsValueCreated) lazyEsppApiClient.Value.Dispose();

                temporaryCompany?.Dispose();
            }
            catch (Exception ex)
            {
                log.Error($"===== Failed to tear down test fixture: {GetType().FullName} =====", ex);
                throw;
            }
            log.Info($"===== Torn down test fixture: {GetType().FullName} =====");
        }

        [SetUp]
        public void __baseTest_SetUp()
        {
            TestOutputAppender.StartTestLog();

            attachmentPaths = new List<string>();
            currentTestStopwatch = Stopwatch.StartNew();

            lazyTestTemporaryEntities = new Lazy<TemporaryEntities>(() => new TemporaryEntities(ApiClient));
            lazyEsppTestTemporaryEntities = new Lazy<TemporaryEntities>(() => new TemporaryEntities(EsppApiClient));

            SaveCheckpointLog(GetLogFileName(TestContext.CurrentContext.Test.FullName, "SetUp.log"));

            log.Info($"----- Starting test: {TestContext.CurrentContext.Test.Name} -----");
            log.Debug($"Name           : {TestContext.CurrentContext.Test.Name}");
            log.Debug($"FullName       : {TestContext.CurrentContext.Test.FullName}");
            log.Debug($"MethodName     : {TestContext.CurrentContext.Test.MethodName}");
            log.Debug($"BaseUrl        : {EnvironmentManager.Instance.BaseUrl}");
            log.Debug($"Browser        : {EnvironmentManager.Instance.Browser}");
            log.Debug($"Local DateTime : {DateTime.Now} {TimeZone.CurrentTimeZone.StandardName}");
        }

        /// <summary>
        /// Take screenshot, save browser and test logs
        /// </summary>
        [TearDown]
        public void __baseTest_TearDown()
        {
            var name = TestContext.CurrentContext.Test.FullName;
            log.Info($"----- Finished test: {name} -----");

            var outcomeArray = new[]
            {
                TestContext.CurrentContext.Result.Outcome.ToString(),
                TestContext.CurrentContext.Result.Message,
                TestContext.CurrentContext.Result.StackTrace,
            };
            var outcomeMessage = string.Join(Environment.NewLine, outcomeArray.Where(s => !string.IsNullOrWhiteSpace(s)));

            try
            {
                log.Info(outcomeMessage);

                if (Failure)
                {
                    SaveDotNetLogs(GetLogFileName(name, "dotnet.log"));
                }

                if (lazyEsppTestTemporaryEntities.IsValueCreated)
                {
                    lazyEsppTestTemporaryEntities.Value.Dispose();
                    lazyEsppTestTemporaryEntities = null;
                }

                if (lazyTestTemporaryEntities.IsValueCreated)
                {
                    lazyTestTemporaryEntities.Value.Dispose();
                    lazyTestTemporaryEntities = null;
                }

                if (SaveTestResults)
                {
                    attachmentPaths.ForEach(s => TestContext.AddTestAttachment(s));
                }
            }
            finally
            {
                var testLog = TestOutputAppender.FinishTestLog();
                if (SaveTestResults)
                {
                    var testLogFileName = GetLogFileName(name, "log");
                    File.WriteAllText(testLogFileName, testLog);
                    TestContext.AddTestAttachment(testLogFileName);
                }

                SaveCheckpointLog(GetLogFileName(name, "TearDown.log"), outcomeMessage);
            }
        }

        protected void AddTestAttachment(string filePath)
        {
            attachmentPaths.Add(filePath);
        }

        protected int[] TestCaseNumbers => Regex.Matches(TestContext.CurrentContext.Test.Name, @"\d{5}").Cast<Match>().Select(m => int.Parse(m.Value)).ToArray();

        protected int TestCaseNumber => TestCaseNumbers.FirstOrDefault();

        /// <summary>
        /// Get random name based on current <see cref="TestCaseNumber"/>
        /// </summary>
        /// <returns></returns>
        protected string GetNextName()
        {
            var name = StaticRandom.GetString();
            if (TestCaseNumber != default(int))
            {
                name = "TC" + TestCaseNumber + "_" + name;
            }
            return name;
        }

        private void SaveDotNetLogs(string fileName)
        {
            try
            {
                var stopwatch = Stopwatch.StartNew();
                var logEntries = Db.GetDotNetLogs(CurrentTestTimeElapsed);
                log.Debug($"Retrieved {logEntries.Count} records from EMS_DOTNET_LOG in {stopwatch.Elapsed.TotalSeconds} seconds");

                if (logEntries.Any())
                {
                    log.Info("SaveDotNetLogs file: " + fileName);
                    Directory.CreateDirectory(Path.GetDirectoryName(fileName));
                    File.WriteAllLines(fileName, logEntries.Select(x => x.ToString()));
                    TestContext.AddTestAttachment(fileName);
                }
            }
            catch (Exception e)
            {
                log.Error("SaveDotNetLogs Exception", e);
            }
        }

        protected bool Failure =>
            TestContext.CurrentContext.Result.Outcome == ResultState.Failure ||
            TestContext.CurrentContext.Result.Outcome == ResultState.Error ||
            TestContext.CurrentContext.Result.Outcome == ResultState.Inconclusive;

        protected bool SaveTestResults
        {
            get
            {
#if DEBUG
                return true;
#else
                return Failure;
#endif
            }
        }

        private void SaveCheckpointLog(string fileName, string message = null)
        {
            string contents = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss.ffffff+0000");
            if (!string.IsNullOrEmpty(message))
                contents += "\n\n" + message;

            Directory.CreateDirectory(Path.GetDirectoryName(fileName));
            File.WriteAllText(fileName, contents);
        }

        private const int MAX_PATH = 259;

        protected static string GetLogFileName(string testName, string fileExtension)
        {
            var rootPath = EnvironmentManager.Instance.CurrentDirectory;
            var logsFolder = EnvironmentManager.Instance.LogsFolder;
            var fullPath = Path.Combine(rootPath, logsFolder);
            var baseName = GetSafeFilename(testName);
            var fileName = MakeFileName(baseName, fileExtension);
            var fullName = Path.Combine(fullPath, fileName);

            var over = fullName.Length - MAX_PATH;
            if (over > 0)
            {
                baseName = baseName.Substring(0, baseName.Length - over);
                fileName = MakeFileName(baseName, fileExtension);
                fullName = Path.Combine(fullPath, fileName);
            }

            return fullName;
        }

        private static string MakeFileName(string name, string extension)
        {
            return $"{name}.{extension}";
        }

        private static string GetSafeFilename(string filename)
        {
            var invalidFileNameChars = Path.GetInvalidFileNameChars();
            var invalidTfsFileNameChars = new[] { '#' }; // TFS 15.117.26912.0 + NUnit 3.11
            var invalidChars = invalidFileNameChars.Union(invalidTfsFileNameChars).ToArray();
            return string.Concat(filename.Split(invalidChars));
        }
    }
}
