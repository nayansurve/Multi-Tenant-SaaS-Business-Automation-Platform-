-- Get Monthly Sales

CREATE PROCEDURE GetMonthlySales
	@ShopId INT
AS
BEGIN
	SELECT
		DATEPART(YEAR , CreatedAt) AS Year,
		DATEPART(MONTH , CreatedAt) AS Month,
		SUM(TotalAmount) AS Total
	FROM Sales
	WHERE ShopId = @ShopId
	GROUP BY
		DATEPART(YEAR , CreatedAt),
		DATEPART(MONTH , CreatedAt)
	ORDER BY Year , Month
END