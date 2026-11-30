using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;

using System.Windows.Forms;
namespace G3FinalProject
{
    public partial class Form3 : Form // written by DeMia, also designed by DeMia
    {
        private Form1 mainForm1;
        private OleDbConnection connection = new OleDbConnection();
        public Form3(Form1 callingForm)
        {
            InitializeComponent();
            mainForm1 = callingForm;

        }

        // submit button of the vendor add form that creates a vendor object
        // and adds it to the table in the database
        private void vndrSbmBtn_Click(object sender, EventArgs e)
        {

            // show confirmation message
            MessageBox.Show($"Vendor \"{txtVndName.Text}\" was added to the vendors list.");

            // create a vendor object and add it to the database
            Vendor vendor = new Vendor(txtVndName.Text, txtVndAddress.Text, txtTeleNum.Text, txtEmailAdd.Text);

            connection.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\demia\OneDrive\Parts Database2.accdb";

            try
            {
                connection.Open();
                // create a string to send to our database to write our data
                string writeQuery = "INSERT INTO tblVendor(vendor, vendorAddress, vendorPhone, vendorEmail) VALUES ('" + txtVndName.Text + "','" + txtVndAddress.Text + "', '" + txtTeleNum.Text + "', '" + txtEmailAdd.Text + "')";
                // create a query command object
                OleDbCommand writeCommand = new OleDbCommand();

                // set the connection property to the string object
                writeCommand.Connection = connection;

                // set the write command sql text
                writeCommand.CommandText = writeQuery;

                // execute the command
                writeCommand.ExecuteNonQuery();

                Console.WriteLine("write successful");
            }
            catch (Exception ex)
            {
                MessageBox.Show("FAILED TO WRITE TO DB " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            // get the vendor name (string) and send it to Form1's method
            // to add it to the vendor drop-down list immediately
            string newVendorName = txtVndName.Text;
            mainForm1.AddVendorToList(newVendorName);

            this.Hide();
        }









        // accidentally double-clicked

        private void txtVndName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
