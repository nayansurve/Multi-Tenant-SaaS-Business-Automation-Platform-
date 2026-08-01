-- Dashboard Summary(Total Revenue + Count)

CREATE PROCEDURE GetDashboardSummary
	@ShopId INT
AS
BEGIN
	SELECT
		COUNT(*) AS TotalSales,
		ISNULL(SUM(TotalAmount),0) AS TotalRevenue
		FROM Sales
		WHERE ShopId = @ShopId
END