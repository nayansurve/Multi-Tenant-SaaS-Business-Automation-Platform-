--Get Quarterly Sales

CREATE PROCEDURE GetQuarterlySales
	@ShopId INT
AS
BEGIN
	SELECT
		DATEPART(YEAR , CreatedAt) AS Year,
		DATEPART(QUARTER , CreatedAt) AS Quarter,
		SUM(TotalAmount) AS Total
	FROM Sales
	WHERE ShopId = @ShopId
	GROUP BY
		DATEPART(YEAR , CreatedAt),
		DATEPART(QUARTER , CreatedAt)
	ORDER BY Year , Quarter
END