using System;
using log4net.Config;
using Xunit;

namespace EM.Tests.LoggingTests
{
    public class LoggerTests
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void DebugLogTest()
        {
            // this normally lives in global.asax
            XmlConfigurator.Configure();
            
            log.Debug("debug");

            //TODO - go find the log and verify it logged correctly
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void InfoLogTest()
        {
            // this normally lives in global.asax
            XmlConfigurator.Configure();
            log.Info("info");

            //TODO - go find the log and verify it logged correctly
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void WarnLogNoExceptionTest()
        {
            // this normally lives in global.asax
            XmlConfigurator.Configure();
            log.Warn("warn");

            //TODO - go find the log and verify it logged correctly
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void WarnLogWithExceptionTest()
        {
            // this normally lives in global.asax
            XmlConfigurator.Configure();
            try
            {
                throw new NullReferenceException("test NRE");
            }
            catch (Exception ex)
            {
                log.Warn("warn",ex);
            }

            //TODO - go find the log and verify it logged correctly
        }


        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ErrorLogTest()
        {
            // this normally lives in global.asax
            XmlConfigurator.Configure();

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
            // this normally lives in global.asax
            XmlConfigurator.Configure();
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
