--================================================================================================================
-- NOMBRE         : spEliminar
-- AUTOR          : Alvaro
-- FECHA CREACION : 13/05/2026
-- DESCRIPCION    : Procedimiento para eliminar registros de examenes
--================================================================================================================
CREATE PROCEDURE spEliminar @idExamen INT
AS
BEGIN 

SET NOCOUNT ON;
    BEGIN TRY

		DELETE tblExamen
		WHERE idExamen = @idExamen

		COMMIT TRANSACTION
        
        SELECT 0 AS Codigo, 'Registro eliminado satisfactoriamente' AS Mensaje;

    END TRY
    BEGIN CATCH
        SELECT ERROR_NUMBER(), ERROR_MESSAGE();
    END CATCH

END