
CREATE TABLE IF NOT EXISTS `sucursales` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Codigo` varchar(20) NOT NULL,
  `Nombre` varchar(100) NOT NULL,
  `Direccion` varchar(255) DEFAULT NULL,
  `ImagenURL` varchar(200) DEFAULT 'ICON.JPG',
  `Telefono` varchar(8) DEFAULT NULL,
  `LogoBytes` longblob,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Codigo` (`Codigo`)
);

CREATE TABLE IF NOT EXISTS `tipodocumentos` (
  `Id` int NOT NULL,
  `Value` varchar(50) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Value` (`Value`)
);

CREATE TABLE IF NOT EXISTS `tipoitems` (
  `Id` int NOT NULL,
  `Value` varchar(100) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Value` (`Value`)
);

CREATE TABLE IF NOT EXISTS `unidadmedidas` (
  `Id` int NOT NULL,
  `Value` varchar(50) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Value` (`Value`)
);

CREATE TABLE IF NOT EXISTS `codactividad` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Value` varchar(255) NOT NULL,
  PRIMARY KEY (`Id`)
);

CREATE TABLE IF NOT EXISTS `categorias` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(100) NOT NULL,
  PRIMARY KEY (`Id`)
);

CREATE TABLE IF NOT EXISTS `usuarios` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `DUI` varchar(10) NOT NULL,
  `Nombre` varchar(50) NOT NULL,
  `Apellido` varchar(50) NOT NULL,
  `Email` varchar(120) NOT NULL,
  `Password` char(32) NOT NULL,
  `FechRegistro` datetime NOT NULL,
  `FechaValidez` datetime NOT NULL,
  `CargoDirectiva` varchar(50) DEFAULT NULL,
  `Estado` tinyint DEFAULT NULL,
  `IdSucursal` int DEFAULT NULL,
  PRIMARY KEY (`Id`)
);

CREATE TABLE IF NOT EXISTS `roles` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(50) NOT NULL,
  PRIMARY KEY (`Id`)
);

CREATE TABLE IF NOT EXISTS `permisos` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(100) NOT NULL,
  `Modulo` varchar(100) NOT NULL,
  PRIMARY KEY (`Id`)
);

CREATE TABLE IF NOT EXISTS `usuariopermisos` (
  `IdUsuario` int NOT NULL,
  `IdPermiso` int NOT NULL,
  PRIMARY KEY (`IdUsuario`,`IdPermiso`),
  KEY `IdPermiso` (`IdPermiso`),
  CONSTRAINT `usuariopermisos_ibfk_1` FOREIGN KEY (`IdUsuario`) REFERENCES `usuarios` (`Id`),
  CONSTRAINT `usuariopermisos_ibfk_2` FOREIGN KEY (`IdPermiso`) REFERENCES `permisos` (`Id`)
);

CREATE TABLE IF NOT EXISTS `usuariosucursales` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `IdUsuario` int NOT NULL,
  `IdSucursal` int NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `fk_usuario` (`IdUsuario`),
  KEY `fk_sucursal` (`IdSucursal`),
  CONSTRAINT `fk_sucursal` FOREIGN KEY (`IdSucursal`) REFERENCES `sucursales` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_usuario` FOREIGN KEY (`IdUsuario`) REFERENCES `usuarios` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE
);

CREATE TABLE IF NOT EXISTS `clientes` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Correlativo` varchar(25) DEFAULT '0',
  `DUI` varchar(10) DEFAULT NULL,
  `Nombre` varchar(50) DEFAULT NULL,
  `Apellido` varchar(50) DEFAULT NULL,
  `Email` varchar(250) DEFAULT NULL,
  `Domicilio` varchar(50) DEFAULT NULL,
  `Departamento` varchar(50) DEFAULT NULL,
  `NIT` varchar(17) DEFAULT NULL,
  `NRC` varchar(20) DEFAULT NULL,
  `IdCodActividad` int DEFAULT NULL,
  `DescActividad` varchar(500) DEFAULT NULL,
  `NombreComercial` varchar(250) DEFAULT NULL,
  `Municipio` varchar(100) DEFAULT NULL,
  `Complemento` varchar(200) DEFAULT NULL,
  `TipoCliente` tinyint DEFAULT NULL,
  `Estado` int DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_CodActividad` (`IdCodActividad`),
  CONSTRAINT `FK_clientes_codactividad` FOREIGN KEY (`IdCodActividad`) REFERENCES `codactividad` (`Id`)
);

CREATE TABLE IF NOT EXISTS `clientedirecciones` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Direccion` varchar(150) NOT NULL,
  `IdCliente` int NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `FK_cliente_clienteDireccion` (`IdCliente`),
  CONSTRAINT `FK_cliente_clienteDireccion` FOREIGN KEY (`IdCliente`) REFERENCES `clientes` (`Id`)
);

