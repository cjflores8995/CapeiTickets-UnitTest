namespace CT.UI.windows.Formularios
{
    partial class FrmTicketsPendiente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTicketsPendiente));
            this.dtgTicketsPendientes = new System.Windows.Forms.DataGridView();
            this.btnSolucion = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.cmbPrioridad = new System.Windows.Forms.ComboBox();
            this.btnPrioridad = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTicketsPendientes)).BeginInit();
            this.SuspendLayout();
            // 
            // dtgTicketsPendientes
            // 
            this.dtgTicketsPendientes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtgTicketsPendientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgTicketsPendientes.Location = new System.Drawing.Point(37, 101);
            this.dtgTicketsPendientes.Margin = new System.Windows.Forms.Padding(2);
            this.dtgTicketsPendientes.Name = "dtgTicketsPendientes";
            this.dtgTicketsPendientes.RowHeadersWidth = 51;
            this.dtgTicketsPendientes.RowTemplate.Height = 24;
            this.dtgTicketsPendientes.Size = new System.Drawing.Size(791, 301);
            this.dtgTicketsPendientes.TabIndex = 18;
            this.dtgTicketsPendientes.SelectionChanged += new System.EventHandler(this.dtgTicketsPendientes_SelectionChanged);
            // 
            // btnSolucion
            // 
            this.btnSolucion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSolucion.FlatAppearance.BorderColor = System.Drawing.Color.DarkRed;
            this.btnSolucion.FlatAppearance.BorderSize = 2;
            this.btnSolucion.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btnSolucion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkGray;
            this.btnSolucion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSolucion.Font = new System.Drawing.Font("Gadugi", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSolucion.ForeColor = System.Drawing.Color.DarkRed;
            this.btnSolucion.Location = new System.Drawing.Point(38, 447);
            this.btnSolucion.Name = "btnSolucion";
            this.btnSolucion.Size = new System.Drawing.Size(208, 33);
            this.btnSolucion.TabIndex = 17;
            this.btnSolucion.Text = "DAR SOLUCION";
            this.btnSolucion.UseVisualStyleBackColor = true;
            this.btnSolucion.Click += new System.EventHandler(this.btnSolucion_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.Window;
            this.label2.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(34, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(303, 14);
            this.label2.TabIndex = 16;
            this.label2.Text = "Seleccione un Ticket para responderlo y dar una solucion ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.Window;
            this.label1.Font = new System.Drawing.Font("Gadugi", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(33, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(225, 25);
            this.label1.TabIndex = 15;
            this.label1.Text = "TICKETS PENDIENTES";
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
            this.btnCerrar.Location = new System.Drawing.Point(774, 12);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(75, 33);
            this.btnCerrar.TabIndex = 14;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // cmbPrioridad
            // 
            this.cmbPrioridad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbPrioridad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrioridad.Font = new System.Drawing.Font("Gadugi", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPrioridad.FormattingEnabled = true;
            this.cmbPrioridad.Items.AddRange(new object[] {
            "Hardware",
            "Software"});
            this.cmbPrioridad.Location = new System.Drawing.Point(598, 47);
            this.cmbPrioridad.Name = "cmbPrioridad";
            this.cmbPrioridad.Size = new System.Drawing.Size(121, 24);
            this.cmbPrioridad.TabIndex = 28;
            // 
            // btnPrioridad
            // 
            this.btnPrioridad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrioridad.FlatAppearance.BorderColor = System.Drawing.Color.DarkRed;
            this.btnPrioridad.FlatAppearance.BorderSize = 2;
            this.btnPrioridad.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btnPrioridad.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkGray;
            this.btnPrioridad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrioridad.Font = new System.Drawing.Font("Gadugi", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrioridad.ForeColor = System.Drawing.Color.DarkRed;
            this.btnPrioridad.Location = new System.Drawing.Point(383, 41);
            this.btnPrioridad.Name = "btnPrioridad";
            this.btnPrioridad.Size = new System.Drawing.Size(174, 33);
            this.btnPrioridad.TabIndex = 29;
            this.btnPrioridad.Text = "Asignar Prioridad";
            this.btnPrioridad.UseVisualStyleBackColor = true;
            this.btnPrioridad.Click += new System.EventHandler(this.btnPrioridad_Click);
            // 
            // FrmTicketsPendiente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(861, 492);
            this.Controls.Add(this.btnPrioridad);
            this.Controls.Add(this.cmbPrioridad);
            this.Controls.Add(this.dtgTicketsPendientes);
            this.Controls.Add(this.btnSolucion);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCerrar);
            this.Name = "FrmTicketsPendiente";
            this.Text = "FrmTicketsPendiente";
            this.Load += new System.EventHandler(this.FrmTicketsPendiente_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dtgTicketsPendientes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dtgTicketsPendientes;
        private System.Windows.Forms.Button btnSolucion;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.ComboBox cmbPrioridad;
        private System.Windows.Forms.Button btnPrioridad;
    }
}