using System.IO; // must have this
using System;
using System.Windows.Forms;
using G3FinalProject;
using System.Data.OleDb;
namespace G3FinalProject
{
    public partial class Form1 : Form // heavily modified by DeMia
    {
        // establish connection to database
        OleDbConnection conn = new OleDbConnection();

        public Form1()
        {
            conn.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\demia\OneDrive\Parts Database2.accdb";
            InitializeComponent();
            cmbPart.DropDownStyle = ComboBoxStyle.DropDownList; // make the combo box a drop down list

            // disable all specific part text fields initially
            disableFields(txtSocketType, txtCoreCount, txtClockSpeed, txtMemory, txtSpeed, txtCapacity, txtFormFactor, txtSocketTypeMB, txtTypeCable, txtLength, txtConnectorType, txtTypeOther);

            // load vendors from table into list
            LoadVendorsIntoList();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try // try catch block for general input data validation
            {
                string price = txtPrice.Text;

                // assign fPrice to a function that makes sure the value is a float. If it isn't, it throws an error. If it is, it returns the value as a float.
                float fPrice = checkFloat(price, "Price");
                string make = txtMake.Text;
                string model = txtModel.Text;
                string comments = txtComments.Text;

                // cast chosen vendor name as vendor object
                Vendor vendor = vndrCmbBox.SelectedItem as Vendor;

                // get input from the user and create an object of the specified class
                if (cmbPart.SelectedItem.ToString() == "RAM") // if the drop down box selection is RAM...
                {
                    createRAM(vendor, fPrice, make, model, comments); // function that creates a ram object and writes it to CSV
                }
                else if (cmbPart.SelectedItem.ToString() == "Motherboard")
                {
                    createMB(vendor, fPrice, make, model, comments); // function that creates a motherboard object and writes to CSV
                }
                else if (cmbPart.SelectedItem.ToString() == "CPU")
                {
                    createCPU(vendor, fPrice, make, model, comments);
                }
                else if (cmbPart.SelectedItem.ToString() == "GPU")
                {
                    createGPU(vendor, fPrice, make, model, comments);
                }
                else if (cmbPart.SelectedItem.ToString() == "Cables")
                {
                    createCables(vendor, fPrice, make, model, comments);
                }
                else if (cmbPart.SelectedItem.ToString() == "Other")
                {
                    createOther(vendor, fPrice, make, model, comments);
                }

                // reset all fields
                clearFields();       
            }
            catch (InvalidParts ex) 
            {
                MessageBox.Show(ex.Message);            
            }

            // clear combobox selections
            vndrCmbBox.SelectedIndex = -1;
        }


