--================================================================================================================
-- NOMBRE         : spConsultar
-- AUTOR          : Alvaro
-- FECHA CREACION : 13/05/2026
-- DESCRIPCION    : Procedimiento para conultar registros de examenes
--================================================================================================================
CREATE PROCEDURE spConsultar @Nombre VARCHAR(255),@Descripcion VARCHAR(255)
AS
BEGIN 

		SELECT Id=idExamen,Nombre,Descripcion FROM tblExamen WITH(NOLOCK)
		WHERE Nombre=@Nombre
		AND Descripcion=@Descripcion

END