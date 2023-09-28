namespace EM.DTO.Users
{
    public class ChangePasswordBaseDto
    {
        public string LoginId { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
