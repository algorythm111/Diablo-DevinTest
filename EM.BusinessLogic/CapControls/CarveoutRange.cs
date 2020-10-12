using System;

namespace EM.BusinessLogic.CapControls
{
	public class CarveoutRange
	{
		public decimal StartV { get; set; }
		public decimal? EndV { get; set; }
		public decimal COValue { get; set; }

		public CarveoutRange(decimal sV, decimal? eV, decimal val)
		{
			StartV = sV;
			EndV = eV;
			COValue = val;
		}
	}

}
