USE AcademicGearDB;
GO
SELECT DB_NAME() AS DatabaseName;
SELECT Id, Username, Role FROM dbo.tblLogin ORDER BY Id;
SELECT Id, SupplierName, ContactPerson, ContactNumber FROM dbo.tblSuppliers ORDER BY Id;
SELECT p.Id, p.ProductCode, p.ProductName, s.SupplierName,
       c.CategoryName, p.UnitOfMeasure, p.CostPrice, p.Price, p.Quantity
FROM dbo.tblProducts p
JOIN dbo.tblCategories c ON c.Id=p.CategoryId
LEFT JOIN dbo.tblSuppliers s ON s.Id=p.SupplierId
ORDER BY p.ProductName;
SELECT TOP (100) CreatedAt, ProductId, MovementType, QuantityChange, Note, PerformedBy
FROM dbo.tblStockMovements ORDER BY Id DESC;
SELECT TOP (100) Id, SaleDate, TotalAmount, PaymentMethod, Status
FROM dbo.tblSales ORDER BY Id DESC;
GO
