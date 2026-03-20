using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD2_
{
    public partial class Form1 : Form
    {
        //Variables principales
        OleDbConnection conBD = new OleDbConnection();
        String sAccion = "";

        public Form1()
        {
            InitializeComponent();

            cboProducto.Items.Add("Laptop");
            cboProducto.Items.Add("Mouse");
            cboProducto.Items.Add("Teclado");
            cboProducto.Items.Add("Monitor");
            cboProducto.Items.Add("Audífonos");
            

        }
        //Metodos para hacer el calculo del costo del producto y el cambio a entregar al cliente
        public void CostoProducto()
        {
            
            // Mostrar precio según el producto seleccionado
            if (cboProducto.SelectedItem.ToString() == "Laptop")
                txtCosto.Text = "500";
            else if (cboProducto.SelectedItem.ToString() == "Mouse")
                txtCosto.Text = "25";
            else if (cboProducto.SelectedItem.ToString() == "Teclado")
                txtCosto.Text = "50";
            else if (cboProducto.SelectedItem.ToString() == "Monitor")
                txtCosto.Text = "300";
            else if (cboProducto.SelectedItem.ToString() == "Audífonos")
                txtCosto.Text = "70";
        }

        private void cboProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            CostoProducto();
        }

        public void CalcularTotal()
        {
            int Costo = Convert.ToInt32(txtCosto.Text);
            int Pago=Convert.ToInt32(txtCancelar.Text);
            int Total = Pago - Costo;
            txtCambio.Text = Total.ToString();
        }
        //Boton para calcular el cambio a entregar al cliente
        private void button1_Click(object sender, EventArgs e)
        {
            CalcularTotal();
        }

        //--------------------------------------------CONEXION-------------------------------------------------------------

        //Abrir conexion a la base de datos
        public void abrirConexion()
        {
            //Se crea el string de conexion a la base de datos
            conBD.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Aarón\Documents\3° Año\Prof.Arcides\Practica 3\CRUD2.accdb";
            try
            {
                //Se abre la conexion a la base de datos
                conBD.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexion" + ex);
            }
        }
        //Cerrar conexion a la base de datos
        public void cerrarConexion()
        {
            //Se chequea si esta la conexion abierta
            if (conBD.State == ConnectionState.Open)
            {
                //Se cierra la conexion a la base de datos
                conBD.Close();
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            abrirConexion();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboProducto.Text == "" || txtCosto.Text == "" ||
            txtCancelar.Text == "" || txtCambio.Text == "")
                {
                    MessageBox.Show("Por favor complete todos los campos");
                    return;
                }

                String sConsulta = "INSERT INTO Tienda (Producto, Costo, Cancelar, Cambio) " +
                                   "VALUES (?, ?, ?, ?)";

                if (conBD.State == ConnectionState.Closed)
                    conBD.Open();

                OleDbCommand oleComando = new OleDbCommand(sConsulta, conBD);

                // Todos como Text porque en Access son "Texto corto"
                oleComando.Parameters.AddWithValue("?", cboProducto.Text);
                oleComando.Parameters.AddWithValue("?", txtCosto.Text);
                oleComando.Parameters.AddWithValue("?", txtCancelar.Text);
                oleComando.Parameters.AddWithValue("?", txtCambio.Text);

                int resultado = oleComando.ExecuteNonQuery();

                if (resultado > 0)
                    MessageBox.Show("Registro guardado correctamente");
                else
                    MessageBox.Show("No se guardó ningún registro");

                txtId.Text = "";
                cboProducto.Text = "";
                txtCosto.Text = "";
                txtCancelar.Text = "";
                txtCambio.Text = "";
            }
            catch
            {
                //Si se ha producido un error, se muestra un mensaje
                MessageBox.Show("Error al insertar el registro");
            }
        }

        private void btnConsulta_Click(object sender, EventArgs e)
        {
            try
            {
                // Verificar que el ID no esté vacío
                if (txtId.Text == "")
                {
                    MessageBox.Show("Por favor ingrese un ID");
                    return;
                }

                String sConsulta = "SELECT * FROM Tienda WHERE Id = ?";

                if (conBD.State == ConnectionState.Closed)
                    conBD.Open();

                OleDbCommand oleComando = new OleDbCommand(sConsulta, conBD);
                oleComando.Parameters.AddWithValue("?", txtId.Text);

                OleDbDataReader reader = oleComando.ExecuteReader();

                if (reader.Read())
                {
                    // Llenar los campos con los datos encontrados
                    txtId.Text = reader["Id"].ToString();
                    cboProducto.Text = reader["Producto"].ToString();
                    txtCosto.Text = reader["Costo"].ToString();
                    txtCancelar.Text = reader["Cancelar"].ToString();
                    txtCambio.Text = reader["Cambio"].ToString();
                }
                else
                {
                    MessageBox.Show("No se encontró ningún registro con ese ID");
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                // Verificar que el ID no esté vacío
                if (txtId.Text == "")
                {
                    MessageBox.Show("Por favor ingrese un ID a eliminar");
                    return;
                }

                // Confirmar antes de eliminar
                DialogResult confirmacion = MessageBox.Show(
                    "¿Está seguro que desea eliminar el registro con ID: " + txtId.Text + "?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirmacion == DialogResult.Yes)
                {
                    String sConsulta = "DELETE FROM Tienda WHERE Id = ?";

                    if (conBD.State == ConnectionState.Closed)
                        conBD.Open();

                    OleDbCommand oleComando = new OleDbCommand(sConsulta, conBD);
                    oleComando.Parameters.AddWithValue("?", txtId.Text);

                    int resultado = oleComando.ExecuteNonQuery();

                    if (resultado > 0)
                    {
                        MessageBox.Show("Registro eliminado correctamente");

                        // Limpiar campos
                        txtId.Text = "";
                        cboProducto.Text = "";
                        txtCosto.Text = "";
                        txtCancelar.Text = "";
                        txtCambio.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("No se encontró ningún registro con ese ID");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnModi_Click(object sender, EventArgs e)
        {
            try
            {
                // Verificar que el ID no esté vacío
                if (txtId.Text == "")
                {
                    MessageBox.Show("Por favor ingrese un ID a modificar");
                    return;
                }

                // Verificar que los campos no estén vacíos
                if (cboProducto.Text == "" || txtCosto.Text == "" ||
                    txtCancelar.Text == "" || txtCambio.Text == "")
                {
                    MessageBox.Show("Por favor complete todos los campos");
                    return;
                }

                // Confirmar antes de modificar
                DialogResult confirmacion = MessageBox.Show(
                    "¿Está seguro que desea modificar el registro con ID: " + txtId.Text + "?",
                    "Confirmar modificación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmacion == DialogResult.Yes)
                {
                    String sConsulta = "UPDATE Tienda SET Producto = ?, " +
                                                       "Costo = ?, " +
                                                       "Cancelar = ?, " +
                                                       "Cambio = ? " +
                                       "WHERE Id = ?";

                    if (conBD.State == ConnectionState.Closed)
                        conBD.Open();

                    OleDbCommand oleComando = new OleDbCommand(sConsulta, conBD);

                    // El orden debe coincidir exactamente con el SET
                    oleComando.Parameters.AddWithValue("?", cboProducto.Text);
                    oleComando.Parameters.AddWithValue("?", txtCosto.Text);
                    oleComando.Parameters.AddWithValue("?", txtCancelar.Text);
                    oleComando.Parameters.AddWithValue("?", txtCambio.Text);
                    oleComando.Parameters.AddWithValue("?", txtId.Text); // WHERE Id = ?

                    int resultado = oleComando.ExecuteNonQuery();

                    if (resultado > 0)
                    {
                        MessageBox.Show("Registro modificado correctamente");

                        // Limpiar campos
                        txtId.Text = "";
                        cboProducto.Text = "";
                        txtCosto.Text = "";
                        txtCancelar.Text = "";
                        txtCambio.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("No se encontró ningún registro con ese ID");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void sALIRToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            cerrarConexion();
            Application.Exit();
        }
    }
}
