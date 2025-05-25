using System;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class Contact
    {
        // Variables
        private string firstName;
        private string lastName;
        private string email;
        private string tel;
        private string adress;
        private string city;
        private Image photo;

        //¨Proprietés

        public string FirstName { get => firstName; private set => firstName = value; }

        public string LastName { get => lastName; private set => lastName = value; }

        public string Email { get => email; private set => email = value; }

        public string Tel { get => tel; private set => tel = value; }

        public string Adress { get => adress; private set => adress = value; }

        public string City { get => city; private set => city = value; }

        public Image Photo { get => photo; private set => photo = value; }

        // Constructeurs

        public Contact()
        {

        }

        public Contact (string firstName, string lastName, string email, string tel, string adress, string city, Image photo)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Email = email;
            this.Tel = tel;
            this.Adress = adress;
            this.City = city;
            this.Photo = photo;
        }

        public override string ToString()
        {
            return firstName + " " + lastName;
        }

    }
}
