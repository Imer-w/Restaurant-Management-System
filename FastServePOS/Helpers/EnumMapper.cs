using FastServePOS.Models;

namespace FastServePOS.Helpers
{
    public static class EnumMapper
    {
        public static string ToDatabaseValue(UserRole role)
        {
            return role.ToString();
        }

        public static string ToDatabaseValue(TableStatus status)
        {
            return status.ToString();
        }

        public static string ToDatabaseValue(OrderStatus status)
        {
            return status.ToString();
        }

        public static string ToDatabaseValue(KitchenStatus status)
        {
            return status.ToString();
        }

        public static string ToDatabaseValue(PaymentMethod method)
        {
            return method.ToString();
        }
    }
}
