using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Xml.Serialization;

namespace JSON_Serialization
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSaveData_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string phoneNumber = txtPhoneNumber.Text;
            string email = txtEmail.Text;

            Contact contact = new Contact(name, phoneNumber, email);

            XmlSerializer serializer = new XmlSerializer(typeof(Contact));

            using (FileStream stream = new FileStream("contacts.xml", FileMode.Create))
            {
                serializer.Serialize(stream, contact);
            }
        }
        private void btnLoadData_Click(object sender, EventArgs e)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(Contact));

                using (FileStream stream = new FileStream("contacts.xml", FileMode.Open))
                {
                    var contact = (Contact)serializer.Deserialize(stream);

                    rtbOutput.Text =
                        "Contact Details:\n" +
                        "Name: " + contact.Name + "\n" +
                        "Phone Number: " + contact.PhoneNumber + "\n" +
                        "Email: " + contact.Email;
                }
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show("File Not Found!\n" + ex.Message, "FileNotFoundException");
            }
        }
    }
}
