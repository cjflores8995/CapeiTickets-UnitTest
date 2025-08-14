using CT.App.Aplicacion.ClaseServicio;
using CT.Dominio.Modelo.Entidades;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestCapeiTickets
{
    [TestClass]
    public class UnitTestUsuario
    {
        UsuarioServicio usuarioServicio = new UsuarioServicio();
        [TestMethod]
        public void TestMethod1()
        {
            Console.WriteLine("\nTABLA USUARIO\n");

            Console.WriteLine("Listar Usuarios");
            var datosBase = usuarioServicio.ListarTodo();
            foreach (var item in datosBase)
            {
                Console.WriteLine(item.UsuarioID + " " + item.Nombres + " " + item.Apellidos);
            }

            USUARIO nuevoUsuario = new USUARIO();
            nuevoUsuario.Nombres = "Alvaro Benjamin";
            nuevoUsuario.Apellidos = "Flores Guerrero";
            nuevoUsuario.Correo = "alvaro.flores@capeipi.org.ec";
            nuevoUsuario.Telefono = "0985389667";
            nuevoUsuario.NickUsuario = "floresa";
            nuevoUsuario.FechaCreacion = DateTime.Now;
            nuevoUsuario.RolID = 1;
            nuevoUsuario.EstadoUsuario = 1;
            usuarioServicio.insertarUsuario(nuevoUsuario);

            USUARIO nuevoUsuario1 = new USUARIO();
            nuevoUsuario1.Nombres = "Jorge Antonio";
            nuevoUsuario1.Apellidos = "Garces Zambrano";
            nuevoUsuario1.Correo = "jorge.garces@capeipi.org.ec";
            nuevoUsuario1.Telefono = "0986814241";
            nuevoUsuario1.NickUsuario = "garcesj";
            nuevoUsuario1.FechaCreacion = DateTime.Now;
            nuevoUsuario1.RolID = 1;
            nuevoUsuario1.EstadoUsuario = 1;
            usuarioServicio.insertarUsuario(nuevoUsuario1);

            USUARIO nuevoUsuario2 = new USUARIO();
            nuevoUsuario2.Nombres = "Daena Nicole";
            nuevoUsuario2.Apellidos = "Munoz Beltran";
            nuevoUsuario2.Correo = "daena.munoz@capeipi.org.ec";
            nuevoUsuario2.Telefono = "0986355742";
            nuevoUsuario2.NickUsuario = "munozd";
            nuevoUsuario2.FechaCreacion = DateTime.Now;
            nuevoUsuario2.RolID = 1;
            nuevoUsuario2.EstadoUsuario = 1;
            usuarioServicio.insertarUsuario(nuevoUsuario2);

            Console.WriteLine("Listar Usuarios");
            var datosBase2 = usuarioServicio.ListarTodo();
            foreach (var item in datosBase2)
            {
                Console.WriteLine(item.UsuarioID + " " + item.Nombres + " " + item.Apellidos + " " + item.Correo);
            }



            Console.WriteLine("\nBuscar por Correo\n");
            var datoBuscado = usuarioServicio.buscarPorCorreo("alvaro.flores@capeipi.org.ec");
            Console.WriteLine(datoBuscado.UsuarioID + " " + datoBuscado.Nombres + " " + datoBuscado.Apellidos);

            Console.WriteLine("\nBuscar por Celular\n");
            var datoBuscado1 = usuarioServicio.buscarPorTelefono("0986355742");
            Console.WriteLine(datoBuscado1.UsuarioID + " " + datoBuscado1.Nombres + " " + datoBuscado1.Apellidos);


            Console.WriteLine("\nBuscar por Nombre de Usuario\n");
            var datoBuscado2 = usuarioServicio.buscarPorNick("garcesj");
            Console.WriteLine(datoBuscado2.UsuarioID + " " + datoBuscado2.Nombres + " " + datoBuscado2.Apellidos);



        }

    }
}
