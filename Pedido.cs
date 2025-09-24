using espacioCliente;
using espacioCadete;

namespace espacioPedido
{
    public enum Estado
    {
        SinAsignar,
        Asignado,
        Entregado
    }
    public class Pedido
    {
        private static int autoincremento = 0;
        private int id;
        private string obs;
        private Cliente cliente;
        private Estado estado;
        private Cadete RefCadete;

        public int Id { get => id; set => id = value; }
        public Estado EstadoPedido { get => estado; set => estado = value; }

        public Pedido() { }

        public Pedido(string obs, string nombre, string dir, string tel, string datosDir)
        {
            this.id = ++autoincremento;
            this.obs = obs;
            this.cliente = new Cliente(nombre, dir, tel, datosDir);
            this.estado = Estado.SinAsignar;
        }

        public override string ToString()
        {
            return $"Id:{this.id}, Observacion Pedido: {this.obs}, Estado: {this.estado}, Cliente: {this.cliente.Nombre}";
        }

        public void SetCadete(Cadete cadeteAsignado)
        {
            this.RefCadete = cadeteAsignado;
            this.estado = Estado.Asignado;
        }

        public int GetIdCadete()
        {
            return RefCadete != null ? RefCadete.Id : 0;
        }
    }
}