CREATE TABLE IF NOT EXISTS `clientetelefonos` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Telefono` varchar(12) NOT NULL,
  `IdCliente` int NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `FK_cliente_clienteTelefono` (`IdCliente`),
  CONSTRAINT `FK_cliente_clienteTelefono` FOREIGN KEY (`IdCliente`) REFERENCES `clientes` (`Id`)
);

CREATE TABLE IF NOT EXISTS `proveedores` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `nit` varchar(20) DEFAULT NULL,
  `nombre` varchar(255) NOT NULL,
  `tipoEstablecimiento` varchar(10) DEFAULT NULL,
  `codEstable` varchar(10) DEFAULT NULL,
  `codPuntoVenta` varchar(10) DEFAULT NULL,
  `telefono` varchar(20) DEFAULT NULL,
  `correo` varchar(255) DEFAULT NULL,
  `nrc` varchar(20) DEFAULT NULL,
  `IdCodActividad` int DEFAULT NULL,
  `descActividad` varchar(255) DEFAULT NULL,
  `NombreComercial` varchar(255) DEFAULT NULL,
  `codEstableMH` varchar(10) DEFAULT NULL,
  `codPuntoVentaMH` varchar(10) DEFAULT NULL,
  `departamento` varchar(20) DEFAULT NULL,
  `municipio` varchar(50) DEFAULT NULL,
  `complemento` varchar(50) DEFAULT NULL,
  `estado` tinyint DEFAULT '1',
  PRIMARY KEY (`Id`),
  UNIQUE KEY `nit` (`nit`)
);

CREATE TABLE IF NOT EXISTS `productos` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Codigo` varchar(50) DEFAULT NULL,
  `IdTipoItem` int DEFAULT '1',
  `IdCategoria` int DEFAULT NULL,
  `IdUniMedida` int DEFAULT NULL,
  `IdUniMedidaBase` int DEFAULT NULL,
  `Descripcion` text,
  `PrecioUni` decimal(10,2) NOT NULL,
  `TipoImpuesto` tinyint DEFAULT '1',
  `EsCompuesto` tinyint(1) NOT NULL DEFAULT '0',
  `Estado` int DEFAULT NULL,
  `UrlImagen` varchar(255) DEFAULT NULL,
  `VisibleEnVentas` tinyint(1) NOT NULL DEFAULT '1',
  PRIMARY KEY (`Id`),
  KEY `IdTipoItem` (`IdTipoItem`),
  KEY `IdUniMedida` (`IdUniMedida`),
  KEY `fk_productos_unimedidabase` (`IdUniMedidaBase`),
  KEY `fk_productos_categoria` (`IdCategoria`),
  CONSTRAINT `fk_productos_categoria` FOREIGN KEY (`IdCategoria`) REFERENCES `categorias` (`Id`),
  CONSTRAINT `fk_productos_unimedidabase` FOREIGN KEY (`IdUniMedidaBase`) REFERENCES `unidadmedidas` (`Id`),
  CONSTRAINT `productos_ibfk_2` FOREIGN KEY (`IdUniMedida`) REFERENCES `unidadmedidas` (`Id`)
);

CREATE TABLE IF NOT EXISTS `productounidades` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `IdProducto` int NOT NULL,
  `IdUniMedida` int NOT NULL,
  `Numerador` int NOT NULL DEFAULT '0',
  `Denominador` int NOT NULL DEFAULT '0',
  `PrecioUni` decimal(20,6) DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `IdProducto` (`IdProducto`),
  KEY `IdUniMedida` (`IdUniMedida`),
  CONSTRAINT `productounidades_ibfk_1` FOREIGN KEY (`IdProducto`) REFERENCES `productos` (`Id`),
  CONSTRAINT `productounidades_ibfk_2` FOREIGN KEY (`IdUniMedida`) REFERENCES `unidadmedidas` (`Id`)
);

CREATE TABLE IF NOT EXISTS `bodegas` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(100) NOT NULL,
  `Ubicacion` varchar(255) DEFAULT NULL,
  `IdSucursal` int DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `FK_bodegas_sucursales` (`IdSucursal`),
  CONSTRAINT `FK_bodegas_sucursales` FOREIGN KEY (`IdSucursal`) REFERENCES `sucursales` (`Id`)
);

