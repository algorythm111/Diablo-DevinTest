using System.ComponentModel.DataAnnotations;

namespace EM.UI.MVC.Models.Login
{
    public class ChangePasswordViewModel
    {
        [Required]
        public string LoginId { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string NewPasswordConfirmation { get; set; }

        public string NotificationMessage { get; set; }

        public bool ShowReturnToLogin { get; set; }

    }
}