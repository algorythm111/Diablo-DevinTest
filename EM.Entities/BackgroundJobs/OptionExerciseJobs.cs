using EM.BusinessLogic.BackgroundJobs;
using System;
using System.Linq;

namespace EM.Entities.BackgroundJobs
{
    public class OptionExerciseJobs: IOptionExerciseJobs
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        
        private readonly IOracleContext _dbContext;

        public OptionExerciseJobs(IOracleContext dbContext)
        {
            _dbContext = dbContext;
        }
        public void ProcessDeletingModeledExercises()
        {
            try
            {
                Log.Info("Start deleting modeled exercises");
                var date = DateTime.Now.AddMinutes(-30);

                var exercises = _dbContext.BS__EMS_STOCK_OPTION_EXERCISES.Where(_ => _.STATUS == "M"
                                                                               && _.LASTMODDATETIME <= date);

                if (exercises.Any())
                {
                    foreach (var exercise in exercises)
                    {
                        _dbContext.BS__EMS_STOCK_OPTION_EXERCISES.Remove(exercise);

                        var cmdtext = "BEGIN SP_EMS_UPDATE_SHARES_EXPIRED(:in_grantID,:in_asofdate); END;";
                        _dbContext.Database.ExecuteSqlCommand(cmdtext, exercise.GRANTID, exercise.EXERCISEDATE);

                        Log.Info($"Exercise with Id={exercise.EXERCISEID} deleted and shares updated successfully");
                    }

                    _dbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Log.Error("Unable to delete modeled exercises", ex);
            }
            finally
            {
                Log.Info("Finish deleting modeled exercises");
            }
        }
    }
}
