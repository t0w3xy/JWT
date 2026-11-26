-- Тестовые данные (необязательно).
USE ShopDB;
GO

INSERT INTO Roles (RoleName, Description) VALUES
 (N'Admin', N'Администратор'),
 (N'Customer', N'Покупатель');

INSERT INTO Users (Username, PasswordHash, Email, FirstName, LastName, RoleId) VALUES
 (N'admin', N'seed', N'admin@shop.local', N'Админ', N'Админов', 1),
 (N'ivan',  N'seed', N'ivan@shop.local',  N'Иван',  N'Петров',  2);

INSERT INTO Categories (CategoryName, Description) VALUES (N'Электроника', N'Техника и гаджеты');
INSERT INTO Categories (CategoryName, ParentCategoryId) VALUES (N'Смартфоны', 1);

INSERT INTO Products (ProductName, Description, Price, StockQuantity, CategoryId) VALUES
 (N'Смартфон X1',  N'6.1", 128 ГБ', 29990.00, 5, 2),
 (N'Наушники Pro', N'Беспроводные', 4990.00, 10, 1),
 (N'Чехол',        N'Силикон',       490.00,  0, 2);
GO