CREATE TABLE IF NOT EXISTS `inventarios` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `IdProducto` int NOT NULL,
  `IdBodega` int NOT NULL,
  `Cantidad` decimal(15,4) NOT NULL DEFAULT '0.0000',
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UQ_Inventario` (`IdProducto`,`IdBodega`),
  KEY `IdBodega` (`IdBodega`),
  CONSTRAINT `inventarios_ibfk_1` FOREIGN KEY (`IdProducto`) REFERENCES `productos` (`Id`),
  CONSTRAINT `inventarios_ibfk_2` FOREIGN KEY (`IdBodega`) REFERENCES `bodegas` (`Id`)
);

CREATE TABLE IF NOT EXISTS `movimientoinventarios` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `IdProducto` int NOT NULL,
  `IdBodega` int NOT NULL,
  `Fecha` datetime NOT NULL,
  `TipoMovimiento` tinyint NOT NULL DEFAULT '0',
  `Cantidad` decimal(15,4) NOT NULL,
  `Referencia` varchar(100) DEFAULT NULL,
  `Observaciones` text,
  `IdVenta` int DEFAULT NULL,
  `IdCompra` int DEFAULT NULL,
  `TipoMovimientoTexto` enum('VENTA','COMPRA','AJUSTE','TRASLADO','ANULACION_VENTA','ANULACION_COMPRA') DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `IdProducto` (`IdProducto`),
  KEY `IdBodega` (`IdBodega`),
  CONSTRAINT `movimientoinventarios_ibfk_1` FOREIGN KEY (`IdProducto`) REFERENCES `productos` (`Id`),
  CONSTRAINT `movimientoinventarios_ibfk_2` FOREIGN KEY (`IdBodega`) REFERENCES `bodegas` (`Id`)
);

CREATE TABLE IF NOT EXISTS `cajas` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `IdSucursal` int NOT NULL,
  `Descripcion` varchar(100) NOT NULL,
  `Ubicacion` varchar(100) DEFAULT NULL,
  `Activa` tinyint(1) DEFAULT '1',
  PRIMARY KEY (`Id`),
  KEY `IdSucursal` (`IdSucursal`),
  CONSTRAINT `cajas_ibfk_1` FOREIGN KEY (`IdSucursal`) REFERENCES `sucursales` (`Id`)
);

CREATE TABLE IF NOT EXISTS `turnoscajas` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `IdCaja` int NOT NULL,
  `IdUsuario` int NOT NULL,
  `FechaApertura` datetime NOT NULL,
  `MontoApertura` decimal(18,2) NOT NULL DEFAULT '0.00',
  `FechaCierre` datetime DEFAULT NULL,
  `MontoContado` decimal(18,2) DEFAULT NULL,
  `MontoEsperado` decimal(18,2) DEFAULT NULL,
  `Diferencia` decimal(18,2) DEFAULT NULL,
  `Estado` int NOT NULL,
  `IdResponsableCierre` int DEFAULT NULL,
  `FechaRevision` datetime DEFAULT NULL,
  `Observacion` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `IdCaja` (`IdCaja`),
  KEY `IdResponsableCierre` (`IdResponsableCierre`),
  KEY `IdUsuario` (`IdUsuario`),
  CONSTRAINT `turnoscajas_ibfk_1` FOREIGN KEY (`IdCaja`) REFERENCES `cajas` (`Id`),
  CONSTRAINT `turnoscajas_ibfk_2` FOREIGN KEY (`IdUsuario`) REFERENCES `usuarios` (`Id`),
  CONSTRAINT `turnoscajas_ibfk_3` FOREIGN KEY (`IdResponsableCierre`) REFERENCES `usuarios` (`Id`)
);

CREATE TABLE IF NOT EXISTS `movimientocajas` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `IdTurno` bigint NOT NULL,
  `tipo` int NOT NULL,
  `concepto` varchar(100) DEFAULT NULL,
  `referencia` varchar(100) DEFAULT NULL,
  `monto` decimal(10,2) NOT NULL,
  `fecha` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `IdUsuario` int NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `IdTurno` (`IdTurno`),
  KEY `IdUsuario` (`IdUsuario`),
  CONSTRAINT `movimientocajas_ibfk_1` FOREIGN KEY (`IdTurno`) REFERENCES `turnoscajas` (`Id`),
  CONSTRAINT `movimientocajas_ibfk_2` FOREIGN KEY (`IdUsuario`) REFERENCES `usuarios` (`Id`)
);

CREATE TABLE IF NOT EXISTS `arqueocajas` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `IdTurno` bigint NOT NULL,
  `FechaHora` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `IdUsuario` int NOT NULL,
  `IdSupervisor` int DEFAULT NULL,
  `MontoEsperado` decimal(12,2) NOT NULL DEFAULT '0.00',
  `MontoContado` decimal(12,2) NOT NULL DEFAULT '0.00',
  `Diferencia` decimal(12,2) NOT NULL DEFAULT '0.00',
  `Tipo` int NOT NULL,
  `Observacion` varchar(500) DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `FK_ArqueosCaja_Turno` (`IdTurno`),
  KEY `FK_ArqueosCaja_Usuario` (`IdUsuario`),
  KEY `FK_ArqueosCaja_Supervisor` (`IdSupervisor`),
  CONSTRAINT `FK_ArqueosCaja_Supervisor` FOREIGN KEY (`IdSupervisor`) REFERENCES `usuarios` (`Id`),
  CONSTRAINT `FK_ArqueosCaja_Turno` FOREIGN KEY (`IdTurno`) REFERENCES `turnoscajas` (`Id`),
  CONSTRAINT `FK_ArqueosCaja_Usuario` FOREIGN KEY (`IdUsuario`) REFERENCES `usuarios` (`Id`)
);

CREATE TABLE IF NOT EXISTS `compras` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `Correlativo` varchar(50) DEFAULT NULL,
  `NumeroControlDTE` varchar(100) DEFAULT NULL,
  `FechaCompra` datetime NOT NULL,
  `IdProveedor` int NOT NULL,
  `TipoDocumentoDTE` tinyint NOT NULL,
  `CondicionOperacion` tinyint NOT NULL,
  `TieneFacturaElectronica` tinyint(1) NOT NULL,
  `TotalNoSujeto` decimal(18,2) NOT NULL DEFAULT '0.00',
  `TotalExenta` decimal(18,2) NOT NULL DEFAULT '0.00',
  `TotalGravada` decimal(18,2) NOT NULL DEFAULT '0.00',
  `TotalIVA` decimal(18,2) NOT NULL DEFAULT '0.00',
  `MontoTotalOperacion` decimal(18,2) NOT NULL DEFAULT '0.00',
  `Comentarios` varchar(500) DEFAULT NULL,
  `IdSucursal` int DEFAULT NULL,
  `Estado` tinyint NOT NULL DEFAULT '1',
  PRIMARY KEY (`Id`),
  KEY `IdProveedor` (`IdProveedor`),
  KEY `IdSucursal` (`IdSucursal`),
  CONSTRAINT `compras_ibfk_1` FOREIGN KEY (`IdProveedor`) REFERENCES `proveedores` (`Id`),
  CONSTRAINT `compras_ibfk_2` FOREIGN KEY (`IdSucursal`) REFERENCES `sucursales` (`Id`)
);

CREATE TABLE IF NOT EXISTS `detallecompras` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `IdCompra` bigint NOT NULL,
  `Descripcion` varchar(255) DEFAULT NULL,
  `IdProducto` int NOT NULL,
  `Cantidad` decimal(18,2) NOT NULL,
  `PrecioUnitario` decimal(18,2) NOT NULL,
  `SubTotal` decimal(18,2) NOT NULL,
  `EsGravado` tinyint(1) NOT NULL,
  `VentaExenta` decimal(18,2) NOT NULL DEFAULT '0.00',
  `IvaItem` decimal(18,2) NOT NULL DEFAULT '0.00',
  `VentaGravada` decimal(18,2) NOT NULL DEFAULT '0.00',
  `VentaNoSujeta` decimal(18,2) NOT NULL DEFAULT '0.00',
  `TipoItem` tinyint DEFAULT NULL,
  `UnidadMedida` tinyint DEFAULT NULL,
  `MontoDescuento` decimal(18,2) NOT NULL DEFAULT '0.00',
  `TipoImpuesto` tinyint DEFAULT NULL,
  `IdBodega` int DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `IdCompra` (`IdCompra`),
  KEY `IdProducto` (`IdProducto`),
  KEY `IdBodega` (`IdBodega`),
  CONSTRAINT `detallecompras_ibfk_1` FOREIGN KEY (`IdCompra`) REFERENCES `compras` (`Id`),
  CONSTRAINT `detallecompras_ibfk_2` FOREIGN KEY (`IdProducto`) REFERENCES `productos` (`Id`),
  CONSTRAINT `detallecompras_ibfk_3` FOREIGN KEY (`IdBodega`) REFERENCES `bodegas` (`Id`)
);

CREATE TABLE IF NOT EXISTS `ventas` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `Correlativo` varchar(50) DEFAULT NULL,
  `FechaVenta` datetime NOT NULL,
  `IdCliente` int DEFAULT NULL,
  `TipoDocumentoDTE` tinyint NOT NULL,
  `CondicionOperacion` tinyint NOT NULL,
  `FormaPago` tinyint NOT NULL,
  `TieneFacturaElectronica` tinyint(1) DEFAULT '0',
  `Invalidacion` tinyint DEFAULT '0',
  `TieneFacturaInvalidada` tinyint(1) DEFAULT '0',
  `TotalNoSujeto` decimal(18,2) DEFAULT '0.00',
  `TotalExenta` decimal(18,2) DEFAULT '0.00',
  `TotalGravada` decimal(18,2) DEFAULT '0.00',
  `TotalIVA` decimal(18,2) DEFAULT '0.00',
  `MontoTotalOperacion` decimal(18,2) DEFAULT '0.00',
  `Comentarios` text,
  `CorreoCliente` varchar(200) DEFAULT NULL,
  `NombreCliente` varchar(200) DEFAULT NULL,
  `IdSucursal` int DEFAULT NULL,
  `PlazoCredito` int DEFAULT NULL,
  `UnidadPlazoCredito` int DEFAULT NULL,
  `Estado` int DEFAULT NULL,
  `EntregoCliente` decimal(20,6) DEFAULT NULL,
  `Cambio` decimal(20,6) DEFAULT NULL,
  `IdTurnoCaja` bigint DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `IdCliente` (`IdCliente`),
  KEY `ventas_ibfk_sucursal` (`IdSucursal`),
  KEY `FK_ventas_turnoscajas` (`IdTurnoCaja`),
  CONSTRAINT `FK_ventas_turnoscajas` FOREIGN KEY (`IdTurnoCaja`) REFERENCES `turnoscajas` (`Id`),
  CONSTRAINT `ventas_ibfk_1` FOREIGN KEY (`IdCliente`) REFERENCES `clientes` (`Id`),
  CONSTRAINT `ventas_ibfk_sucursal` FOREIGN KEY (`IdSucursal`) REFERENCES `sucursales` (`Id`)
);

CREATE TABLE IF NOT EXISTS `detalleventas` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `IdVenta` bigint NOT NULL,
  `Descripcion` varchar(255) DEFAULT NULL,
  `IdProducto` int NOT NULL,
  `IdBodega` int NOT NULL,
  `Cantidad` decimal(18,2) NOT NULL,
  `PrecioUnitario` decimal(18,2) NOT NULL,
  `SubTotal` decimal(18,2) NOT NULL,
  `EsGravado` tinyint(1) DEFAULT '0',
  `VentaExenta` decimal(18,2) DEFAULT '0.00',
  `IvaItem` decimal(18,2) DEFAULT '0.00',
  `VentaGravada` decimal(18,2) DEFAULT '0.00',
  `VentaNoSujeta` decimal(18,2) DEFAULT '0.00',
  `TipoItem` tinyint DEFAULT NULL,
  `UnidadMedida` tinyint DEFAULT NULL,
  `MontoDescuento` decimal(18,2) DEFAULT '0.00',
  `TipoImpuesto` tinyint DEFAULT NULL,
  `DescuentoPorcentaje` decimal(4,2) DEFAULT '0.00',
  PRIMARY KEY (`Id`),
  KEY `IdVenta` (`IdVenta`),
  KEY `IdProducto` (`IdProducto`),
  KEY `IX_IdBodega` (`IdBodega`),
  CONSTRAINT `detalleventas_ibfk_1` FOREIGN KEY (`IdVenta`) REFERENCES `ventas` (`Id`),
  CONSTRAINT `detalleventas_ibfk_2` FOREIGN KEY (`IdProducto`) REFERENCES `productos` (`Id`),
  CONSTRAINT `detalleventas_ibfk_3` FOREIGN KEY (`IdBodega`) REFERENCES `bodegas` (`Id`)
);

CREATE TABLE IF NOT EXISTS `inventarioajustes` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `IdProducto` int NOT NULL,
  `IdBodega` int NOT NULL,
  `IdSucursal` int NOT NULL,
  `Fecha` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `Cantidad` decimal(18,3) NOT NULL,
  `TipoMovimiento` int NOT NULL,
  `IdUsuario` int NOT NULL,
  `Observaciones` varchar(500) DEFAULT NULL,
  `TipoAjuste` int NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `IdProducto` (`IdProducto`),
  KEY `IdBodega` (`IdBodega`),
  KEY `IdSucursal` (`IdSucursal`),
  KEY `IdUsuario` (`IdUsuario`),
  CONSTRAINT `inventarioajustes_ibfk_1` FOREIGN KEY (`IdProducto`) REFERENCES `productos` (`Id`),
  CONSTRAINT `inventarioajustes_ibfk_2` FOREIGN KEY (`IdBodega`) REFERENCES `bodegas` (`Id`),
  CONSTRAINT `inventarioajustes_ibfk_3` FOREIGN KEY (`IdSucursal`) REFERENCES `sucursales` (`Id`),
  CONSTRAINT `inventarioajustes_ibfk_4` FOREIGN KEY (`IdUsuario`) REFERENCES `usuarios` (`Id`)
);

CREATE TABLE IF NOT EXISTS `ajustedetalles` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `IdAjuste` int NOT NULL,
  `IdProducto` int NOT NULL,
  `IdBodega` int NOT NULL,
  `Cantidad` decimal(18,3) NOT NULL,
  `Motivo` varchar(100) NOT NULL,
  `TipoAjuste` int NOT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  KEY `fk_ajustedetalles_ajuste` (`IdAjuste`) USING BTREE,
  KEY `fk_ajustedetalles_producto` (`IdProducto`) USING BTREE,
  KEY `fk_ajustedetalles_bodega` (`IdBodega`) USING BTREE,
  CONSTRAINT `fk_ajustedetalles_ajuste` FOREIGN KEY (`IdAjuste`) REFERENCES `inventarioajustes` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `fk_ajustedetalles_bodega` FOREIGN KEY (`IdBodega`) REFERENCES `bodegas` (`Id`),
  CONSTRAINT `fk_ajustedetalles_producto` FOREIGN KEY (`IdProducto`) REFERENCES `productos` (`Id`)
);

CREATE TABLE IF NOT EXISTS `mesas` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Codigo` varchar(10) NOT NULL,
  `Ubicacion` varchar(200) NOT NULL,
  `Estado` tinyint NOT NULL DEFAULT '0',
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Codigo` (`Codigo`)
);

CREATE TABLE IF NOT EXISTS `mesatokens` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `IdMesa` int NOT NULL,
  `Token` varchar(50) NOT NULL,
  `Activo` tinyint(1) DEFAULT '1',
  PRIMARY KEY (`Id`),
  KEY `IdMesa` (`IdMesa`),
  CONSTRAINT `mesatokens_ibfk_1` FOREIGN KEY (`IdMesa`) REFERENCES `mesas` (`Id`)
);

CREATE TABLE IF NOT EXISTS `pedidos` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Fecha` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `IdMesa` int DEFAULT NULL,
  `IdCliente` int DEFAULT NULL,
  `IdUsuario` int DEFAULT NULL,
  `Estado` tinyint NOT NULL,
  `Origen` tinyint NOT NULL DEFAULT '0',
  `Observaciones` varchar(200) DEFAULT 'A',
  `IdSucursal` int DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `IdMesa` (`IdMesa`),
  KEY `IdCliente` (`IdCliente`),
  KEY `IdUsuario` (`IdUsuario`),
  KEY `FK_pedidos_sucursales` (`IdSucursal`),
  CONSTRAINT `FK_pedidos_sucursales` FOREIGN KEY (`IdSucursal`) REFERENCES `sucursales` (`Id`),
  CONSTRAINT `pedidos_ibfk_1` FOREIGN KEY (`IdMesa`) REFERENCES `mesas` (`Id`),
  CONSTRAINT `pedidos_ibfk_2` FOREIGN KEY (`IdCliente`) REFERENCES `clientes` (`Id`),
  CONSTRAINT `pedidos_ibfk_3` FOREIGN KEY (`IdUsuario`) REFERENCES `usuarios` (`Id`)
);

