using System;
using Xunit;

namespace EM.Tests.LoggingTests
{
    public class LoggerTests
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<LoggerTests>();

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void DebugLogTest()
        {
            log.Debug("debug");

            //TODO - go find the log and verify it logged correctly
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void InfoLogTest()
        {
            
            log.Information("info");

            //TODO - go find the log and verify it logged correctly
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void WarnLogNoExceptionTest()
        {
            log.Warning("warn");

            //TODO - go find the log and verify it logged correctly
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void WarnLogWithExceptionTest()
        {
            try
            {
                throw new NullReferenceException("test NRE");
            }
            catch (Exception ex)
            {
                log.Warning("warn",ex);
            }

            //TODO - go find the log and verify it logged correctly
        }


        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ErrorLogTest()
        {
            try
            {
                throw new NullReferenceException("test NRE");
            }
            catch (Exception ex)
            {
                log.Error("error", ex);
            }

            //TODO - go find the log and verify it logged correctly
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void FatalLogTest()
        {
            try
            {
                throw new NullReferenceException("test NRE");
            }
            catch (Exception ex)
            {
                log.Fatal("fatal", ex);
            }

            //TODO - go find the log and verify it logged correctly
        }
    }
}
