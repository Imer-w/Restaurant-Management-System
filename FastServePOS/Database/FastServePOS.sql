PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Roles
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS Users
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL UNIQUE,
    Password TEXT NOT NULL,
    Role TEXT NOT NULL,
    RoleId INTEGER NOT NULL,
    RFID TEXT NULL,
    PIN TEXT NOT NULL,
    FOREIGN KEY(RoleId) REFERENCES Roles(Id)
);

CREATE TABLE IF NOT EXISTS Employees
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL UNIQUE,
    Name TEXT NOT NULL,
    RoleId INTEGER NOT NULL,
    Salary REAL NOT NULL DEFAULT 0,
    Shift TEXT NULL,
    IsActive INTEGER NOT NULL DEFAULT 1,
    FOREIGN KEY(UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    FOREIGN KEY(RoleId) REFERENCES Roles(Id)
);

CREATE TABLE IF NOT EXISTS Halls
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE,
    IsActive INTEGER NOT NULL DEFAULT 1
);

CREATE TABLE IF NOT EXISTS RestaurantTables
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    HallId INTEGER NULL,
    Name TEXT NOT NULL,
    Status TEXT NOT NULL DEFAULT 'Free',
    Capacity INTEGER NOT NULL DEFAULT 4,
    IsActive INTEGER NOT NULL DEFAULT 1,
    FOREIGN KEY(HallId) REFERENCES Halls(Id)
);

CREATE TABLE IF NOT EXISTS Categories
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE,
    IsActive INTEGER NOT NULL DEFAULT 1
);

CREATE TABLE IF NOT EXISTS Products
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    Price REAL NOT NULL,
    VAT REAL NOT NULL DEFAULT 18,
    CategoryId INTEGER NOT NULL,
    Barcode TEXT NULL,
    SendToKitchen INTEGER NOT NULL DEFAULT 1,
    IsActive INTEGER NOT NULL DEFAULT 1,
    FOREIGN KEY(CategoryId) REFERENCES Categories(Id)
);

CREATE TABLE IF NOT EXISTS Orders
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    TableId INTEGER NOT NULL,
    WaiterEmployeeId INTEGER NULL,
    OrderDate TEXT NOT NULL DEFAULT (datetime('now')),
    Total REAL NOT NULL DEFAULT 0,
    Status TEXT NOT NULL DEFAULT 'Open',
    DiscountAmount REAL NOT NULL DEFAULT 0,
    Notes TEXT NULL,
    Subtotal REAL NOT NULL DEFAULT 0,
    VATAmount REAL NOT NULL DEFAULT 0,
    ClosedAt TEXT NULL,
    FOREIGN KEY(TableId) REFERENCES RestaurantTables(Id),
    FOREIGN KEY(WaiterEmployeeId) REFERENCES Employees(Id)
);

CREATE TABLE IF NOT EXISTS OrderItems
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderId INTEGER NOT NULL,
    ProductId INTEGER NOT NULL,
    Quantity REAL NOT NULL,
    Comment TEXT NULL,
    UnitPrice REAL NOT NULL DEFAULT 0,
    VatPercent REAL NOT NULL DEFAULT 0,
    DiscountAmount REAL NOT NULL DEFAULT 0,
    KitchenStatus TEXT NOT NULL DEFAULT 'New',
    SendToKitchen INTEGER NOT NULL DEFAULT 1,
    FOREIGN KEY(OrderId) REFERENCES Orders(Id) ON DELETE CASCADE,
    FOREIGN KEY(ProductId) REFERENCES Products(Id)
);

CREATE TABLE IF NOT EXISTS Payments
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderId INTEGER NOT NULL,
    Amount REAL NOT NULL,
    Method TEXT NOT NULL,
    Date TEXT NOT NULL DEFAULT (datetime('now')),
    CashierEmployeeId INTEGER NULL,
    FOREIGN KEY(OrderId) REFERENCES Orders(Id),
    FOREIGN KEY(CashierEmployeeId) REFERENCES Employees(Id)
);

CREATE TABLE IF NOT EXISTS Settings
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Key TEXT NOT NULL UNIQUE,
    Value TEXT NULL
);

CREATE TABLE IF NOT EXISTS Receipts
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderId INTEGER NOT NULL,
    ReceiptNo TEXT NOT NULL UNIQUE,
    PrintedAt TEXT NOT NULL DEFAULT (datetime('now')),
    TotalAmount REAL NOT NULL DEFAULT 0,
    FOREIGN KEY(OrderId) REFERENCES Orders(Id)
);

CREATE TABLE IF NOT EXISTS Logs
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NULL,
    ActionName TEXT NOT NULL,
    Details TEXT NULL,
    LoggedAt TEXT NOT NULL DEFAULT (datetime('now'))
);

CREATE INDEX IF NOT EXISTS IX_Users_Username ON Users(Username);
CREATE INDEX IF NOT EXISTS IX_Orders_Status ON Orders(Status, OrderDate);
CREATE INDEX IF NOT EXISTS IX_OrderItems_OrderId ON OrderItems(OrderId);
CREATE INDEX IF NOT EXISTS IX_Products_CategoryId ON Products(CategoryId);
CREATE INDEX IF NOT EXISTS IX_RestaurantTables_HallId ON RestaurantTables(HallId, Status);

