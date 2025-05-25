using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public static class Global
    {
        public static List<Group> contactsGroup = new List<Group>()
        {
            new Group ("Amis"),
            new Group ("Travail"),
            new Group ("Famille")
        };
    }
}
