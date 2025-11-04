using System;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class PersonaController1 : Controller
    {
        public IActionResult Index()
        {
            List<Persona> lista = new List<Persona>();
            Persona Per1 = new Persona();

            Per1.Id = 1;
            Per1.Nombre = "Juan";
            Per1.PrimerApellido = "Pérez";
            Per1.SegundoApellido = "Gómez";
            lista.Add(Per1);

            Persona Per2 = new Persona();
            Per2.Id = 2;
            Per2.Nombre = "María";
            Per2.PrimerApellido = "López";
            Per2.SegundoApellido = "Martínez";
            lista.Add(Per2);

            Persona Per3 = new Persona();
            Per3.Id = 3;
            Per3.Nombre = "Carlos";
            Per3.PrimerApellido = "Sánchez";
            Per3.SegundoApellido = "Rodríguez";
            lista.Add(Per3);

            return View(lista);
        }
    }
}
