using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.OleDb;

namespace G3FinalProject
{
    public partial class Form2 : Form // heavily modified by DeMia
    {
        OleDbConnection conn;
        public Form2(OleDbConnection connect)
        {
            InitializeComponent();
            dataGridView.ReadOnly = true;

            conn = connect;
            this.Size = new Size(1950, 700);
        }

        // method that puts parts into table by type
        private void PartsByType(Part part)
        {
            dataGridView.Columns.Clear();
            try
            {
                conn.Open();
                string partDataQuery = "";

                // depending on the part, show certain columns of data
                if (part.GetType() == typeof(CPU))
                {
                    partDataQuery = "SELECT type, vendor, price, make, model, comment, socketType, coreCount, clockSpeed FROM tblParts WHERE type = 'CPU'";
                }
                else if (part.GetType() == typeof(GPU))
                {
                    partDataQuery = "SELECT type,  vendor, price, make, model, comment, memory FROM tblParts WHERE type = 'GPU'";
                }
                else if (part.GetType() == typeof(RAM))
                {
                    partDataQuery = "SELECT type, vendor, price, make, model, comment, capacity, speed FROM tblParts WHERE type = 'RAM'";
                }
                else if (part.GetType() == typeof(Motherboard))
                {
                    partDataQuery = "SELECT type, vendor, price, make, model, comment, socketType, formFactor FROM tblParts WHERE type = 'Motherboard'";
                }
                else if (part.GetType() == typeof(Cables))
                {
                    partDataQuery = "SELECT type, vendor, price, make, model, comment, cableType, length, connectionType FROM tblParts WHERE type = 'Cable'";
                }
                else if (part.GetType() == typeof(Other))
                {
                    partDataQuery = "SELECT type, vendor, price, make, model, comment FROM tblParts WHERE type = 'Other'";
                }

                // create an adapter to exchange data between the database and datatable
                OleDbDataAdapter adapter = new OleDbDataAdapter(partDataQuery, conn);
                DataTable dataTable = new DataTable();

                // use the adapter to fill the datatable with data from the database
                adapter.Fill(dataTable);
                dataGridView.DataSource = dataTable;
                dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            // close form 2, return to form 1
            this.Close();
        }

        // CPU button 
        private void CpuBtn_Click(object sender, EventArgs e)
        {
            CPU cpu = new CPU();
            PartsByType(cpu);
        }

        // GPU button
        private void GpuBtn_Click(object sender, EventArgs e)
        {
            GPU gpu = new GPU();
            PartsByType(gpu);

        }

        // RAM button
        private void RamBtn_Click(object sender, EventArgs e)
        {
            RAM ram = new RAM();
            PartsByType(ram);
        }

        // Motherboard button
        private void MtbBtn_Click(object sender, EventArgs e)
        {
            Motherboard mb = new Motherboard();
            PartsByType(mb);
        }

        // Cables button
        private void CablesBtn_Click(object sender, EventArgs e)
        {
            Cables cables = new Cables();
            PartsByType(cables);
        }

        // Others button
        private void OthersBtn_Click(object sender, EventArgs e)
        {
            Other other = new Other();
            PartsByType(other);
        }
























        // accidentally double-clicked
        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