CREATE TABLE IF NOT EXISTS `detallepedidos` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `IdPedido` int NOT NULL,
  `IdProducto` int NOT NULL,
  `Cantidad` decimal(10,2) NOT NULL,
  `PrecioUnitario` decimal(10,2) NOT NULL,
  `PrecioConDescuento` decimal(10,2) DEFAULT NULL,
  `PorcentajeDescuento` decimal(5,2) DEFAULT NULL,
  `Comentario` varchar(50) DEFAULT 'A',
  `Estado` tinyint NOT NULL DEFAULT '0',
  `UnidadMedida` tinyint DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `IdPedido` (`IdPedido`),
  KEY `IdProducto` (`IdProducto`),
  CONSTRAINT `detallepedidos_ibfk_1` FOREIGN KEY (`IdPedido`) REFERENCES `pedidos` (`Id`),
  CONSTRAINT `detallepedidos_ibfk_2` FOREIGN KEY (`IdProducto`) REFERENCES `productos` (`Id`)
);

CREATE TABLE IF NOT EXISTS `pedidoventa` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `IdPedido` int NOT NULL,
  `IdVenta` bigint NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `IdPedido` (`IdPedido`),
  KEY `IdVenta` (`IdVenta`),
  CONSTRAINT `pedidoventa_ibfk_1` FOREIGN KEY (`IdPedido`) REFERENCES `pedidos` (`Id`),
  CONSTRAINT `pedidoventa_ibfk_2` FOREIGN KEY (`IdVenta`) REFERENCES `ventas` (`Id`)
);

