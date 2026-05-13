--Creacion de BD

CREATE DATABASE BdiExamen

--Creacion de Tabla

CREATE TABLE tblExamen(
idExamen INT IDENTITY (1,1) NOT NULL,
Nombre VARCHAR(255) NULL,
Descripcion VARCHAR(255) NULL
)

ALTER TABLE tblExamen
ADD CONSTRAINT PK_tblExamen_idExamen
PRIMARY KEY CLUSTERED (idExamen)

EXEC SpAgregarDescripcionTabla @nombreTabla = N'tblExamen',
                               @descripcion = N'Tabla usada para guardar examenes'

EXEC SpAgregarDescripcionColumnaPorTablas @nombresTablas = N'tblExamen',
                                          @nombreColumna = N'idExamen',
                                          @descripcion = N'Este campo almacena el Id autoincrementable de la tabla';

EXEC SpAgregarDescripcionColumnaPorTablas @nombresTablas = N'tblExamen',
										  @nombreColumna = N'Nombre',
										  @descripcion = N'Este campo almacena el nombre del examen';

EXEC SpAgregarDescripcionColumnaPorTablas @nombresTablas = N'tblExamen',
										  @nombreColumna = N'Descripcion',
										  @descripcion = N'Este campo almacena la descripcion del examen';