        // creating a CPU object
        private void createCPU (Vendor vendor, float fPrice, string make, string model, string comments)
        {
            // getting specific CPU
            string socketType = txtSocketType.Text;
            string clockSpeed = txtClockSpeed.Text;
            string coreCount = txtCoreCount.Text;

            try
            {
                float fSpeed = checkFloat(clockSpeed, "Clock Speed");
                int intCount = checkInt(coreCount, "Core Count");

                // creating a new CPU object
                CPU cpu = new CPU(socketType, intCount, fSpeed, vendor, fPrice, make, model, comments);

                // writing it to the parts table in the database
                Writer.Write(conn, cpu);


                // let user know data was appended
                MessageBox.Show("CPU information was written to database.");
            }
            catch (InvalidInteger ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        // creating a GPU object
        private void createGPU (Vendor vendor, float fPrice, string make, string model, string comments)
        {
           string memory = txtMemory.Text;
           try
            {
                int intMemory = checkInt(memory, "Memory");

                // creating a new GPU object
                GPU gpu = new GPU(intMemory, vendor, fPrice, make, model, comments);

                // writing it to the parts table in the database
                Writer.Write(conn, gpu);

                // let user know data was appended
                MessageBox.Show("GPU information was written to database.");
            }
            catch (InvalidInteger ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        // creating a RAM object
        private void createRAM (Vendor vendor, float fPrice, string make, string model, string comments)
        {
            // getting specific RAM input
            string speed = txtSpeed.Text;
            string capacity = txtCapacity.Text;
            try 
            {
                // make sure speed and capacity are integers
                int intSpeed = checkInt(speed, "Speed"); // function that checks if the value is an integer, throws an error if not
                int intCapacity = checkInt(capacity, "Capacity");

                // creating a new RAM object
                RAM ram = new RAM(intSpeed, intCapacity, vendor, fPrice, make, model, comments);

                // writing it to the parts table in the database
                Writer.Write(conn, ram);

                // let user know data was appended
                MessageBox.Show("RAM information was written to database.");
            }
            catch (InvalidRAM ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (InvalidInteger ex) 
            {
                MessageBox.Show(ex.Message);
            }
        }

        // creating a motherboard object
        private void createMB(Vendor vendor, float fPrice, string make, string model, string comments)
        {
            // get input from the user
            string socketType = txtSocketTypeMB.Text;
            string formFactor = txtFormFactor.Text;
            try
            {
                // creating a new motherboard object
                Motherboard motherboard = new Motherboard(formFactor, socketType, vendor, fPrice, make, model, comments);

                // writing it to the parts table in the database
                Writer.Write(conn, motherboard);

                // let user know that the data was appended
                MessageBox.Show("Motherboard information was written to database.");
            }
            catch (InvalidMB ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // creating a cable object
        private void createCables(Vendor vendor, float fPrice, string make, string model, string comments)
        {
            // get input from the user
            string type = txtTypeCable.Text;
            string length = txtLength.Text;
            string connectorType = txtConnectorType.Text;

            try 
            {
                int intLength = checkInt(length, "Length");

                // create a new cable object
                Cables cables = new Cables(type, connectorType, intLength, vendor, fPrice, make, model, comments);

                // writing it to the parts table in the database
                Writer.Write(conn, cables);

                // let user know that the data was appended
                MessageBox.Show("Cable information was written to database.");
            }
            catch (InvalidInteger ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // creating an 'other' object
        private void createOther (Vendor vendor, float fPrice, string make, string model, string comments)
        {
            string type = txtTypeOther.Text;

            // create new other object
            Other other = new Other(type, vendor, fPrice, make, model, comments);

            // writing it to the parts table in the database
            Writer.Write(conn, other);

            // let user know that the data was appended
            MessageBox.Show("Part information was written to database.");
        }



        // Once the user selects an item from the combo box, text fields are disabled or enabled
        private void cmbPart_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Disable all fields by default
            disableFields(txtSocketType, txtCoreCount, txtClockSpeed, txtMemory, txtSpeed, txtCapacity, txtFormFactor, txtSocketTypeMB, txtTypeCable, txtLength, txtConnectorType, txtTypeOther);
            

            if (cmbPart.SelectedItem.ToString() == "CPU")
            {
                // enable fields and disable all other fields
                enableFields(txtSocketType, txtCoreCount, txtClockSpeed);
            }
            else if (cmbPart.SelectedItem.ToString() == "GPU")
            {
                enableFields(txtMemory);
            }
            else if (cmbPart.SelectedItem.ToString() == "RAM")
            {
                enableFields(txtSpeed, txtCapacity);
            }
            else if (cmbPart.SelectedItem.ToString() == "Motherboard")
            {
                enableFields(txtFormFactor, txtSocketTypeMB);
            }
            else if (cmbPart.SelectedItem.ToString() == "Cables")
            {
                enableFields(txtTypeCable, txtLength, txtConnectorType);
            }
            else if (cmbPart.SelectedItem.ToString() == "Other")
            {
                enableFields(txtTypeOther);
            }
        }


        // function that disables text fields
        private void disableFields(params Control[] controls)
        {
            foreach (var control in controls)
            {
                control.Enabled = false;
            }
        }

        // function that enables text fields
        private void enableFields(params Control[] controls)
        {
            foreach (var control in controls)
            {
                control.Enabled = true;
            }
        }

        // function that clears all text fields
        private void clearFields()
        {
            // Clear text boxes
            foreach (Control control in this.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Text = "";
                }
            }
            txtComments.Clear();
        }


        // event handler that opens form 2 when the display button is clicked
        private void btnDisplay_Click(object sender, EventArgs e)
        {
            OleDbConnection conn2 = new OleDbConnection();
            conn2.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\demia\OneDrive\Parts Database2.accdb";

            // open second form from the first form
            Form2 partsData = new Form2(conn2);
            partsData.Show();
        }


        // function that makes sure the value from a text field is an integer
        private int checkInt(string strValue, string type)
        {
            int intValue;
            if (!int.TryParse(strValue, out intValue))
            {
                if (cmbPart.SelectedItem.ToString() == "RAM")
                {
                    throw new InvalidInteger(type + " must be an integer.");
                }
            }
            return intValue;
        }


        // function that makes sure the value from a text field is a float
        private float checkFloat (string strValue, string type)
        {
            float floatValue;
            if (!float.TryParse(strValue, out floatValue))
            {
                throw new InvalidFloat(type + "must be a number");
            }
            return floatValue;
        }
        private void vndrAddBtn_Click(object sender, EventArgs e)
        {
            // open third form  (vendor add form) from the first form
            Form3 vendorData = new Form3(this);
            vendorData.Show();
        }

        // add names of vendors from database table to vendor drop-down list
        private void LoadVendorsIntoList()
        {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\demia\OneDrive\Parts Database2.accdb";

            try
            {
                // get the vendor names from the database
                string sqlReadStatement = "SELECT vendor FROM tblVendor";
                conn.Open();
                
                OleDbCommand readCommand = new OleDbCommand(sqlReadStatement, conn);
                OleDbDataReader reader = readCommand.ExecuteReader();

                vndrCmbBox.Items.Clear();

                // read the names from the table and add them to the list
                while (reader.Read())
                {
                    // get string version of vendor name in table
                    string vendorName = reader["vendor"].ToString();

                   // create vendor object using that name, then add it to the vendor combobox list
                    Vendor ven = new Vendor(vendorName);
                    vndrCmbBox.Items.Add(ven);
                }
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

        // method called by Form3 (vendor add form) that immediately adds the 
        // new vendor created by the user into the combo box and sets it as
        // their selected vendor
        public void AddVendorToList(string vendorName)
        {
            Vendor currentVendor = new Vendor(vendorName);
            vndrCmbBox.Items.Add(currentVendor);
            vndrCmbBox.SelectedItem = currentVendor;
        }































        // accidentally double clicked following functions
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {
        }

        private void label11_Click(object sender, EventArgs e)
        {
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void label31_Click(object sender, EventArgs e)
        {
        }

        
        private void vndrCmbBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        

        private void txtVendor_TextChanged(object sender, EventArgs e)
        {

        }

    }
}