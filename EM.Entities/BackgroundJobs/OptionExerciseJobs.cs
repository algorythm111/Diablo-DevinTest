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

                        _logger.LogInformation($"Exercise with Id={exercise.EXERCISEID} deleted and shares updated successfully");
                    }

                    _dbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Unable to delete modeled exercises", ex);
            }
            finally
            {
                _logger.LogInformation("Finish deleting modeled exercises");
            }
        }
    }
}
