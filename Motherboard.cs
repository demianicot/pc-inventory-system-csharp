using System;
using System.Collections.Generic;

namespace G3FinalProject
{
    internal class Motherboard : Part
    {
        private string formFactor = "";
        private string socketType = "";

        public string FormFactor
        { 
            get { return formFactor; } 
            set {  formFactor = value; } 
        }

        public string SocketType
        { get { return socketType; } set {  socketType = value; } }

        // constructor
        public Motherboard() : base()
        {
            formFactor = "";
            socketType = "";
        }
        public Motherboard(string f, string s, Vendor v, float p, string ma, string mo, string c): base(v, p, ma, mo, c)
        {
            FormFactor = f;
            SocketType = s;
        }

        public override string getData()
        {
            return "Motherboard," + base.getData() + ",Form Factor: " + FormFactor + "   Socket Type: " + SocketType;
        }
    }
}
