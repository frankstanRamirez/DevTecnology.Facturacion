using DevTecnology.Facturacion.AppWebMVC.Models.Menu;
using Microsoft.AspNetCore.Mvc;
using static QRCoder.PayloadGenerator;

namespace DevTecnology.Facturacion.AppWebMVC.Views
{
   public class MenuViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var menu = InicializarMenu();
            var userClaims = HttpContext.User.Claims
                .Where(c => c.Type == "Permiso")
                .Select(c => c.Value)
                .ToList();

            foreach (var m in menu)
            {
                m.SubMenu = m.SubMenu.Where(s => userClaims.Contains(s.Permiso)).ToList();
            }

            menu = menu.Where(m => m.SubMenu.Any()).ToList();

            return View(menu);
        }

        private List<MenuDTO> InicializarMenu()
        {
            return new List<MenuDTO>
    {
        // === MÓDULO DE VENTAS ===
        new MenuDTO
        {
            Nombre = "Ventas",
            Icono = "fas fa-cash-register",
            SubMenu = new List<SubMenuDTO>
            {
                
                new SubMenuDTO
                {
                    Nombre = "CF",
                    Url = Url.Action("Create", "Venta", new { id = 0, accion = 1 }),
                    Permiso = "CF_VENTA",
                    Icono = "fas fa-receipt me-2"
                },
                new SubMenuDTO
                {
                    Nombre = "CCFE",
                    Url = Url.Action("ccfe","Venta"),
                    Permiso = "CCFE_VENTA",
                    Icono = "fas fa-file-signature me-2"
                },
                new SubMenuDTO
                {
                    Nombre = "Ventas",
                    Url = Url.Action("Index","Venta"),
                    Permiso = "INDEX_VENTA",
                    Icono = "fas fa-chart-line me-2"
                },

                new SubMenuDTO
                {
                    Nombre = "Reporte",
                    Url = Url.Action("Ventas","Venta"),
                    Permiso = "VENTA_REPORTE",
                    Icono = "fas fa-chart-line me-2"
                },
                new SubMenuDTO
                {
                    Nombre = "Clientes",
                    Url = Url.Action("Index","Cliente"),
                    Permiso = "INDEX_CLIENTES",
                    Icono = "fas fa-users me-2"
                }
            }
        },
          new MenuDTO
        {
            Nombre = "Fact. Electrónica",
            Icono = "fas fa-receipt",            
            SubMenu = new List<SubMenuDTO>
            {
                new SubMenuDTO
                {
                    Nombre = "FE",
                    Url = Url.Action("Index", "Fe", new { id = 0, accion = 1 }),
                    Permiso = "FE_VENTA",
                    Icono = "fas fa-file-invoice me-2"
                },
                new SubMenuDTO
                {
                    Nombre = "CF",
                    Url = Url.Action("Create", "Venta", new { id = 0, accion = 1 }),
                    Permiso = "CF_VENTA",
                    Icono = "fas fa-receipt me-2"
                },
                new SubMenuDTO
                {
                    Nombre = "CCFE",
                    Url = Url.Action("ccfe","Venta"),
                    Permiso = "CCFE_VENTA",
                    Icono = "fas fa-file-signature me-2"
                },
                new SubMenuDTO
                {
                    Nombre = "FE Sujeto Excluido",
                    Url = Url.Action("Create","FEFSE"),
                    Permiso = "CREAR_FEFSE",
                    Icono = "fas fa-id-card me-2"
                },
                new SubMenuDTO
                {
                    Nombre = "Sujeto Excluido",
                    Url = Url.Action("Index","SujetoExcluido"),
                    Permiso = "CREAR_FEFSE",
                    Icono = "fas fa-id-card me-2"
                }
            }
        },

        // === MÓDULO DE COMPRAS ===
        new MenuDTO
        {
            Nombre = "Compras",
            Icono = "fas fa-cart-plus",
            SubMenu = new List<SubMenuDTO>
            {
                new SubMenuDTO
                {
                    Nombre = "Compras",
                    Url = Url.Action("Index","Compra"),
                    Permiso = "INDEX_COMPRA",
                    Icono = "fas fa-shopping-bag me-2"
                },
                new SubMenuDTO
                {
                    Nombre = "Proveedor",
                    Url = Url.Action("Index","Proveedor"),
                    Permiso = "INDEX_PROVEEDOR",
                    Icono = "fas fa-truck me-2"
                }

            }
        },

        // === MÓDULO DE INVENTARIO ===
        new MenuDTO
        {
            Nombre = "Inventario",
            Icono = "fas fa-boxes",
            SubMenu = new List<SubMenuDTO>
            {
                new SubMenuDTO
                {
                    Nombre = "Productos",
                    Url = Url.Action("Index","Producto"),
                    Permiso = "INDEX_PRODUCTO",
                    Icono = "fas fa-box me-2"
                },
                new SubMenuDTO
                {
                    Nombre = "Categorías",
                    Url = Url.Action("Index","Categoria"),
                    Permiso = "INDEX_CATEGORIA",
                    Icono = "fas fa-tags me-2"
                },
                new SubMenuDTO
                {
                    Nombre = "Sucursales",
                    Url = Url.Action("Index","Sucursal"),
                    Permiso = "INDEX_SUCURSAL",
                    Icono = "fas fa-store me-2"
                },
            new SubMenuDTO
            {
                Nombre = "Reporte Inventario",
                Url = Url.Action("Index","Inventario"),
                Permiso = "REPORTE_INVENTARIO",
                Icono = "fas fa-file-alt me-2"
            },
            new SubMenuDTO
            {
                 Nombre="Ajuste Inventario",
                 Url=Url.Action("Index","Ajuste"),
                 Permiso="INDEX_AJUSTE",
                 Icono="fas fa-sliders-h me-2"
            },
            new SubMenuDTO
            {
                Nombre = "Kardex",
                Url = Url.Action("Kardex", "Inventario"),
                Permiso = "INDEX_KARDEX",
                Icono = "fas fa-clipboard-list me-2"
            },

            }

        },

        // === MÓDULO DE CAJA ===
        new MenuDTO
        {
            Nombre = "Caja",
            Icono = "fas fa-cash-register",
            SubMenu = new List<SubMenuDTO>
            {
                new SubMenuDTO
                {
                    Nombre = "Caja",
                    Url = Url.Action("Index","Caja"),
                    Permiso = "INDEX_CAJA",
                    Icono = "fas fa-wallet me-2"
                },
                new SubMenuDTO
                {
                    Nombre = "Turnos Caja",
                    Url = Url.Action("Index","Turnoscaja"),
                    Permiso = "INDEX_TURNO",
                    Icono = "fas fa-user-clock me-2"
                },
                new SubMenuDTO
                {
                    Nombre = "Arqueo Caja",
                    Url = Url.Action("Index","ArqueoCaja"),
                    Permiso = "INDEX_ARQUEO_CAJA",
                    Icono = "fas fa-coins me-2"
                }
            }
        },
           // === MÓDULO DE BODEGA ===
            new MenuDTO
        {
            Nombre = "Bodega",
            Icono = "fas fa-warehouse",
            SubMenu = new List<SubMenuDTO>
            {
                new SubMenuDTO
                {
                    Nombre = "Bodega",
                    Url = Url.Action("Index","Bodega"),
                    Permiso = "INDEX_BODEGA",
                    Icono = "fas fa-user-lock me-2"
                },
                 new SubMenuDTO
                {
                    Nombre = "Traslado Bodega",
                    Url = Url.Action("Index","Trasladobodega"),
                    Permiso = "INDEX_TRASLADO",
                    Icono = "fas fa-truck-loading me-2"
                },
            }
        },


        // === MÓDULO DE SEGURIDAD ===
        new MenuDTO
        {
            Nombre = "Seguridad",
            Icono = "fas fa-shield-alt",
            SubMenu = new List<SubMenuDTO>
            {
                new SubMenuDTO
                {
                    Nombre = "Usuarios",
                    Url = Url.Action("Index","Usuario"),
                    Permiso = "INDEX_USUARIO",
                    Icono = "fas fa-user-lock me-2"
                },
                new SubMenuDTO
                {
                    Nombre = "Roles",
                    Url = Url.Action("Index","Rol"),
                    Permiso = "INDEX_ROL",
                    Icono = "fas fa-user-tag me-2"
                }
            }
        }
    };
        }
    }
}
