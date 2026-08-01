-- Category Performance

CREATE PROCEDURE GetCategoryPerformance
	@ShopId INT
AS
BEGIN
	SELECT 
		c.Name,
		SUM(si.Quantity * si.PriceAtTime) AS TotalRevenue
	FROM SalesItems si
	JOIN Products p ON p.Id = si.ProductId
	JOIN Categories c ON c.Id = p.CategoryId
	WHERE si.ShopId = @ShopId
	GROUP BY c.Name
END