using CT.App.Aplicacion.ClaseServicio;
using CT.Dominio.Modelo.Abstracciones;
using CT.Dominio.Modelo.Entidades;
using CT.UI.windows.Controladores;
using CT.UI.windows.VistaModelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CT.UI.windows.Formularios
{
    public partial class FrmIngresarTicket : Form
    {
        private TicketController servicio;
        private TicketVistaModelo ticketVM;
        private CategoriaServicio categoriaService;
        private int usuarioID;

        public FrmIngresarTicket(int usuarioID)
        {
            this.usuarioID = usuarioID;
            servicio = new TicketController();
            ticketVM = new TicketVistaModelo();
            InitializeComponent();

            categoriaService = new CategoriaServicio();

            Load += FrmIngresarTicket_Load;
        }

        private void CargarCategorias()
        {
            var categorias = categoriaService.ObtenerCategorias();
            cmbCategoria.DataSource = categorias;
            cmbCategoria.DisplayMember = "Nombre";
            cmbCategoria.ValueMember = "CategoriaID";
        }

        private void FrmIngresarTicket_Load(object sender, EventArgs e)
        {
            CargarCategorias();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void Limpiar()
        {
            txtTema.Text = " ";
            txtDescripcion.Text = " ";
            cmbCategoria.SelectedIndex = 0;
        }

        public void CrearTicket()
        {
            ticketVM.usuarioID = usuarioID;
            ticketVM.fechaCreacion = DateTime.Now;
            ticketVM.prioridadID = 1;
            ticketVM.categoriaID = (int)cmbCategoria.SelectedValue;
            ticketVM.tema = txtTema.Text;
            ticketVM.descripcionTicket = txtDescripcion.Text;
            ticketVM.estadoTicket = 1;

            if (servicio.InsertarTicket(ticketVM))
            {
                MessageBox.Show("Registro Insertado Correctamente");
                Limpiar();
            }
        }

        private void txtUsuarioID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            CrearTicket();
        }
    }
}
