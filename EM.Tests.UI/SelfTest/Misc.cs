using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Components.Configuration;
using EM.Tests.UI.Model.Diablo.Login;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Remote;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.SelfTest
{
    [Category(TestCategory.SelfTest)]
    public class Misc
    {
        [TestCase(1)]
        [TestCase(2)]
        public void TestChromeDriverService(int sessionsNumber)
        {
            Assume.That(Process.GetProcessesByName("chromedriver"), Is.Empty);

            var service = ChromeDriverService.CreateDefaultService();
            var options = new ChromeOptions();
            service.Start();
            var drivers = Enumerable.Range(0, sessionsNumber).Select(i => new RemoteWebDriver(service.ServiceUrl, options)).ToList();
            drivers.ForEach(d => d.Quit());
            service.Dispose();

            Assert.That(Process.GetProcessesByName("chromedriver"), Is.Empty);
        }

        [Test]
        public void LoginMicrosoftEdge()
        {
            var user = EnvironmentManager.Instance.MultipleRolesRW;

            for (int i = 0; i < 100; i++)
            {
                using (var driver = DriverManager.Start(Browser.Edge))
                {
                    var loginPage = new LoginPage(driver);

                    loginPage.Load();
                    loginPage.Login(user.Name, user.Password);
                }
            }
        }

        [Test]
        public void TestMethod()
        {
            var downloadPath = @"c:\Users\abozhko\Downloads";
            var files = new DirectoryInfo(downloadPath).GetFiles();
            var ctrl = files.Select(f => File.GetAccessControl(f.FullName));
        }

        [Test]
        public void StaticRandomGetDecimal()
        {
            var a = StaticRandom.GetDecimal(1m, 100m);
        }

        [Test]
        public void TestTestingEnvironment()
        {
            var env = EnvironmentManager.Instance.TestingEnvironment;
            TestContext.WriteLine($"Name = {env.Name}");
            TestContext.WriteLine($"BaseUrl = {EnvironmentManager.Instance.BaseUrl}");
            TestContext.WriteLine($"TestingEnvironment.BaseUrl = {env.BaseUrl}");
            TestContext.WriteLine($"DefaultSchema = {env.DefaultSchema}");
            TestContext.WriteLine("Users:");
            foreach (TestingEnvironmentUser user in env.Users.AsList())
            {
                TestContext.WriteLine($"    Id = {user.Id}; Name = {user.Name}; Password = {user.Password}");
            }
        }

        [TestCase(Browser.Chrome)]
        [TestCase(Browser.Firefox)]
        public void DriverManager_WindowSize(Browser browser)
        {
            using (var driver = DriverManager.Start(browser, true))
            {
                Assert.That(driver.Manage().Window.Size, Is.EqualTo(DriverManager.WindowSize));
            }
        }

        [Test]
        public void WebDriverExtension_UserAgent_Chrome()
        {
            using (var driver = DriverManager.Start(Browser.Chrome, true))
            {
                Assert.That(driver.IsChrome(), Is.True);
                Assert.That(driver.IsEdge(), Is.False);
                Assert.That(driver.IsMicrosoft(), Is.False);
                Assert.That(driver.IsInternetExplorer(), Is.False);
                Assert.That(driver.IsFirefox(), Is.False);
            }
        }

        [Test]
        public void WebDriverExtension_UserAgent_Firefox()
        {
            using (var driver = DriverManager.Start(Browser.Firefox, true))
            {
                Assert.That(driver.IsChrome(), Is.False);
                Assert.That(driver.IsEdge(), Is.False);
                Assert.That(driver.IsMicrosoft(), Is.False);
                Assert.That(driver.IsInternetExplorer(), Is.False);
                Assert.That(driver.IsFirefox(), Is.True);
            }
        }

        [Test]
        public void WebDriverExtension_UserAgent_InternetExplorer()
        {
            using (var driver = DriverManager.Start(Browser.IE))
            {
                Assert.That(driver.IsChrome(), Is.False);
                Assert.That(driver.IsEdge(), Is.False);
                Assert.That(driver.IsMicrosoft(), Is.True);
                Assert.That(driver.IsInternetExplorer(), Is.True);
                Assert.That(driver.IsFirefox(), Is.False);
            }
        }

        [Test]
        public void WebDriverExtension_UserAgent_Edge()
        {
            using (var driver = DriverManager.Start(Browser.Edge))
            {
                Assert.That(driver.IsChrome(), Is.False);
                Assert.That(driver.IsEdge(), Is.True);
                Assert.That(driver.IsMicrosoft(), Is.True);
                Assert.That(driver.IsInternetExplorer(), Is.False);
                Assert.That(driver.IsFirefox(), Is.False);
            }
        }

        private struct AgentAndFixture
        {
            public int Agent;
            public string Fixture;
        }

        private struct WorkerAndStartAndFinish
        {
            public int Worker;
            public DateTime StartTime;
            public DateTime? FinishTime;
        }

        [Test]
        public void ExtractCollectionExecutionDurationsFromLogs()
        {
            var path = EnvironmentManager.Instance.CurrentDirectory + @"\TestResults\1_Agent Phase - Multi-Agent\";
            var assembly = "EM.Tests.UI";
            var setupRegex = new Regex(@"(\d\d\d\d-\d\d-\d\d \d\d:\d\d:\d\d,\d\d\d) \[ParallelWorker#(\d+)\] INFO  BaseWebDriverTest - ===== Setting up test fixture: (.*) =====");
            var teardownRegex = new Regex(@"(\d\d\d\d-\d\d-\d\d \d\d:\d\d:\d\d,\d\d\d) \[ParallelWorker#(\d+)\] (INFO |ERROR) BaseWebDriverTest - ===== (Torn|Failed to tear) down test fixture: (.*) =====");

            var fixtureToTime = new Dictionary<AgentAndFixture, List<WorkerAndStartAndFinish>>();

            var files = Directory.GetFiles(path, $"*{assembly}.info.log", SearchOption.AllDirectories);
            foreach (var file in files)
            {
                var agentStr = Path.GetFileName(Path.GetDirectoryName(file));
                var agent = int.Parse(new Regex(@"Agent (\d+) of \d+").Match(agentStr).Groups[1].Value);
                foreach (var line in File.ReadLines(file))
                {
                    var setupMatch = setupRegex.Match(line);
                    if (setupMatch.Success)
                    {
                        var time = DateTime.ParseExact(setupMatch.Groups[1].Value, "yyyy-MM-dd HH:mm:ss,fff", CultureInfo.InvariantCulture);
                        var worker = int.Parse(setupMatch.Groups[2].Value);
                        var fixture = setupMatch.Groups[3].Value;
                        if (fixture.StartsWith(assembly + "."))
                            fixture = fixture.Substring(assembly.Length + 1);
                        var key = new AgentAndFixture { Agent = agent, Fixture = fixture };
                        if (!fixtureToTime.ContainsKey(key))
                        {
                            fixtureToTime.Add(key, new List<WorkerAndStartAndFinish>());
                        }
                        else
                        {
                            //Assert.That(fixtureToTime[key].Last().FinishTime, Is.Not.Null);
                        }
                        fixtureToTime[key].Add(new WorkerAndStartAndFinish { Worker = worker, StartTime = time, FinishTime = null });
                    }
                    else
                    {
                        var teardownMatch = teardownRegex.Match(line);
                        if (teardownMatch.Success)
                        {
                            var time = DateTime.ParseExact(teardownMatch.Groups[1].Value, "yyyy-MM-dd HH:mm:ss,fff", CultureInfo.InvariantCulture);
                            var worker = int.Parse(teardownMatch.Groups[2].Value);
                            var fixture = teardownMatch.Groups[5].Value;
                            if (fixture.StartsWith(assembly + "."))
                                fixture = fixture.Substring(assembly.Length + 1);
                            var key = new AgentAndFixture { Agent = agent, Fixture = fixture };
                            var executionInfoList = fixtureToTime[key];
                            //Assert.That(executionInfoList.Last().FinishTime, Is.Null);
                            var executionInfoIndex = executionInfoList.FindIndex(x => x.FinishTime == null);
                            executionInfoList[executionInfoIndex] = new WorkerAndStartAndFinish { Worker = executionInfoList[executionInfoIndex].Worker, StartTime = executionInfoList[executionInfoIndex].StartTime, FinishTime = time };
                        }
                    }
                }
            }

            var executionTimes = fixtureToTime.SelectMany(kv => kv.Value.Select(v => new
            {
                kv.Key.Agent,
                v.Worker,
                kv.Key.Fixture,
                v.StartTime,
                v.FinishTime
            })).ToList().OrderBy(x => new Tuple<int, int>(x.Agent, x.Worker));

            var executionTimesOutput = executionTimes.Select(x => $"[\"Agent {x.Agent} / Worker {x.Worker}\", \"{x.Fixture}\", new Date(\"{x.StartTime.ToString("yyyy-MM-ddTHH:mm:ss.fff")}\"), new Date(\"{(x.FinishTime ?? DateTime.Now).ToString("yyyy-MM-ddTHH:mm:ss.fff")}\")],");

            var outputHtml = @"
<html><body>
    <script type='text/javascript' src='https://www.gstatic.com/charts/loader.js'></script>
    <script>
        google.charts.load('current', { 'packages': ['timeline'] });
        google.charts.setOnLoadCallback(drawChart);
        function drawChart() {
            var container = document.getElementById('timeline');
            var chart = new google.visualization.Timeline(container);
            var dataTable = new google.visualization.DataTable();

            dataTable.addColumn({ type: 'string', id: 'Agent' });
            dataTable.addColumn({ type: 'string', id: 'Fixture' });
            dataTable.addColumn({ type: 'date', id: 'Start' });
            dataTable.addColumn({ type: 'date', id: 'End' });
            dataTable.addRows([
                " + string.Join("\n", executionTimesOutput) + @"
            ]);
            var options = { timeline: { showBarLabels: true } };
            chart.draw(dataTable, options);
        }
    </script>
    <div id='timeline' style='height: 100%;'></div>
</body></html>";

            File.WriteAllText(Path.Combine(path, "ExecutionTimes.html"), outputHtml);
        }
    }
}