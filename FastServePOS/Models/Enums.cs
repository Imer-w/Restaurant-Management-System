namespace FastServePOS.Models
{
    public enum UserRole
    {
        Admin = 1,
        Manager = 2,
        Waiter = 3,
        Cashier = 4,
        Kitchen = 5
    }

    public enum TableStatus
    {
        Free = 1,
        Busy = 2,
        Reserved = 3,
        WaitingBill = 4
    }

    public enum OrderStatus
    {
        Open = 1,
        Held = 2,
        SentToKitchen = 3,
        Ready = 4,
        Served = 5,
        Closed = 6,
        Cancelled = 7
    }

    public enum KitchenStatus
    {
        New = 1,
        Cooking = 2,
        Ready = 3,
        Served = 4
    }

    public enum PaymentMethod
    {
        Cash = 1,
        Card = 2,
        Mixed = 3
    }
}
