-- Get Sales History

CREATE PROCEDURE GetSalesbyShop
	@ShopId INT
AS
BEGIN
	SELECT * 
	FROM Sales
	WHERE ShopId = @ShopId
	ORDER BY CreatedAt DESC
END