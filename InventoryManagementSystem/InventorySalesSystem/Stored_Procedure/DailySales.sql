--   Get Daily Sales 

CREATE PROCEDURE GetDailySales
	@ShopId INT
AS
BEGIN	
	SELECT
		CAST(CreatedAt AS DATE) AS Date,
		SUM(TotalAmount) AS Total
	FROM Sales
	WHERE ShopId = @ShopId
	GROUP BY CAST(CreatedAt AS DATE)
	ORDER BY Date
END