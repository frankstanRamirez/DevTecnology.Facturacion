using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.CajaDTOs;
using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using DevTecnology.Facturacion.BL.DTOs.UsuarioDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN.CajaENs;
using Microsoft.EntityFrameworkCore;
using static DevTecnology.Facturacion.BL.DTOs.CajaDTOs.ArqueoCajaDTO;
using static DevTecnology.Facturacion.BL.DTOs.CajaDTOs.TurnoCajaMantDTO;

namespace DevTecnology.Facturacion.DAL
{
    public class TurnosCajaDAL : ITurnosCajaBL
    {
        private readonly ASCOBRADbContext dbContext;

        public TurnosCajaDAL(ASCOBRADbContext context) => dbContext = context;

        internal IQueryable<TurnoCaja> QuerySelect(IQueryable<TurnoCaja> pQuery, TurnoCajaBuscarDTO pTurno)
        {
            if (pTurno == null)
                return pQuery.OrderByDescending(s => s.Id);

            if (!string.IsNullOrWhiteSpace(pTurno.Usuario_Like))
                pQuery = pQuery.Where(s => s.Usuario.Nombre.Contains(pTurno.Usuario_Like));

            if (pTurno.Estado_Like.HasValue)
                pQuery = pQuery.Where(s => s.Estado == pTurno.Estado_Like.Value);

            if (pTurno.Fecha_AperturaDesde_Like.HasValue)
                pQuery = pQuery.Where(s => s.FechaApertura >= pTurno.Fecha_AperturaDesde_Like.Value);

            if (pTurno.Fecha_AperturaHasta_Like.HasValue)
                pQuery = pQuery.Where(s => s.FechaApertura <= pTurno.Fecha_AperturaHasta_Like.Value);

            if (pTurno.FechaCierreDesde.HasValue)
                pQuery = pQuery.Where(s => s.FechaCierre >= pTurno.FechaCierreDesde.Value);

            if (pTurno.FechaCierreHasta.HasValue)
                pQuery = pQuery.Where(s => s.FechaCierre <= pTurno.FechaCierreHasta.Value);
            if (pTurno.IdUsuario.HasValue)
                pQuery = pQuery.Where(t => t.IdUsuario == pTurno.IdUsuario.Value);

            if (pTurno.IdSucursal.HasValue)
                pQuery = pQuery.Where(t => t.Caja.IdSucursal == pTurno.IdSucursal.Value);

            pQuery = pQuery.OrderByDescending(s => s.Id);

            if (pTurno.Take > 0)
                pQuery = pQuery.Skip(pTurno.Skip).Take(pTurno.Take);

            return pQuery;
        }
        public async Task<PaginacionOutputDTO<List<TurnoCajaMantDTO>>> BuscarAsync(TurnoCajaBuscarDTO pTurnoBuscarDTO)
        {
            var result = new PaginacionOutputDTO<List<TurnoCajaMantDTO>>();
            result.Data = new List<TurnoCajaMantDTO>();

            var select = dbContext.CajaTurnos
                .Include(t => t.Caja)
                .Include(t => t.Usuario)
                .Include(t => t.SupervisorCierre)
                .AsQueryable();

            select = QuerySelect(select, pTurnoBuscarDTO);
            var turnos = await select.ToListAsync();

            if (turnos.Count > 0)
            {
                if (pTurnoBuscarDTO.IsCount)
                {
                    pTurnoBuscarDTO.Take = 0;
                    var selectCount = dbContext.CajaTurnos.AsQueryable();
                    result.Count = await QuerySelect(selectCount, pTurnoBuscarDTO).CountAsync();
                }

                turnos.ForEach(t => result.Data.Add(new TurnoCajaMantDTO
                {
                    Id = t.Id,
                    IdCaja = t.IdCaja,
                    IdUsuario = t.IdUsuario,
                    FechaApertura = t.FechaApertura,
                    MontoApertura = t.MontoApertura,
                    FechaCierre = t.FechaCierre,
                    MontoContado = t.MontoContado,
                    MontoEsperado = t.MontoEsperado,
                    Diferencia = t.Diferencia,
                    Estado = t.Estado,
                    IdResponsableCierre = t.IdResponsableCierre,
                    FechaRevision = t.FechaRevision,
                    Observacion = t.Observacion,

                    Caja = t.Caja != null ? new CajaMantDTO
                    {
                        Id = t.Caja.Id,
                        Descripcion = t.Caja.Descripcion
                    } : null,

                    Usuario = t.Usuario != null ? new UsuarioMantDTO
                    {
                        Id = t.Usuario.Id,
                        Nombre = t.Usuario.Nombre
                    } : null,

                    SupervisorCierre = t.SupervisorCierre != null ? new UsuarioMantDTO
                    {
                        Id = t.SupervisorCierre.Id,
                        Nombre = t.SupervisorCierre.Nombre
                    } : null
                }));
            }

            return result;
        }

