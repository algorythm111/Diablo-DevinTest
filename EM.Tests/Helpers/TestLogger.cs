using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.Helpers
{
    internal class TestLogger<T> : ILogger<T>
    {
        public List<(LogLevel LogLevel, EventId EventId, Object State, Exception exception)> Logs = new List<(LogLevel LogLevel, EventId EventId, object State, Exception exception)>();

        public IDisposable BeginScope<TState>(TState state)
        {
            return new ContextScope<TState>()
            {
                State = state
            };
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            throw new NotImplementedException();
        }

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
        {
            this.Logs.Add((logLevel, eventId, state, exception));
        }

        private class ContextScope<T> : IDisposable
        {
            public T State { get; set; }

            public void Dispose()
            {
            }
        }
    }
}
