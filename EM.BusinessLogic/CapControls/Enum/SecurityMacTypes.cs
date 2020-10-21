using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls.Enum
{
	public enum SecurityMacTypes : byte
	{ Equity = 1, Option = 2, Warrant = 3, Debt = 4, CarveOut = 5, ConDebt = 6, StockAppreciationRight = 7, OptionWarrantStockAppreciationRight = 98, All = 99 }
}
