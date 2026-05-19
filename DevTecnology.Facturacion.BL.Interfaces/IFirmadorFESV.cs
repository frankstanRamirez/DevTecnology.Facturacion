using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface IFirmadorFESV
    {
        public Task<FirmadorFESVOutputDTO> Firmar(object fe); 
    }
}
