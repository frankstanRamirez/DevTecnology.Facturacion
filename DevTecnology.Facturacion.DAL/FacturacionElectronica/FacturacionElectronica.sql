CREATE TABLE fegosv (
    Id BIGINT PRIMARY KEY AUTO_INCREMENT,
    CodigoGeneracion VARCHAR(36),
    SelloRecibido VARCHAR(50),
    FhProcesamiento VARCHAR(50),
    FechaEmision DATETIME,
    Estado VARCHAR(50),
    DocumentoFirmado TEXT,
    DocumentoJSON TEXT,
    RespuestaAPIGobJSON TEXT,
    Comentario TEXT,
    IdRow BIGINT,
    Tabla VARCHAR(50) 
);

CREATE TABLE EmisorConfig (
    Id INT PRIMARY KEY,
    Nit VARCHAR(14) NOT NULL,
    Nrc VARCHAR(25),
    Nombre VARCHAR(255) NOT NULL,
     CodActividad VARCHAR(6),         
    DescActividad VARCHAR(100),      
    NombreComercial VARCHAR(150),    
    TipoEstablecimiento CHAR(2),    
    Departamento CHAR(2),            
    Municipio CHAR(2),               
    Complemento VARCHAR(300),       
    Telefono VARCHAR(8),             
    Correo VARCHAR(50),              
    CodEstableMH VARCHAR(4),        
    CodEstable CHAR(4),              
    CodPuntoVentaMH VARCHAR(4),      
    CodPuntoVenta CHAR(4)       
);
CREATE TABLE IdentificacionConfig (
    Id INT PRIMARY KEY,
    Version INT NOT NULL,             
    Ambiente CHAR(2) NOT NULL,        
    TipoDte CHAR(2) NOT NULL,         
    TipoModelo TINYINT NOT NULL,     
    TipoOperacion TINYINT NOT NULL,  
    TipoMoneda CHAR(3) NOT NULL    
);
CREATE TABLE TipoItems(
Id INT(11) NOT NULL,
Value VARCHAR(100) NOT NULL UNIQUE,
PRIMARY KEY (Id)
);

CREATE TABLE UnidadMedidas(
Id INT(11) NOT NULL,
Value VARCHAR(50) NOT NULL UNIQUE,
PRIMARY KEY (Id)
);

CREATE TABLE Productos (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Codigo VARCHAR(50) NOT NULL,
    IdTipoItem INT,
    IdUniMedida INT,
    Descripcion TEXT,
    PrecioUni DECIMAL(10, 2) NOT NULL,
    FOREIGN KEY (IdTipoItem) REFERENCES TipoItems(Id),
    FOREIGN KEY (IdUniMedida) REFERENCES UnidadMedidas(Id)
);

CREATE TABLE TipoDocumentos(
Id INT(11) NOT NULL,
Value VARCHAR(50) NOT NULL UNIQUE,
PRIMARY KEY (Id)
);


CREATE TABLE CodActividad (
  Id int(5) NOT NULL AUTO_INCREMENT,
  Value varchar(255) NOT NULL, 
  PRIMARY KEY (Id)
);


CREATE TABLE SujetoExcluidos (
Id INT AUTO_INCREMENT PRIMARY KEY,
IdTipoDocumento INT NOT NULL, 
NumDocumento VARCHAR(20) NOT NULL, 
Nombre VARCHAR(250) NOT NULL, 
IdCodActividad INT NOT NULL, 
DescActividad VARCHAR(150), 
Telefono VARCHAR(30), 
Correo VARCHAR(100),
Departamento VARCHAR(100) NOT NULL,
Municipio VARCHAR(225) NOT NULL,
Complemento VARCHAR(200),
CONSTRAINT FK_TipoDocumento FOREIGN KEY (IdTipoDocumento) REFERENCES TipoDocumentos(Id), 
CONSTRAINT FK_CodActividad FOREIGN KEY (IdCodActividad) REFERENCES CodActividad(Id) 
);

-- Marvin Barrera 2025-01-02 15:26 
ALTER TABLE fegosv
  ADD TipoDte CHAR(2);

-- **********************
ALTER TABLE `clientes`
ADD COLUMN `Email` varchar(250) DEFAULT NULL;

ALTER TABLE fegosv
    ADD COLUMN Invalidacion TINYINT DEFAULT 1;

CREATE TABLE fegosvInvalidacion (
    Id BIGINT PRIMARY KEY AUTO_INCREMENT,
    CodigoGeneracion VARCHAR(36),
    SelloRecibido VARCHAR(50),
    FhProcesamiento VARCHAR(50),
    FechaEmision DATETIME,
    Estado VARCHAR(50),
    DocumentoFirmado TEXT,
    DocumentoJSON TEXT,
    RespuestaAPIGobJSON TEXT,
    IdFEGOSV BIGINT NOT NULL,
    CONSTRAINT FK_FEGOSV FOREIGN KEY (IdFEGOSV) REFERENCES fegosv(Id)
);

-- actualizacion marvin barrera 2025-01-17
ALTER TABLE fegosv
    ADD COLUMN Contigencia TINYINT DEFAULT 1;

CREATE TABLE fegosvcontigencia (
    Id BIGINT PRIMARY KEY AUTO_INCREMENT,  
    SelloRecibido VARCHAR(50),
    FhProcesamiento VARCHAR(50),
    FechaEmision DATETIME,
    Estado VARCHAR(50),
    DocumentoFirmado TEXT,
    DocumentoJSON TEXT,
    RespuestaAPIGobJSON TEXT
);

ALTER TABLE fegosv
    ADD COLUMN IdContigencia BIGINT DEFAULT NULL;