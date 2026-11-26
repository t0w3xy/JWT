-- Новая таблица для бизнес-операции «резервирование товара».
-- Выполнить ПОСЛЕ 01_ShopDB.sql.
USE ShopDB;
GO

CREATE TABLE ProductReservations (
    ReservationId INT PRIMARY KEY IDENTITY(1,1),
    ProductId INT NOT NULL,
    UserId INT NOT NULL,
    Quantity INT NOT NULL,
    ReservedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    ReleasedAt DATETIME2 NULL,            -- NULL = резерв активен
    CONSTRAINT FK_Reservations_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId),
    CONSTRAINT FK_Reservations_Users FOREIGN KEY (UserId) REFERENCES Users(UserId),
    CONSTRAINT CHK_Reservation_Quantity_Positive CHECK (Quantity > 0)
);
GO

CREATE INDEX IX_Reservations_Product_Active
    ON ProductReservations(ProductId) WHERE ReleasedAt IS NULL;
GO
