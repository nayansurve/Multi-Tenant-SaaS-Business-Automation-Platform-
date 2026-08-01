-- Low Stock

CREATE PROCEDURE GetLowStockProducts
	@ShopId INT
AS
BEGIN
	SELECT *
	FROM Products
	WHERE StockQuantity < 5
	AND ShopId = @ShopId
END

