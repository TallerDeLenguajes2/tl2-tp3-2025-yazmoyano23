// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
using System.IO;
using espacioCadeteria;
Console.WriteLine("Hello, World!");

Cadeteria Micadeteria = new Cadeteria("La Cadeteria", "3814561394");
Console.WriteLine(Micadeteria);

Micadeteria.AgregarCadete(1,"Juan Ledesma", "Gral Paz 550", "3815678796");
Micadeteria.AgregarCadete(2,"Ricardo Ruben", "Prospero Mena 852", "3815678796");

var Cadetes = Micadeteria.GetCadetes();
foreach (var cadete in Cadetes)
{
    Console.WriteLine(cadete);
}

Micadeteria.TomarPedido("Yazmin", "Prospero Mena", "3814411392", "-", "Milanesa");//Se agregaa el cadete a lista

Micadeteria.AsignarPedidoACadete(2, 1);

Micadeteria.TomarPedido("Marcela", "9 de julio", "3814411391", "-", "Milanesa");

Micadeteria.AsignarPedidoACadete(2, 2);

Console.WriteLine("--------Nueva listaishon--------------");
var Pedidos1 = Micadeteria.GetPedidos();
foreach (var pedido in Pedidos1)
{
    Console.WriteLine(pedido);
}


if (Micadeteria.CambiarEstadoDePedidoPorId(2,2) && Micadeteria.CambiarEstadoDePedidoPorId(1,2))
{
    Console.WriteLine("Se modifico el estado correctamente");
}
else
{
    Console.WriteLine("No se pudo modficar");
};

Console.WriteLine("\nJornal cadete 1: $" + Micadeteria.JornalACobrar(1));
Console.WriteLine("\nJornal cadete 2: $" + Micadeteria.JornalACobrar(2));

if (Micadeteria.ReasignarPedidoACadete(1, 1)) 
{
    Micadeteria.CambiarEstadoDePedidoPorId(1, 2);
    Console.WriteLine("\nJornal cadete 1: $" + Micadeteria.JornalACobrar(1));
    Console.WriteLine("\nJornal cadete 2: $" + Micadeteria.JornalACobrar(2));
} else
{
    Console.WriteLine("No se pudo reasignar");
}