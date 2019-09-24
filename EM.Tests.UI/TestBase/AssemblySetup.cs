using EM.Tests.UI.TestBase;
using log4net;
using NUnit.Framework;
using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

[assembly: LevelOfParallelism(8)]

[SetUpFixture]
public class AssemblySetup
{
    private static readonly ILog log = LogManager.GetLogger(typeof(AssemblySetup));

    private Stopwatch stopwatch;

    [OneTimeSetUp]
    public void RunBeforeAllTests()
    {
        log.Info("***** Starting assembly tests *****");
        log.Info($"AGENT_JOBNAME     : {Environment.GetEnvironmentVariable("AGENT_JOBNAME")}");
        log.Info($"AGENT_MACHINENAME : {Environment.GetEnvironmentVariable("AGENT_MACHINENAME")}");
        log.Info($"AGENT_NAME        : {Environment.GetEnvironmentVariable("AGENT_NAME")}");

        log.Debug("ASSEMBLIES:" + Environment.NewLine + string.Join(Environment.NewLine, Assembly.GetExecutingAssembly().GetReferencedAssemblies().Select(a => "    " + a.FullName).OrderBy(x => x, StringComparer.OrdinalIgnoreCase)));

        stopwatch = Stopwatch.StartNew();
    }

    [OneTimeTearDown]
    public void RunAfterAllTests()
    {
        DriverManager.StopChromeDriverService();
        stopwatch.Stop();
        var result = TestContext.CurrentContext.Result;
        var totalTests = result.PassCount + result.FailCount + result.InconclusiveCount + result.SkipCount + result.WarningCount;
        log.Info($"***** Finished {totalTests} tests in {stopwatch.Elapsed:g}: {result.PassCount} passed, {result.FailCount} failed, {result.SkipCount} skipped, {result.InconclusiveCount} inconclusive, {result.WarningCount} warnings *****");
    }
}
