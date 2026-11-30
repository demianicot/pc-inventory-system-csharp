
namespace G3FinalProject
{
    public class Vendor // written by DeMia
    {

        private string name;
        private string address;
        private string telephoneNum;
        private string emailAddress;

        public string Name { get { return name; } }
        public string Address { get { return address; } }
        public string TelephoneNum { get { return telephoneNum; } }
        public string EmailAddress { get { return emailAddress; } }

        public Vendor()
        {
            name = "";
            address = "";
            telephoneNum = "";
            emailAddress = "";
        }

        // constructor that just takes the name 
        public Vendor(string nameParam)
        {
            name = nameParam;
        }

        // overloaded constructor that takes in all data fields
        public Vendor(string n, string add, string phoneNum, string emailAdd)
        {
            name = n;
            address = add;
            telephoneNum = phoneNum;
            emailAddress = emailAdd;
        }

        public override string ToString()
        {
            return Name;
        }

    }

}
