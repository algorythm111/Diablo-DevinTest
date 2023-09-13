namespace EM.DTO.Users
{
    public class ResetPasswordDTO : ChangePasswordBaseDto
    {
        public string ResetPasswordToken { get; set; }
    }
}
