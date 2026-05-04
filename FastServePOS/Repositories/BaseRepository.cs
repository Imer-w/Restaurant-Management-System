using System;
using System.Data;
using System.Data.SQLite;
using FastServePOS.Helpers;

namespace FastServePOS.Repositories
{
    public abstract class BaseRepository
    {
        protected SQLiteConnection CreateConnection()
        {
            return ConnectionHelper.CreateConnection();
        }

        protected static object DbNullIfEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        protected static bool ReadBool(IDataRecord record, string fieldName)
        {
            var value = record[fieldName];
            return value != DBNull.Value && Convert.ToBoolean(value);
        }

        protected static int ReadInt(IDataRecord record, string fieldName)
        {
            return record[fieldName] == DBNull.Value ? 0 : Convert.ToInt32(record[fieldName]);
        }

        protected static decimal ReadDecimal(IDataRecord record, string fieldName)
        {
            return record[fieldName] == DBNull.Value ? 0M : Convert.ToDecimal(record[fieldName]);
        }

        protected static string ReadString(IDataRecord record, string fieldName)
        {
            return record[fieldName] == DBNull.Value ? string.Empty : Convert.ToString(record[fieldName]);
        }
    }
}