        public async Task<TurnoCajaMantDTO> AbrirTurnoAsync(TurnoCajaMantDTO pTurnosCajaDTO)
        {

            //var existeTurnoUsuario = await dbContext.CajaTurnos
            //    .AnyAsync(t => t.IdUsuario == pTurnosCajaDTO.IdUsuario
            //                && (t.Estado == ENUMEstado.ABIERTO || t.Estado == ENUMEstado.REVISION));
            var existeTurnoCaja = await dbContext.CajaTurnos
                    .AnyAsync(t => t.IdCaja == pTurnosCajaDTO.IdCaja
                        && (t.Estado == ENUMEstado.ABIERTO));

            //if (existeTurnoUsuario)
            //    throw new InvalidOperationException("El usuario ya tiene un turno en estado ABIERTO o en REVISIÓN.");

            if (existeTurnoCaja)
                throw new InvalidOperationException("Ya existe un turno ABIERTO para esta caja.");


            TurnoCaja turnoCaja = new TurnoCaja()
            {
                IdCaja = pTurnosCajaDTO.IdCaja,
                IdUsuario = pTurnosCajaDTO.IdUsuario,
                FechaApertura = DateTime.Now,
                MontoApertura = pTurnosCajaDTO.MontoApertura,
                Estado = ENUMEstado.ABIERTO,
            };

            dbContext.CajaTurnos.Add(turnoCaja);
            await dbContext.SaveChangesAsync();

            ArqueoCaja arqueoInicial = new ArqueoCaja()
            {
                IdTurno = turnoCaja.Id,
                FechaHora = DateTime.Now,
                IdUsuario = pTurnosCajaDTO.IdUsuario,
                MontoEsperado = pTurnosCajaDTO.MontoApertura,
                MontoContado = pTurnosCajaDTO.MontoApertura,
                Diferencia = 0,
                Tipo = ENUMArqueo.INICIAL,
                Observacion = "Arqueo inicial, apertura de turno"
            };

            dbContext.ArqueoCajas.Add(arqueoInicial);
            await dbContext.SaveChangesAsync();

            return new TurnoCajaMantDTO
            {
                Id = turnoCaja.Id,
                IdCaja = turnoCaja.IdCaja,
                IdUsuario = turnoCaja.IdUsuario,
                FechaApertura = turnoCaja.FechaApertura,
                MontoApertura = turnoCaja.MontoApertura,
                Estado = turnoCaja.Estado
            };
        }

