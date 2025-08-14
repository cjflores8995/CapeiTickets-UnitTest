namespace CT.UI.windows.Formularios
{
    partial class FrmAdmin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAdmin));
            this.panelContenedor = new System.Windows.Forms.Panel();
            this.panelFormularios = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnTicketsIngresados = new System.Windows.Forms.Button();
            this.btnestado = new System.Windows.Forms.Button();
            this.btnIngresarTicket = new System.Windows.Forms.Button();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.btnHistorialTicket = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.lblMensajeAdmin = new System.Windows.Forms.Label();
            this.lblCorreoMostrar = new System.Windows.Forms.Label();
            this.lblCorreoUsuario = new System.Windows.Forms.Label();
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.btnGestionUsuario = new System.Windows.Forms.Button();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            this.btnTicketsPendiente = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.configuraciToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.administrarCategoriaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.administrarRodToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.administratPrioridadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panelBarraTitulo = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.administrarPrioridadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.administrarRolToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panelContenedor.SuspendLayout();
            this.panelFormularios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.panelBarraTitulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // panelContenedor
            // 
            this.panelContenedor.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panelContenedor.Controls.Add(this.panelFormularios);
            this.panelContenedor.Controls.Add(this.panelMenu);
            this.panelContenedor.Controls.Add(this.panelBarraTitulo);
            this.panelContenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenedor.Location = new System.Drawing.Point(0, 0);
            this.panelContenedor.Margin = new System.Windows.Forms.Padding(4);
            this.panelContenedor.Name = "panelContenedor";
            this.panelContenedor.Size = new System.Drawing.Size(1467, 805);
            this.panelContenedor.TabIndex = 0;
            // 
            // panelFormularios
            // 
            this.panelFormularios.BackColor = System.Drawing.Color.White;
            this.panelFormularios.Controls.Add(this.pictureBox1);
            this.panelFormularios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFormularios.Location = new System.Drawing.Point(332, 76);
            this.panelFormularios.Margin = new System.Windows.Forms.Padding(4);
            this.panelFormularios.Name = "panelFormularios";
            this.panelFormularios.Size = new System.Drawing.Size(1135, 729);
            this.panelFormularios.TabIndex = 2;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1135, 729);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.DimGray;
            this.panelMenu.Controls.Add(this.btnTicketsIngresados);
            this.panelMenu.Controls.Add(this.btnestado);
            this.panelMenu.Controls.Add(this.btnIngresarTicket);
            this.panelMenu.Controls.Add(this.pictureBox3);
            this.panelMenu.Controls.Add(this.btnHistorialTicket);
            this.panelMenu.Controls.Add(this.label2);
            this.panelMenu.Controls.Add(this.lblMensajeAdmin);
            this.panelMenu.Controls.Add(this.lblCorreoMostrar);
            this.panelMenu.Controls.Add(this.lblCorreoUsuario);
            this.panelMenu.Controls.Add(this.lblBienvenida);
            this.panelMenu.Controls.Add(this.btnGestionUsuario);
            this.panelMenu.Controls.Add(this.btnCerrarSesion);
            this.panelMenu.Controls.Add(this.btnTicketsPendiente);
            this.panelMenu.Controls.Add(this.menuStrip1);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 76);
            this.panelMenu.Margin = new System.Windows.Forms.Padding(4);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(332, 729);
            this.panelMenu.TabIndex = 1;
            // 
            // btnTicketsIngresados
            // 
            this.btnTicketsIngresados.FlatAppearance.BorderSize = 0;
            this.btnTicketsIngresados.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black;
            this.btnTicketsIngresados.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnTicketsIngresados.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTicketsIngresados.Font = new System.Drawing.Font("Gadugi", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTicketsIngresados.ForeColor = System.Drawing.Color.DarkRed;
            this.btnTicketsIngresados.Image = ((System.Drawing.Image)(resources.GetObject("btnTicketsIngresados.Image")));
            this.btnTicketsIngresados.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTicketsIngresados.Location = new System.Drawing.Point(24, 570);
            this.btnTicketsIngresados.Margin = new System.Windows.Forms.Padding(4);
            this.btnTicketsIngresados.Name = "btnTicketsIngresados";
            this.btnTicketsIngresados.Size = new System.Drawing.Size(252, 53);
            this.btnTicketsIngresados.TabIndex = 22;
            this.btnTicketsIngresados.Text = "Mis Tickets";
            this.btnTicketsIngresados.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTicketsIngresados.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTicketsIngresados.UseVisualStyleBackColor = true;
            this.btnTicketsIngresados.Click += new System.EventHandler(this.btnTicketsIngresados_Click);
            // 
            // btnestado
            // 
            this.btnestado.FlatAppearance.BorderSize = 0;
            this.btnestado.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black;
            this.btnestado.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnestado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnestado.Font = new System.Drawing.Font("Gadugi", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnestado.ForeColor = System.Drawing.Color.DarkRed;
            this.btnestado.Image = ((System.Drawing.Image)(resources.GetObject("btnestado.Image")));
            this.btnestado.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnestado.Location = new System.Drawing.Point(81, 0);
            this.btnestado.Margin = new System.Windows.Forms.Padding(4);
            this.btnestado.Name = "btnestado";
            this.btnestado.Size = new System.Drawing.Size(195, 47);
            this.btnestado.TabIndex = 21;
            this.btnestado.Text = " Editar Perfil";
            this.btnestado.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnestado.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnestado.UseVisualStyleBackColor = true;
            this.btnestado.Click += new System.EventHandler(this.btnestado_Click);
            // 
            // btnIngresarTicket
            // 
            this.btnIngresarTicket.FlatAppearance.BorderSize = 0;
            this.btnIngresarTicket.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black;
            this.btnIngresarTicket.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnIngresarTicket.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIngresarTicket.Font = new System.Drawing.Font("Gadugi", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIngresarTicket.ForeColor = System.Drawing.Color.DarkRed;
            this.btnIngresarTicket.Image = ((System.Drawing.Image)(resources.GetObject("btnIngresarTicket.Image")));
            this.btnIngresarTicket.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnIngresarTicket.Location = new System.Drawing.Point(0, 256);
            this.btnIngresarTicket.Margin = new System.Windows.Forms.Padding(4);
            this.btnIngresarTicket.Name = "btnIngresarTicket";
            this.btnIngresarTicket.Size = new System.Drawing.Size(236, 53);
            this.btnIngresarTicket.TabIndex = 20;
            this.btnIngresarTicket.Text = "Ingresar Ticket";
            this.btnIngresarTicket.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIngresarTicket.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnIngresarTicket.UseVisualStyleBackColor = true;
            this.btnIngresarTicket.Click += new System.EventHandler(this.button1_Click);
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(4, 190);
            this.pictureBox3.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(53, 41);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox3.TabIndex = 19;
            this.pictureBox3.TabStop = false;
            // 
            // btnHistorialTicket
            // 
            this.btnHistorialTicket.FlatAppearance.BorderSize = 0;
            this.btnHistorialTicket.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black;
            this.btnHistorialTicket.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnHistorialTicket.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistorialTicket.Font = new System.Drawing.Font("Gadugi", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHistorialTicket.ForeColor = System.Drawing.Color.DarkRed;
            this.btnHistorialTicket.Image = ((System.Drawing.Image)(resources.GetObject("btnHistorialTicket.Image")));
            this.btnHistorialTicket.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnHistorialTicket.Location = new System.Drawing.Point(4, 487);
            this.btnHistorialTicket.Margin = new System.Windows.Forms.Padding(4);
            this.btnHistorialTicket.Name = "btnHistorialTicket";
            this.btnHistorialTicket.Size = new System.Drawing.Size(274, 53);
            this.btnHistorialTicket.TabIndex = 18;
            this.btnHistorialTicket.Text = "Historial de Tickets";
            this.btnHistorialTicket.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHistorialTicket.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnHistorialTicket.UseVisualStyleBackColor = true;
            this.btnHistorialTicket.Click += new System.EventHandler(this.btnHistorialTicket_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Gadugi", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkRed;
            this.label2.Location = new System.Drawing.Point(-1, 114);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 28);
            this.label2.TabIndex = 17;
            this.label2.Text = "En sesión:";
            // 
            // lblMensajeAdmin
            // 
            this.lblMensajeAdmin.AutoSize = true;
            this.lblMensajeAdmin.Font = new System.Drawing.Font("Gadugi", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMensajeAdmin.ForeColor = System.Drawing.Color.Snow;
            this.lblMensajeAdmin.Location = new System.Drawing.Point(140, 114);
            this.lblMensajeAdmin.Name = "lblMensajeAdmin";
            this.lblMensajeAdmin.Size = new System.Drawing.Size(172, 28);
            this.lblMensajeAdmin.TabIndex = 16;
            this.lblMensajeAdmin.Text = "________________";
            // 
            // lblCorreoMostrar
            // 
            this.lblCorreoMostrar.AutoSize = true;
            this.lblCorreoMostrar.Font = new System.Drawing.Font("Gadugi", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCorreoMostrar.ForeColor = System.Drawing.Color.Snow;
            this.lblCorreoMostrar.Location = new System.Drawing.Point(93, 142);
            this.lblCorreoMostrar.Name = "lblCorreoMostrar";
            this.lblCorreoMostrar.Size = new System.Drawing.Size(0, 19);
            this.lblCorreoMostrar.TabIndex = 14;
            // 
            // lblCorreoUsuario
            // 
            this.lblCorreoUsuario.AutoSize = true;
            this.lblCorreoUsuario.Font = new System.Drawing.Font("Gadugi", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCorreoUsuario.ForeColor = System.Drawing.Color.DarkRed;
            this.lblCorreoUsuario.Location = new System.Drawing.Point(20, 142);
            this.lblCorreoUsuario.Name = "lblCorreoUsuario";
            this.lblCorreoUsuario.Size = new System.Drawing.Size(0, 19);
            this.lblCorreoUsuario.TabIndex = 13;
            // 
            // lblBienvenida
            // 
            this.lblBienvenida.AutoSize = true;
            this.lblBienvenida.Font = new System.Drawing.Font("Gadugi", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBienvenida.ForeColor = System.Drawing.Color.Snow;
            this.lblBienvenida.Location = new System.Drawing.Point(75, 55);
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.Size = new System.Drawing.Size(180, 34);
            this.lblBienvenida.TabIndex = 10;
            this.lblBienvenida.Text = "¡Bienvenido!";
            // 
            // btnGestionUsuario
            // 
            this.btnGestionUsuario.FlatAppearance.BorderSize = 0;
            this.btnGestionUsuario.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black;
            this.btnGestionUsuario.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnGestionUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGestionUsuario.Font = new System.Drawing.Font("Gadugi", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGestionUsuario.ForeColor = System.Drawing.Color.DarkRed;
            this.btnGestionUsuario.Image = ((System.Drawing.Image)(resources.GetObject("btnGestionUsuario.Image")));
            this.btnGestionUsuario.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGestionUsuario.Location = new System.Drawing.Point(0, 335);
            this.btnGestionUsuario.Margin = new System.Windows.Forms.Padding(4);
            this.btnGestionUsuario.Name = "btnGestionUsuario";
            this.btnGestionUsuario.Size = new System.Drawing.Size(278, 53);
            this.btnGestionUsuario.TabIndex = 4;
            this.btnGestionUsuario.Text = "Administrar Usuarios";
            this.btnGestionUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGestionUsuario.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnGestionUsuario.UseVisualStyleBackColor = true;
            this.btnGestionUsuario.Click += new System.EventHandler(this.btnIngresarTicket_Click);
            // 
            // btnCerrarSesion
            // 
            this.btnCerrarSesion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCerrarSesion.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnCerrarSesion.FlatAppearance.BorderSize = 3;
            this.btnCerrarSesion.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black;
            this.btnCerrarSesion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnCerrarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrarSesion.Font = new System.Drawing.Font("Gadugi", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrarSesion.ForeColor = System.Drawing.Color.Snow;
            this.btnCerrarSesion.Image = ((System.Drawing.Image)(resources.GetObject("btnCerrarSesion.Image")));
            this.btnCerrarSesion.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCerrarSesion.Location = new System.Drawing.Point(0, 660);
            this.btnCerrarSesion.Margin = new System.Windows.Forms.Padding(4);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(332, 69);
            this.btnCerrarSesion.TabIndex = 3;
            this.btnCerrarSesion.Text = "             Cerrar Sesion";
            this.btnCerrarSesion.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCerrarSesion.UseVisualStyleBackColor = true;
            this.btnCerrarSesion.Click += new System.EventHandler(this.btnCerrarSesion_Click);
            // 
            // btnTicketsPendiente
            // 
            this.btnTicketsPendiente.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            this.btnTicketsPendiente.FlatAppearance.BorderSize = 0;
            this.btnTicketsPendiente.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black;
            this.btnTicketsPendiente.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnTicketsPendiente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTicketsPendiente.Font = new System.Drawing.Font("Gadugi", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTicketsPendiente.ForeColor = System.Drawing.Color.DarkRed;
            this.btnTicketsPendiente.Image = ((System.Drawing.Image)(resources.GetObject("btnTicketsPendiente.Image")));
            this.btnTicketsPendiente.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnTicketsPendiente.Location = new System.Drawing.Point(-13, 411);
            this.btnTicketsPendiente.Margin = new System.Windows.Forms.Padding(4);
            this.btnTicketsPendiente.Name = "btnTicketsPendiente";
            this.btnTicketsPendiente.Size = new System.Drawing.Size(289, 53);
            this.btnTicketsPendiente.TabIndex = 1;
            this.btnTicketsPendiente.Text = "Tickets Pendientes";
            this.btnTicketsPendiente.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTicketsPendiente.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTicketsPendiente.UseVisualStyleBackColor = true;
            this.btnTicketsPendiente.Click += new System.EventHandler(this.button2_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.DimGray;
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.configuraciToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(61, 193);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(164, 32);
            this.menuStrip1.Stretch = false;
            this.menuStrip1.TabIndex = 15;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // configuraciToolStripMenuItem
            // 
            this.configuraciToolStripMenuItem.BackColor = System.Drawing.Color.DimGray;
            this.configuraciToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.configuraciToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.administrarCategoriaToolStripMenuItem,
            this.administrarRodToolStripMenuItem,
            this.administratPrioridadToolStripMenuItem});
            this.configuraciToolStripMenuItem.Font = new System.Drawing.Font("Gadugi", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.configuraciToolStripMenuItem.ForeColor = System.Drawing.Color.DarkRed;
            this.configuraciToolStripMenuItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.configuraciToolStripMenuItem.ImageTransparentColor = System.Drawing.Color.Black;
            this.configuraciToolStripMenuItem.Name = "configuraciToolStripMenuItem";
            this.configuraciToolStripMenuItem.Size = new System.Drawing.Size(157, 28);
            this.configuraciToolStripMenuItem.Text = "Configuracion";
            this.configuraciToolStripMenuItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.configuraciToolStripMenuItem.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            // 
            // administrarCategoriaToolStripMenuItem
            // 
            this.administrarCategoriaToolStripMenuItem.BackColor = System.Drawing.Color.Gray;
            this.administrarCategoriaToolStripMenuItem.Font = new System.Drawing.Font("Gadugi", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.administrarCategoriaToolStripMenuItem.ForeColor = System.Drawing.Color.DarkRed;
            this.administrarCategoriaToolStripMenuItem.Name = "administrarCategoriaToolStripMenuItem";
            this.administrarCategoriaToolStripMenuItem.Size = new System.Drawing.Size(260, 26);
            this.administrarCategoriaToolStripMenuItem.Text = "Administrar Categoria";
            this.administrarCategoriaToolStripMenuItem.TextDirection = System.Windows.Forms.ToolStripTextDirection.Horizontal;
            this.administrarCategoriaToolStripMenuItem.Click += new System.EventHandler(this.administrarCategoriaToolStripMenuItem_Click);
            // 
            // administrarRodToolStripMenuItem
            // 
            this.administrarRodToolStripMenuItem.BackColor = System.Drawing.Color.Gray;
            this.administrarRodToolStripMenuItem.Font = new System.Drawing.Font("Gadugi", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.administrarRodToolStripMenuItem.ForeColor = System.Drawing.Color.DarkRed;
            this.administrarRodToolStripMenuItem.Name = "administrarRodToolStripMenuItem";
            this.administrarRodToolStripMenuItem.Size = new System.Drawing.Size(260, 26);
            this.administrarRodToolStripMenuItem.Text = "Administrar Rol";
            this.administrarRodToolStripMenuItem.Click += new System.EventHandler(this.administrarRodToolStripMenuItem_Click);
            // 
            // administratPrioridadToolStripMenuItem
            // 
            this.administratPrioridadToolStripMenuItem.BackColor = System.Drawing.Color.Gray;
            this.administratPrioridadToolStripMenuItem.Font = new System.Drawing.Font("Gadugi", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.administratPrioridadToolStripMenuItem.ForeColor = System.Drawing.Color.DarkRed;
            this.administratPrioridadToolStripMenuItem.Name = "administratPrioridadToolStripMenuItem";
            this.administratPrioridadToolStripMenuItem.Size = new System.Drawing.Size(260, 26);
            this.administratPrioridadToolStripMenuItem.Text = "Administrat Prioridad";
            this.administratPrioridadToolStripMenuItem.Click += new System.EventHandler(this.administratPrioridadToolStripMenuItem_Click);
            // 
            // panelBarraTitulo
            // 
            this.panelBarraTitulo.BackColor = System.Drawing.Color.DarkRed;
            this.panelBarraTitulo.Controls.Add(this.pictureBox2);
            this.panelBarraTitulo.Controls.Add(this.label1);
            this.panelBarraTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBarraTitulo.Location = new System.Drawing.Point(0, 0);
            this.panelBarraTitulo.Margin = new System.Windows.Forms.Padding(4);
            this.panelBarraTitulo.Name = "panelBarraTitulo";
            this.panelBarraTitulo.Size = new System.Drawing.Size(1467, 76);
            this.panelBarraTitulo.TabIndex = 0;
            this.panelBarraTitulo.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panelBarraTitulo_MouseMove);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(284, 7);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(50, 50);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox2.TabIndex = 5;
            this.pictureBox2.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Berlin Sans FB", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label1.Location = new System.Drawing.Point(16, 15);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(239, 46);
            this.label1.TabIndex = 4;
            this.label1.Text = "CapeiTickets";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // administrarPrioridadToolStripMenuItem
            // 
            this.administrarPrioridadToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.administrarPrioridadToolStripMenuItem.Font = new System.Drawing.Font("Gadugi", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.administrarPrioridadToolStripMenuItem.ForeColor = System.Drawing.Color.DarkRed;
            this.administrarPrioridadToolStripMenuItem.Name = "administrarPrioridadToolStripMenuItem";
            this.administrarPrioridadToolStripMenuItem.Size = new System.Drawing.Size(144, 23);
            this.administrarPrioridadToolStripMenuItem.Text = "Administrar Prioridad";
            // 
            // administrarRolToolStripMenuItem
            // 
            this.administrarRolToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.administrarRolToolStripMenuItem.Font = new System.Drawing.Font("Gadugi", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.administrarRolToolStripMenuItem.ForeColor = System.Drawing.Color.DarkRed;
            this.administrarRolToolStripMenuItem.Name = "administrarRolToolStripMenuItem";
            this.administrarRolToolStripMenuItem.Size = new System.Drawing.Size(109, 23);
            this.administrarRolToolStripMenuItem.Text = "Administrar Rol";
            // 
            // FrmAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1467, 805);
            this.Controls.Add(this.panelContenedor);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(901, 605);
            this.Name = "FrmAdmin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Administrador";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelContenedor.ResumeLayout(false);
            this.panelFormularios.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panelBarraTitulo.ResumeLayout(false);
            this.panelBarraTitulo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelContenedor;
        private System.Windows.Forms.Panel panelFormularios;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Panel panelBarraTitulo;
        private System.Windows.Forms.Button btnTicketsPendiente;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.Button btnGestionUsuario;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Label lblCorreoUsuario;
        private System.Windows.Forms.Label lblCorreoMostrar;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblMensajeAdmin;
        private System.Windows.Forms.Button btnHistorialTicket;
        private System.Windows.Forms.ToolStripMenuItem configuraciToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem administrarCategoriaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem administrarPrioridadToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem administrarRolToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem administrarRodToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem administratPrioridadToolStripMenuItem;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Button btnIngresarTicket;
        private System.Windows.Forms.Button btnestado;
        private System.Windows.Forms.Button btnTicketsIngresados;
    }
}