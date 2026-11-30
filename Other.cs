
namespace G3FinalProject
    {
        internal class Other : Part
        {
            // Private fields
            private string type = "";

            // Properties
            public string Type
            {
                get { return type; }
                set { type = value; }
            }

            // Constructor
            public Other() : base()
            {
                type = "";
            }
            public Other(string t, Vendor v, float p, string m, string mk, string c) : base(v, p, m, mk, c)
            {
                Type = t;
            }

            // Overrides base class display method
            public override string getData()
            {
                return "Other," + base.getData() + ",Type of Part: " + Type;
            }
        }
}

