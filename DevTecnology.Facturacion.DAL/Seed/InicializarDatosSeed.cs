using DevTecnology.Facturacion.EN;
using DevTecnology.Facturacion.EN.Seguridad;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.DAL.Seed
{
  
        public static class InicializarDatosSeed
        {
            public static void Inicializar(ASCOBRADbContext dbContext)
            {
            #region Sucursal
            var sucursal = dbContext.Sucursales
                    .AsNoTracking()
                    .FirstOrDefault(s => s.Id == 1);

                if (sucursal == null)
                    {
                        sucursal = new Sucursal
                        {
                            Id = 1,
                            Codigo = "CASA001",
                            Nombre = "CASA MATRIZ",
                            Direccion = " 3A. AV. NTE. Y 5A. CALLE PTE. #LOCAL 3, BARRIO SANTA LUCIA,",
                            Telefono = "79003443"
                        };
                        dbContext.Sucursales.Add(sucursal);
                        dbContext.SaveChanges();
                }

            #endregion

            #region Permisos
                var permisos = new[]
                {

                // Módulo Ajuste Inventario
                //new Permiso { Nombre = "INDEX_AJUSTE", Modulo = "AJUSTE" },
                //new Permiso { Nombre = "CREAR_AJUSTE", Modulo = "AJUSTE" },
                //new Permiso { Nombre = "EDITAR_AJUSTE", Modulo = "AJUSTE" },
                //new Permiso { Nombre = "VER_AJUSTE", Modulo = "AJUSTE" },
                //new Permiso { Nombre = "ELIMINAR_AJUSTE", Modulo = "AJUSTE" },
                //new Permiso { Nombre = "REPORTE_INVENTARIO", Modulo = "AJUSTE" },


                // Módulo Kardex
                //new Permiso { Nombre = "INDEX_KARDEX", Modulo = "KARDEX" },
                //new Permiso { Nombre = "CONSULTAR_KARDEX", Modulo = "KARDEX" },
                //new Permiso { Nombre = "REPORTE_KARDEX", Modulo = "KARDEX" },


                //// Módulo Arqueo Caja
                new Permiso { Nombre = "INDEX_ARQUEO_CAJA", Modulo = "ARQUEO_CAJA" },
                new Permiso { Nombre = "CREAR_ARQUEO_CAJA", Modulo = "ARQUEO_CAJA" },
                new Permiso { Nombre = "EDITAR_ARQUEO_CAJA", Modulo = "ARQUEO_CAJA" },
                new Permiso { Nombre = "VER_ARQUEO_CAJA", Modulo = "ARQUEO_CAJA" },
                new Permiso { Nombre = "ELIMINAR_ARQUEO_CAJA", Modulo = "ARQUEO_CAJA" },

                // Módulo Bodega
                new Permiso { Nombre = "INDEX_BODEGA", Modulo = "BODEGA" },
                new Permiso { Nombre = "CREAR_BODEGA", Modulo = "BODEGA" },
                new Permiso { Nombre = "EDITAR_BODEGA", Modulo = "BODEGA" },
                new Permiso { Nombre = "VER_BODEGA", Modulo = "BODEGA" },
                new Permiso { Nombre = "ELIMINAR_BODEGA", Modulo = "BODEGA" },

                // Módulo Caja
                new Permiso { Nombre = "INDEX_CAJA", Modulo = "CAJA" },
                new Permiso { Nombre = "CREAR_CAJA", Modulo = "CAJA" },
                new Permiso { Nombre = "EDITAR_CAJA", Modulo = "CAJA" },
                new Permiso { Nombre = "VER_CAJA", Modulo = "CAJA" },
                new Permiso { Nombre = "ELIMINAR_CAJA", Modulo = "CAJA" },

                // Módulo Categoría
                new Permiso { Nombre = "INDEX_CATEGORIA", Modulo = "CATEGORIA" },
                new Permiso { Nombre = "CREAR_CATEGORIA", Modulo = "CATEGORIA" },
                new Permiso { Nombre = "EDITAR_CATEGORIA", Modulo = "CATEGORIA" },
                new Permiso { Nombre = "VER_CATEGORIA", Modulo = "CATEGORIA" },
                new Permiso { Nombre = "ELIMINAR_CATEGORIA", Modulo = "CATEGORIA" },

                // Módulo Clientes
                new Permiso { Nombre = "INDEX_CLIENTES", Modulo = "CLIENTES" },
                new Permiso { Nombre = "CREAR_CLIENTES", Modulo = "CLIENTES" },
                new Permiso { Nombre = "EDITAR_CLIENTES", Modulo = "CLIENTES" },
                new Permiso { Nombre = "VER_CLIENTES", Modulo = "CLIENTES" },
                new Permiso { Nombre = "ELIMINAR_CLIENTES", Modulo = "CLIENTES" },

                // Módulo Compras
                new Permiso { Nombre = "INDEX_COMPRA", Modulo = "COMPRAS" },
                new Permiso { Nombre = "CREAR_COMPRAS", Modulo = "COMPRAS" },
                new Permiso { Nombre = "EDITAR_COMPRAS", Modulo = "COMPRAS" },
                new Permiso { Nombre = "VER_COMPRAS", Modulo = "COMPRAS" },
                new Permiso { Nombre = "ANULAR_COMPRA", Modulo = "COMPRAS" },

                // Módulo Facturación Electrónica
                new Permiso { Nombre = "GENERAR_FACTURA", Modulo = "FACTURACION_ELECTRONICA" },
                new Permiso { Nombre = "ANULAR_FACTURA", Modulo = "FACTURACION_ELECTRONICA" },
                new Permiso { Nombre = "CREAR_FEFSE", Modulo = "FACTURACION_ELECTRONICA" },

                // Módulo Productos
                new Permiso { Nombre = "INDEX_PRODUCTO", Modulo = "PRODUCTOS" },
                new Permiso { Nombre = "CREAR_PRODUCTOS", Modulo = "PRODUCTOS" },
                new Permiso { Nombre = "EDITAR_PRODUCTOS", Modulo = "PRODUCTOS" },
                new Permiso { Nombre = "VER_PRODUCTOS", Modulo = "PRODUCTOS" },
                new Permiso { Nombre = "ELIMINAR_PRODUCTOS", Modulo = "PRODUCTOS" },

                // Módulo Roles
                //new Permiso { Nombre = "INDEX_ROL", Modulo = "ROLES" },
                //new Permiso { Nombre = "CREAR_ROLES", Modulo = "ROLES" },
                //new Permiso { Nombre = "EDITAR_ROLES", Modulo = "ROLES" },
                //new Permiso { Nombre = "VER_ROLES", Modulo = "ROLES" },
                //new Permiso { Nombre = "ELIMINAR_ROLES", Modulo = "ROLES" },

                //Módulo Sucursales
                new Permiso { Nombre = "INDEX_SUCURSAL", Modulo = "SUCURSALES" },
                new Permiso { Nombre = "CREAR_SUCURSAL", Modulo = "SUCURSALES" },
                new Permiso { Nombre = "EDITAR_SUCURSAL", Modulo = "SUCURSALES" },
                new Permiso { Nombre = "VER_SUCURSAL", Modulo = "SUCURSALES" },
                new Permiso { Nombre = "ELIMINAR_SUCURSAL", Modulo = "SUCURSALES" },

                // Módulo Traslados
                //new Permiso { Nombre = "INDEX_TRASLADO", Modulo = "TRASLADO" },
                //new Permiso { Nombre = "CREAR_TRASLADO", Modulo = "TRASLADO" },
                //new Permiso { Nombre = "EDITAR_TRASLADO", Modulo = "TRASLADO" },
                //new Permiso { Nombre = "VER_TRASLADO", Modulo = "TRASLADO" },
                //new Permiso { Nombre = "ELIMINAR_TRASLADO", Modulo = "TRASLADO" },

                //Módulo Turnos
                new Permiso { Nombre = "INDEX_TURNO", Modulo = "TURNOS" },
                new Permiso { Nombre = "CREAR_TURNO", Modulo = "TURNOS" },
                new Permiso { Nombre = "EDITAR_TURNO", Modulo = "TURNOS" },
                new Permiso { Nombre = "VER_TURNO", Modulo = "TURNOS" },
                new Permiso { Nombre = "CERRAR_TURNO", Modulo = "TURNOS" },

                // Módulo Usuarios
                new Permiso { Nombre = "INDEX_USUARIO", Modulo = "USUARIO" },
                new Permiso { Nombre = "CREAR_USUARIO", Modulo = "USUARIO" },
                new Permiso { Nombre = "EDITAR_USUARIO", Modulo = "USUARIO" },
                new Permiso { Nombre = "VER_USUARIO", Modulo = "USUARIO" },
                new Permiso { Nombre = "ELIMINAR_USUARIO", Modulo = "USUARIO" },
                new Permiso { Nombre = "SEGURIDAD_USUARIO", Modulo = "USUARIO" },

                // Módulo Ventas
                new Permiso { Nombre = "INDEX_VENTA", Modulo = "VENTAS" },
                new Permiso { Nombre = "CREAR_VENTA", Modulo = "VENTAS" },
                new Permiso { Nombre = "IMPRIMIR_VENTA", Modulo = "VENTAS" },
                new Permiso { Nombre = "REPORTE_VENTA", Modulo = "VENTAS" },
                new Permiso { Nombre = "ANULAR_VENTA", Modulo = "VENTAS" },
                new Permiso { Nombre = "CF_VENTA", Modulo = "VENTAS" },
                new Permiso { Nombre = "CCFE_VENTA", Modulo = "VENTAS" },
                new Permiso { Nombre = "FE_VENTA", Modulo = "VENTAS" },

                
                
                // Módulo Proveedor
                new Permiso { Nombre = "INDEX_PROVEEDOR", Modulo = "PROVEEDOR" },
                new Permiso { Nombre = "CREAR_PROVEEDOR", Modulo = "PROVEEDOR" },
                new Permiso { Nombre = "EDITAR_PROVEEDOR", Modulo = "PROVEEDOR" },
                new Permiso { Nombre = "VER_PROVEEDOR", Modulo = "PROVEEDOR" },
                new Permiso { Nombre = "ELIMINAR_PROVEEDOR", Modulo = "PROVEEDOR" },

            };

                foreach (var permiso in permisos)
                {
                    if (!dbContext.Permisos.Any(p => p.Nombre == permiso.Nombre && p.Modulo == permiso.Modulo))
                    {
                        dbContext.Permisos.Add(permiso);
                    }
                }
                dbContext.SaveChanges();


                var usuarioAdmin = dbContext.Usuarios.FirstOrDefault(u => u.Email == "admindev@gmail.com");
                if (usuarioAdmin == null)
                {
                    usuarioAdmin = new Usuario
                    {
                        Nombre = "Admin",
                        Apellido = "Principal",
                        Email = "admindev@gmail.com",
                        Password = "Admin123",
                        Estado = 1,
                        DUI = "000000000",
                        IdSucursal = 1
                    };
                    dbContext.Usuarios.Add(usuarioAdmin);
                    dbContext.SaveChanges();
                }

                var permisosAsignados = dbContext.UsuarioPermisos
                    .Where(up => up.IdUsuario == usuarioAdmin.Id)
                    .Select(up => up.IdPermiso)
                    .ToList();

                foreach (var permiso in dbContext.Permisos)
                {
                    if (!permisosAsignados.Contains(permiso.Id))
                    {
                        dbContext.UsuarioPermisos.Add(new UsuarioPermiso
                        {
                            IdUsuario = usuarioAdmin.Id,
                            IdPermiso = permiso.Id
                        });
                    }
                }

            #endregion


            #region Asignación Usuario - Sucursal
            int idUsuarioAdmin = usuarioAdmin.Id;
            int idSucursalCentral = 1; 

            var usuarioSucursalAsignada = dbContext.UsuarioSucursales
                .AsNoTracking()
                .FirstOrDefault(us => us.IdUsuario == idUsuarioAdmin && us.IdSucursal == idSucursalCentral);

            if (usuarioSucursalAsignada == null)
            {
                dbContext.UsuarioSucursales.Add(new UsuarioSucursal
                {
                    IdUsuario = idUsuarioAdmin,
                    IdSucursal = idSucursalCentral
                });
                dbContext.SaveChanges();
            }

            #endregion


            #region Correlativos sucursal inicial
                Correlativo[] correlativosData = new[]
            {
                new Correlativo { Tipo = 1, Valor = 0, AliasInicio = null, UltFechaActualizacion = DateTime.Parse("2025-07-02 15:38:52"), AliasFin = null, IdSucursal = 1 },
                new Correlativo { Tipo = 2, Valor = 0, AliasInicio = "VENTA SUC 1", UltFechaActualizacion = DateTime.Parse("2025-09-16 11:41:41"), AliasFin = null, IdSucursal = 1 },
                new Correlativo { Tipo = 4, Valor = 0, AliasInicio = "VENTA-CCF", UltFechaActualizacion = DateTime.Parse("2025-08-02 21:57:02"), AliasFin = null, IdSucursal = 1 },
                new Correlativo { Tipo = 5, Valor = 0, AliasInicio = "FE SUC 1", UltFechaActualizacion = DateTime.Parse("2025-07-25 08:12:26"), AliasFin = null, IdSucursal = 1 },
                new Correlativo { Tipo = 7, Valor = 0, AliasInicio = "SUC1", UltFechaActualizacion = DateTime.Parse("2025-09-03 16:44:22"), AliasFin = null, IdSucursal = 1 },
                new Correlativo { Tipo = 8, Valor = 0, AliasInicio = "CCFE SUC1", UltFechaActualizacion = null, AliasFin = null, IdSucursal = 1 },
                new Correlativo { Tipo = 9, Valor = 0, AliasInicio = "CCFE", UltFechaActualizacion = DateTime.Parse("2025-09-11 09:28:36"), AliasFin = null, IdSucursal = 1 },
                new Correlativo { Tipo = 11, Valor = 0, AliasInicio = "NC SUC 1", UltFechaActualizacion = null, AliasFin = null, IdSucursal = 1 }
            };

                var correlativosToInsert = new List<Correlativo>();

                foreach (var c in correlativosData)
            {
                bool existe = dbContext.Correlativos
                    .AsNoTracking()
                    .Any(x => x.Tipo == c.Tipo && x.IdSucursal == c.IdSucursal);

                if (!existe)
                {
                    correlativosToInsert.Add(new Correlativo
                    {
                        Tipo = c.Tipo,
                        Valor = c.Valor,
                        AliasInicio = c.AliasInicio,
                        AliasFin = c.AliasFin,
                        UltFechaActualizacion = c.UltFechaActualizacion,
                        IdSucursal = c.IdSucursal
                    });
                }
            }

                dbContext.Correlativos.AddRange(correlativosToInsert);
                dbContext.SaveChanges();

                #endregion
            }

        }
 }    

