using System;
using System.Collections.Generic;
using FastServePOS.Models;

namespace FastServePOS.Repositories
{
    public sealed class OrderRepository : BaseRepository
    {
        public Order GetOpenOrderByTable(int tableId)
        {
            Order order = null;

            using (var connection = CreateConnection())
            {
                connection.Open();
                using (var orderCommand = connection.CreateCommand())
                {
                    orderCommand.CommandText = @"
SELECT o.Id AS OrderId,
       o.TableId,
       t.Name AS TableName,
       IFNULL(o.WaiterEmployeeId, 0) AS WaiterEmployeeId,
       IFNULL(e.Name, 'Unknown') AS WaiterName,
       o.OrderDate AS OpenedAt,
       o.ClosedAt,
       o.Status,
       IFNULL(o.DiscountAmount, 0) AS DiscountAmount,
       IFNULL(o.Notes, '') AS Notes,
       IFNULL(o.Subtotal, 0) AS Subtotal,
       IFNULL(o.VATAmount, 0) AS VatAmount,
       IFNULL(o.Total, 0) AS TotalAmount
FROM Orders o
INNER JOIN RestaurantTables t ON t.Id = o.TableId
LEFT JOIN Employees e ON e.Id = o.WaiterEmployeeId
WHERE o.TableId = @TableId AND o.Status IN ('Open', 'Held', 'SentToKitchen', 'Ready')
ORDER BY o.Id DESC
LIMIT 1;";
                    orderCommand.Parameters.AddWithValue("@TableId", tableId);
                    using (var reader = orderCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            order = new Order
                            {
                                OrderId = ReadInt(reader, "OrderId"),
                                TableId = ReadInt(reader, "TableId"),
                                TableName = ReadString(reader, "TableName"),
                                WaiterEmployeeId = ReadInt(reader, "WaiterEmployeeId"),
                                WaiterName = ReadString(reader, "WaiterName"),
                                OpenedAt = Convert.ToDateTime(reader["OpenedAt"]),
                                ClosedAt = reader["ClosedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["ClosedAt"]),
                                Status = (OrderStatus)Enum.Parse(typeof(OrderStatus), ReadString(reader, "Status")),
                                DiscountAmount = ReadDecimal(reader, "DiscountAmount"),
                                Notes = ReadString(reader, "Notes"),
                                Subtotal = ReadDecimal(reader, "Subtotal"),
                                VatAmount = ReadDecimal(reader, "VatAmount"),
                                TotalAmount = ReadDecimal(reader, "TotalAmount")
                            };
                        }
                    }
                }

                if (order != null)
                {
                    using (var itemCommand = connection.CreateCommand())
                    {
                        itemCommand.CommandText = @"
SELECT oi.Id AS OrderItemId,
       oi.OrderId,
       oi.ProductId,
       p.Name AS ProductName,
       oi.Quantity,
       IFNULL(oi.UnitPrice, p.Price) AS UnitPrice,
       IFNULL(oi.VatPercent, p.VAT) AS VatPercent,
       IFNULL(oi.DiscountAmount, 0) AS DiscountAmount,
       IFNULL(oi.Comment, '') AS ItemNote,
       IFNULL(oi.KitchenStatus, 'New') AS KitchenStatusName,
       IFNULL(oi.SendToKitchen, p.SendToKitchen) AS SendToKitchen
FROM OrderItems oi
INNER JOIN Products p ON p.Id = oi.ProductId
WHERE oi.OrderId = @OrderId
ORDER BY oi.Id;";
                        itemCommand.Parameters.AddWithValue("@OrderId", order.OrderId);
                        using (var reader = itemCommand.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                order.Items.Add(new OrderItem
                                {
                                    OrderItemId = ReadInt(reader, "OrderItemId"),
                                    OrderId = ReadInt(reader, "OrderId"),
                                    ProductId = ReadInt(reader, "ProductId"),
                                    ProductName = ReadString(reader, "ProductName"),
                                    Quantity = ReadDecimal(reader, "Quantity"),
                                    UnitPrice = ReadDecimal(reader, "UnitPrice"),
                                    VatPercent = ReadDecimal(reader, "VatPercent"),
                                    DiscountAmount = ReadDecimal(reader, "DiscountAmount"),
                                    ItemNote = ReadString(reader, "ItemNote"),
                                    KitchenStatus = (KitchenStatus)Enum.Parse(typeof(KitchenStatus), ReadString(reader, "KitchenStatusName")),
                                    SendToKitchen = ReadBool(reader, "SendToKitchen")
                                });
                            }
                        }
                    }
                }
            }

