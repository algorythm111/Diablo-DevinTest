namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface IUserValidationRepository
    {
        bool MeetsHistoryRequirements(string newPassword, string loginId);
        bool TokenTtlValid(string loginId);
        bool IsUserExist(string loginId);
        bool TempPasswordExpired(string loginId);
        bool OldPasswordDoesNotMatch(string loginId, string oldPassword);
    }
}
