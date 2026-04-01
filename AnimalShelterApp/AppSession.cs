namespace AnimalShelterApp
{
    public static class AppSession
    {
        public static Users CurrentUser { get; set; }

        public static bool IsAdmin
        {
            get
            {
                if (CurrentUser == null || CurrentUser.Roles == null)
                    return false;
                return CurrentUser.Roles.RoleName == "Администратор";
            }
        }

        public static bool IsEmployee
        {
            get
            {
                if (CurrentUser == null || CurrentUser.Roles == null)
                    return false;
                return CurrentUser.Roles.RoleName == "Сотрудник";
            }
        }

        public static bool IsVolunteer
        {
            get
            {
                if (CurrentUser == null || CurrentUser.Roles == null)
                    return false;
                return CurrentUser.Roles.RoleName == "Волонтёр";
            }
        }
    }
}