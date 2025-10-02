using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Prueba
{
    public partial class FrmGestionProductos : Form
    {
        public FrmGestionProductos()
        {
            InitializeComponent();
        }

        private void FrmGestionProductos_Load(object sender, EventArgs e)
        {
            dgvListado.Columns.Clear();

            dgvListado.Columns.Add("codigo", "CODIGO");
            dgvListado.Columns[0].Width = 110;

            dgvListado.Columns.Add("descripcion", "DESCRIPCION");
            dgvListado.Columns[1].Width = 250;

            dgvListado.Columns.Add("stock", "STOCK");
            dgvListado.Columns[2].Width = 130;

            dgvListado.Columns.Add("precio", "PRECIO");
            dgvListado.Columns[3].Width = 200;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            txtCodigo.Focus();
 


            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Se debe Completar el Campo Codigo", "Validar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("Se debe Completar el Campo Descripcion ", "Validar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDescripcion.Focus();
                return;
            }
 
            if (string.IsNullOrWhiteSpace(txtStock.Text))
            {
                MessageBox.Show("Se debe Completar el Campo Stock", "Validar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStock.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPrecio.Text))
            {
                MessageBox.Show("Se debe Completar el Campo Precio", "Validar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecio.Focus();
                return;
            }

            dgvListado.Rows.Add(txtCodigo.Text.Trim(),
            txtDescripcion.Text.Trim(),
            txtStock.Text.Trim(),
            txtPrecio.Text.Trim());

            txtCodigo.Clear();
            txtDescripcion.Clear();
            txtStock.Clear();
            txtPrecio.Clear();



        }

        private void Agregar(string codigo, string descripcion, string stock, string precio)
        { 

        }
       

        private bool validarControl()
        {
            errorIcono.Clear();

            var controles = new List<Control>
            {
                txtCodigo, txtDescripcion,txtStock,txtPrecio
            };

            bool esValido = true;

            foreach (Control control in controles)
            {
                if (control.Text.Trim() == string.Empty)
                {
                    errorIcono.SetError(control, "Este campo es requerido.");
                    esValido = false;
                }
            }

            if (!esValido)
                return false;

            return true;

        }


        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Size = new Size(1042, 743);
        }

        private void limpiarControles()
        {
            txtCodigo.Clear();
            txtDescripcion.Clear();
            txtStock.Clear();
            txtPrecio.Clear();

            txtCodigo.Focus();

        }

private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var eliminar = MessageBox.Show("Seguro que desea elimanar del sistema", "Eliminar",
             MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (eliminar == DialogResult.Yes)
            {
                if (dgvListado.SelectedRows.Count > 0)
                {

                    dgvListado.Rows.RemoveAt(dgvListado.SelectedRows[0].Index);

                }
                else
                {
                    MessageBox.Show("Debe seleccionar un registro para eliminar.",
                                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
