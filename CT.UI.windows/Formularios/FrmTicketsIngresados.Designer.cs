namespace CT.UI.windows.Formularios
{
    partial class FrmTicketsIngresados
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTicketsIngresados));
            this.btnCerrar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnPendientes = new System.Windows.Forms.Button();
            this.btnResueltos = new System.Windows.Forms.Button();
            this.dtgTicketsIngresados = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTicketsIngresados)).BeginInit();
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
            this.btnCerrar.Margin = new System.Windows.Forms.Padding(4);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(100, 41);
            this.btnCerrar.TabIndex = 8;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.Window;
            this.label1.Font = new System.Drawing.Font("Gadugi", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(37, 25);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(296, 32);
            this.label1.TabIndex = 9;
            this.label1.Text = "TICKETS INGRESADOS";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.Window;
            this.label2.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(40, 79);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(331, 17);
            this.label2.TabIndex = 10;
            this.label2.Text = "Seleccione una opcion para ver su historial de tickets:";
            // 
            // btnPendientes
            // 
            this.btnPendientes.FlatAppearance.BorderColor = System.Drawing.Color.DarkRed;
            this.btnPendientes.FlatAppearance.BorderSize = 2;
            this.btnPendientes.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btnPendientes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkGray;
            this.btnPendientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPendientes.Font = new System.Drawing.Font("Gadugi", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPendientes.ForeColor = System.Drawing.Color.DarkRed;
            this.btnPendientes.Location = new System.Drawing.Point(243, 159);
            this.btnPendientes.Margin = new System.Windows.Forms.Padding(4);
            this.btnPendientes.Name = "btnPendientes";
            this.btnPendientes.Size = new System.Drawing.Size(171, 41);
            this.btnPendientes.TabIndex = 11;
            this.btnPendientes.Text = "Pendientes";
            this.btnPendientes.UseVisualStyleBackColor = true;
            this.btnPendientes.Click += new System.EventHandler(this.btnPendientes_Click);
            // 
            // btnResueltos
            // 
            this.btnResueltos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnResueltos.FlatAppearance.BorderColor = System.Drawing.Color.DarkRed;
            this.btnResueltos.FlatAppearance.BorderSize = 2;
            this.btnResueltos.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btnResueltos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkGray;
            this.btnResueltos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResueltos.Font = new System.Drawing.Font("Gadugi", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResueltos.ForeColor = System.Drawing.Color.DarkRed;
            this.btnResueltos.Location = new System.Drawing.Point(675, 159);
            this.btnResueltos.Margin = new System.Windows.Forms.Padding(4);
            this.btnResueltos.Name = "btnResueltos";
            this.btnResueltos.Size = new System.Drawing.Size(171, 41);
            this.btnResueltos.TabIndex = 12;
            this.btnResueltos.Text = "Resueltos";
            this.btnResueltos.UseVisualStyleBackColor = true;
            this.btnResueltos.Click += new System.EventHandler(this.btnResueltos_Click);
            // 
            // dtgTicketsIngresados
            // 
            this.dtgTicketsIngresados.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtgTicketsIngresados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgTicketsIngresados.Location = new System.Drawing.Point(43, 242);
            this.dtgTicketsIngresados.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtgTicketsIngresados.Name = "dtgTicketsIngresados";
            this.dtgTicketsIngresados.RowHeadersWidth = 51;
            this.dtgTicketsIngresados.RowTemplate.Height = 24;
            this.dtgTicketsIngresados.Size = new System.Drawing.Size(1007, 313);
            this.dtgTicketsIngresados.TabIndex = 13;
            this.dtgTicketsIngresados.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgTicketsIngresados_CellContentClick);
            // 
            // FrmTicketsIngresados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1113, 614);
            this.Controls.Add(this.dtgTicketsIngresados);
            this.Controls.Add(this.btnResueltos);
            this.Controls.Add(this.btnPendientes);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCerrar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmTicketsIngresados";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dtgTicketsIngresados)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnPendientes;
        private System.Windows.Forms.Button btnResueltos;
        private System.Windows.Forms.DataGridView dtgTicketsIngresados;
    }
}