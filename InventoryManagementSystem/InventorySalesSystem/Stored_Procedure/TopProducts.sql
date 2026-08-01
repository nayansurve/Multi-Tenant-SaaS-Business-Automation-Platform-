-- Top Products

CREATE PROCEDURE GetTopProducts
	@ShopId INT
AS
BEGIN
	SELECT
		p.Name,
		SUM(si.Quantity) AS TotalSold
		FROM SalesItems si
		JOIN Products p ON p.Id = si.ProductId
		WHERE si.ShopId = @ShopId
		GROUP BY p.Name
		ORDER BY TotalSold DESC
END