namespace EM.DTO.Users
{
    public class ResetPasswordDTO
    {
        public string ResetPasswordToken { get; set; }
        public string LoginId { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
