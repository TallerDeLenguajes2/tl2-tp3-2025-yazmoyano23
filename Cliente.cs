namespace espacioCliente
{
    public class Cliente
    {
        private string nombre;
        private string direccion;
        private string telefono;
        private string datosReferenciaDireccion;

        public Cliente(){}

        public Cliente(string nombre,string dir,string tel,string datosDir){
            this.nombre = nombre;
            this.Direccion = dir;
            this.telefono = tel;
            this.datosReferenciaDireccion = datosDir;
        }

        public string Direccion { get => direccion; set => direccion = value; }

        public void InfoCliente(){
            Console.WriteLine("Nombre: "  + this.nombre);
            Console.WriteLine("Direccion: "  + this.Direccion);
            Console.WriteLine("Telefono: "  + this.telefono);
            Console.WriteLine("Referencia Direccion: "  + this.datosReferenciaDireccion);
        }
    }   
}
