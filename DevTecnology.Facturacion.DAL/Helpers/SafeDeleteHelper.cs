using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.DAL.Helpers
{
    public static class SafeDeleteHelper
    {
        public static async Task<(bool Success, string ErrorMessage)> TryDeleteAsync(Func<Task> deleteOperation)
        {
            try
            {
                await deleteOperation();
                return (true, null);
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException?.Message.Contains("FOREIGN KEY") == true)
                {
                    return (false, "No se puede eliminar: registro relacionado con otros datos.");
                }

                return (false, "Ocurrió un error al eliminar.");
            }
            catch (Exception)
            {
                return (false, "Error inesperado al eliminar.");
            }
        }
    }

}
