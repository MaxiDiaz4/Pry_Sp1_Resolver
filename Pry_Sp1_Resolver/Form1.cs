using System.Diagnostics.Eventing.Reader;

namespace Pry_Sp1_Resolver
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();

        }
        //Declaración de array
        static string[,] Usuarios = new string[100, 2];

        //Declaración de variables
        int Intentos = 0;
        int Indice = 0;
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            //El boton te lleva de un formulario a otro, primero validando que los datos son correctos

            if (txtUsuario.Text == "Adm" && txtContraseña.Text == "1@" && (lstModulo.SelectedIndex == 0 || lstModulo.SelectedIndex == 2 || lstModulo.SelectedIndex == 3))
            {
                Intentos = 0;
                frmBienvenido frmbienvenido = new frmBienvenido();
                frmbienvenido.ShowDialog();
            }
            else if (txtUsuario.Text == "Jonh" && txtContraseña.Text == "2b" && lstModulo.SelectedIndex == 1)
            {

                Intentos = 0;
                frmBienvenido frmBienvenido = new frmBienvenido();
                frmBienvenido.ShowDialog();
            }
            else if (txtUsuario.Text == "Ceci" && txtContraseña.Text == "@3c" && (lstModulo.SelectedIndex == 0 || lstModulo.SelectedIndex == 3))
            {
                Intentos = 0;
                frmBienvenido frmBienvenido = new frmBienvenido();
                frmBienvenido.ShowDialog();
            }
            else
            {
                MessageBox.Show("Usuario y/o contraseña incorrecta para el modulo seleccionado", "Datos incorrectos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Intentos++;
                if (Intentos == 3)
                {
                    this.Close(); //cierra el form
                }
            }
            if (Indice < 100)
            {
                //grabo todos los intentos de ingreso
                Usuarios[Indice, 0] = txtUsuario.Text;
                Usuarios[Indice, 1] = txtContraseña.Text;
                Indice++;
            }
            else
            {
                MessageBox.Show("El array se encuentra lleno", "Array lleno", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnAceptar.Enabled = false;
            }
            txtContraseña.Text = " ";
            txtUsuario.Text = " ";
            lstModulo.SelectedIndex = -1;
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            //Aca limpiamos las cajas de texto
            txtUsuario.Text = "";

            txtContraseña.Text = "";

            //Selecciona la opcion -1 ya que no hay opcion ahi
            lstModulo.SelectedIndex = -1;
        }

        private void txtContraseña_TextChanged_1(object sender, EventArgs e)
        {
            //el if valida que se escriba la contraseña para activar la lista desplegable
            if (txtContraseña.Text == "")
            {
                lstModulo.Enabled = false;
            }
            else
            {
                lstModulo.Enabled = true;
            }
        }


        private void txtUsuario_TextChanged_1(object sender, EventArgs e)
        {
            //el if valida que usuario tenga caracteres para habilitar el txtcontraseña
            if (txtUsuario.Text == "")
            {
                txtContraseña.Enabled = false;
            }
            else
            {
                txtContraseña.Enabled = true;
            }
        }

        private void lstModulo_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            //el if valida que se seleccione algo en la lista para habilitar el boton aceptar
            if (lstModulo.SelectedIndex > -1 && lstModulo.SelectedIndex < 4)
            {
                btnAceptar.Enabled = true;
            }
            else
            {
                btnAceptar.Enabled = false;
            }
        }

        private void BtnCancelar_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
