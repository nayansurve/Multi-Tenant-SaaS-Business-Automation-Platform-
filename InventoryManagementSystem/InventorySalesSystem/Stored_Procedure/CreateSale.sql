-- Create Sale Stored Procedure

CREATE PROCEDURE CreateSale
	@ShopId INT,
	@Items NVARCHAR(MAX)
AS
BEGIN
	BEGIN TRANSACTION;
	 
	 BEGIN TRY
		DECLARE @TotalAmount DECIMAL(18,2) = 0;
		DECLARE @Temp TABLE(ProductId INT , Quantity INT);

		INSERT INTO @Temp (ProductId, Quantity)
		SELECT ProductId, Quantity
		FROM OPENJSON(@Items)
		WITH (
		    ProductId INT '$.ProductId',
			Quantity INT '$.Quantity'
			);

		--VALIDATION
		IF EXISTS(
			SELECT 1
			 FROM @Temp t
			 JOIN Products p ON p.Id = t.ProductId
			 WHERE p.StockQuantity < t.Quantity
			  OR p.ShopId <> @ShopId
		)
		BEGIN
			RAISERROR('Invalid product or insufficient stock',16,1);
			ROLLBACK;
			RETURN;
		END

		--Total
		SELECT @TotalAmount = SUM(p.SellingPrice * t.Quantity)
		FROM @Temp t
		JOIN Products p ON p.Id = t.ProductId;

		--Insert Sale
		INSERT INTO Sales (TotalAmount, ShopId , CreatedAt)
		VALUES (@TotalAmount , @ShopId , GETUTCDATE());

		DECLARE @SalesId INT = SCOPE_IDENTITY();

		--Insert Items
		INSERT INTO SalesItems (SaleId , ProductId , Quantity , PriceAtTime , ShopId)
		SELECT @SalesId , p.Id , t.Quantity , p.SellingPrice , @ShopId
		FROM @Temp t
		JOIN Products p ON p.Id = t.ProductId;

		--Stock Update
		UPDATE p
		SET StockQuantity = StockQuantity - t.Quantity
		FROM Products p
		JOIN @Temp t ON p.Id = t.ProductId;

		COMMIT;

	END TRY
	BEGIN CATCH
		ROLLBACK;
		THROW;
	END CATCH
END


-- Manullay checking 
EXEC CreateSale @ShopId = 1 , @Items = '[{"ProductId" : 1,"Quantity":5}]'

DROP PROCEDURE CreateSale