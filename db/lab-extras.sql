-- AwInventory 舊版用的自訂預存程序
-- 在已建立 AdventureWorks 的 SQL Server 上執行一次即可（可重複執行）
USE [AdventureWorks]
GO

-- 庫存調整：直接用新的數量覆寫，沒有交易，也沒有併行檢查
CREATE OR ALTER PROCEDURE [dbo].[uspLabAdjustInventory]
    @ProductID int,
    @LocationID smallint,
    @NewQuantity smallint
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [Production].[ProductInventory]
    SET [Quantity] = @NewQuantity,
        [ModifiedDate] = GETDATE()
    WHERE [ProductID] = @ProductID AND [LocationID] = @LocationID;
END
GO
