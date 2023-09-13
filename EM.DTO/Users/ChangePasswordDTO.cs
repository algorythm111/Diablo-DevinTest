namespace EM.DTO.Users
{
    public class ChangePasswordDTO : ChangePasswordBaseDto
    {
        public string LoginId { get; set; }
        public string OldPassword { get; set; }
    }
}
