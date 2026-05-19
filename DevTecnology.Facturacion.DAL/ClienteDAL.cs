
using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.ClienteDTOs;
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace DevTecnology.Facturacion.DAL
{
    internal class ClienteDAL : IClienteBL
    {
        readonly ASCOBRADbContext dbContext;
        public ClienteDAL(ASCOBRADbContext context) => dbContext = context;

        internal IQueryable<Cliente> QuerySelect(IQueryable<Cliente> pQuery, ClienteBuscarDTO pCliente)
        {
            if (!string.IsNullOrWhiteSpace(pCliente.Dui_Cliente_Like))
                pQuery = pQuery.Where(s => s.DUI.Contains(pCliente.Dui_Cliente_Like));

            if (!string.IsNullOrWhiteSpace(pCliente.Nombre_Cliente_Like))
                pQuery = pQuery.Where(s => s.Nombre.Contains(pCliente.Nombre_Cliente_Like));

            if (!string.IsNullOrWhiteSpace(pCliente.Apellido_Cliente_Like))
                pQuery = pQuery.Where(s => s.Apellido.Contains(pCliente.Apellido_Cliente_Like));

            if (pCliente.TipoCliente != null)
                pQuery = pQuery.Where(s => s.TipoCliente == pCliente.TipoCliente);

            if (!string.IsNullOrWhiteSpace(pCliente.Telefono))
                pQuery = pQuery.Where(s => s.ClienteTelefono.Any(t => t.Telefono.Contains(pCliente.Telefono)));

            if (pCliente.Estado_Like > 0)
                pQuery = pQuery.Where(s => s.Estado == pCliente.Estado_Like);


            pQuery = pQuery.OrderByDescending(s => s.Id).AsQueryable();

            if (pCliente.Take > 0)
                pQuery = pQuery.Skip(pCliente.Skip).Take(pCliente.Take).AsQueryable();

            return pQuery;
        }



        public async Task<PaginacionOutputDTO<List<ClienteMantDTO>>> BuscarAsync(ClienteBuscarDTO pClienteBuscarDTO)
        {
            var result = new PaginacionOutputDTO<List<ClienteMantDTO>>();
            result.Data = new List<ClienteMantDTO>();

            var select = dbContext.Clientes
                        .Include(c => c.ClienteTelefono)
                        .AsQueryable();



            if (pClienteBuscarDTO.Estado_Like == 0 || pClienteBuscarDTO.Estado_Like == 1)
            {
                // Filtrar clientes según el estado (1 = activo, 0 = inactivo)
                select = select.Where(c => c.Estado == pClienteBuscarDTO.Estado_Like);
            }

            select = QuerySelect(select, pClienteBuscarDTO);



            var clientes = await select.ToListAsync();

            if (clientes.Count > 0)
            {


                clientes.ForEach(s => result.Data.Add(new ClienteMantDTO
                {
                    Id = s.Id,
                    DUI = s.DUI,
                    Nombre = s.Nombre,
                    Apellido = s.Apellido,
                    Domicilio = s.Domicilio,
                    Departamento = s.Departamento,
                    Correlativo = s.Correlativo,
                    Email = s.Email,
                    NIT = s.NIT,
                    NRC = s.NRC,
                    IdCodActividad = s.IdCodActividad,
                    DescActividad = s.DescActividad,
                    NombreComercial = s.NombreComercial,
                    Municipio = s.Municipio,
                    Complemento = s.Complemento,
                    TipoCliente = s.TipoCliente,
                    Estado = s.Estado,
                    Telefono = s.ClienteTelefono
                    .Select(t => new ClienteTelefonoMantDTO
                    {
                        Id = t.Id,
                        Telefono = t.Telefono,
                        IdCliente = t.IdCliente
                    }).ToList()


                }));
            }

            return result;
        }


        public async Task<int> CrearAsync(ClienteMantDTO pClienteMantDTO)
        {
            // Solo validar Nombre si es cliente natural (TipoCliente 0)
            if (pClienteMantDTO.TipoCliente == 0 &&
                !string.Equals(pClienteMantDTO.Nombre, "Clientes Varios", StringComparison.OrdinalIgnoreCase))
            {
                // Validaciones para clientes naturales
                if (!string.IsNullOrWhiteSpace(pClienteMantDTO.DUI))
                {
                    bool clienteExistente = await dbContext.Clientes
                        .AnyAsync(c => c.DUI == pClienteMantDTO.DUI);
                    if (clienteExistente) return 0;
                }
            }

            // Validación para contribuyente (TipoCliente 1)
            if (pClienteMantDTO.TipoCliente == 1)
            {
                if (!string.IsNullOrWhiteSpace(pClienteMantDTO.NIT))
                {
                    bool clienteExistenteCon = await dbContext.Clientes
                        .AnyAsync(c => c.NIT == pClienteMantDTO.NIT);
                    if (clienteExistenteCon) return 0;
                }
            }

            pClienteMantDTO = await UpdateCorrelativo(pClienteMantDTO, true);

            Cliente cliente = new Cliente()
            {
                Correlativo = pClienteMantDTO.Correlativo,
                DUI = pClienteMantDTO.DUI,
                Nombre = pClienteMantDTO.Nombre,
                Apellido = pClienteMantDTO.Apellido,
                Domicilio = pClienteMantDTO.Domicilio,
                Departamento = pClienteMantDTO.Departamento,
                Email = pClienteMantDTO.Email,
                NIT = pClienteMantDTO.NIT,
                NRC = pClienteMantDTO.NRC,
                IdCodActividad = pClienteMantDTO.IdCodActividad,
                DescActividad = pClienteMantDTO.DescActividad,
                NombreComercial = pClienteMantDTO.NombreComercial,
                Municipio = pClienteMantDTO.Municipio,
                Complemento = pClienteMantDTO.ClienteDireccion[0].Direccion,
                TipoCliente = (byte)pClienteMantDTO.TipoCliente,
                Estado = 1,
                ClienteTelefono = pClienteMantDTO.Telefono?
                    .Where(t => !string.IsNullOrWhiteSpace(t.Telefono))
                    .Select(t => new ClienteTelefono { Telefono = t.Telefono })
                    .ToList() ?? new List<ClienteTelefono>(),
                ClienteDireccion = pClienteMantDTO.ClienteDireccion?
                    .Where(d => !string.IsNullOrWhiteSpace(d.Direccion))
                    .Select(d => new ClienteDireccion { Direccion = d.Direccion })
                    .ToList() ?? new List<ClienteDireccion>()
            };

            CRUDClienteDireccion(pClienteMantDTO, cliente);
            CRUDClienteTelefono(pClienteMantDTO, cliente);

            dbContext.Add(cliente);
            return await dbContext.SaveChangesAsync();
        }


        public async Task<bool> VerificarExistenciaClienteAsync(ClienteMantDTO pClienteMantDTO)
        {
            return await dbContext.Clientes.AnyAsync(c => c.DUI == pClienteMantDTO.DUI);
        }


        public async Task<int> EliminarAsync(ClienteMantDTO pClienteMantDTO)
        {
            var cliente = await dbContext.Clientes
                .Include(s => s.ClienteTelefono)
                .Include(s => s.ClienteDireccion)
                .FirstOrDefaultAsync(s => s.Id == pClienteMantDTO.Id);

            if (cliente != null && cliente.Id != 0)
            {
                cliente.Estado = 0;
                dbContext.Clientes.Update(cliente);
                return await dbContext.SaveChangesAsync();
            }

            return 0;
        }



        public async Task<int> ModificarAsync(ClienteMantDTO pClienteMantDTO)
        {
            var cliente = await dbContext.Clientes.Where(s => s.Id == pClienteMantDTO.Id)
                .Include(s => s.ClienteTelefono)
                .Include(s => s.ClienteDireccion)
                .FirstOrDefaultAsync();
            if (cliente != null && cliente.Id != 0)
            {
                cliente.Correlativo = pClienteMantDTO.Correlativo;
                cliente.DUI = pClienteMantDTO.DUI;
                cliente.Nombre = pClienteMantDTO.Nombre;
                cliente.Apellido = pClienteMantDTO.Apellido;
                cliente.Departamento = pClienteMantDTO.Departamento;
                cliente.Domicilio = pClienteMantDTO.Domicilio;
                cliente.Email = pClienteMantDTO.Email;
                cliente.NIT = pClienteMantDTO.NIT;
                cliente.NRC = pClienteMantDTO.NRC;
                cliente.IdCodActividad = string.IsNullOrEmpty(pClienteMantDTO.IdCodActividad?.ToString())
                    ? null
                    : pClienteMantDTO.IdCodActividad;
                cliente.DescActividad = pClienteMantDTO.DescActividad;
                cliente.NombreComercial = pClienteMantDTO.NombreComercial;
                cliente.Municipio = pClienteMantDTO.Municipio;
                cliente.Complemento = pClienteMantDTO.Complemento;
                cliente.TipoCliente = (byte)pClienteMantDTO.TipoCliente;

                CRUDClienteDireccion(pClienteMantDTO, cliente);
                CRUDClienteTelefono(pClienteMantDTO, cliente);

                dbContext.Update(cliente);
                return await dbContext.SaveChangesAsync();
            }
            else
                return 0;
        }

        public async Task<ClienteMantDTO> ObtenerPorIdAsync(ClienteMantDTO pClienteMantDTO)
        {
            var cliente = await dbContext.Clientes.Where(s => s.Id == pClienteMantDTO.Id)
                .Include(s => s.ClienteTelefono)
                .Include(s => s.ClienteDireccion)
                .FirstOrDefaultAsync();
            if (cliente != null && cliente.Id != 0)
            {
                return new ClienteMantDTO
                {
                    Id = cliente.Id,
                    DUI = cliente.DUI,
                    Nombre = cliente.Nombre,
                    Apellido = cliente.Apellido,
                    Domicilio = cliente.Domicilio,
                    Departamento = cliente.Departamento,
                    Correlativo = cliente.Correlativo,
                    Email = cliente.Email,
                    NIT = cliente.NIT,
                    NRC = cliente.NRC,
                    IdCodActividad = cliente.IdCodActividad,
                    DescActividad = cliente.DescActividad,
                    NombreComercial = cliente.NombreComercial,
                    Municipio = cliente.Municipio,
                    Complemento = cliente.Complemento,
                    TipoCliente = cliente.TipoCliente,
                    Telefono = SetClienteTelefono(cliente),
                    ClienteDireccion = SetClienteDireccion(cliente)
                };
            }
            else
                return new ClienteMantDTO();
        }


        private List<ClienteTelefonoMantDTO> SetClienteTelefono(Cliente pCliente)
        {
            if (pCliente.ClienteTelefono != null)
            {
                var list = new List<ClienteTelefonoMantDTO>();
                pCliente.ClienteTelefono.ForEach(s => list.Add(new ClienteTelefonoMantDTO
                {
                    Id = s.Id,
                    IdCliente = s.IdCliente,
                    Telefono = s.Telefono
                }));
                return list;
            }
            else
                return new List<ClienteTelefonoMantDTO>();
        }
        private List<ClienteDireccionMantDTO> SetClienteDireccion(Cliente pCliente)
        {
            if (pCliente.ClienteDireccion != null)
            {
                var list = new List<ClienteDireccionMantDTO>();
                pCliente.ClienteDireccion.ForEach(s => list.Add(new ClienteDireccionMantDTO
                {
                    Id = s.Id,
                    IdCliente = s.IdCliente,
                    Direccion = s.Direccion
                }));
                return list;
            }
            else
                return new List<ClienteDireccionMantDTO>();
        }

        public async Task<ClienteMantDTO> ObtenerPorDUIAsync(ClienteMantDTO pClienteMantDTO)
        {
            var cliente = await dbContext.Clientes.FirstOrDefaultAsync(s => s.DUI == pClienteMantDTO.DUI);
            if (cliente != null && cliente.DUI != null)
            {
                return new ClienteMantDTO
                {
                    Id = cliente.Id,
                    DUI = cliente.DUI,
                    Nombre = cliente.Nombre,
                    Apellido = cliente.Apellido,
                    Domicilio = cliente.Domicilio,
                    Departamento = cliente.Departamento,
                    Email = cliente.Email,
                    NIT = cliente.NIT,
                    NRC = cliente.NRC,
                    IdCodActividad = cliente.IdCodActividad,
                    DescActividad = cliente.DescActividad,
                    NombreComercial = cliente.NombreComercial,
                    Municipio = cliente.Municipio,
                    Complemento = cliente.Complemento,
                    TipoCliente = cliente.TipoCliente
                };
            }
            else
                return new ClienteMantDTO();
        }




        private int CRUDClienteTelefono(ClienteMantDTO pClienteDTO, Cliente pCliente)
        {
            int results = 0;
            Action<List<ClienteTelefonoMantDTO>> agregarClienteTelefono = (List<ClienteTelefonoMantDTO> pClienteTelefonoes) =>
            {
                if (pCliente.ClienteTelefono == null)
                    pCliente.ClienteTelefono = new List<ClienteTelefono>();

                foreach (var s in pClienteTelefonoes)
                {
                    if (!string.IsNullOrWhiteSpace(s.Telefono))
                    {
                        results++;
                        pCliente.ClienteTelefono.Add(new ClienteTelefono()
                        {
                            Telefono = s.Telefono,
                            IdCliente = pCliente.Id
                        });
                    }
                }
            };
            Action<List<ClienteTelefonoMantDTO>> modificarClienteTelefono = async (List<ClienteTelefonoMantDTO> pClienteTelefonoes) =>
            {
                if (pCliente.ClienteTelefono != null)
                {
                    foreach (var item in pClienteTelefonoes)
                    {
                        var find = pCliente.ClienteTelefono.Find(s => s.Id == item.Id);
                        find.Telefono = item.Telefono;
                        results++;
                    }
                }
            };
            Action<List<ClienteTelefonoMantDTO>> eliminarClienteTelefono = async (List<ClienteTelefonoMantDTO> pClienteTelefonoes) =>
            {
                if (pCliente.ClienteTelefono != null)
                {
                    foreach (var item in pClienteTelefonoes)
                    {
                        var find = pCliente.ClienteTelefono.Find(s => s.Id == item.Id);
                        pCliente.ClienteTelefono.Remove(find);

                    }
                }
            };

            if (pClienteDTO.Telefono != null && pClienteDTO.Telefono.Count > 0)

            {
                var clienteTelefonoes_Nuevo = pClienteDTO.Telefono.Where(s => s.Accion_aux == (byte)Actions_enum.NUEVO).ToList();
                if (clienteTelefonoes_Nuevo != null && clienteTelefonoes_Nuevo.Count > 0)
                    agregarClienteTelefono(pClienteDTO.Telefono);
                var clienteTelefonoes_Modificar = pClienteDTO.Telefono.Where(s => s.Accion_aux == (byte)Actions_enum.MODIFICAR).ToList();
                if (clienteTelefonoes_Modificar != null && clienteTelefonoes_Modificar.Count > 0)
                    modificarClienteTelefono(clienteTelefonoes_Modificar);
                var clienteTelefonoes_Eliminar = pClienteDTO.Telefono.Where(s => s.Accion_aux == (byte)Actions_enum.ELIMINAR).ToList();
                if (clienteTelefonoes_Eliminar != null && clienteTelefonoes_Eliminar.Count > 0)
                    eliminarClienteTelefono(clienteTelefonoes_Eliminar);
            }
            return results;
        }

        private int CRUDClienteDireccion(ClienteMantDTO pClienteDTO, Cliente pCliente)
        {
            int results = 0;
            Action<List<ClienteDireccionMantDTO>> agregarClienteDireccion = (List<ClienteDireccionMantDTO> pClienteDirecciones) =>
            {
                if (pCliente.ClienteDireccion == null)
                    pCliente.ClienteDireccion = new List<ClienteDireccion>();

                foreach (var s in pClienteDirecciones)
                {
                    if (
                        !string.IsNullOrWhiteSpace(s.Direccion)

                        )
                    {
                        results++;
                        pCliente.ClienteDireccion.Add(new ClienteDireccion()
                        {
                            Direccion = s.Direccion,
                            IdCliente = pCliente.Id
                        });
                    }
                }
            };



            Action<List<ClienteDireccionMantDTO>> modificarClienteDireccion = async (List<ClienteDireccionMantDTO> pClienteDirecciones) =>
            {
                if (pCliente.ClienteDireccion != null)
                {
                    foreach (var item in pClienteDirecciones)
                    {
                        var find = pCliente.ClienteDireccion.Find(s => s.Id == item.Id);
                        find.Direccion = item.Direccion;
                        results++;
                    }
                }
            };
            Action<List<ClienteDireccionMantDTO>> eliminarClienteDireccion = async (List<ClienteDireccionMantDTO> pClienteDirecciones) =>
            {
                if (pCliente.ClienteDireccion != null)
                {
                    foreach (var item in pClienteDirecciones)
                    {
                        var find = pCliente.ClienteDireccion.Find(s => s.Id == item.Id);
                        pCliente.ClienteDireccion.Remove(find);

                    }
                }
            };


            if (pClienteDTO.ClienteDireccion != null && pClienteDTO.ClienteDireccion.Count > 0)
            {
                var clienteDirecciones_Nuevo = pClienteDTO.ClienteDireccion.Where(s => s.Accion_aux == (byte)Actions_enum.NUEVO).ToList();
                if (clienteDirecciones_Nuevo != null && clienteDirecciones_Nuevo.Count > 0)
                    agregarClienteDireccion(pClienteDTO.ClienteDireccion);
                var clienteDirecciones_Modificar = pClienteDTO.ClienteDireccion.Where(s => s.Accion_aux == (byte)Actions_enum.MODIFICAR).ToList();
                if (clienteDirecciones_Modificar != null && clienteDirecciones_Modificar.Count > 0)
                    modificarClienteDireccion(clienteDirecciones_Modificar);
                var clienteDirecciones_Eliminar = pClienteDTO.ClienteDireccion.Where(s => s.Accion_aux == (byte)Actions_enum.ELIMINAR).ToList();
                if (clienteDirecciones_Eliminar != null && clienteDirecciones_Eliminar.Count > 0)
                    eliminarClienteDireccion(clienteDirecciones_Eliminar);
            }
            return results;
        }

        public async Task<List<DepartamentoDTO>> ObtenerDepartamentosAsync()
        {
            var departamentos = new List<DepartamentoDTO>
              {
               new DepartamentoDTO { Id = 1, Nombre = "Ahuachapán",Codigo="01" },
                new DepartamentoDTO { Id = 2, Nombre = "Cabañas", Codigo = "09" },
                new DepartamentoDTO { Id = 3, Nombre = "Chalatenango", Codigo = "04" },
                new DepartamentoDTO { Id = 4, Nombre = "Cuscatlán", Codigo = "07" },
                new DepartamentoDTO { Id = 5, Nombre = "La Libertad", Codigo = "05" },
                new DepartamentoDTO { Id = 6, Nombre = "La Paz", Codigo = "08" },
                new DepartamentoDTO { Id = 7, Nombre = "La Unión", Codigo = "14" },
                new DepartamentoDTO { Id = 8, Nombre = "Morazán", Codigo = "13" },
                new DepartamentoDTO { Id = 9, Nombre = "San Miguel", Codigo = "12"  },
                new DepartamentoDTO { Id = 10, Nombre = "San Salvador", Codigo = "06"  },
                new DepartamentoDTO { Id = 11, Nombre = "San Vicente", Codigo = "10"  },
                new DepartamentoDTO { Id = 12, Nombre = "Santa Ana",Codigo="02" },
                new DepartamentoDTO { Id = 13, Nombre = "Sonsonate",Codigo="03" },
                new DepartamentoDTO { Id = 14, Nombre = "Usulután", Codigo = "11"  }
              };

            return await Task.FromResult(departamentos);
        }
        public async Task<List<MunicipioDTO>> ObtenerMunicipiosPorDepartamentoAsync(string pDep)
        {
            var municipios = new List<MunicipioDTO>();

            if (pDep == "Ahuachapán") // Ahuachapán #01
            {
                //norte 13
                municipios.Add(new MunicipioDTO { Id = 3, Nombre = "Atiquizaya", DepartamentoId = 01, Codigo = "13" });
                municipios.Add(new MunicipioDTO { Id = 5, Nombre = "El Refugio", DepartamentoId = 01, Codigo = "13" });
                municipios.Add(new MunicipioDTO { Id = 9, Nombre = "San Lorenzo", DepartamentoId = 01, Codigo = "13" });
                municipios.Add(new MunicipioDTO { Id = 12, Nombre = "Turín", DepartamentoId = 01, Codigo = "13" });

                // centro 14
                municipios.Add(new MunicipioDTO { Id = 1, Nombre = "Ahuachapán", DepartamentoId = 01, Codigo = "14" });
                municipios.Add(new MunicipioDTO { Id = 2, Nombre = "Apaneca", DepartamentoId = 01, Codigo = "14" });
                municipios.Add(new MunicipioDTO { Id = 4, Nombre = "Concepción de Ataco", DepartamentoId = 01, Codigo = "14" });
                municipios.Add(new MunicipioDTO { Id = 11, Nombre = "Tacuba", DepartamentoId = 01, Codigo = "14" });

                // sur 15
                municipios.Add(new MunicipioDTO { Id = 6, Nombre = "Guaymango", DepartamentoId = 01, Codigo = "15" });
                municipios.Add(new MunicipioDTO { Id = 7, Nombre = "Jujutla", DepartamentoId = 01, Codigo = "15" });
                municipios.Add(new MunicipioDTO { Id = 8, Nombre = "San Francisco Menéndez", DepartamentoId = 01, Codigo = "15" });
                municipios.Add(new MunicipioDTO { Id = 10, Nombre = "San Pedro Puxtla", DepartamentoId = 01, Codigo = "15" });
            }
            else if (pDep == "Cabañas") // Cabañas #09
            {
                // oeste 10
                municipios.Add(new MunicipioDTO { Id = 1, Nombre = "Cinquera", DepartamentoId = 09, Codigo = "10" });
                municipios.Add(new MunicipioDTO { Id = 4, Nombre = "Ilobasco", DepartamentoId = 09, Codigo = "10" });
                municipios.Add(new MunicipioDTO { Id = 5, Nombre = "Jutiapa", DepartamentoId = 09, Codigo = "10" });
                municipios.Add(new MunicipioDTO { Id = 8, Nombre = "Tejutepeque", DepartamentoId = 09, Codigo = "10" });

                // este 11
                municipios.Add(new MunicipioDTO { Id = 2, Nombre = "Dolores", DepartamentoId = 09, Codigo = "11" });
                municipios.Add(new MunicipioDTO { Id = 3, Nombre = "Guacotecti", DepartamentoId = 09, Codigo = "11" });
                municipios.Add(new MunicipioDTO { Id = 6, Nombre = "San Isidro", DepartamentoId = 09, Codigo = "11" });
                municipios.Add(new MunicipioDTO { Id = 7, Nombre = "Sensuntepeque", DepartamentoId = 09, Codigo = "11" });
                municipios.Add(new MunicipioDTO { Id = 9, Nombre = "Victoria", DepartamentoId = 09, Codigo = "11" });
            }
            else if (pDep == "Chalatenango") // Chalatenango #04
            {
                // norte 34
                municipios.Add(new MunicipioDTO { Id = 5, Nombre = "Citalá", DepartamentoId = 04, Codigo = "34" });
                municipios.Add(new MunicipioDTO { Id = 26, Nombre = "San Ignacio", DepartamentoId = 04, Codigo = "34" });
                municipios.Add(new MunicipioDTO { Id = 12, Nombre = "La Palma", DepartamentoId = 04, Codigo = "34" });

                // centro 35
                municipios.Add(new MunicipioDTO { Id = 1, Nombre = "Agua Caliente", DepartamentoId = 04, Codigo = "35" });
                municipios.Add(new MunicipioDTO { Id = 8, Nombre = "Dulce Nombre de María", DepartamentoId = 04, Codigo = "35" });
                municipios.Add(new MunicipioDTO { Id = 10, Nombre = "El Paraíso", DepartamentoId = 04, Codigo = "35" });
                municipios.Add(new MunicipioDTO { Id = 13, Nombre = "La Reina", DepartamentoId = 04, Codigo = "35" });
                municipios.Add(new MunicipioDTO { Id = 17, Nombre = "Nueva Concepción", DepartamentoId = 04, Codigo = "35" });
                municipios.Add(new MunicipioDTO { Id = 23, Nombre = "San Fernando", DepartamentoId = 04, Codigo = "35" });
                municipios.Add(new MunicipioDTO { Id = 25, Nombre = "San Francisco Morazán", DepartamentoId = 04, Codigo = "35" });
                municipios.Add(new MunicipioDTO { Id = 32, Nombre = "San Rafael", DepartamentoId = 04, Codigo = "35" });
                municipios.Add(new MunicipioDTO { Id = 33, Nombre = "Santa Rita", DepartamentoId = 04, Codigo = "35" });
                municipios.Add(new MunicipioDTO { Id = 14, Nombre = "Tejutla", DepartamentoId = 04, Codigo = "35" });

                // sur 36

                municipios.Add(new MunicipioDTO { Id = 2, Nombre = "Arcatao", DepartamentoId = 04, Codigo = "36" });
                municipios.Add(new MunicipioDTO { Id = 3, Nombre = "Azacualpa", DepartamentoId = 04, Codigo = "36" });
                municipios.Add(new MunicipioDTO { Id = 4, Nombre = "Chalatenango", DepartamentoId = 04, Codigo = "36" });
                municipios.Add(new MunicipioDTO { Id = 6, Nombre = "Comalapa", DepartamentoId = 04, Codigo = "36" });
                municipios.Add(new MunicipioDTO { Id = 7, Nombre = "Concepción Quezaltepeque", DepartamentoId = 04, Codigo = "36" });
                municipios.Add(new MunicipioDTO { Id = 9, Nombre = "El Carrizal", DepartamentoId = 04, Codigo = "36" });
                municipios.Add(new MunicipioDTO { Id = 11, Nombre = "La Laguna", DepartamentoId = 04, Codigo = "36" });
                municipios.Add(new MunicipioDTO { Id = 15, Nombre = "Las Vueltas", DepartamentoId = 04, Codigo = "36" });
                municipios.Add(new MunicipioDTO { Id = 16, Nombre = "Nombre de Jesús", DepartamentoId = 04, Codigo = "36" });
                municipios.Add(new MunicipioDTO { Id = 18, Nombre = "Nueva Trinidad", DepartamentoId = 04, Codigo = "36" });
                municipios.Add(new MunicipioDTO { Id = 19, Nombre = "Ojos de Agua", DepartamentoId = 04, Codigo = "36" });
                municipios.Add(new MunicipioDTO { Id = 20, Nombre = "Potonico", DepartamentoId = 04, Codigo = "36" });
                municipios.Add(new MunicipioDTO { Id = 21, Nombre = "San Antonio de la Cruz", DepartamentoId = 04, Codigo = "36" });
                municipios.Add(new MunicipioDTO { Id = 22, Nombre = "San Antonio Los Ranchos", DepartamentoId = 04, Codigo = "36" });
                municipios.Add(new MunicipioDTO { Id = 24, Nombre = "San Francisco Lempa", DepartamentoId = 04, Codigo = "36" });
                municipios.Add(new MunicipioDTO { Id = 27, Nombre = "San Isidro Labrador", DepartamentoId = 04, Codigo = "36" });
                municipios.Add(new MunicipioDTO { Id = 28, Nombre = "San José Cancasque", DepartamentoId = 04, Codigo = "36" });
                municipios.Add(new MunicipioDTO { Id = 29, Nombre = "San José Las Flores", DepartamentoId = 04, Codigo = "36" });
                municipios.Add(new MunicipioDTO { Id = 30, Nombre = "San Luis del Carmen", DepartamentoId = 04, Codigo = "36" });
                municipios.Add(new MunicipioDTO { Id = 31, Nombre = "San Miguel de Mercedes", DepartamentoId = 04, Codigo = "36" });

            }
            else if (pDep == "Cuscatlán") //Cuscatlan #07
            {
                // norte 17
                municipios.Add(new MunicipioDTO { Id = 6, Nombre = "Oratorio de Concepción", DepartamentoId = 07, Codigo = "17" });
                municipios.Add(new MunicipioDTO { Id = 7, Nombre = "San Bartolomé Perulapía", DepartamentoId = 07, Codigo = "17" });
                municipios.Add(new MunicipioDTO { Id = 9, Nombre = "San José Guayabal", DepartamentoId = 07, Codigo = "17" });
                municipios.Add(new MunicipioDTO { Id = 10, Nombre = "San Pedro Perulapán", DepartamentoId = 07, Codigo = "17" });
                municipios.Add(new MunicipioDTO { Id = 15, Nombre = "Suchitoto", DepartamentoId = 07, Codigo = "17" });

                // sur 18
                municipios.Add(new MunicipioDTO { Id = 1, Nombre = "Candelaria", DepartamentoId = 07, Codigo = "18" });
                municipios.Add(new MunicipioDTO { Id = 2, Nombre = "Cojutepeque", DepartamentoId = 07, Codigo = "18" });
                municipios.Add(new MunicipioDTO { Id = 3, Nombre = "El Carmen", DepartamentoId = 07, Codigo = "18" });
                municipios.Add(new MunicipioDTO { Id = 4, Nombre = "El Rosario", DepartamentoId = 07, Codigo = "18" });
                municipios.Add(new MunicipioDTO { Id = 5, Nombre = "Monte San Juan", DepartamentoId = 07, Codigo = "18" });
                municipios.Add(new MunicipioDTO { Id = 8, Nombre = "San Cristóbal", DepartamentoId = 07, Codigo = "18" });
                municipios.Add(new MunicipioDTO { Id = 11, Nombre = "San Rafael Cedros", DepartamentoId = 07, Codigo = "18" });
                municipios.Add(new MunicipioDTO { Id = 12, Nombre = "San Ramón", DepartamentoId = 07, Codigo = "18" });
                municipios.Add(new MunicipioDTO { Id = 13, Nombre = "Santa Cruz Analquito", DepartamentoId = 07, Codigo = "18" });
                municipios.Add(new MunicipioDTO { Id = 14, Nombre = "Santa Cruz Michapa", DepartamentoId = 07, Codigo = "18" });
                municipios.Add(new MunicipioDTO { Id = 16, Nombre = "Tenancingo", DepartamentoId = 07, Codigo = "18" });
            }
            else if (pDep == "La Libertad") // La Libertad #05
            {
                // norte 23
                municipios.Add(new MunicipioDTO { Id = 13, Nombre = "Quezaltepeque", DepartamentoId = 05, Codigo = "23" });
                municipios.Add(new MunicipioDTO { Id = 16, Nombre = "San Matías", DepartamentoId = 05, Codigo = "23" });
                municipios.Add(new MunicipioDTO { Id = 17, Nombre = "San Pablo Tacachico", DepartamentoId = 05, Codigo = "23" });

                // centro 24
                municipios.Add(new MunicipioDTO { Id = 3, Nombre = "Ciudad Arce", DepartamentoId = 05, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 12, Nombre = "San Juan Opico", DepartamentoId = 05, Codigo = "24" });

                // oeste 25
                municipios.Add(new MunicipioDTO { Id = 4, Nombre = "Colón", DepartamentoId = 05, Codigo = "25" });
                municipios.Add(new MunicipioDTO { Id = 7, Nombre = "Jayaque", DepartamentoId = 05, Codigo = "25" });
                municipios.Add(new MunicipioDTO { Id = 14, Nombre = "Sacacoyo", DepartamentoId = 05, Codigo = "25" });
                municipios.Add(new MunicipioDTO { Id = 18, Nombre = "Talnique", DepartamentoId = 05, Codigo = "25" });
                municipios.Add(new MunicipioDTO { Id = 21, Nombre = "Tepecoyo", DepartamentoId = 05, Codigo = "25" });

                // este 26
                municipios.Add(new MunicipioDTO { Id = 1, Nombre = "Antiguo Cuscatlán", DepartamentoId = 05, Codigo = "26" });
                municipios.Add(new MunicipioDTO { Id = 6, Nombre = "Huizúcar", DepartamentoId = 05, Codigo = "26" });
                municipios.Add(new MunicipioDTO { Id = 11, Nombre = "Nuevo Cuscatlán", DepartamentoId = 05, Codigo = "26" });
                municipios.Add(new MunicipioDTO { Id = 15, Nombre = "San José Villanueva", DepartamentoId = 05, Codigo = "26" });
                municipios.Add(new MunicipioDTO { Id = 22, Nombre = "Zaragoza", DepartamentoId = 05, Codigo = "26" });

                // costa 27
                municipios.Add(new MunicipioDTO { Id = 8, Nombre = "Jicalapa", DepartamentoId = 05, Codigo = "27" });
                municipios.Add(new MunicipioDTO { Id = 9, Nombre = "La Libertad", DepartamentoId = 05, Codigo = "27" });
                municipios.Add(new MunicipioDTO { Id = 19, Nombre = "Tamanique", DepartamentoId = 05, Codigo = "27" });
                municipios.Add(new MunicipioDTO { Id = 20, Nombre = "Teotepeque", DepartamentoId = 05, Codigo = "27" });
                municipios.Add(new MunicipioDTO { Id = 2, Nombre = "Chiltiupán", DepartamentoId = 05, Codigo = "27" });

                // sur 28   
                municipios.Add(new MunicipioDTO { Id = 5, Nombre = "Comasagua", DepartamentoId = 05, Codigo = "28" });
                municipios.Add(new MunicipioDTO { Id = 10, Nombre = "Santa Tecla", DepartamentoId = 05, Codigo = "28" });

            }
            else if (pDep == "La Paz") // La Paz #08
            {
                // oeste 23
                municipios.Add(new MunicipioDTO { Id = 2, Nombre = "Cuyultitán", DepartamentoId = 08, Codigo = "23" });
                municipios.Add(new MunicipioDTO { Id = 6, Nombre = "Olocuilta", DepartamentoId = 08, Codigo = "23" });
                municipios.Add(new MunicipioDTO { Id = 10, Nombre = "San Francisco Chinameca", DepartamentoId = 08, Codigo = "23" });
                municipios.Add(new MunicipioDTO { Id = 11, Nombre = "San Pedro Masahuat", DepartamentoId = 08, Codigo = "23" });
                municipios.Add(new MunicipioDTO { Id = 13, Nombre = "San Juan Talpa", DepartamentoId = 08, Codigo = "23" });
                municipios.Add(new MunicipioDTO { Id = 16, Nombre = "San Luis Talpa", DepartamentoId = 08, Codigo = "23" });
                municipios.Add(new MunicipioDTO { Id = 22, Nombre = "Tapalhuaca", DepartamentoId = 08, Codigo = "23" });

                //centro 24
                municipios.Add(new MunicipioDTO { Id = 3, Nombre = "El Rosario", DepartamentoId = 08, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 4, Nombre = "Jerusalén", DepartamentoId = 08, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 5, Nombre = "Mercedes La Ceiba", DepartamentoId = 08, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 7, Nombre = "Paraíso de Osorio", DepartamentoId = 08, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 8, Nombre = "San Antonio Masahuat", DepartamentoId = 08, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 9, Nombre = "San Emigdio", DepartamentoId = 08, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 14, Nombre = "San Juan Tepezontes", DepartamentoId = 08, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 15, Nombre = "San Luis La Herradura", DepartamentoId = 08, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 17, Nombre = "San Miguel Tepezontes", DepartamentoId = 08, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 18, Nombre = "San Pedro Nonualco", DepartamentoId = 08, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 20, Nombre = "Santa María Ostuma", DepartamentoId = 08, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 21, Nombre = "Santiago Nonualco", DepartamentoId = 08, Codigo = "24" });

                // este 25
                municipios.Add(new MunicipioDTO { Id = 12, Nombre = "San Juan Nonualco", DepartamentoId = 08, Codigo = "25" });
                municipios.Add(new MunicipioDTO { Id = 19, Nombre = "San Rafael Obrajuelo", DepartamentoId = 08, Codigo = "25" });
                municipios.Add(new MunicipioDTO { Id = 1, Nombre = "Zacatecoluca", DepartamentoId = 08, Codigo = "25" });
            }
            else if (pDep == "La Unión") // La Union #14
            {
                // norte 19
                municipios.Add(new MunicipioDTO { Id = 1, Nombre = "Anamorós", DepartamentoId = 14, Codigo = "19" });
                municipios.Add(new MunicipioDTO { Id = 2, Nombre = "Bolívar", DepartamentoId = 14, Codigo = "19" });
                municipios.Add(new MunicipioDTO { Id = 3, Nombre = "Concepción de Oriente", DepartamentoId = 14, Codigo = "19" });
                municipios.Add(new MunicipioDTO { Id = 6, Nombre = "El Sauce", DepartamentoId = 14, Codigo = "19" });
                municipios.Add(new MunicipioDTO { Id = 9, Nombre = "Lislique", DepartamentoId = 14, Codigo = "19" });
                municipios.Add(new MunicipioDTO { Id = 11, Nombre = "Nueva Esparta", DepartamentoId = 14, Codigo = "19" });
                municipios.Add(new MunicipioDTO { Id = 12, Nombre = "Pasaquina", DepartamentoId = 14, Codigo = "19" });
                municipios.Add(new MunicipioDTO { Id = 13, Nombre = "Polorós", DepartamentoId = 14, Codigo = "19" });
                municipios.Add(new MunicipioDTO { Id = 15, Nombre = "San José", DepartamentoId = 14, Codigo = "19" });
                municipios.Add(new MunicipioDTO { Id = 16, Nombre = "Santa Rosa de Lima", DepartamentoId = 14, Codigo = "19" });

                // sur 20
                municipios.Add(new MunicipioDTO { Id = 4, Nombre = "Conchagua", DepartamentoId = 14, Codigo = "20" });
                municipios.Add(new MunicipioDTO { Id = 5, Nombre = "El Carmen", DepartamentoId = 14, Codigo = "20" });
                municipios.Add(new MunicipioDTO { Id = 7, Nombre = "Intipucá", DepartamentoId = 14, Codigo = "20" });
                municipios.Add(new MunicipioDTO { Id = 8, Nombre = "La Unión", DepartamentoId = 14, Codigo = "20" });
                municipios.Add(new MunicipioDTO { Id = 10, Nombre = "Meanguera del Golfo", DepartamentoId = 14, Codigo = "20" });
                municipios.Add(new MunicipioDTO { Id = 14, Nombre = "San Alejo", DepartamentoId = 14, Codigo = "20" });
                municipios.Add(new MunicipioDTO { Id = 17, Nombre = "Yayantique", DepartamentoId = 14, Codigo = "20" });
                municipios.Add(new MunicipioDTO { Id = 18, Nombre = "Yucuaiquín", DepartamentoId = 14, Codigo = "20" });
            }
            else if (pDep == "Morazán") // Morazan #13
            {
                // norte 27 
                municipios.Add(new MunicipioDTO { Id = 1, Nombre = "Arambala", DepartamentoId = 13, Codigo = "27" });
                municipios.Add(new MunicipioDTO { Id = 2, Nombre = "Cacaopera", DepartamentoId = 13, Codigo = "27" });
                municipios.Add(new MunicipioDTO { Id = 3, Nombre = "Corinto", DepartamentoId = 13, Codigo = "27" });
                municipios.Add(new MunicipioDTO { Id = 4, Nombre = "El Rosario", DepartamentoId = 13, Codigo = "27" });
                municipios.Add(new MunicipioDTO { Id = 5, Nombre = "Joateca", DepartamentoId = 13, Codigo = "27" });
                municipios.Add(new MunicipioDTO { Id = 6, Nombre = "Jocoaitique", DepartamentoId = 13, Codigo = "27" });
                municipios.Add(new MunicipioDTO { Id = 7, Nombre = "Meanguera", DepartamentoId = 13, Codigo = "27" });
                municipios.Add(new MunicipioDTO { Id = 8, Nombre = "Perquín", DepartamentoId = 13, Codigo = "27" });
                municipios.Add(new MunicipioDTO { Id = 9, Nombre = "San Fernando", DepartamentoId = 13, Codigo = "27" });
                municipios.Add(new MunicipioDTO { Id = 10, Nombre = "San Isidro", DepartamentoId = 13, Codigo = "27" });
                municipios.Add(new MunicipioDTO { Id = 11, Nombre = "Torola", DepartamentoId = 13, Codigo = "27" });

                // sur 28
                municipios.Add(new MunicipioDTO { Id = 12, Nombre = "Chilanga", DepartamentoId = 13, Codigo = "28" });
                municipios.Add(new MunicipioDTO { Id = 13, Nombre = "Delicias de Concepción", DepartamentoId = 13, Codigo = "28" });
                municipios.Add(new MunicipioDTO { Id = 14, Nombre = "Guatajiagua", DepartamentoId = 13, Codigo = "28" });
                municipios.Add(new MunicipioDTO { Id = 15, Nombre = "El Divisadero", DepartamentoId = 13, Codigo = "28" });
                municipios.Add(new MunicipioDTO { Id = 16, Nombre = "Gualococti", DepartamentoId = 13, Codigo = "28" });
                municipios.Add(new MunicipioDTO { Id = 17, Nombre = "Sensembra", DepartamentoId = 13, Codigo = "28" });
                municipios.Add(new MunicipioDTO { Id = 18, Nombre = "Yamabal", DepartamentoId = 13, Codigo = "28" });
                municipios.Add(new MunicipioDTO { Id = 19, Nombre = "Sociedad", DepartamentoId = 13, Codigo = "28" });
                municipios.Add(new MunicipioDTO { Id = 20, Nombre = "San Francisco Gotera", DepartamentoId = 13, Codigo = "28" });
                municipios.Add(new MunicipioDTO { Id = 21, Nombre = "Jocoro", DepartamentoId = 13, Codigo = "28" });
                municipios.Add(new MunicipioDTO { Id = 22, Nombre = "San Carlos", DepartamentoId = 13, Codigo = "28" });
                municipios.Add(new MunicipioDTO { Id = 23, Nombre = "Osicala", DepartamentoId = 13, Codigo = "28" });
                municipios.Add(new MunicipioDTO { Id = 24, Nombre = "San Simón", DepartamentoId = 13, Codigo = "28" });
                municipios.Add(new MunicipioDTO { Id = 25, Nombre = "Yoloaiquin", DepartamentoId = 13, Codigo = "28" });
                municipios.Add(new MunicipioDTO { Id = 26, Nombre = "Lolotiquillo", DepartamentoId = 13, Codigo = "28" });
            }
            else if (pDep == "San Miguel") // San Miguel #12
            {
                // norte

                municipios.Add(new MunicipioDTO { Id = 1, Nombre = "Carolina", DepartamentoId = 12, Codigo = "21" });
                municipios.Add(new MunicipioDTO { Id = 2, Nombre = "Chapeltique", DepartamentoId = 12, Codigo = "21" });
                municipios.Add(new MunicipioDTO { Id = 3, Nombre = "Ciudad Barrios", DepartamentoId = 12, Codigo = "21" });
                municipios.Add(new MunicipioDTO { Id = 4, Nombre = "Nuevo Edén de San Juan", DepartamentoId = 12, Codigo = "21" });
                municipios.Add(new MunicipioDTO { Id = 5, Nombre = "San Antonio del Mosco", DepartamentoId = 12, Codigo = "21" });
                municipios.Add(new MunicipioDTO { Id = 6, Nombre = "San Gerardo", DepartamentoId = 12, Codigo = "21" });
                municipios.Add(new MunicipioDTO { Id = 7, Nombre = "San Luis de la Reina", DepartamentoId = 12, Codigo = "21" });
                municipios.Add(new MunicipioDTO { Id = 8, Nombre = "Sesori", DepartamentoId = 12, Codigo = "21" });
                //centro
                municipios.Add(new MunicipioDTO { Id = 9, Nombre = "Chirilagua", DepartamentoId = 12, Codigo = "22" });
                municipios.Add(new MunicipioDTO { Id = 10, Nombre = "San Miguel", DepartamentoId = 12, Codigo = "22" });
                municipios.Add(new MunicipioDTO { Id = 11, Nombre = "Comacarán", DepartamentoId = 12, Codigo = "22" });
                municipios.Add(new MunicipioDTO { Id = 12, Nombre = "Quelepa", DepartamentoId = 12, Codigo = "22" });
                municipios.Add(new MunicipioDTO { Id = 13, Nombre = "Uluazapa", DepartamentoId = 12, Codigo = "22" });
                municipios.Add(new MunicipioDTO { Id = 14, Nombre = "Moncagua", DepartamentoId = 12, Codigo = "22" });
                //oeste
                municipios.Add(new MunicipioDTO { Id = 15, Nombre = "El Tránsito", DepartamentoId = 12, Codigo = "23" });
                municipios.Add(new MunicipioDTO { Id = 16, Nombre = "Lolotique", DepartamentoId = 12, Codigo = "23" });
                municipios.Add(new MunicipioDTO { Id = 17, Nombre = "Nueva Guadalupe", DepartamentoId = 12, Codigo = "23" });
                municipios.Add(new MunicipioDTO { Id = 18, Nombre = "Chinameca", DepartamentoId = 12, Codigo = "23" });
                municipios.Add(new MunicipioDTO { Id = 19, Nombre = "San Jorge", DepartamentoId = 12, Codigo = "23" });
                municipios.Add(new MunicipioDTO { Id = 20, Nombre = "San Rafael Oriente", DepartamentoId = 12, Codigo = "23" });
            }
            else if (pDep == "San Salvador") // San Salvador #06
            {
                // norte
                municipios.Add(new MunicipioDTO { Id = 1, Nombre = "Aguilares", DepartamentoId = 06, Codigo = "20" });
                municipios.Add(new MunicipioDTO { Id = 2, Nombre = "El Paisnal", DepartamentoId = 06, Codigo = "20" });
                municipios.Add(new MunicipioDTO { Id = 3, Nombre = "Guazapa", DepartamentoId = 06, Codigo = "20" });
                //oeste
                municipios.Add(new MunicipioDTO { Id = 4, Nombre = "Apopa", DepartamentoId = 06, Codigo = "21" });
                municipios.Add(new MunicipioDTO { Id = 5, Nombre = "Nejapa", DepartamentoId = 06, Codigo = "21" });
                //este
                municipios.Add(new MunicipioDTO { Id = 6, Nombre = "Ilopango", DepartamentoId = 06, Codigo = "22" });
                municipios.Add(new MunicipioDTO { Id = 7, Nombre = "San Martín", DepartamentoId = 06, Codigo = "22" });
                municipios.Add(new MunicipioDTO { Id = 8, Nombre = "Soyapango", DepartamentoId = 06, Codigo = "22" });
                municipios.Add(new MunicipioDTO { Id = 9, Nombre = "Tonacatepeque", DepartamentoId = 06, Codigo = "22" });
                //centro
                municipios.Add(new MunicipioDTO { Id = 10, Nombre = "San Salvador", DepartamentoId = 06, Codigo = "23" });
                municipios.Add(new MunicipioDTO { Id = 11, Nombre = "Ayutuxtepeque", DepartamentoId = 06, Codigo = "23" });
                municipios.Add(new MunicipioDTO { Id = 12, Nombre = "Cuscatancingo", DepartamentoId = 06, Codigo = "23" });
                municipios.Add(new MunicipioDTO { Id = 13, Nombre = "Ciudad Delgado", DepartamentoId = 06, Codigo = "23" });
                municipios.Add(new MunicipioDTO { Id = 14, Nombre = "Mejicanos", DepartamentoId = 06, Codigo = "23" });
                //sur
                municipios.Add(new MunicipioDTO { Id = 15, Nombre = "Panchimalco", DepartamentoId = 06, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 16, Nombre = "Rosario de Mora", DepartamentoId = 06, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 17, Nombre = "San Marcos", DepartamentoId = 06, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 18, Nombre = "Santiago Texacuangos", DepartamentoId = 06, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 19, Nombre = "Santo Tomás", DepartamentoId = 06, Codigo = "24" });

            }
            else if (pDep == "San Vicente") // San Vicente #10
            {
                // norte
                municipios.Add(new MunicipioDTO { Id = 1, Nombre = "Apastepeque", DepartamentoId = 10, Codigo = "14" });
                municipios.Add(new MunicipioDTO { Id = 2, Nombre = "San Esteban Catarina", DepartamentoId = 10, Codigo = "14" });
                municipios.Add(new MunicipioDTO { Id = 3, Nombre = "San Ildefonso", DepartamentoId = 10, Codigo = "14" });
                municipios.Add(new MunicipioDTO { Id = 4, Nombre = "San Lorenzo", DepartamentoId = 10, Codigo = "14" });
                municipios.Add(new MunicipioDTO { Id = 5, Nombre = "San Sebastián", DepartamentoId = 10, Codigo = "14" });
                municipios.Add(new MunicipioDTO { Id = 6, Nombre = "Santa Clara", DepartamentoId = 10, Codigo = "14" });
                municipios.Add(new MunicipioDTO { Id = 7, Nombre = "Santo Domingo", DepartamentoId = 10, Codigo = "14" });
                //sur
                municipios.Add(new MunicipioDTO { Id = 8, Nombre = "San Vicente", DepartamentoId = 10, Codigo = "15" });
                municipios.Add(new MunicipioDTO { Id = 9, Nombre = "Guadalupe", DepartamentoId = 10, Codigo = "15" });
                municipios.Add(new MunicipioDTO { Id = 10, Nombre = "San Cayetano Istepeque", DepartamentoId = 10, Codigo = "15" });
                municipios.Add(new MunicipioDTO { Id = 11, Nombre = "Tecoluca", DepartamentoId = 10, Codigo = "15" });
                municipios.Add(new MunicipioDTO { Id = 12, Nombre = "Tepetitán", DepartamentoId = 10, Codigo = "15" });
                municipios.Add(new MunicipioDTO { Id = 13, Nombre = "Verapaz", DepartamentoId = 10, Codigo = "15" });
            }
            else if (pDep == "Santa Ana") // Santa Ana #02
            {
                //norte
                municipios.Add(new MunicipioDTO { Id = 1, Nombre = "Masahuat", DepartamentoId = 02, Codigo = "14" });
                municipios.Add(new MunicipioDTO { Id = 2, Nombre = "Metapán", DepartamentoId = 02, Codigo = "14" });
                municipios.Add(new MunicipioDTO { Id = 3, Nombre = "Santa Rosa Guachipilín", DepartamentoId = 02, Codigo = "14" });
                municipios.Add(new MunicipioDTO { Id = 4, Nombre = "Texistepeque", DepartamentoId = 02, Codigo = "14" });
                //centro
                municipios.Add(new MunicipioDTO { Id = 5, Nombre = "Santa Ana", DepartamentoId = 02, Codigo = "15" });
                //este
                municipios.Add(new MunicipioDTO { Id = 6, Nombre = "Coatepeque", DepartamentoId = 02, Codigo = "16" });
                municipios.Add(new MunicipioDTO { Id = 7, Nombre = "El Congo", DepartamentoId = 02, Codigo = "16" });
                //oeste
                municipios.Add(new MunicipioDTO { Id = 8, Nombre = "Candelaria de la Frontera", DepartamentoId = 02, Codigo = "17" });
                municipios.Add(new MunicipioDTO { Id = 9, Nombre = "Chalchuapa", DepartamentoId = 02, Codigo = "17" });
                municipios.Add(new MunicipioDTO { Id = 10, Nombre = "El Porvenir", DepartamentoId = 02, Codigo = "17" });
                municipios.Add(new MunicipioDTO { Id = 11, Nombre = "San Antonio Pajonal", DepartamentoId = 02, Codigo = "17" });
                municipios.Add(new MunicipioDTO { Id = 12, Nombre = "San Sebastián Salitrillo", DepartamentoId = 02, Codigo = "17" });
                municipios.Add(new MunicipioDTO { Id = 13, Nombre = "Santiago de la Frontera", DepartamentoId = 02, Codigo = "17" });

            }
            else if (pDep == "Sonsonate")//Sonsonate #03
            {
                //norte
                municipios.Add(new MunicipioDTO { Id = 1, Nombre = "Nahuizalco", DepartamentoId = 03, Codigo = "17" });
                municipios.Add(new MunicipioDTO { Id = 2, Nombre = "Juayúa", DepartamentoId = 03, Codigo = "17" });
                municipios.Add(new MunicipioDTO { Id = 3, Nombre = "Salcoatitán", DepartamentoId = 03, Codigo = "17" });
                municipios.Add(new MunicipioDTO { Id = 4, Nombre = "Santa Catarina Masahuat", DepartamentoId = 03, Codigo = "17" });
                //centro 
                municipios.Add(new MunicipioDTO { Id = 5, Nombre = "Nahulingo", DepartamentoId = 03, Codigo = "18" });
                municipios.Add(new MunicipioDTO { Id = 6, Nombre = "Santo Domingo de Guzmán", DepartamentoId = 03, Codigo = "18" });
                municipios.Add(new MunicipioDTO { Id = 7, Nombre = "Sonsonate", DepartamentoId = 03, Codigo = "18" });
                municipios.Add(new MunicipioDTO { Id = 8, Nombre = "Sonzacate", DepartamentoId = 03, Codigo = "18" });
                municipios.Add(new MunicipioDTO { Id = 9, Nombre = "San Antonio del Monte", DepartamentoId = 03, Codigo = "18" });
                //este
                municipios.Add(new MunicipioDTO { Id = 10, Nombre = "San Julián", DepartamentoId = 03, Codigo = "19" });
                municipios.Add(new MunicipioDTO { Id = 11, Nombre = "Cuisnahuat", DepartamentoId = 03, Codigo = "19" });
                municipios.Add(new MunicipioDTO { Id = 12, Nombre = "Armenia", DepartamentoId = 03, Codigo = "19" });
                municipios.Add(new MunicipioDTO { Id = 13, Nombre = "Izalco", DepartamentoId = 03, Codigo = "19" });
                municipios.Add(new MunicipioDTO { Id = 14, Nombre = "Caluco", DepartamentoId = 03, Codigo = "19" });
                municipios.Add(new MunicipioDTO { Id = 15, Nombre = "Santa Isabel Ishuatán", DepartamentoId = 03, Codigo = "19" });
                //oeste
                municipios.Add(new MunicipioDTO { Id = 16, Nombre = "Acajutla", DepartamentoId = 03, Codigo = "20" });
            }
            else if (pDep == "Usulután")//Usulutan #11
            {
                //norte
                municipios.Add(new MunicipioDTO { Id = 1, Nombre = "Alegría", DepartamentoId = 11, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 2, Nombre = "Berlín", DepartamentoId = 11, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 3, Nombre = "El Triunfo", DepartamentoId = 11, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 4, Nombre = "Estanzuelas", DepartamentoId = 11, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 5, Nombre = "Jucuapa", DepartamentoId = 11, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 6, Nombre = "Mercedes Umaña", DepartamentoId = 11, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 7, Nombre = "Nueva Granada", DepartamentoId = 11, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 8, Nombre = "San Buenaventura", DepartamentoId = 11, Codigo = "24" });
                municipios.Add(new MunicipioDTO { Id = 9, Nombre = "Santiago de María", DepartamentoId = 11, Codigo = "24" });
                //este
                municipios.Add(new MunicipioDTO { Id = 10, Nombre = "California", DepartamentoId = 11, Codigo = "25" });
                municipios.Add(new MunicipioDTO { Id = 11, Nombre = "Concepción Batres", DepartamentoId = 11, Codigo = "25" });
                municipios.Add(new MunicipioDTO { Id = 12, Nombre = "Ereguayquín", DepartamentoId = 11, Codigo = "25" });
                municipios.Add(new MunicipioDTO { Id = 13, Nombre = "Jucuarán", DepartamentoId = 11, Codigo = "25" });
                municipios.Add(new MunicipioDTO { Id = 14, Nombre = "Ozatlán", DepartamentoId = 11, Codigo = "25" });
                municipios.Add(new MunicipioDTO { Id = 15, Nombre = "Santa Elena", DepartamentoId = 11, Codigo = "25" });
                municipios.Add(new MunicipioDTO { Id = 16, Nombre = "Santa María", DepartamentoId = 11, Codigo = "25" });
                municipios.Add(new MunicipioDTO { Id = 17, Nombre = "Tecapán", DepartamentoId = 11, Codigo = "25" });
                municipios.Add(new MunicipioDTO { Id = 18, Nombre = "Usulutan", DepartamentoId = 11, Codigo = "25" });
                municipios.Add(new MunicipioDTO { Id = 19, Nombre = "San Dionisio", DepartamentoId = 11, Codigo = "25" });
                //oeste
                municipios.Add(new MunicipioDTO { Id = 20, Nombre = "Jiquilisco", DepartamentoId = 11, Codigo = "26" });
                municipios.Add(new MunicipioDTO { Id = 21, Nombre = "Puerto El Triunfo", DepartamentoId = 11, Codigo = "26" });
                municipios.Add(new MunicipioDTO { Id = 22, Nombre = "San Agustín", DepartamentoId = 11, Codigo = "26" });
                municipios.Add(new MunicipioDTO { Id = 23, Nombre = "San Francisco Javier", DepartamentoId = 11, Codigo = "26" });

            }

            return await Task.FromResult(municipios);
        }
        public async Task<ClienteMantDTO> UpdateCorrelativo(ClienteMantDTO pCliente, bool IsUpdate = false)
        {
            var correlativo = await dbContext.Correlativos.Where(s => s.Tipo == 3).FirstOrDefaultAsync();
            if (correlativo != null)
            {
                correlativo.Valor += 1;
                correlativo.IdSucursal = null;
                if (IsUpdate)
                {
                    correlativo.UltFechaActualizacion = DateTime.Now;
                    dbContext.Correlativos.Update(correlativo);
                }
                pCliente.Correlativo = correlativo.Valor.ToString().PadLeft(8, '0');
            }
            return pCliente;
        }
        public async Task<List<ClienteMantDTO>> ObtenerTodosAsync(ClienteBuscarDTO clienteBuscarDTO)
        {
            var clientes = await dbContext.Clientes.Where(s => s.TipoCliente == clienteBuscarDTO.TipoCliente)
                .ToListAsync();

            if (clientes != null && clientes.Count > 0)
            {
                var list = new List<ClienteMantDTO>();
                clientes.ForEach(s => list.Add(new ClienteMantDTO
                {
                    Id = s.Id,
                    DUI = s.DUI,
                    Nombre = s.Nombre,
                    Apellido = s.Apellido,
                    Domicilio = s.Domicilio,
                    Departamento = s.Departamento,
                    Email = s.Email,
                    Correlativo = s.Correlativo,
                    NIT = s.NIT,
                    NRC = s.NRC,
                    IdCodActividad = s.IdCodActividad,
                    DescActividad = s.DescActividad,
                    NombreComercial = s.NombreComercial,
                    Municipio = s.Municipio,
                    Complemento = s.Complemento,
                    TipoCliente = (byte)s.TipoCliente
                }));
                return list;
            }
            else
                return new List<ClienteMantDTO>();
        }

        public async Task<int> ActivarAsync(ClienteMantDTO pClienteMantDTO)
        {
            var cliente = await dbContext.Clientes.FirstOrDefaultAsync(s => s.Id == pClienteMantDTO.Id);

            if (cliente != null)
            {
                cliente.Estado = 1;
                dbContext.Clientes.Update(cliente);
                return await dbContext.SaveChangesAsync();
            }
            else
            {
                return 0;
            }
        }
        public async Task<int> ContarClientesActivosAsync()
        {
            // Cuenta solo los clientes cuyo estado es 1 (activos)
            return await dbContext.Clientes
                .Where(c => c.Estado == 1)
                .CountAsync();
        }

        // ✅ Nuevo método: busca o crea el cliente "Clientes Varios" automáticamente
        public async Task<ClienteMantDTO> ObtenerClienteVariosAsync()
        {
            // Buscar el cliente "Clientes Varios" (sin importar mayúsculas/minúsculas)
            var clienteVarios = await dbContext.Clientes
                .FirstOrDefaultAsync(c => c.Nombre.ToLower() == "clientes varios");

            // Si existe, lo retornamos
            if (clienteVarios != null)
            {
                return new ClienteMantDTO
                {
                    Id = clienteVarios.Id,
                    Nombre = clienteVarios.Nombre,
                    Domicilio = clienteVarios.Domicilio,
                    Departamento = clienteVarios.Departamento,
                    Email = clienteVarios.Email,
                    TipoCliente = clienteVarios.TipoCliente
                };
            }

            // Si no existe, lo creamos
            var nuevoCliente = new Cliente
            {
                Nombre = "Clientes Varios",
                Domicilio = "No especificado",
                Departamento = "San Salvador",
                Email = "clientesvarios@correo.com",
                Estado = 1,
                TipoCliente = 0 // 0 = consumidor final
            };

            dbContext.Clientes.Add(nuevoCliente);
            await dbContext.SaveChangesAsync();

            // Retornar el nuevo cliente creado
            return new ClienteMantDTO
            {
                Id = nuevoCliente.Id,
                Nombre = nuevoCliente.Nombre,
                Domicilio = nuevoCliente.Domicilio,
                Departamento = nuevoCliente.Departamento,
                Email = nuevoCliente.Email,
                TipoCliente = nuevoCliente.TipoCliente
            };
        }

    }
}
