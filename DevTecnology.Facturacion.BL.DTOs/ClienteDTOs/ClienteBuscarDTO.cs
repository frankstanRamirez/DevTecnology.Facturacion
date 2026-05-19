namespace DevTecnology.Facturacion.BL.DTOs.ClienteDTOs
{
    public class ClienteBuscarDTO : PaginacionInputDTO
    {
        public string Dui_Cliente_Like { get; set; }
        public string Nombre_Cliente_Like { get; set; }
        public string Apellido_Cliente_Like { get; set; }
        public string Rol_Equal { get; set; }
        public byte TipoCliente { get; set; }
        public int Estado_Like { get; set; }
        public string? Telefono { get; set; }

    }
}
