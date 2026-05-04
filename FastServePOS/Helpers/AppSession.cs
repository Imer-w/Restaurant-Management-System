using FastServePOS.Models;

namespace FastServePOS.Helpers
{
    public static class AppSession
    {
        public static UserSession Current { get; set; }
    }
}
