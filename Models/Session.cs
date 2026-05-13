using System;


// Models/Session.cs
// Global session holder – set after successful login

using Antique_Collection_System.Models;

namespace Antique_Collection_System
{
    /// <summary>Holds the currently logged-in user for the application lifetime.</summary>
    public static class Session
    {
        public static User? CurrentUser { get; private set; }
        public static bool IsLoggedIn => CurrentUser != null;
        public static bool IsAdmin => CurrentUser?.IsAdmin ?? false;

        public static void Login(User user) => CurrentUser = user;
        public static void Logout() => CurrentUser = null;
    }
}