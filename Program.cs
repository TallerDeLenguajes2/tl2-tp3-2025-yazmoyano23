// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
using System.IO;
using espacioCadeteria;
Console.WriteLine("Hello, World!");



Cadeteria Micadeteria = new Cadeteria("La Cadeteria", "3814561394");
Console.WriteLine(Micadeteria.MostrarCadeteria());
List<Cadete> cadetes = new List<Cadete>();
cadetes.Add(new Cadete(1,"Juan Ledesma","Gral Paz 550","3815678796")); 