CREATE TABLE IF NOT EXISTS `preventas` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `Codigo` varchar(20) NOT NULL,
  `IdCliente` int DEFAULT NULL,
  `FechaCreacion` datetime NOT NULL,
  `Estado` tinyint NOT NULL,
  `Total` decimal(18,2) NOT NULL,
  `IdUsuario` int NOT NULL,
  `Observaciones` longtext,
  `IdSucursal` int NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `FK_Preventas_Clientes_IdCliente` (`IdCliente`),
  KEY `FK_Preventas_Sucursales_IdSucursal` (`IdSucursal`),
  KEY `FK_Preventas_Usuarios_IdUsuario` (`IdUsuario`),
  CONSTRAINT `FK_Preventas_Clientes_IdCliente` FOREIGN KEY (`IdCliente`) REFERENCES `clientes` (`Id`),
  CONSTRAINT `FK_Preventas_Sucursales_IdSucursal` FOREIGN KEY (`IdSucursal`) REFERENCES `sucursales` (`Id`),
  CONSTRAINT `FK_Preventas_Usuarios_IdUsuario` FOREIGN KEY (`IdUsuario`) REFERENCES `usuarios` (`Id`)
);

CREATE TABLE IF NOT EXISTS `preventadetalles` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `IdPreventa` bigint NOT NULL,
  `IdProducto` int NOT NULL,
  `Cantidad` decimal(18,2) NOT NULL,
  `Precio` decimal(18,2) NOT NULL,
  `Total` decimal(18,2) NOT NULL,
  `IdBodega` int NOT NULL,
  `IdUnidadMedida` int NOT NULL,
  `DescuentoPorcentaje` decimal(65,30) NOT NULL DEFAULT '0.000000000000000000000000000000',
  `MontoDescuento` decimal(65,30) NOT NULL DEFAULT '0.000000000000000000000000000000',
  PRIMARY KEY (`Id`),
  KEY `FK_PreventaDetalles_Preventas_IdPreventa` (`IdPreventa`),
  KEY `FK_PreventaDetalles_Productos_IdProducto` (`IdProducto`),
  KEY `FK_PreventaDetalles_Bodegas_IdBodega` (`IdBodega`),
  CONSTRAINT `FK_PreventaDetalles_Bodegas_IdBodega` FOREIGN KEY (`IdBodega`) REFERENCES `bodegas` (`Id`),
  CONSTRAINT `FK_PreventaDetalles_Preventas_IdPreventa` FOREIGN KEY (`IdPreventa`) REFERENCES `preventas` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_PreventaDetalles_Productos_IdProducto` FOREIGN KEY (`IdProducto`) REFERENCES `productos` (`Id`)
);

CREATE TABLE IF NOT EXISTS `subproductos` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `IdProductoPadre` int NOT NULL,
  `IdProductoHijo` int NOT NULL,
  `Cantidad` decimal(15,4) NOT NULL,
  `IdUniMedida` int NOT NULL,
  `IdBodega` int DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `IdProductoPadre` (`IdProductoPadre`),
  KEY `IdProductoHijo` (`IdProductoHijo`),
  KEY `IdUniMedida` (`IdUniMedida`),
  KEY `fk_subproductos_bodega` (`IdBodega`),
  CONSTRAINT `fk_subproductos_bodega` FOREIGN KEY (`IdBodega`) REFERENCES `bodegas` (`Id`),
  CONSTRAINT `subproductos_ibfk_1` FOREIGN KEY (`IdProductoPadre`) REFERENCES `productos` (`Id`),
  CONSTRAINT `subproductos_ibfk_2` FOREIGN KEY (`IdProductoHijo`) REFERENCES `productos` (`Id`),
  CONSTRAINT `subproductos_ibfk_3` FOREIGN KEY (`IdUniMedida`) REFERENCES `unidadmedidas` (`Id`)
);

CREATE TABLE IF NOT EXISTS `correlativos` (
  `Id` tinyint NOT NULL AUTO_INCREMENT,
  `Tipo` tinyint NOT NULL DEFAULT '0',
  `Valor` int(10) unsigned zerofill NOT NULL,
  `AliasInicio` varchar(50) DEFAULT NULL,
  `UltFechaActualizacion` datetime DEFAULT NULL,
  `AliasFin` varchar(50) DEFAULT NULL,
  `IdSucursal` int DEFAULT NULL,
  PRIMARY KEY (`Id`)
);

CREATE TABLE IF NOT EXISTS `emisorconfig` (
  `Id` int NOT NULL,
  `Nit` varchar(14) NOT NULL,
  `Nrc` varchar(25) DEFAULT NULL,
  `Nombre` varchar(255) NOT NULL,
  `CodActividad` varchar(6) DEFAULT NULL,
  `DescActividad` varchar(100) DEFAULT NULL,
  `NombreComercial` varchar(150) DEFAULT NULL,
  `TipoEstablecimiento` char(2) DEFAULT NULL,
  `Departamento` char(2) DEFAULT NULL,
  `Municipio` char(2) DEFAULT NULL,
  `Complemento` varchar(300) DEFAULT NULL,
  `Telefono` varchar(8) DEFAULT NULL,
  `Correo` varchar(50) DEFAULT NULL,
  `CodEstableMH` varchar(4) DEFAULT NULL,
  `CodEstable` char(4) DEFAULT NULL,
  `CodPuntoVentaMH` varchar(4) DEFAULT NULL,
  `CodPuntoVenta` char(4) DEFAULT NULL,
  PRIMARY KEY (`Id`)
);

CREATE TABLE IF NOT EXISTS `identificacionconfig` (
  `Id` int NOT NULL,
  `Version` int NOT NULL,
  `Ambiente` char(2) NOT NULL,
  `TipoDte` char(2) NOT NULL,
  `TipoModelo` tinyint NOT NULL,
  `TipoOperacion` tinyint NOT NULL,
  `TipoMoneda` char(3) NOT NULL,
  PRIMARY KEY (`Id`)
);

CREATE TABLE IF NOT EXISTS `fegosv` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `CodigoGeneracion` varchar(36) DEFAULT NULL,
  `SelloRecibido` varchar(50) DEFAULT NULL,
  `FhProcesamiento` varchar(50) DEFAULT NULL,
  `FechaEmision` datetime DEFAULT NULL,
  `Estado` varchar(50) DEFAULT NULL,
  `DocumentoFirmado` mediumtext,
  `DocumentoJSON` mediumtext,
  `RespuestaAPIGobJSON` mediumtext,
  `Comentario` mediumtext,
  `IdRow` bigint DEFAULT NULL,
  `Tabla` varchar(50) DEFAULT NULL,
  `TipoDte` char(2) DEFAULT NULL,
  `Invalidacion` tinyint DEFAULT '1',
  `Contigencia` tinyint DEFAULT '1',
  `IdContigencia` bigint DEFAULT NULL,
  PRIMARY KEY (`Id`)
);

CREATE TABLE IF NOT EXISTS `fegosvcontigencia` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `SelloRecibido` varchar(50) DEFAULT NULL,
  `FhProcesamiento` varchar(50) DEFAULT NULL,
  `FechaEmision` datetime DEFAULT NULL,
  `Estado` varchar(50) DEFAULT NULL,
  `DocumentoFirmado` mediumtext,
  `DocumentoJSON` mediumtext,
  `RespuestaAPIGobJSON` mediumtext,
  PRIMARY KEY (`Id`)
);

CREATE TABLE IF NOT EXISTS `fegosvinvalidacion` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `CodigoGeneracion` varchar(36) DEFAULT NULL,
  `SelloRecibido` varchar(50) DEFAULT NULL,
  `FhProcesamiento` varchar(50) DEFAULT NULL,
  `FechaEmision` datetime DEFAULT NULL,
  `Estado` varchar(50) DEFAULT NULL,
  `DocumentoFirmado` mediumtext,
  `DocumentoJSON` mediumtext,
  `RespuestaAPIGobJSON` mediumtext,
  `IdFEGOSV` bigint NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `FK_FEGOSV` (`IdFEGOSV`),
  CONSTRAINT `FK_FEGOSV` FOREIGN KEY (`IdFEGOSV`) REFERENCES `fegosv` (`Id`)
);

CREATE TABLE IF NOT EXISTS `sujetoexcluidos` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `IdTipoDocumento` int NOT NULL,
  `NumDocumento` varchar(20) NOT NULL,
  `Nombre` varchar(250) NOT NULL,
  `IdCodActividad` int NOT NULL,
  `DescActividad` varchar(150) DEFAULT NULL,
  `Telefono` varchar(30) DEFAULT NULL,
  `Correo` varchar(100) DEFAULT NULL,
  `Departamento` varchar(100) NOT NULL,
  `Municipio` varchar(225) NOT NULL,
  `Complemento` varchar(200) DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `FK_TipoDocumento` (`IdTipoDocumento`),
  KEY `FK_CodActividad` (`IdCodActividad`),
  CONSTRAINT `FK_CodActividad` FOREIGN KEY (`IdCodActividad`) REFERENCES `codactividad` (`Id`),
  CONSTRAINT `FK_TipoDocumento` FOREIGN KEY (`IdTipoDocumento`) REFERENCES `tipodocumentos` (`Id`)
);

CREATE TABLE IF NOT EXISTS `traslado_bodega` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `IdBodegaOrigen` int NOT NULL,
  `IdBodegaDestino` int NOT NULL,
  `Referencia` varchar(255) DEFAULT NULL,
  `Observaciones` text,
  `Motivo` varchar(255) DEFAULT NULL,
  `IdUsuario` int NOT NULL,
  `FechaTraslado` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`),
  KEY `fk_tb_bodega_origen` (`IdBodegaOrigen`),
  KEY `fk_tb_bodega_destino` (`IdBodegaDestino`),
  KEY `fk_tb_usuario` (`IdUsuario`),
  CONSTRAINT `fk_tb_bodega_destino` FOREIGN KEY (`IdBodegaDestino`) REFERENCES `bodegas` (`Id`),
  CONSTRAINT `fk_tb_bodega_origen` FOREIGN KEY (`IdBodegaOrigen`) REFERENCES `bodegas` (`Id`),
  CONSTRAINT `fk_tb_usuario` FOREIGN KEY (`IdUsuario`) REFERENCES `usuarios` (`Id`)
);

CREATE TABLE IF NOT EXISTS `traslado_bodega_detalle` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `IdTraslado` int NOT NULL,
  `IdProducto` int NOT NULL,
  `Cantidad` decimal(10,2) NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `fk_tbd_traslado` (`IdTraslado`),
  KEY `fk_tbd_producto` (`IdProducto`),
  CONSTRAINT `fk_tbd_producto` FOREIGN KEY (`IdProducto`) REFERENCES `productos` (`Id`),
  CONSTRAINT `fk_tbd_traslado` FOREIGN KEY (`IdTraslado`) REFERENCES `traslado_bodega` (`Id`) ON DELETE CASCADE
);


INSERT INTO Permisos (Nombre, Modulo) VALUES
('PREVENTA_VER', 'PREVENTAS'),
('PREVENTA_CREAR', 'PREVENTAS'),
('PREVENTA_EDITAR', 'PREVENTAS'),
('PREVENTA_CONFIRMAR', 'PREVENTAS'),
('PREVENTA_CANCELAR', 'PREVENTAS'),
('PREVENTA_CONVERTIR', 'PREVENTAS'),
('PREVENTA_TICKET_REIMPRIMIR', 'PREVENTAS');

