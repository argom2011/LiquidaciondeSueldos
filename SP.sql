CREATE OR ALTER PROCEDURE SP_GenerarLiquidacion
    @EmpleadoId INT,
    @Periodo VARCHAR(6)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRAN;


        DECLARE @TotalHaberes DECIMAL(18,2) = 0;
        DECLARE @TotalDescuentos DECIMAL(18,2) = 0;
        DECLARE @LiquidacionId INT;

        INSERT INTO Liquidaciones
        (EmpleadoId, Periodo, FechaLiquidacion, TotalHaberes, TotalDescuentos, NetoCobrar, Estado)
        VALUES (@EmpleadoId, @Periodo, GETDATE(), 0, 0, 0, 'GENERADA');

        SET @LiquidacionId = SCOPE_IDENTITY();

        DECLARE reglas CURSOR FOR
        SELECT r.ConceptoId, r.Formula, c.Codigo, c.Descripcion, c.Tipo
        FROM ReglasCalculo r
        JOIN ConceptosHaberes c ON c.ConceptoId = r.ConceptoId
        ORDER BY r.Prioridad;

        DECLARE 
            @ConceptoId INT, 
            @Formula VARCHAR(500),
            @Codigo VARCHAR(10), 
            @Desc VARCHAR(100), 
            @Tipo CHAR(1),
            @Cantidad DECIMAL(10,2), 
            @Importe DECIMAL(18,2);

        OPEN reglas;
        FETCH NEXT FROM reglas INTO @ConceptoId,@Formula,@Codigo,@Desc,@Tipo;

        WHILE @@FETCH_STATUS = 0
        BEGIN
            SELECT 
                @Cantidad = ISNULL(SUM(n.Cantidad),1),
                @Importe  = ISNULL(SUM(n.Importe),0)
            FROM Novedades n
            WHERE n.EmpleadoId = @EmpleadoId
              AND n.Periodo = @Periodo
              AND n.Tipo LIKE @Codigo + '%';

            --IF @Importe <> 0
            --BEGIN
                INSERT INTO LiquidacionDetalle
                (LiquidacionId, ConceptoId, Codigo, Descripcion, Tipo, Cantidad, Importe)
                VALUES (@LiquidacionId, @ConceptoId, @Codigo, @Desc, @Tipo, @Cantidad, @Importe);

                IF @Tipo = 'H'
                    SET @TotalHaberes += @Importe;
                ELSE
                    SET @TotalDescuentos += @Importe;
            --END

            FETCH NEXT FROM reglas INTO @ConceptoId,@Formula,@Codigo,@Desc,@Tipo;
        END

        CLOSE reglas;
        DEALLOCATE reglas;

        UPDATE Liquidaciones
        SET TotalHaberes = @TotalHaberes,
            TotalDescuentos = @TotalDescuentos,
            NetoCobrar = @TotalHaberes - @TotalDescuentos
        WHERE LiquidacionId = @LiquidacionId;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK;

        DECLARE @Msg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@Msg,16,1);
    END CATCH
END
