using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace G3FinalProject
{
    internal static class Writer // written by Gabriel
    {
        public static void Write(OleDbConnection conn, Part part)
        {
            string type; //type temporary variable to write type to database
            if (part.GetType() == typeof(CPU))
            {
                try
                {
                    CPU cpu = (CPU)part; //downcasting to cpu
                    type = "CPU";

                    conn.Open();

                    //insertion query
                    string writeQuery = "INSERT INTO tblParts(type, vendor, price, make, model, comment, socketType, coreCount, clockSpeed) VALUES ('" + type + "','" + cpu.VendorObj.Name + "', " + cpu.Price + ", '" + cpu.Make + "', '" + cpu.Model + "', '" + cpu.Comment + "','" + cpu.SocketType + "'," + cpu.CoreCount + "," + cpu.ClockSpeed + ");";

                    // create a query command object
                    OleDbCommand writeCommand = new OleDbCommand();

                    // set the connection property to the string object
                    writeCommand.Connection = conn;

                    // set the write command sql text
                    writeCommand.CommandText = writeQuery;

                    // execute the command
                    writeCommand.ExecuteNonQuery();

                    Console.WriteLine("write successful");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    conn.Close();
                }

            }
            if (part.GetType() == typeof(GPU))
            {
                try
                {
                    GPU gpu = (GPU)part; //downcast
                    type = "GPU";

                    conn.Open();
                    //insertion query
                    string writeQuery = "INSERT INTO tblParts(type, vendor, price, make, model, comment, memory) VALUES ('" + type + "','" + gpu.VendorObj.Name + "', " + gpu.Price + ", '" + gpu.Make + "', '" + gpu.Model + "', '" + gpu.Comment + "'," + gpu.Memory + ");";

                    // create a query command object
                    OleDbCommand writeCommand = new OleDbCommand();

                    // set the connection property to the string object
                    writeCommand.Connection = conn;

                    // set the write command sql text
                    writeCommand.CommandText = writeQuery;

                    // execute the command
                    writeCommand.ExecuteNonQuery();

                    Console.WriteLine("write successful");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    conn.Close();
                }

            }
            //Ram database writer
            if (part.GetType() == typeof(RAM))
            {

                try
                {
                    RAM ram = (RAM)part;//downcast
                    type = "RAM";

                    conn.Open();
                    //insertion query
                    string writeQuery = "INSERT INTO tblParts(type, vendor, price, make, model, comment, speed, capacity) VALUES ('" + type + "','" + ram.VendorObj.Name + "', " + ram.Price + ", '" + ram.Make + "', '" + ram.Model + "', '" + ram.Comment + "'," + ram.Speed + "," + ram.Capacity + ");";

                    // create a query command object
                    OleDbCommand writeCommand = new OleDbCommand();

                    // set the connection property to the string object
                    writeCommand.Connection = conn;

                    // set the write command sql text
                    writeCommand.CommandText = writeQuery;

                    // execute the command
                    writeCommand.ExecuteNonQuery();

                    Console.WriteLine("write successful");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    conn.Close();
                }

            }
            if (part.GetType() == typeof(Motherboard))
            {
                try
                {
                    Motherboard mb = (Motherboard)part;
                    type = "Motherboard";

                    conn.Open();
                    //insertion query
                    string writeQuery = "INSERT INTO tblParts(type, vendor, price, make, model, comment, socketType, formFactor) VALUES ('" + type + "','" + mb.VendorObj.Name + "', " + mb.Price + ", '" + mb.Make + "', '" + mb.Model + "', '" + mb.Comment + "','" + mb.SocketType + "','" + mb.FormFactor + "');";

                    // create a query command object
                    OleDbCommand writeCommand = new OleDbCommand();

                    // set the connection property to the string object
                    writeCommand.Connection = conn;

                    // set the write command sql text
                    writeCommand.CommandText = writeQuery;

                    // execute the command
                    writeCommand.ExecuteNonQuery();

                    Console.WriteLine("write successful");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    conn.Close();
                }

            }
            if (part.GetType() == typeof(Cables))
            {
                try
                {
                    Cables cable = (Cables)part;//downcast
                    type = "Cable";

                    conn.Open();
                    //insertion query
                    string writeQuery = "INSERT INTO tblParts(type, vendor, price, make, model, comment,cableType,length,connectionType) VALUES ('" + type + "','" + cable.VendorObj.Name + "', " + cable.Price + ", '" + cable.Make + "', '" + cable.Model + "', '" + cable.Comment + "','" + cable.Type + "'," + cable.Length + ",'" + cable.ConnectorType + "');";

                    // create a query command object
                    OleDbCommand writeCommand = new OleDbCommand();

                    // set the connection property to the string object
                    writeCommand.Connection = conn;

                    // set the write command sql text
                    writeCommand.CommandText = writeQuery;

                    // execute the command
                    writeCommand.ExecuteNonQuery();

                    Console.WriteLine("write successful");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    conn.Close();
                }

            }
            if (part.GetType() == typeof(Other))
            {
                try
                {
                    Other other = (Other)part;//downcast
                    type = "Other";

                    conn.Open();
                    //insertion query
                    string writeQuery = "INSERT INTO tblParts(type, vendor, price, make, model, comment) VALUES ('" + type + "','" + other.VendorObj.Name + "'," + other.Price + ",'" + other.Make + "','" + other.Model + "','" + other.Comment + "');";

                    // create a query command object
                    OleDbCommand writeCommand = new OleDbCommand();

                    // set the connection property to the string object
                    writeCommand.Connection = conn;

                    // set the write command sql text
                    writeCommand.CommandText = writeQuery;

                    // execute the command
                    writeCommand.ExecuteNonQuery();

                    Console.WriteLine("write successful");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    conn.Close();
                }

            }
        }
    }
}
