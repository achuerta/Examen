--================================================================================================================
-- NOMBRE         : spActualizar
-- AUTOR          : Alvaro
-- FECHA CREACION : 13/05/2026
-- DESCRIPCION    : Procedimiento para actualizar registros examenes
--================================================================================================================
CREATE PROCEDURE spActualizar @idExamen INT,@Nombre VARCHAR(255),@Descripcion VARCHAR(255)
AS
BEGIN 

SET NOCOUNT ON;
    BEGIN TRY

		UPDATE tblExamen WITH(ROWLOCK)
		SET Nombre=@Nombre,Descripcion=@Descripcion
		WHERE idExamen = @idExamen

		COMMIT TRANSACTION
        
        SELECT 0 AS Codigo, 'Registro actualiizado satisfactoriamente' AS Mensaje;

    END TRY
    BEGIN CATCH
        SELECT ERROR_NUMBER(), ERROR_MESSAGE();
    END CATCH

END