INSERT OR IGNORE INTO Roles(Id, Name) VALUES
(1, 'Admin'),
(2, 'Manager'),
(3, 'Waiter'),
(4, 'Cashier'),
(5, 'Kitchen');

INSERT OR IGNORE INTO Users(Id, Username, Password, Role, RoleId, RFID, PIN) VALUES
(1, 'admin', 'JAvlGPq9JyTdtvBO6x2llnRI1+gxwIyPqCKAn3THIKk=', 'Admin', 1, 'RFID-001', 'D/4avRoIIVNTwjPW4AlhPpXuxCU4Mqdhryj/N6xaFQw='),
(2, 'manager', 'hmSFeWz6jXwM9xEWQCBbgwdkM1R1d1EdgfgDCumezqU=', 'Manager', 2, 'RFID-002', '7e4p+IJUO5VmILJtDuDn6VA5mxxCIvXeBeBkJbTJlek='),
(3, 'waiter1', 'GjA+h1mWMuShnTYDyjamdi3qMw3MuAF3ltajufghVKw=', 'Waiter', 3, 'RFID-003', 'MYruP+2MnQQNNaf8H6d2+zEwODOqLeiFNU3fPUTY+2k='),
(4, 'cashier', 'tMlAA8Viuw2JU17Kd/ByhP5WD9SKfMHtmfClYmPWFro=', 'Cashier', 4, 'RFID-004', 'efBvj94zNGFznyIAkKI8sqefbXFL7hANDktK8kkpRhk='),
(5, 'kitchen', '5c+djjiEuyqJk3K5/Lh69vzZs6rS/wfiwHa0px/61nw=', 'Kitchen', 5, 'RFID-005', 'wfMw0K/zHByHQD8eQ0e8whr/fBeZCHI1NfKzFyNwJSU=');

INSERT OR IGNORE INTO Employees(Id, UserId, Name, RoleId, Salary, Shift, IsActive) VALUES
(1, 1, 'System Administrator', 1, 1200.00, 'Full Day', 1),
(2, 2, 'Floor Manager', 2, 1000.00, 'Morning', 1),
(3, 3, 'John Waiter', 3, 700.00, 'Evening', 1),
(4, 4, 'Cash Desk Operator', 4, 750.00, 'Full Day', 1),
(5, 5, 'Kitchen Chief', 5, 900.00, 'Morning', 1);

INSERT OR IGNORE INTO Halls(Id, Name, IsActive) VALUES
(1, 'Main Hall', 1),
(2, 'Terrace', 1),
(3, 'VIP Room', 1);

INSERT OR IGNORE INTO RestaurantTables(Id, HallId, Name, Status, Capacity, IsActive) VALUES
(1, 1, 'T1', 'Free', 4, 1),
(2, 1, 'T2', 'Busy', 4, 1),
(3, 1, 'T3', 'Reserved', 6, 1),
(4, 2, 'T4', 'Free', 4, 1),
(5, 2, 'T5', 'WaitingBill', 4, 1),
(6, 3, 'VIP1', 'Free', 8, 1);

INSERT OR IGNORE INTO Categories(Id, Name, IsActive) VALUES
(1, 'Food', 1),
(2, 'Drinks', 1),
(3, 'Desserts', 1),
(4, 'Extras', 1);

INSERT OR IGNORE INTO Products(Id, Name, Price, VAT, CategoryId, Barcode, SendToKitchen, IsActive) VALUES
(1, 'Cheeseburger', 5.50, 18, 1, '100001', 1, 1),
(2, 'Chicken Salad', 4.80, 18, 1, '100002', 1, 1),
(3, 'Mineral Water', 1.50, 18, 2, '200001', 0, 1),
(4, 'Cola', 2.00, 18, 2, '200002', 0, 1),
(5, 'Chocolate Cake', 3.20, 18, 3, '300001', 1, 1),
(6, 'Extra Sauce', 0.60, 18, 4, '400001', 1, 1);

INSERT OR IGNORE INTO Settings(Key, Value) VALUES
('CompanyName', 'FastServe POS Demo Restaurant'),
('Address', 'City Center, Tirane'),
('Phone', '+355 69 000 0000'),
('TaxNumber', 'TAX-445566'),
('Currency', 'EUR'),
('PrinterName', ''),
('BackupFolder', ''),
('LanguageCode', 'en-US');

INSERT OR IGNORE INTO Orders(Id, TableId, WaiterEmployeeId, OrderDate, Total, Status, DiscountAmount, Notes, Subtotal, VATAmount) VALUES
(1, 2, 3, datetime('now', '-15 minutes'), 8.85, 'SentToKitchen', 0, 'Lunch service', 7.50, 1.35);

INSERT OR IGNORE INTO OrderItems(Id, OrderId, ProductId, Quantity, Comment, UnitPrice, VatPercent, DiscountAmount, KitchenStatus, SendToKitchen) VALUES
(1, 1, 1, 1, 'extra sauce', 5.50, 18, 0, 'Cooking', 1),
(2, 1, 3, 1, '', 1.50, 18, 0, 'Ready', 0);
