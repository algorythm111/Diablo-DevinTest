using EM.BusinessLogic.BackgroundJobs;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;

namespace EM.Entities.BackgroundJobs
{
    public class OptionExerciseJobs: IOptionExerciseJobs
    {
        private readonly ILogger<OptionExerciseJobs> _logger;

        private readonly IOracleContext _dbContext;

        public OptionExerciseJobs(IOracleContext dbContext, ILogger<OptionExerciseJobs> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }
        public void ProcessDeletingModeledExercises()
        {
            /*
             * NEED TO UPDATE JOB BEFORE TURNING ON:  
             * Issue 1: There is a delete trigger on table: BS__EMS_STOCK_OPTION_EXERCISE called T_AD_BS__EMS_STOCK_OPT_EXER that does almost same thing as SP_EMS_UPDATE_SHARES_EXPIRED. 
             *          Update the bussiness logic accordly.
             * Issue 2: Something to consider, the SP_EMS_UPDATE_SHARES_EXPIRED is run as a raw sql executed immediately. This means that if you run this logic in the datatbase the delete trigger gets exectued before the SP
             *          but in entity framework the save context is after the SP so the delete trigger gets run after. Might not be the intent, just something to consider when making change. 
             */
            try
            {
                _logger.LogInformation("Start deleting modeled exercises");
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

                        _logger.LogInformation("Exercise with Id={ExerciseId} deleted and shares updated successfully", exercise.EXERCISEID);
                    }

                    _dbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to delete modeled exercises");
            }
            finally
            {
                _logger.LogInformation("Finish deleting modeled exercises");
            }
        }
    }
}
