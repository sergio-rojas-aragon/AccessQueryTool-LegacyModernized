using ConsultaAccessC.Services;
using System.Data;
using System.Windows.Forms;

namespace ConsultaAccessC
{
    public partial class FormQuerys : Form
    {

        public FormQuerys()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            Txt_clave.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Validar())
            {

                try
                {
                    var query = new QueryDatabases();
                    var dataSet = query.EjecutarQuery(txt_query.Text.Trim(), txt_Path.Text.Trim(), Txt_clave.Text.Trim());

                    llenarDataGridView(dataSet);

                }
                catch (DatabaseRequiresPasswordException)
                {
                    MessageBox.Show("La base de datos requiere una contraseña válida. Introduce la clave y vuelve a intentarlo.", "Clave requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
        }



        private void btn_VerTablas_Click(object sender, EventArgs e)
        {
            if (Validar())
            {
                try
                {
                    ArbolTablas.Nodes.Clear();
                    var query = new QueryDatabases();
                    List<string> tablas = query.ObtenerTablas(txt_Path.Text.Trim(), Txt_clave.Text.Trim());
                    AddToTree(tablas);
                }
                catch (DatabaseRequiresPasswordException)
                {
                    MessageBox.Show("La base de datos requiere una contraseña válida. Introduce la clave y vuelve a intentarlo.", "Clave requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
        }



        private void ArbolTablas_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void Btn_Limpiar_Click(object sender, EventArgs e)
        {
            ArbolTablas.Nodes.Clear();
        }

        #region Funciones

        public bool Validar()
        {
            if (radioButton1.Checked == false && radioButton2.Checked == false)
            {
                MessageBox.Show("Seleccione un criterio de búsqueda", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (radioButton2.Checked == true && string.IsNullOrWhiteSpace(Txt_clave.Text))
            {
                MessageBox.Show("Ingrese la clave a buscar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (txt_Path.Text == string.Empty)
            {
                MessageBox.Show("Ingrese la ruta de la base de datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


            return true;
        }

        private void AddToTree(List<string> tablas)
        {
            foreach (var item in tablas)
            {
                ArbolTablas.Nodes.Add(item);
            }

        }

        private void llenarDataGridView(DataSet dataSet)
        {
            // limpieza
            dataGridView1.DataSource = null;
            dataGridView1.Rows.Clear();

            dataGridView1.DataSource = dataSet.Tables[0];


        }

        #endregion

        private void btn_examinar_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Archivos de Access (*.accdb;*.mdb)|*.accdb;*.mdb";
            openFileDialog1.Title = "Seleccionar base de datos de Access";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string rutaArchivo = openFileDialog1.FileName;
                txt_Path.Text = rutaArchivo;
            }
        }

        private void Txt_clave_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
