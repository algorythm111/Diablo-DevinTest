using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Abstractions;

namespace EM.Tests.Helpers
{
    internal class TestLogger<T> : TestLogger, ILogger<T>
    {

    }


    internal class TestLogger : ILogger
    {
        private readonly ITestOutputHelper _testOutputHelper;
        public List<(LogLevel LogLevel, EventId EventId, Object State, Exception exception)> Logs = new List<(LogLevel LogLevel, EventId EventId, object State, Exception exception)>();

        public TestLogger()
        {

        }

        public TestLogger(ITestOutputHelper testOutputHelper)
        {
            _testOutputHelper = testOutputHelper;
        }

        public IDisposable BeginScope<TState>(TState state)
        {
            return new ContextScope<TState>()
            {
                State = state
            };
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return true;
        }

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
        {
            this.Logs.Add((logLevel, eventId, state, exception));
            _testOutputHelper?.WriteLine($"Log Event:" + Environment.NewLine +
                $"\tLogLevel = {logLevel}, " + Environment.NewLine +
                $"\tEventId = {eventId}, " + Environment.NewLine +
                $"\tState = {JsonConvert.SerializeObject(state, Formatting.None)}, " + Environment.NewLine +
                $"\tException = {exception}, " + Environment.NewLine +
                $"\tMessage = {formatter(state, exception)}");
        }

        private class ContextScope<T> : IDisposable
        {
            public T State { get; set; }

            public void Dispose()
            {
            }
        }
    }

    class TestHelperLogProvider : ILoggerProvider
    {
        private readonly ITestOutputHelper _logger;

        public TestHelperLogProvider(ITestOutputHelper logger)
        {
            _logger = logger;
        }

        public ILogger CreateLogger(string categoryName)
        {
            return new TestLogger(_logger);
        }

        public void Dispose()
        {
        }

    }

}
