using CT.App.Aplicacion.ClaseServicio;
using CT.Dominio.Modelo.Entidades;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestCapeiTickets
{
    [TestClass]
    public class UnitTestSolucion
    {
        Solucion_TicketServicio solucionServicio = new Solucion_TicketServicio();
        [TestMethod]
        public void TestMethod1()
        {

            Console.WriteLine("\nTABLA SOLUCION_TICKET\n");

            SOLUCION_TICKET solucion1 = new SOLUCION_TICKET();
            solucion1.TicketID = 2;
            solucion1.Solucion = "Se actualizo el aplicativo mencionado y se valido el reporte donde señalaba el problema";
            solucion1.EstadoSolucion = 0;
            solucionServicio.insertarSolucion(solucion1);

            SOLUCION_TICKET solucion2 = new SOLUCION_TICKET();
            solucion2.TicketID = 3;
            solucion2.Solucion = "Se valido el equipo y se verifico que el problema era por el cable de ethernet dañado, se cambio el cable y se valido correcta la conexion";
            solucion2.EstadoSolucion = 0;
            solucionServicio.insertarSolucion(solucion2);

            SOLUCION_TICKET solucion3 = new SOLUCION_TICKET();
            solucion3.TicketID = 4;
            solucion3.Solucion = "Se reviso el equipo, se realizo proceso de limpieza del equipo, pero el problema persistio, luego se añadio una memoria RAM extra y el problema se solvento";
            solucion3.EstadoSolucion = 0;
            solucionServicio.insertarSolucion(solucion3);

            Console.WriteLine("Listar Soluciones");
            var datosBase2 = solucionServicio.ListarTodo();
            foreach (var item in datosBase2)
            {
                Console.WriteLine(item.SolucionTicketID + " " + item.Solucion + " " + item.EstadoSolucion);
            }

            Console.WriteLine("\nBuscar por ID de la solucion\n");
            var datoBuscado = solucionServicio.buscarPorID(1);
            Console.WriteLine(datoBuscado.TicketID + " " + datoBuscado.Solucion + "  " + datoBuscado.EstadoSolucion);

            Console.WriteLine("\nBuscar por Estado\n");
            var datoBuscado1 = solucionServicio.buscarPorEstado(0);
            Console.WriteLine(datoBuscado1.SolucionTicketID + " " + datoBuscado1.TicketID + "  " + datoBuscado1.Solucion);

            Console.WriteLine("\nBuscar por Tipo de Categoria\n");
            var datoBuscado2 = solucionServicio.buscarPorTipoCategoria("Hardware");
            Console.WriteLine(datoBuscado2.TicketID + " " + datoBuscado2.Solucion);

        }
    }
}
