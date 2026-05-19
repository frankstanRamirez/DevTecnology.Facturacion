namespace DevTecnology.Facturacion.EN
{
    public class ClienteTelefono
    {
        public int Id { get; set; }
        public string Telefono { get; set; }
        public int IdCliente { get; set; }
        public Cliente? Cliente { get; set; }
    }
}
