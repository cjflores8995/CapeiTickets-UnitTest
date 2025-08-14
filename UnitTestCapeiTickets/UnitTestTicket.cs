using CT.App.Aplicacion.ClaseServicio;
using CT.Dominio.Modelo.Entidades;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;

namespace UnitTestCapeiTickets
{
    [TestClass]
    public class UnitTestTicket
    {
        TicketServicio ticketServicio = new TicketServicio();
        [TestMethod]
        public void TestMethod1()
        {

            Console.WriteLine("\nTABLA TICKET\n");

            TICKET ticket1 = new TICKET();
            ticket1.UsuarioID = 1;
            ticket1.PrioridadID = 1;
            ticket1.CategoriaID = 1;
            ticket1.FechaCreacion = DateTime.Parse("2024-05-28");
            ticket1.Tema = "PowerBI desactualizado";
            ticket1.DescripcionTicket = "Quise abrir un reporte en PowerBI de otro compañero, pero me dice que esta desactualizado";
            ticket1.EstadoTicket = 0;
            ticketServicio.insertarTicket(ticket1);

            TICKET ticket2 = new TICKET();
            ticket2.UsuarioID = 2;
            ticket2.PrioridadID = 1;
            ticket2.CategoriaID = 1;
            ticket2.FechaCreacion = DateTime.Parse("2024-03-10");
            ticket2.Tema = "No tengo internet en mi equipo";
            ticket2.DescripcionTicket = "Al prender mi equipo me di cuenta que el cable de internet estaba conectado pero salia sin conexion, pero si tengo acceso por wifi";
            ticket2.EstadoTicket = 0;
            ticketServicio.insertarTicket(ticket2);

            TICKET ticket3 = new TICKET();
            ticket3.UsuarioID = 3;
            ticket3.PrioridadID = 2;
            ticket3.CategoriaID = 1;
            ticket3.FechaCreacion = DateTime.Parse("2024-01-05");
            ticket3.Tema = "Mi equipo esta lento";
            ticket3.DescripcionTicket = "Al momento de ingresar a mi correo se demora 10 minutos al abrir y a cada rato se traba";
            ticket3.EstadoTicket = 0;
            ticketServicio.insertarTicket(ticket3);

            Console.WriteLine("Listar Tickets");
            var datosBase2 = ticketServicio.ListarTodo();
            foreach (var item in datosBase2)
            {
                Console.WriteLine(item.TicketID + " " + item.FechaCreacion);
            }

            Console.WriteLine("\nBuscar por ID\n");
            var datoBuscado = ticketServicio.buscarPorID(1);
            Console.WriteLine(datoBuscado.UsuarioID + " " + datoBuscado.Tema + " " + datoBuscado.DescripcionTicket);

            string fechaString = "2024-05-28";
            DateTime fechaCreacion = DateTime.ParseExact(fechaString, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            Console.WriteLine("\nBuscar por Fecha de Creacion\n");
            var datoBuscado1 = ticketServicio.buscarPorFechaCreacion(fechaCreacion);
            Console.WriteLine(datoBuscado1.UsuarioID + " " + datoBuscado1.Tema + " " + datoBuscado1.DescripcionTicket);


        }
    }
}
