using System;

namespace FastServePOS.Helpers
{
    public static class AppLogger
    {
        public static void Log(string actionName, string details)
        {
            try
            {
                using (var connection = ConnectionHelper.CreateConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "INSERT INTO Logs(UserId, ActionName, Details, LoggedAt) VALUES(@UserId, @ActionName, @Details, datetime('now'))";
                    command.Parameters.AddWithValue("@UserId", (object)(AppSession.Current != null ? AppSession.Current.UserId : 1));
                    command.Parameters.AddWithValue("@ActionName", actionName);
                    command.Parameters.AddWithValue("@Details", details);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch
            {
            }
        }
    }
}
