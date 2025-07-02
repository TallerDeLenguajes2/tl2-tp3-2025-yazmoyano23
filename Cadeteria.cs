using espacioCadete;
using espacioPedido;
using System.Threading.Channels;

namespace espacioCadeteria
{
    public class Cadeteria 
    {
        private string Nombre;
        private string Telefono;
        private List<Cadete> ListadoCadetes;
        private List<Pedido> ListadoPedidos = new List<Pedido>();

        public Cadeteria(){}
        public Cadeteria( string nombre, string tel){
            this.Nombre = nombre;
            this.Telefono = tel;
        }

        public string MostrarNombreCadeteria(){
            return this.Nombre;
        }

        public string MostrarTelefonoCadeteria(){
            return this.Telefono;
        }

        public string MostrarCadeteria(){
            return $"Nombre: {this.Nombre}, Telefono: {this.Telefono}";
        }

        public string MostrarCadetes(){
            foreach (var cadete in ListadoCadetes)
            {
                return;
            }
        }

        public void AsignarPedidoACadete(int idCadete, int idPedido){ //Debe devolver un booleano, para evitar mostrar por pantalla dentro de los metodos

            //buscar id con linq
            Pedido pedBuscado = ListadoPedidos.Single(p => p.Id == idPedido); //Si encuentra el pedido lo devuelve, si no larga excepcion
            if(pedBuscado != null ){
                foreach (var cadete in ListadoCadetes)
                {
                    if (idCadete == cadete.Id)
                    {
                        cadete.AgregarPedidoALista(pedBuscado);
                    } else
                    {
                        Console.WriteLine("\nNo existe cadete con el id ingresado");
                    }
                }
            }
        }

    }
}

