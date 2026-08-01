-- Profit Analysis

CREATE PROCEDURE GetProfitAnalysis
	@ShopId INT
AS
BEGIN
	SELECT
		SUM((p.SellingPrice - p.CostPrice) * si.Quantity) AS TotalProfit
	FROM SalesItems si
	JOIN Products p ON p.Id = si.ProductId
	WHERE si.ShopId = @ShopId
END