            return order;
        }

        public void SaveOrder(Order order)
        {
            using (var connection = CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    if (order.OrderId == 0)
                    {
                        using (var insertCommand = connection.CreateCommand())
                        {
                            insertCommand.Transaction = transaction;
                            insertCommand.CommandText = @"
INSERT INTO Orders(TableId, WaiterEmployeeId, OrderDate, Total, Status, DiscountAmount, Notes, Subtotal, VATAmount)
VALUES(@TableId, @WaiterEmployeeId, datetime('now'), @Total, @Status, @DiscountAmount, @Notes, @Subtotal, @VatAmount);
SELECT last_insert_rowid();";
                            FillOrderHeader(insertCommand, order);
                            order.OrderId = Convert.ToInt32((long)insertCommand.ExecuteScalar());
                        }
                    }
                    else
                    {
                        using (var updateCommand = connection.CreateCommand())
                        {
                            updateCommand.Transaction = transaction;
                            updateCommand.CommandText = @"
UPDATE Orders
SET TableId = @TableId,
    WaiterEmployeeId = @WaiterEmployeeId,
    Total = @Total,
    Status = @Status,
    DiscountAmount = @DiscountAmount,
    Notes = @Notes,
    Subtotal = @Subtotal,
    VATAmount = @VatAmount
WHERE Id = @OrderId;";
                            FillOrderHeader(updateCommand, order);
                            updateCommand.Parameters.AddWithValue("@OrderId", order.OrderId);
                            updateCommand.ExecuteNonQuery();
                        }

                        using (var deleteItems = connection.CreateCommand())
                        {
                            deleteItems.Transaction = transaction;
                            deleteItems.CommandText = "DELETE FROM OrderItems WHERE OrderId = @OrderId;";
                            deleteItems.Parameters.AddWithValue("@OrderId", order.OrderId);
                            deleteItems.ExecuteNonQuery();
                        }
                    }

                    foreach (var item in order.Items)
                    {
                        using (var insertItem = connection.CreateCommand())
                        {
                            insertItem.Transaction = transaction;
                            insertItem.CommandText = @"
INSERT INTO OrderItems(OrderId, ProductId, Quantity, Comment, UnitPrice, VatPercent, DiscountAmount, KitchenStatus, SendToKitchen)
VALUES(@OrderId, @ProductId, @Quantity, @Comment, @UnitPrice, @VatPercent, @DiscountAmount, @KitchenStatus, @SendToKitchen);";
                            insertItem.Parameters.AddWithValue("@OrderId", order.OrderId);
                            insertItem.Parameters.AddWithValue("@ProductId", item.ProductId);
                            insertItem.Parameters.AddWithValue("@Quantity", item.Quantity);
                            insertItem.Parameters.AddWithValue("@Comment", DbNullIfEmpty(item.ItemNote));
                            insertItem.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                            insertItem.Parameters.AddWithValue("@VatPercent", item.VatPercent);
                            insertItem.Parameters.AddWithValue("@DiscountAmount", item.DiscountAmount);
                            insertItem.Parameters.AddWithValue("@KitchenStatus", item.KitchenStatus.ToString());
                            insertItem.Parameters.AddWithValue("@SendToKitchen", item.SendToKitchen ? 1 : 0);
                            insertItem.ExecuteNonQuery();
                        }
                    }

                    var tableStatus = order.Status == OrderStatus.Closed || order.Status == OrderStatus.Cancelled
                        ? TableStatus.Free.ToString()
                        : order.Status == OrderStatus.Ready
                            ? TableStatus.WaitingBill.ToString()
                            : TableStatus.Busy.ToString();

                    using (var tableCommand = connection.CreateCommand())
                    {
                        tableCommand.Transaction = transaction;
                        tableCommand.CommandText = "UPDATE RestaurantTables SET Status = @Status WHERE Id = @TableId;";
                        tableCommand.Parameters.AddWithValue("@Status", tableStatus);
                        tableCommand.Parameters.AddWithValue("@TableId", order.TableId);
                        tableCommand.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
            }
        }

        public void CloseOrder(int orderId, Payment payment, string receiptNo)
        {
            using (var connection = CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    int tableId;
                    decimal totalAmount;

                    using (var selectCommand = connection.CreateCommand())
                    {
                        selectCommand.Transaction = transaction;
                        selectCommand.CommandText = "SELECT TableId, Total FROM Orders WHERE Id = @OrderId;";
                        selectCommand.Parameters.AddWithValue("@OrderId", orderId);
                        using (var reader = selectCommand.ExecuteReader())
                        {
                            reader.Read();
                            tableId = Convert.ToInt32(reader["TableId"]);
                            totalAmount = Convert.ToDecimal(reader["Total"]);
                        }
                    }

                    using (var updateCommand = connection.CreateCommand())
                    {
                        updateCommand.Transaction = transaction;
                        updateCommand.CommandText = "UPDATE Orders SET Status = 'Closed', ClosedAt = datetime('now') WHERE Id = @OrderId;";
                        updateCommand.Parameters.AddWithValue("@OrderId", orderId);
                        updateCommand.ExecuteNonQuery();
                    }

                    using (var paymentCommand = connection.CreateCommand())
                    {
                        paymentCommand.Transaction = transaction;
                        paymentCommand.CommandText = @"
INSERT INTO Payments(OrderId, Amount, Method, Date, CashierEmployeeId)
VALUES(@OrderId, @Amount, @Method, datetime('now'), @CashierEmployeeId);";
                        paymentCommand.Parameters.AddWithValue("@OrderId", orderId);
                        paymentCommand.Parameters.AddWithValue("@Amount", payment.Amount);
                        paymentCommand.Parameters.AddWithValue("@Method", payment.PaymentMethod.ToString());
                        paymentCommand.Parameters.AddWithValue("@CashierEmployeeId", payment.CashierEmployeeId);
                        paymentCommand.ExecuteNonQuery();
                    }

                    using (var receiptCommand = connection.CreateCommand())
                    {
                        receiptCommand.Transaction = transaction;
                        receiptCommand.CommandText = @"
INSERT INTO Receipts(OrderId, ReceiptNo, PrintedAt, TotalAmount)
VALUES(@OrderId, @ReceiptNo, datetime('now'), @TotalAmount);";
                        receiptCommand.Parameters.AddWithValue("@OrderId", orderId);
                        receiptCommand.Parameters.AddWithValue("@ReceiptNo", receiptNo);
                        receiptCommand.Parameters.AddWithValue("@TotalAmount", totalAmount);
                        receiptCommand.ExecuteNonQuery();
                    }

                    using (var tableCommand = connection.CreateCommand())
                    {
                        tableCommand.Transaction = transaction;
                        tableCommand.CommandText = "UPDATE RestaurantTables SET Status = 'Free' WHERE Id = @Id;";
                        tableCommand.Parameters.AddWithValue("@Id", tableId);
                        tableCommand.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
            }
        }

        public IList<KitchenOrderTicket> GetKitchenTickets()
        {
            var items = new List<KitchenOrderTicket>();
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
SELECT oi.Id AS OrderItemId,
       oi.OrderId,
       t.Name AS TableName,
       p.Name AS ProductName,
       oi.Quantity,
       IFNULL(e.Name, 'Unknown') AS WaiterName,
       IFNULL(oi.Comment, '') AS ItemNote,
       IFNULL(oi.KitchenStatus, 'New') AS KitchenStatusName,
       o.OrderDate AS OpenedAt
FROM OrderItems oi
INNER JOIN Orders o ON o.Id = oi.OrderId
INNER JOIN RestaurantTables t ON t.Id = o.TableId
INNER JOIN Products p ON p.Id = oi.ProductId
LEFT JOIN Employees e ON e.Id = o.WaiterEmployeeId
WHERE oi.SendToKitchen = 1
  AND oi.KitchenStatus IN ('New', 'Cooking', 'Ready')
  AND o.Status IN ('Open', 'Held', 'SentToKitchen', 'Ready')
ORDER BY o.OrderDate, oi.Id;";
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new KitchenOrderTicket
                        {
                            OrderItemId = ReadInt(reader, "OrderItemId"),
                            OrderId = ReadInt(reader, "OrderId"),
                            TableName = ReadString(reader, "TableName"),
                            ProductName = ReadString(reader, "ProductName"),
                            Quantity = ReadDecimal(reader, "Quantity"),
                            WaiterName = ReadString(reader, "WaiterName"),
                            ItemNote = ReadString(reader, "ItemNote"),
                            KitchenStatus = (KitchenStatus)Enum.Parse(typeof(KitchenStatus), ReadString(reader, "KitchenStatusName")),
                            OpenedAt = Convert.ToDateTime(reader["OpenedAt"])
                        });
                    }
                }
            }

            return items;
        }

        public void UpdateKitchenStatus(int orderItemId, KitchenStatus kitchenStatus)
        {
            using (var connection = CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    int orderId;
                    using (var selectCommand = connection.CreateCommand())
                    {
                        selectCommand.Transaction = transaction;
                        selectCommand.CommandText = "SELECT OrderId FROM OrderItems WHERE Id = @Id;";
                        selectCommand.Parameters.AddWithValue("@Id", orderItemId);
                        orderId = Convert.ToInt32(selectCommand.ExecuteScalar());
                    }

                    using (var updateItem = connection.CreateCommand())
                    {
                        updateItem.Transaction = transaction;
                        updateItem.CommandText = "UPDATE OrderItems SET KitchenStatus = @Status WHERE Id = @Id;";
                        updateItem.Parameters.AddWithValue("@Status", kitchenStatus.ToString());
                        updateItem.Parameters.AddWithValue("@Id", orderItemId);
                        updateItem.ExecuteNonQuery();
                    }

                    var orderStatus = "SentToKitchen";
                    if (kitchenStatus == KitchenStatus.Ready)
                    {
                        orderStatus = "Ready";
                    }
                    else if (kitchenStatus == KitchenStatus.Served)
                    {
                        orderStatus = "Served";
                    }

                    using (var updateOrder = connection.CreateCommand())
                    {
                        updateOrder.Transaction = transaction;
                        updateOrder.CommandText = "UPDATE Orders SET Status = @Status WHERE Id = @Id;";
                        updateOrder.Parameters.AddWithValue("@Status", orderStatus);
                        updateOrder.Parameters.AddWithValue("@Id", orderId);
                        updateOrder.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
            }
        }

        private static void FillOrderHeader(System.Data.SQLite.SQLiteCommand command, Order order)
        {
            command.Parameters.AddWithValue("@TableId", order.TableId);
            command.Parameters.AddWithValue("@WaiterEmployeeId", order.WaiterEmployeeId);
            command.Parameters.AddWithValue("@Total", order.TotalAmount);
            command.Parameters.AddWithValue("@Status", order.Status.ToString());
            command.Parameters.AddWithValue("@DiscountAmount", order.DiscountAmount);
            command.Parameters.AddWithValue("@Notes", (object)order.Notes ?? DBNull.Value);
            command.Parameters.AddWithValue("@Subtotal", order.Subtotal);
            command.Parameters.AddWithValue("@VatAmount", order.VatAmount);
        }
    }
}
