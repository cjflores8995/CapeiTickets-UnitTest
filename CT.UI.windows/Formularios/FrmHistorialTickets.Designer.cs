namespace CT.UI.windows.Formularios
{
    partial class FrmHistorialTickets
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmHistorialTickets));
            this.btnCerrar = new System.Windows.Forms.Button();
            this.lblHistorialTickets = new System.Windows.Forms.Label();
            this.btnBuscarTickets = new System.Windows.Forms.Button();
            this.dgvHistorial = new System.Windows.Forms.DataGridView();
            this.txtNickUsuario = new System.Windows.Forms.TextBox();
            this.lblIngresoUsuario = new System.Windows.Forms.Label();
            this.lblHistoricoTicketsUsuario = new System.Windows.Forms.Label();
            this.btnListar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorial)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCerrar
            // 
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.FlatAppearance.BorderColor = System.Drawing.Color.DarkRed;
            this.btnCerrar.FlatAppearance.BorderSize = 2;
            this.btnCerrar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btnCerrar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkGray;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Font = new System.Drawing.Font("Gadugi", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrar.ForeColor = System.Drawing.Color.DarkRed;
            this.btnCerrar.Location = new System.Drawing.Point(997, 15);
            this.btnCerrar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(100, 41);
            this.btnCerrar.TabIndex = 8;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // lblHistorialTickets
            // 
            this.lblHistorialTickets.AutoSize = true;
            this.lblHistorialTickets.BackColor = System.Drawing.SystemColors.Window;
            this.lblHistorialTickets.Font = new System.Drawing.Font("Gadugi", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHistorialTickets.Location = new System.Drawing.Point(37, 25);
            this.lblHistorialTickets.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHistorialTickets.Name = "lblHistorialTickets";
            this.lblHistorialTickets.Size = new System.Drawing.Size(489, 32);
            this.lblHistorialTickets.TabIndex = 9;
            this.lblHistorialTickets.Text = "HISTORICO DE TICKETS INGRESADOS";
            // 
            // btnBuscarTickets
            // 
            this.btnBuscarTickets.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBuscarTickets.FlatAppearance.BorderColor = System.Drawing.Color.DarkRed;
            this.btnBuscarTickets.FlatAppearance.BorderSize = 2;
            this.btnBuscarTickets.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btnBuscarTickets.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkGray;
            this.btnBuscarTickets.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscarTickets.Font = new System.Drawing.Font("Gadugi", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscarTickets.ForeColor = System.Drawing.Color.DarkRed;
            this.btnBuscarTickets.Location = new System.Drawing.Point(900, 386);
            this.btnBuscarTickets.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnBuscarTickets.Name = "btnBuscarTickets";
            this.btnBuscarTickets.Size = new System.Drawing.Size(171, 41);
            this.btnBuscarTickets.TabIndex = 12;
            this.btnBuscarTickets.Text = "Buscar Tickets";
            this.btnBuscarTickets.UseVisualStyleBackColor = true;
            this.btnBuscarTickets.Click += new System.EventHandler(this.btnBuscarTickets_Click);
            // 
            // dgvHistorial
            // 
            this.dgvHistorial.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvHistorial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistorial.Location = new System.Drawing.Point(24, 95);
            this.dgvHistorial.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvHistorial.Name = "dgvHistorial";
            this.dgvHistorial.RowHeadersWidth = 51;
            this.dgvHistorial.RowTemplate.Height = 24;
            this.dgvHistorial.Size = new System.Drawing.Size(819, 508);
            this.dgvHistorial.TabIndex = 13;
            // 
            // txtNickUsuario
            // 
            this.txtNickUsuario.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNickUsuario.Location = new System.Drawing.Point(900, 308);
            this.txtNickUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtNickUsuario.Name = "txtNickUsuario";
            this.txtNickUsuario.Size = new System.Drawing.Size(171, 22);
            this.txtNickUsuario.TabIndex = 14;
            // 
            // lblIngresoUsuario
            // 
            this.lblIngresoUsuario.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblIngresoUsuario.AutoSize = true;
            this.lblIngresoUsuario.BackColor = System.Drawing.SystemColors.Window;
            this.lblIngresoUsuario.Font = new System.Drawing.Font("Gadugi", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIngresoUsuario.Location = new System.Drawing.Point(909, 261);
            this.lblIngresoUsuario.Name = "lblIngresoUsuario";
            this.lblIngresoUsuario.Size = new System.Drawing.Size(151, 20);
            this.lblIngresoUsuario.TabIndex = 15;
            this.lblIngresoUsuario.Text = "Ingrese el Usuario";
            // 
            // lblHistoricoTicketsUsuario
            // 
            this.lblHistoricoTicketsUsuario.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHistoricoTicketsUsuario.BackColor = System.Drawing.SystemColors.Window;
            this.lblHistoricoTicketsUsuario.Font = new System.Drawing.Font("Gadugi", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHistoricoTicketsUsuario.Location = new System.Drawing.Point(891, 95);
            this.lblHistoricoTicketsUsuario.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHistoricoTicketsUsuario.Name = "lblHistoricoTicketsUsuario";
            this.lblHistoricoTicketsUsuario.Size = new System.Drawing.Size(197, 138);
            this.lblHistoricoTicketsUsuario.TabIndex = 16;
            this.lblHistoricoTicketsUsuario.Text = "Buscar historico de Tickets por usuario";
            this.lblHistoricoTicketsUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnListar
            // 
            this.btnListar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnListar.FlatAppearance.BorderColor = System.Drawing.Color.DarkRed;
            this.btnListar.FlatAppearance.BorderSize = 2;
            this.btnListar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btnListar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkGray;
            this.btnListar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListar.Font = new System.Drawing.Font("Gadugi", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListar.ForeColor = System.Drawing.Color.DarkRed;
            this.btnListar.Location = new System.Drawing.Point(672, 15);
            this.btnListar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnListar.Name = "btnListar";
            this.btnListar.Size = new System.Drawing.Size(171, 41);
            this.btnListar.TabIndex = 17;
            this.btnListar.Text = "Mostrar Todo";
            this.btnListar.UseVisualStyleBackColor = true;
            this.btnListar.Click += new System.EventHandler(this.btnListar_Click);
            // 
            // FrmHistorialTickets
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1113, 614);
            this.Controls.Add(this.btnListar);
            this.Controls.Add(this.lblHistoricoTicketsUsuario);
            this.Controls.Add(this.lblIngresoUsuario);
            this.Controls.Add(this.txtNickUsuario);
            this.Controls.Add(this.dgvHistorial);
            this.Controls.Add(this.btnBuscarTickets);
            this.Controls.Add(this.lblHistorialTickets);
            this.Controls.Add(this.btnCerrar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FrmHistorialTickets";
            this.Text = "Historial de Tickets";
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorial)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Label lblHistorialTickets;
        private System.Windows.Forms.Button btnBuscarTickets;
        private System.Windows.Forms.DataGridView dgvHistorial;
        private System.Windows.Forms.TextBox txtNickUsuario;
        private System.Windows.Forms.Label lblIngresoUsuario;
        private System.Windows.Forms.Label lblHistoricoTicketsUsuario;
        private System.Windows.Forms.Button btnListar;
    }
}