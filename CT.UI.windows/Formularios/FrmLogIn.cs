using CT.App.Aplicacion.ClaseServicio;
using CT.App.AplicacionDTO.DTO;

using System;
using System.Windows.Forms;

namespace CT.UI.windows.Formularios
{
    public partial class FrmLogIn : Form
    {
        private readonly IAuthService _auth;
        public static int UsuarioID { get; private set; }

        public FrmLogIn() : this(new SqlAuthService()) { }

        public FrmLogIn(IAuthService authService)
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(FrmLogIn_KeyDown);
            _auth = authService;
        }

        public static int ObtenerUsuarioID() => UsuarioID;

        public void Logear(string usuario, string contrasena)
        {
            var res = _auth.TryLogin(usuario, contrasena);
            if (res.Success)
            {
                UsuarioID = res.UsuarioID;
                this.Hide();
                if (res.RolID == 1)
                    new FrmAdmin(res.Nombres, UsuarioID).Show();
                else if (res.RolID == 2)
                    new FrmUsuario(res.Nombres, UsuarioID).Show();
            }
            else
            {
                MessageBox.Show(res.Error ?? "Usuario y/o Contraseña incorrecta");
            }
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e) =>
            Logear(this.txtUsuario.Text, this.txtContraseña.Text);

        private void FrmLogIn_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Logear(this.txtUsuario.Text, this.txtContraseña.Text);
                e.SuppressKeyPress = true;
            }
        }

        private void btnRecuperarContrasena_Click(object sender, EventArgs e)
        {
            FrmRecuperarContrasena frmRecuperar = new FrmRecuperarContrasena();
            frmRecuperar.ShowDialog();
        }
    }

    //public partial class FrmLogIn : Form
    //{
    //    public FrmLogIn()
    //    {
    //        InitializeComponent();
    //        this.KeyPreview = true;
    //        this.KeyDown += new KeyEventHandler(FrmLogIn_KeyDown);
    //    }

    //    public static string connectionString = ConfigurationManager.ConnectionStrings["CapeiTicketsEntities"].ConnectionString;
    //    SqlConnection con = new SqlConnection(connectionString);


    //    public static int UsuarioID { get; private set; }

    //    public static int ObtenerUsuarioID()
    //    {
    //        return UsuarioID;
    //    }

    //    public void Logear(string usuario, string contrasena)
    //    {
    //        try
    //        {
    //            con.Open();
    //            // Hash the password before comparing it to the database
    //            byte[] contrasenaHash = ComputeSha256Hash(contrasena);

    //            SqlCommand cmd = new SqlCommand("SELECT UsuarioID, Nombres, RolID FROM USUARIO WHERE NickUsuario = @usuario AND ContraseñaHash = @contrasena", con);
    //            cmd.Parameters.AddWithValue("@usuario", usuario);
    //            cmd.Parameters.AddWithValue("@contrasena", contrasenaHash);

    //            SqlDataAdapter sda = new SqlDataAdapter(cmd);
    //            DataTable dt = new DataTable();
    //            sda.Fill(dt);

    //            if (dt.Rows.Count == 1)
    //            {
    //                UsuarioID = Convert.ToInt32(dt.Rows[0]["UsuarioID"]);
    //                this.Hide();
    //                string rol = dt.Rows[0]["RolID"].ToString();
    //                if (rol == "1")
    //                {
    //                    new FrmAdmin(dt.Rows[0]["Nombres"].ToString(), UsuarioID).Show();
    //                }
    //                else if (rol == "2")
    //                {
    //                    new FrmUsuario(dt.Rows[0]["Nombres"].ToString(), UsuarioID).Show();
    //                }
    //            }
    //            else
    //            {
    //                MessageBox.Show("Usuario y/o Contraseña incorrecta");
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            MessageBox.Show("Error: " + ex.Message);
    //        }
    //        finally
    //        {
    //            con.Close();
    //        }
    //    }

    //    private byte[] ComputeSha256Hash(string rawData)
    //    {
    //        // Create a SHA256
    //        using (SHA256 sha256Hash = SHA256.Create())
    //        {
    //            // ComputeHash - returns byte array
    //            return sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
    //        }
    //    }

    //    private void btnIniciarSesion_Click(object sender, EventArgs e)
    //    {
    //        Logear(this.txtUsuario.Text, this.txtContraseña.Text);
    //    }

    //    private void FrmLogIn_KeyDown(object sender, KeyEventArgs e)
    //    {
    //        if (e.KeyCode == Keys.Enter)
    //        {
    //            Logear(this.txtUsuario.Text, this.txtContraseña.Text);
    //            e.SuppressKeyPress = true;
    //        }
    //    }

    //    private void btnRecuperarContrasena_Click(object sender, EventArgs e)
    //    {
    //        FrmRecuperarContrasena frmRecuperar = new FrmRecuperarContrasena();
    //        frmRecuperar.ShowDialog();
    //    }
    //}
}
