using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JSON_Serialization
{ 
    public class Contact
    {
        private string mName;
        private string mPhoneNumber;
        private string mEmail;

        public string Name
        {
            get { return mName; }
            set { mName = value; }
        }

        public string PhoneNumber
        {
            get { return mPhoneNumber; }
            set { mPhoneNumber = value; }
        }

        public string Email
        {
            get { return mEmail; }
            set { mEmail = value; }
        }

        public Contact()
        {
            mName = "";
            mPhoneNumber = "";
            mEmail = "";
        }

        public Contact(string name, string phoneNumber, string email)
        {
            mName = name;
            mPhoneNumber = phoneNumber;
            mEmail = email;
        }
    }
}
