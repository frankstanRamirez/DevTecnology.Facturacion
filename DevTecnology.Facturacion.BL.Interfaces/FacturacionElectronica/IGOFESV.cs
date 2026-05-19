using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface IGOFESV
    {
        public Task<GOFESVAuthOutputDTO> Auth();
        public Task<GOFERecepcionDTEOutputDTO> RecepcionDTE(string tokenAuth, GOFERecepcionDTEInputDTO gOFERecepcionDTE);
        public Task<GOFEAnularDTEOutputDTO> AnularDTE(string tokenAuth, GOFEAnularDTEInputDTO gOFEAnularDTE);
        public Task<GOFEContigenciaOutputDTO> EnviarEventoContigencia(string tokenAuth, GOFEContigenciaDTEInputDTO gOFEContigenciaDTE);
        public string ObtenerAmbiente();
    }
}
