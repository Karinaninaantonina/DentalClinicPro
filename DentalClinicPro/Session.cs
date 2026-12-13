namespace DentalClinicPro
{
    /// <summary>
    /// Дані користувача, який увійшов у програму.
    /// </summary>
    public static class Session
    {
        public const string RoleAdmin = "Адміністратор";
        public const string RoleDentist = "Стоматолог";

        public static int UserId { get; set; }
        public static string FullName { get; set; }
        public static string Role { get; set; }

        public static bool IsAdmin
        {
            get { return Role == RoleAdmin; }
        }

        public static bool IsDentist
        {
            get { return Role == RoleDentist; }
        }

        public static void Clear()
        {
            UserId = 0;
            FullName = "";
            Role = "";
        }
    }
}
