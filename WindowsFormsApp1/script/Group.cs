using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class Group
    {
        //Variables
        private string name;
        private List<Contact> contactList;

        //Proprtés
        public string Name { get => name; private set => name = value; }

        public List<Contact> Contacts { get => contactList; private set => contactList = value; }

        //Constructeurs

        public Group()
        {
            this.Name = "Undefined";
            this.Contacts = new List<Contact>();
        }

        public Group (string groupName)
        {
            this.Name = groupName;
            this.Contacts = new List<Contact>();
        }

        public Group(string groupName, List<Contact>contacts)
        {
            this.Name = groupName;
            this.Contacts = contacts;
        }

        public override string ToString()
        {
            return this.Name;
        }
    }
}
