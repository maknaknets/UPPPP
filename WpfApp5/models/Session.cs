using System;

namespace WpfApp5.models
{
    public static class Session
    {
        public static DateTime LoginTime { get; set; }

        public static void StartSession(Users user)
        {
            Core.CurrentUser = user;
            LoginTime = DateTime.Now;
        }

        public static void Clear()
        {
            Core.CurrentUser = null;
        }
    }
}