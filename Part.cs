
namespace G3FinalProject
{
    internal class Part // briefly edited by DeMia (I also editied the child classes)
    {
        private Vendor vendorObj = new Vendor();
        private float price;
        private string make = "";
        private string model = "";
        private string comments = "";

        public Vendor VendorObj
        {
            get { return vendorObj; }
            set { vendorObj = value; }
        }

        public float Price
        { 
            get { return price; } 
            set {  price = value; } 
        }

        public string Make
        { 
            get { return make; } 
            set {  make = value; } 
        }

        public string Model
        { 
           get { return model; } 
           set { model = value; }
        }
        
        public string Comment
        { 
          get { return comments; }
            set {  
                if (value == ",")
                {
                    throw new InvalidParts("Please include a comment (can be 'no comment')");
                }   
                comments = value; 
            }
        }

        //public constructor
        public Part()
        {
            vendorObj = new Vendor();
            make = "";
            model = "";
            comments = "No comments.";
            price = 0;
            make = "";
        } 

        // overloaded constructor
        public Part(Vendor v, float p, string m, string mk, string c)
        {
            VendorObj = v;
            Model = m;
            Comment = c;
            Price = p;
            Make = mk;
        }

        //virtual display method
        public virtual string getData()
        {
            return vendorObj.Name + "," + Price.ToString() + "," + Model + "," + Make + "," + Comment;
        }

    }
}

