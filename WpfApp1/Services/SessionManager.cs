using WpfApp1.Models;

namespace WpfApp1.Services
{
    class SessionManager
    {
        public User? CurrentUser { get; private set; }
        public bool IsLoggedIn => CurrentUser is not null;

        public void SetUser(User user) => CurrentUser = user;
        public void ClearUser() => CurrentUser = null;
    }
}