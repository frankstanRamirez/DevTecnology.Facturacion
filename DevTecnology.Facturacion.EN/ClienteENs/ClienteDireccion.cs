namespace DevTecnology.Facturacion.EN
{
    public class ClienteDireccion
    {
        public int Id { get; set; }
        public string Direccion { get; set; }
        public int IdCliente { get; set; }
        public Cliente? Cliente { get; set; }
    }
}
