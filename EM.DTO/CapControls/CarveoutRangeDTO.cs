using System;

namespace EM.DTO.CapControls
{
	public class CarveoutRangeDTO
	{
		public decimal StartV { get; set; }
		public decimal? EndV { get; set; }
		public decimal COValue { get; set; }

		public CarveoutRangeDTO(decimal sV, decimal? eV, decimal val)
		{
			StartV = sV;
			EndV = eV;
			COValue = val;
		}
	}

}
