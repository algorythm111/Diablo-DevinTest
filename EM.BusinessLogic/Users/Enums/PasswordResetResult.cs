namespace EM.BusinessLogic.Users.Enums
{
    public static class PasswordResetResult
    {
        public static string NotFound = "User not found or current password incorrect";
        public static string Success = "Your password has been successfully changed";
        public static string PasswordNotMatch = "Password does not match";
        public static string FailsComplexity = "Passwords must be at least 10 characters long and must contain at least three of these four character types: uppercase letter, lowercase letter, number, and a special character (! @ # $ % +).";
        public static string FailsHistory = "You have already used this password recently";
        // TODO: exact message
        public static string FailsTTL = "Your token has expired";
        public static string TemporaryPasswordExpired = "Temporary password has expired. Please go to login page and click on forgot password link to generate password again.";
    }
}
