using Canteen_PosIventory_system.Models;

namespace Canteen_PosIventory_system.Security
{
    /// <summary>
    /// Holds the user who is currently logged in so every form can check permissions.
    /// </summary>
    public static class Session
    {
        public static User CurrentUser { get; private set; }

        public static bool IsLoggedIn
        {
            get { return CurrentUser != null; }
        }

        public static void Start(User user)
        {
            CurrentUser = user;
        }

        public static void End()
        {
            CurrentUser = null;
        }
    }
}