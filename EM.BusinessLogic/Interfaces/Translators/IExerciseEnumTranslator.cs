using EM.BusinessLogic.Transactions.Enums;

namespace EM.BusinessLogic.Interfaces.Translators
{
    public interface IExerciseEnumTranslator
    {
        ExerciseStatus TranslateExerciseStatus(string exerciseStatusString);
        string TranslateExerciseStatus(ExerciseStatus code);
    }
}