-- Get Sale Details

CREATE PROCEDURE GetSaleDetails
	@SaleId INT,
	@ShopId INT

AS
BEGIN 
	SELECT
	si.ProductId,
	p.Name,
	si.Quantity,
	si.PriceAtTime
	FROM SalesItems si
	JOIN Products p ON p.Id = si.ProductId
	WHERE si.SaleId = @SaleId
	AND si.ShopId = @ShopId
END

EXEC GetSaleDetails @SaleId = 3, @ShopId = 1

