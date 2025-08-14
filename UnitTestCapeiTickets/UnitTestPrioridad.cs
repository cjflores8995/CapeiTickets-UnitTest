using CT.App.Aplicacion.ClaseServicio;
using CT.Dominio.Modelo.Entidades;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;

namespace UnitTestCapeiTickets
{
    [TestClass]
    public class UnitTestPrioridad
    {
        PrioridadServicio prioridadServicio = new PrioridadServicio();
        [TestMethod]
        public void TestMethod1()
        {

            Console.WriteLine("\nTABLA PRIORIDAD\n");


            PRIORIDAD prioridad1 = new PRIORIDAD();
            prioridad1.DescripcionPrioridad = "Tiempo estimado de 1 a 3 semanas";
            prioridad1.EstadoPrioridad = 1;
            prioridad1.Tipo = "Baja";
            prioridadServicio.insertarPrioridad(prioridad1);

            PRIORIDAD prioridad2 = new PRIORIDAD();
            prioridad2.DescripcionPrioridad = "Tiempo estimado de 5 a 7 dias";
            prioridad2.EstadoPrioridad = 1;
            prioridad2.Tipo = "Media";
            prioridadServicio.insertarPrioridad(prioridad2);

            PRIORIDAD prioridad3 = new PRIORIDAD();
            prioridad3.DescripcionPrioridad = "Tiempo estimado de 1 a 3 dias";
            prioridad3.EstadoPrioridad = 1;
            prioridad3.Tipo = "Alta";
            prioridadServicio.insertarPrioridad(prioridad3);

            Console.WriteLine("Listar Prioridades");
            var datosBase2 = prioridadServicio.ListarTodo();
            foreach (var item in datosBase2)
            {
                Console.WriteLine(item.PrioridadID + " " + item.DescripcionPrioridad + " " + item.EstadoPrioridad);
            }

            Console.WriteLine("\nBuscar por ID\n");
            var datoBuscado = prioridadServicio.buscarPorID(1);
            Console.WriteLine(datoBuscado.PrioridadID + " " + datoBuscado.Tipo + " " + datoBuscado.DescripcionPrioridad);


            Console.WriteLine("\nBuscar por Tipo\n");
            var datoBuscado1 = prioridadServicio.buscarPorTipo("Alta");
            Console.WriteLine(datoBuscado1.PrioridadID + " " + datoBuscado1.Tipo + " " + datoBuscado1.DescripcionPrioridad);


            Console.WriteLine("\nBuscar por Descripcion\n");
            var datoBuscado2 = prioridadServicio.buscarPorDescripcion("semanas");
            Console.WriteLine(datoBuscado2.PrioridadID + " " + datoBuscado2.Tipo + " " + datoBuscado2.DescripcionPrioridad);


        }
    }
}
