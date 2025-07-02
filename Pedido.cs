using espacioCliente;

namespace espacioPedido
{
    public class Pedido
    {
        public enum Estado
        {
            Pendiente,
            Entregado,
            SinAsignar
        }
        private int id;
        private string obs;
        private Cliente cliente;
        private Estado estado;

        public int Id { get => id; set => id = value; }
        public Estado EstadoPedido { get => estado; set => estado = value; }

        public Pedido(){}

        public Pedido(int id, string obs,string nombre,string dir,string tel,string datosDir){
            this.id = id;
            this.obs = obs;
            this.cliente = new Cliente(nombre,dir,tel,datosDir);
            this.estado = Estado.Pendiente;
        }


        public void VerDireccionCLiente(){
            Console.WriteLine("Direccion Cliente: " + cliente.Direccion);
        }

        public void VerDatosCliente(){
            cliente.InfoCliente();
        }

        public void InfoPedido(){
            Console.WriteLine("\nId: " + this.id);
            Console.WriteLine("Observacion: " + this.obs);
            cliente.InfoCliente();
            Console.WriteLine("Estado: " + this.estado);
        }

        
    }
    

}