        public async Task<TurnoCajaMantDTO> CerrarTurnoAsync(TurnoCajaMantDTO turnoDTO)
        {
            using var transaction = await dbContext.Database.BeginTransactionAsync();

            try
            {
                var turnoCaja = await dbContext.CajaTurnos
                    .Include(t => t.MovimientoCajas)
                    .FirstOrDefaultAsync(t => t.Id == turnoDTO.Id && t.Estado == ENUMEstado.ABIERTO);

                if (turnoCaja == null)
                    throw new InvalidOperationException("El turno no existe o ya fue cerrado.");

                decimal ingresos = turnoCaja.MovimientoCajas
                    .Where(m => m.Tipo == ENUMMovimiento.INGRESO)
                    .Sum(m => m.Monto);

                decimal egresos = turnoCaja.MovimientoCajas
                    .Where(m => m.Tipo == ENUMMovimiento.EGRESO)
                    .Sum(m => m.Monto);

                decimal montoEsperado = turnoCaja.MontoApertura + ingresos - egresos;
                decimal montoContado = turnoDTO.MontoContado ?? 0;
                decimal diferencia = montoContado - montoEsperado;

                var totalVenta = await ObtenerTotalVentasDelTurnoAsync(turnoCaja.Id);

                turnoCaja.FechaCierre = DateTime.Now;
                turnoCaja.MontoContado = montoContado;
                turnoCaja.MontoEsperado = montoEsperado;
                turnoCaja.Diferencia = diferencia;


                if (diferencia == 0)
                {
                    turnoCaja.Estado = ENUMEstado.CERRADO;
                }
                else if (diferencia < 0)
                {
                    turnoCaja.Estado = ENUMEstado.CERRADO_FALTANTE;
                }
                else
                {
                    turnoCaja.Estado = ENUMEstado.CERRADO_SOBRANTE;
                }

                dbContext.CajaTurnos.Update(turnoCaja);

                ArqueoCaja arqueoFinal = new ArqueoCaja()
                {
                    IdTurno = turnoCaja.Id,
                    FechaHora = DateTime.Now,
                    IdUsuario = turnoDTO.IdUsuario,
                    IdSupervisor = null,
                    MontoEsperado = montoEsperado,
                    MontoContado = montoContado,
                    TotalVenta = totalVenta,
                    Diferencia = diferencia,
                    Tipo = ENUMArqueo.FINAL,
                    Observacion = "Arqueo final, cierre de turno"
                };

                dbContext.ArqueoCajas.Add(arqueoFinal);

                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();

                return new TurnoCajaMantDTO
                {
                    Id = turnoCaja.Id,
                    IdCaja = turnoCaja.IdCaja,
                    FechaApertura = turnoCaja.FechaApertura,
                    MontoApertura = turnoCaja.MontoApertura,
                    FechaCierre = turnoCaja.FechaCierre,
                    MontoContado = turnoCaja.MontoContado,
                    MontoEsperado = turnoCaja.MontoEsperado,
                    Diferencia = turnoCaja.Diferencia,
                    Estado = turnoCaja.Estado,
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<TurnoCajaMantDTO> ObtenerTurnoPorIdAsync(long idTurno)
        {
            var turno = await dbContext.CajaTurnos
                   .Include(t => t.Caja)
                   .Include(t => t.Usuario)
                   .Include(t => t.Usuario)
                   .ThenInclude(u => u.Sucursal)
                   .FirstOrDefaultAsync(t => t.Id == idTurno);

            if (turno == null)
                throw new InvalidOperationException("Turno no encontrado.");

            return new TurnoCajaMantDTO
            {
                Id = turno.Id,
                IdCaja = turno.IdCaja,
                IdUsuario = turno.IdUsuario,
                FechaApertura = turno.FechaApertura,
                MontoApertura = turno.MontoApertura,
                FechaCierre = turno.FechaCierre,
                MontoContado = turno.MontoContado,
                MontoEsperado = turno.MontoEsperado,
                Diferencia = turno.Diferencia,
                Estado = turno.Estado,
                IdResponsableCierre = turno.IdResponsableCierre,
                Observacion = turno.Observacion,
                Caja = new CajaMantDTO
                {
                    Id = turno.Caja.Id,
                    Descripcion = turno.Caja.Descripcion,
                    Ubicacion = turno.Caja.Ubicacion,
                    Sucursal = turno.Caja.Sucursal == null ? null : new SucursalMantDTO
                    {
                        Id = turno.Caja.Sucursal.Id,
                        Nombre = turno.Caja.Sucursal.Nombre
                    }
                },
                Usuario = new UsuarioMantDTO
                {
                    Id = turno.Usuario.Id,
                    Nombre = turno.Usuario.Nombre,
                    Apellido = turno.Usuario.Apellido,
                   
                    Sucursal = turno.Usuario.Sucursal == null ? null : new SucursalMantDTO
                    {
                        Id = turno.Usuario.Sucursal.Id,
                        Nombre = turno.Usuario.Sucursal.Nombre
                    }
                }
            };
        }

        public async Task<List<TurnoCajaMantDTO>> ObtenerTurnosPorCajaAsync(int idCaja)
        {
            var turnos = await dbContext.CajaTurnos
                .Where(t => t.IdCaja == idCaja)
                .ToListAsync();

            return turnos.Select(t => new TurnoCajaMantDTO
            {
                Id = t.Id,
                IdCaja = t.IdCaja,
                IdUsuario = t.IdUsuario,
                FechaApertura = t.FechaApertura,
                MontoApertura = t.MontoApertura,
                FechaCierre = t.FechaCierre,
                MontoContado = t.MontoContado,
                MontoEsperado = t.MontoEsperado,
                Diferencia = t.Diferencia,
                Estado = t.Estado,
            }).ToList();
        }

        public async Task<List<TurnoCajaMantDTO>> ObtenerTurnosPorSucursalAsync(int idSucursal)
        {
            var turnos = await dbContext.CajaTurnos
                .Include(t => t.Caja)
                .ThenInclude(c => c.Sucursal)
                .Include(t => t.Usuario)
                .Include(t => t.SupervisorCierre)
                .Where(t => t.Caja.IdSucursal == idSucursal)
                .OrderByDescending(t => t.FechaApertura)
                .ToListAsync();

            return turnos.Select(t => new TurnoCajaMantDTO
            {
                Id = t.Id,
                IdCaja = t.IdCaja,
                FechaApertura = t.FechaApertura,
                IdUsuario = t.IdUsuario,
                MontoApertura = t.MontoApertura,
                FechaCierre = t.FechaCierre,
                MontoContado = t.MontoContado,
                MontoEsperado = t.MontoEsperado,
                Diferencia = t.Diferencia,
                Estado = t.Estado,
                Caja = new CajaMantDTO
                {
                    Id = t.Caja.Id,
                    Descripcion = t.Caja.Descripcion,
                    Sucursal = new SucursalMantDTO
                    {
                        Id = t.Caja.Sucursal.Id,
                        Nombre = t.Caja.Sucursal.Nombre
                    }
                },
                Usuario = new UsuarioMantDTO
                {
                    Id = t.Usuario.Id,
                    Nombre = t.Usuario.Nombre,
                    Apellido = t.Usuario.Apellido
                },
                SupervisorCierre = new UsuarioMantDTO
                {
                    Id = t.SupervisorCierre?.Id ?? 0,
                    Nombre = t.SupervisorCierre?.Nombre,
                    Apellido = t.SupervisorCierre?.Apellido
                }
            }).ToList();
        }

        public async Task<decimal> ObtenerTotalVentasDelTurnoAsync(long idTurnoCaja)
        {
            var totalVentas = await dbContext.Ventas
                    .Where(v => v.IdTurnoCaja == idTurnoCaja && v.Estado == 1)
                    .SumAsync(v => (decimal?)v.MontoTotalOperacion) ?? 0;

            return totalVentas;
        }

        public async Task<TurnoCajaMantDTO> RevisarTurnoAsync(TurnoCajaMantDTO turno)
        {
            var turnoCaja = await dbContext.CajaTurnos
                .FirstOrDefaultAsync(t => t.Id == turno.Id && t.Estado == ENUMEstado.REVISION);

            if (turnoCaja == null)
                throw new InvalidOperationException("No se encontró un turno en revisión con el ID especificado.");

            turnoCaja.Estado = ENUMEstado.CERRADO;

            dbContext.CajaTurnos.Update(turnoCaja);
            await dbContext.SaveChangesAsync();

            return new TurnoCajaMantDTO
            {
                Id = turnoCaja.Id,
                IdCaja = turnoCaja.IdCaja,
                IdUsuario = turnoCaja.IdUsuario,
                FechaApertura = turnoCaja.FechaApertura,
                MontoApertura = turnoCaja.MontoApertura,
                FechaCierre = turnoCaja.FechaCierre,
                MontoContado = turnoCaja.MontoContado,
                MontoEsperado = turnoCaja.MontoEsperado,
                Diferencia = turnoCaja.Diferencia,
                Estado = turnoCaja.Estado,
            };
        }

        public async Task<long> RegistrarArqueoParcialAsync(ArqueoCajaDTO arqueoDTO)
        {
            await using var transaction = await dbContext.Database.BeginTransactionAsync();

            try
            {
                var turnoCaja = await dbContext.CajaTurnos
                    .Include(t => t.MovimientoCajas)
                    .FirstOrDefaultAsync(t => t.Id == arqueoDTO.IdTurno && t.Estado == ENUMEstado.ABIERTO);

                if (turnoCaja == null)
                    throw new InvalidOperationException("El turno no existe o ya está cerrado.");

                // Calcular ingresos/egresos hasta este momento
                decimal ingresos = turnoCaja.MovimientoCajas
                    .Where(m => m.Tipo == ENUMMovimiento.INGRESO)
                    .Sum(m => m.Monto);

                decimal egresos = turnoCaja.MovimientoCajas
                    .Where(m => m.Tipo == ENUMMovimiento.EGRESO)
                    .Sum(m => m.Monto);

                decimal totalVentas = await ObtenerTotalVentasDelTurnoAsync(arqueoDTO.IdTurno);
                decimal montoEsperado = turnoCaja.MontoApertura + ingresos - egresos;
                decimal montoContado = montoEsperado;
                decimal diferencia = montoEsperado - montoContado;

                var arqueoParcial = new ArqueoCaja
                {
                    IdTurno = arqueoDTO.IdTurno,
                    FechaHora = DateTime.Now,
                    IdUsuario = arqueoDTO.IdUsuario,
                    MontoContado = montoContado,
                    MontoEsperado = montoEsperado,
                    TotalVenta = totalVentas,
                    Diferencia = diferencia,
                    Tipo = ENUMArqueo.PARCIAL,
                    Observacion = !string.IsNullOrWhiteSpace(arqueoDTO.Observacion)
                        ? arqueoDTO.Observacion
                        : $"Arqueo parcial realizado automáticamente"
                };

                dbContext.ArqueoCajas.Add(arqueoParcial);
                await dbContext.SaveChangesAsync();

                await transaction.CommitAsync();

                return arqueoParcial.Id;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new InvalidOperationException("Error al registrar el arqueo parcial.", ex);
            }
        }

        public async Task<List<ArqueoCajaDTO>> ObtenerArqueosPorTurnoAsync(long idTurno)
        {
            var arqueos = await dbContext.ArqueoCajas
                .Where(a => a.IdTurno == idTurno)
                .OrderBy(a => a.FechaHora)
                .Select(a => new ArqueoCajaDTO
                {
                    Id = a.Id,
                    IdTurno = a.IdTurno,
                    FechaHora = a.FechaHora,
                    IdUsuario = a.IdUsuario,
                    IdSupervisor = a.IdSupervisor,
                    MontoEsperado = a.MontoEsperado,
                    MontoContado = a.MontoContado,
                    Diferencia = a.Diferencia,
                    Tipo = a.Tipo,
                    Observacion = a.Observacion
                }).ToListAsync();

            return arqueos;
        }
        public async Task<ArqueoCajaDTO> ObtenerArqueoPorIdAsync(long idArqueo)
        {
            var arqueo = await dbContext.ArqueoCajas
                .Include(a => a.TurnoCaja)
                    .ThenInclude(t => t.Caja)
                        .ThenInclude(c => c.Sucursal)
                .Include(a => a.TurnoCaja)
                    .ThenInclude(t => t.Usuario)
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(a => a.Id == idArqueo);

            if (arqueo == null)
                throw new InvalidOperationException("Arqueo no encontrado.");

            return new ArqueoCajaDTO
            {
                Id = arqueo.Id,
                IdTurno = arqueo.IdTurno,
                FechaHora = arqueo.FechaHora,
                IdUsuario = arqueo.IdUsuario,
                MontoEsperado = arqueo.MontoEsperado,
                MontoContado = arqueo.MontoContado,
                TotalVenta = arqueo.TotalVenta,
                Diferencia = arqueo.Diferencia,
                Tipo = arqueo.Tipo,
                Observacion = arqueo.Observacion,
                Usuario =  new UsuarioMantDTO
                {
                    Id = arqueo.Usuario.Id,
                    Nombre = arqueo.Usuario.Nombre,
                    Apellido = arqueo.Usuario.Apellido
                },
                TurnoCaja = new TurnoCajaMantDTO
                {
                    Id = arqueo.TurnoCaja.Id,
                    MontoApertura = arqueo.TurnoCaja.MontoApertura,
                    Caja = new CajaMantDTO
                    {
                        Id = arqueo.TurnoCaja.Caja.Id,
                        Descripcion = arqueo.TurnoCaja.Caja.Descripcion,
                        Ubicacion = arqueo.TurnoCaja.Caja.Ubicacion,
                        Sucursal = new SucursalMantDTO
                        {
                            Id = arqueo.TurnoCaja.Caja.Sucursal.Id,
                            Nombre = arqueo.TurnoCaja.Caja.Sucursal.Nombre,
                            Direccion = arqueo.TurnoCaja.Caja.Sucursal.Direccion,
                            Telefono = arqueo.TurnoCaja.Caja.Sucursal.Telefono
                        }
                    },
                    Usuario =  new UsuarioMantDTO
                    {
                        Id = arqueo.TurnoCaja.Usuario.Id,
                        Nombre = arqueo.TurnoCaja.Usuario.Nombre,
                        Apellido = arqueo.TurnoCaja.Usuario.Apellido
                    }
                }
            };
        }

    }
}
