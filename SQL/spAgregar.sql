--================================================================================================================
-- NOMBRE         : spAgregar
-- AUTOR          : Alvaro
-- FECHA CREACION : 13/05/2026
-- DESCRIPCION    : Procedimiento para registrar examenes
--================================================================================================================
CREATE PROCEDURE spAgregar @Nombre VARCHAR(255),@Descripcion VARCHAR(255)
AS
BEGIN 

SET NOCOUNT ON;
    BEGIN TRY
		BEGIN TRANSACTION
			INSERT INTO tblExamen (Nombre,Descripcion)
			VALUES (@Nombre,@Descripcion)
		COMMIT TRANSACTION
        
        SELECT 0 AS Codigo, 'Registro insertado satisfactoriamente' AS Mensaje;

    END TRY
    BEGIN CATCH
        SELECT ERROR_NUMBER(), ERROR_MESSAGE();
    END CATCH

END