using EM.BusinessLogic.Plans.Enums;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Plans;
using System;
using System.Linq;
using System.Linq.Expressions;

namespace EM.Entities.DataAccess
{
    public class PlanDal : IPlanDal
    {
        public Expression<Func<BS__EMS_STOCK_OPTION_PLAN, decimal>> GetCurrentReserveSharesSelector()
        {
            return x => x.BS__EMS_PLAN_RESERVE_SHARES
                        .Where(x1 => x1.RESERVEDATE < DateTime.Now)
                        .OrderByDescending(x1 => x1.RESERVEDATE)
                        .Select(x1 => x1.RESERVESHARES == null ? 0 : x1.RESERVESHARES.Value)
                        .FirstOrDefault();
        }

        public static Expression<Func<EMS_PLAN_TERM_ACTION, string, TerminationExercisePeriod>> TerminationExercisePeriodSelector()
        {
            return (a, c) =>
                a.TERMINATIONTYPELOOKUPID == (int)TerminationType.ForCause ? a.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_STK_OPT_PLAN_PROVISION.Where(p => p.OPTIONTYPECODE == c).Any(p => a.TERMINATIONTYPELOOKUPID == (int)TerminationType.ForCause && p.TERMCAUSEEXPDAYS.Value > 0) ? TerminationExercisePeriod.Days : TerminationExercisePeriod.Months :
                a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Voluntary ? a.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_STK_OPT_PLAN_PROVISION.Where(p => p.OPTIONTYPECODE == c).Any(p => a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Voluntary && p.TERMVOLUNTARYEXPDAYS.Value > 0) ? TerminationExercisePeriod.Days : TerminationExercisePeriod.Months :
                a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Involuntary ? a.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_STK_OPT_PLAN_PROVISION.Where(p => p.OPTIONTYPECODE == c).Any(p => a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Involuntary && p.TERMINVOLUNTARYEXPDAYS.Value > 0) ? TerminationExercisePeriod.Days : TerminationExercisePeriod.Months :
                a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Death ? a.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_STK_OPT_PLAN_PROVISION.Where(p => p.OPTIONTYPECODE == c).Any(p => a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Death && p.TERMDEATHEXPDAYS.Value > 0) ? TerminationExercisePeriod.Days : TerminationExercisePeriod.Months :
                a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Disability ? a.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_STK_OPT_PLAN_PROVISION.Where(p => p.OPTIONTYPECODE == c).Any(p => a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Disability && p.TERMDISABILITYEXPDAYS.Value > 0) ? TerminationExercisePeriod.Days : TerminationExercisePeriod.Months :
                a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Retirement ? a.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_STK_OPT_PLAN_PROVISION.Where(p => p.OPTIONTYPECODE == c).Any(p => a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Retirement && p.TERMRETIREMENTEXPDAYS.Value > 0) ? TerminationExercisePeriod.Days : TerminationExercisePeriod.Months :
                default;
        }

        public static Expression<Func<EMS_PLAN_TERM_ACTION, string, int>> TerminationExercisePeriodUnitsSelector()
        {
            return (a, c) => (int?)(
                a.TERMINATIONTYPELOOKUPID == (int)TerminationType.ForCause ? a.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_STK_OPT_PLAN_PROVISION.Where(p => p.OPTIONTYPECODE == c).Select(p => a.TERMINATIONTYPELOOKUPID == (int)TerminationType.ForCause && p.TERMCAUSEEXPDAYS > 0 ? p.TERMCAUSEEXPDAYS : p.TERMCAUSEEXPMOS).FirstOrDefault() :
                a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Voluntary ? a.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_STK_OPT_PLAN_PROVISION.Where(p => p.OPTIONTYPECODE == c).Select(p => a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Voluntary && p.TERMVOLUNTARYEXPDAYS > 0 ? p.TERMVOLUNTARYEXPDAYS : p.TERMVOLUNTARYEXPMOS).FirstOrDefault() :
                a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Involuntary ? a.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_STK_OPT_PLAN_PROVISION.Where(p => p.OPTIONTYPECODE == c).Select(p => a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Involuntary && p.TERMINVOLUNTARYEXPDAYS > 0 ? p.TERMINVOLUNTARYEXPDAYS : p.TERMINVOLUNTARYEXPMOS).FirstOrDefault() :
                a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Death ? a.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_STK_OPT_PLAN_PROVISION.Where(p => p.OPTIONTYPECODE == c).Select(p => a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Death && p.TERMDEATHEXPDAYS > 0 ? p.TERMDEATHEXPDAYS : p.TERMDEATHEXPMOS).FirstOrDefault() :
                a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Disability ? a.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_STK_OPT_PLAN_PROVISION.Where(p => p.OPTIONTYPECODE == c).Select(p => a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Disability && p.TERMDISABILITYEXPDAYS > 0 ? p.TERMDISABILITYEXPDAYS : p.TERMDISABILITYEXPMOS).FirstOrDefault() :
                a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Retirement ? a.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_STK_OPT_PLAN_PROVISION.Where(p => p.OPTIONTYPECODE == c).Select(p => a.TERMINATIONTYPELOOKUPID == (int)TerminationType.Retirement && p.TERMRETIREMENTEXPDAYS > 0 ? p.TERMRETIREMENTEXPDAYS : p.TERMRETIREMENTEXPMOS).FirstOrDefault() :
                default) ?? 0;
        }
    }
}
