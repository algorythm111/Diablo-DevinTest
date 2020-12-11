using System;
using System.Collections.Generic;
using System.Linq;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.Common
{
	public class StepTimer
	{
		public class Step
		{
			public string Name { get; set; }
			public TimeSpan Time { get; set; }
		}

		private const string DefaultTimeFormat = @"h\:mm\:ss\.fff";
		private DateTime _stepStart;
		private DateTime _start;

		public StepTimer()
		{
			_start = DateTime.Now;
			RestartTimer();
			Steps = new List<Step>();
			TimeFormat = DefaultTimeFormat;
		}

		public string TimeFormat { get; set; }
		public List<Step> Steps { get; private set; }

		[Transaction]

		public void AddStep(string format, params object[] args)
		{
			AddStep(string.Format(format, args));
		}

		[Transaction]
		public void AddStep(string name)
		{
			Steps.Add(new Step() { Name = name, Time = DateTime.Now - _stepStart });
			RestartTimer();
		}
		public Step LastStep
		{
			get
			{
				return Steps.LastOrDefault();
			}
		}

		public string LastStepText
		{
			get
			{
				var step = LastStep;
				return step == null ? null : step.Name + '\t' + step.Time.ToString(TimeFormat);
			}
		}

		[Transaction]
		public void RestartTimer()
		{
			_stepStart = DateTime.Now;
		}

		public TimeSpan TotalTime
		{
			get { return DateTime.Now - _start; }
		}
		public string TotalTimeText
		{
			get { return TotalTime.ToString(TimeFormat); }
		}

		[Transaction]
		public override string ToString()
		{
			return string.Join("\r\n",
				Steps.Select(s => s.Name + "\t" + s.Time.ToString(TimeFormat))
				.Concat(new string[] { "Total\t" + (DateTime.Now - _start).ToString(TimeFormat) }));
		}
	}
}