namespace AutomationTest.DataTest
{
    public static class Data
    {
        public static class Admin
        {
            public const string LoginUrl = "http://localhost:6688/Admin/Login";
            public const string ValidUsername = "ad";
            public const string ValidPassword = "1";
            public const string WrongPassword = "999";
            public const string WrongUsername = "abcxyz";
            public const string ErrorMessage = "Tên và mật khẩu không chính xác";
        }

        public static class Client
        {
            public const string LoginUrl = "http://localhost:6688/account/login";
            public const string ValidUsername = "han";
            public const string ValidPassword = "1";
            public const string ErrorMessage = "Tên và mật khẩu không chính xác";
        }
    }
}
