using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls.Enum
{
	public enum SecurityIssueTypes : byte
	{
		Common = 1, PreferredStock = 2, RestrictedStock = 3, CommonUnits = 4, PreferredUnits = 5, RestrictedUnits = 6,
		OptionPlan = 7, Warrant = 8, Debt = 9, CarveOut = 10, ConDebt = 11, StockAppreciationRight = 12
	};
}
