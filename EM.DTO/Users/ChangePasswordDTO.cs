namespace EM.DTO.Users
{
    public class ChangePasswordDTO
    {
        public string LoginId { get; set; }
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
