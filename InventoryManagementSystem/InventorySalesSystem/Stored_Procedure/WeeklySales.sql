--Get Weekly Sales

CREATE PROCEDURE GetWeeklySales
	@ShopId INT
AS
BEGIN
	SELECT
		DATEPART(YEAR , CreatedAt) AS Year,
		DATEPART(WEEK , CreatedAt) AS Week,
		SUM(TotalAmount) AS Total
	FROM Sales
	WHERE ShopId = @ShopId
	GROUP BY
		DATEPART(YEAR , CreatedAt),
		DATEPART(WEEK , CreatedAt)
	ORDER BY Year , Week
END