using CT.App.Aplicacion.ClaseServicio;
using CT.Dominio.Modelo.Entidades;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestCapeiTickets
{
    [TestClass]
    public class UnitTestCategoria
    {
        CategoriaServicio categoriaServicio = new CategoriaServicio();
        [TestMethod]
        public void TestMethod1()
        {

            Console.WriteLine("\nTABLA CATEGORIA\n");


            CATEGORIA nuevaCategoria = new CATEGORIA();
            nuevaCategoria.CategoriaID = 1;
            nuevaCategoria.Nombre = "Software";
            nuevaCategoria.EstadoCategoria = 1;
            nuevaCategoria.DescripcionCategoria = "Problemas con aplicaciones en los equipos";
            categoriaServicio.insertarCategoria(nuevaCategoria);

            CATEGORIA nuevaCategoria1 = new CATEGORIA();
            nuevaCategoria1.CategoriaID = 2;
            nuevaCategoria1.Nombre = "Hardware";
            nuevaCategoria1.EstadoCategoria = 1;
            nuevaCategoria1.DescripcionCategoria = "Problemas con el equipo en general";
            categoriaServicio.insertarCategoria(nuevaCategoria1);

            Console.WriteLine("Listar Categorias");
            var datosBase = categoriaServicio.ListarTodo();
            foreach (var item in datosBase)
            {
                Console.WriteLine(item.Nombre + " " + item.DescripcionCategoria + " " + item.EstadoCategoria);
            }

            Console.WriteLine("\nBuscar por Tipo de Categoria\n");
            var datoBuscado = categoriaServicio.buscarPorTipo("Hardware");
            Console.WriteLine(datoBuscado.Nombre + " " + datoBuscado.DescripcionCategoria + "  " + datoBuscado.EstadoCategoria);

            Console.WriteLine("\nBuscar por Estado\n");
            var datoBuscado1 = categoriaServicio.buscarPorEstado(1);
            Console.WriteLine(datoBuscado1.Nombre + " " + datoBuscado1.DescripcionCategoria + "  " + datoBuscado1.EstadoCategoria);

            Console.WriteLine("\nBuscar por palabra\n");
            var datoBuscado2 = categoriaServicio.buscarPorPalabra("general");
            Console.WriteLine(datoBuscado2.Nombre + " " + datoBuscado2.DescripcionCategoria + "  " + datoBuscado2.EstadoCategoria);
        }
    }
}
