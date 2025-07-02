using System.Data.Common;
using espacioPedido;

namespace espacioCadete
{
    public class Cadete
    {
        private int id;
        string nombre;
        string direccion;
        string telefono;
        List<Pedido> ListaPedidos = new List<Pedido>();

        public Cadete(){}

        public Cadete(int id, string nombre, string dir, string tel){
            this.id = id;
            this.nombre = nombre;
            this.direccion = dir;
            this.telefono = tel;
        }

        public int Id { get => id; set => id = value; }

        public string MostrarCadete(){
            return $"Id: {this.id}, Nombre: {this.nombre}, Direccion: {this.direccion}, Telefono: {this.telefono}";
        }

        public void infoCadete(){
            Console.WriteLine($"ID: {this.id}, Nombre: {this.nombre}, Direccion: {this.direccion}, Telefono: {this.telefono}");
            Console.WriteLine($"Listado de Pedidos, Cadete: {this.id}");
            foreach (var pedido in ListaPedidos)
            {
                pedido.InfoPedido();
            }
        }

        public void AgregarPedidoALista(Pedido nuevoPedido){
            nuevoPedido.EstadoPedido = Pedido.Estado.Pendiente;
            ListaPedidos.Add(nuevoPedido);
        }

        public void InfoPedidos(){
           foreach (var pedido in ListaPedidos)
            {
                pedido.InfoPedido();
            }
        }
    }

}