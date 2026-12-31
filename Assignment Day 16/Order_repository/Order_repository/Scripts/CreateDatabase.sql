
CREATE DATABASE OrderManagementDB;
GO

USE OrderManagementDB;
GO

-- Products table
CREATE TABLE Products
(
    ProductID INT PRIMARY KEY IDENTITY(1,1),
    ProductName VARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL
);
GO

-- Orders table
CREATE TABLE Orders
(
    OrderID INT PRIMARY KEY IDENTITY(1,1),
    CustomerName VARCHAR(100) NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL,
    TotalAmount DECIMAL(10,2) NOT NULL,
    OrderDate DATETIME2 DEFAULT GETDATE(),

    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);
GO

-- Insert sample products
INSERT INTO Products (ProductName, Price, Stock)
VALUES
('Laptop', 55000, 10),
('Mouse', 500, 20),
('Keyboard', 1200, 15),
('Monitor', 12000, 5);
GO

-- View order summary
CREATE VIEW vw_OrderSummary
AS
SELECT
    o.OrderID,
    o.CustomerName,
    p.ProductName,
    o.Quantity,
    o.TotalAmount,
    o.OrderDate
FROM Orders o
INNER JOIN Products p
ON o.ProductID = p.ProductID;
GO


USE OrderManagementDB;
GO

CREATE PROCEDURE usp_PlaceOrder
    @CustomerName VARCHAR(100),
    @ProductID INT,
    @Quantity INT,
    @OrderID INT OUTPUT,
    @Message VARCHAR(200) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Price DECIMAL(10,2);
        DECLARE @Stock INT;

        SELECT
            @Price = Price,
            @Stock = Stock
        FROM Products WITH (UPDLOCK, HOLDLOCK)
        WHERE ProductID = @ProductID;

        IF @Stock IS NULL
        BEGIN
            THROW 50001, 'Product not found.', 1;
        END;

        IF @Quantity <= 0
        BEGIN
            THROW 50002, 'Invalid quantity.', 1;
        END;

        IF @Stock < @Quantity
        BEGIN
            THROW 50003, 'Insufficient stock.', 1;
        END;

        INSERT INTO Orders
        (
            CustomerName,
            ProductID,
            Quantity,
            TotalAmount
        )
        VALUES
        (
            @CustomerName,
            @ProductID,
            @Quantity,
            @Price * @Quantity
        );

        SET @OrderID = SCOPE_IDENTITY();

        UPDATE Products
        SET Stock = Stock - @Quantity
        WHERE ProductID = @ProductID;

        SET @Message = 'Order placed successfully.';

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;
GO
