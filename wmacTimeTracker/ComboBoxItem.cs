using System;
using System.Data.SqlClient;
using wmacTimeTracker.Models;

namespace wmacTimeTracker
{
    internal class ComboBoxItem
    {
        internal int Key { get; set; }
        internal string Value { get; set; }

        internal ComboBoxItem(Project project)
        {
            Key = Convert.ToInt32(project.ID);
            Value = Convert.ToString(project.ProjectName);
        }

        internal ComboBoxItem(Client client)
        {
            Key = Convert.ToInt32(client.ID);
            Value = Convert.ToString(client.ClientName);
        }

        internal ComboBoxItem(Contact contact)
        {
            Key = Convert.ToInt32(contact.ID);
            Value = string.Equals(contact.LastName, contact.FirstName, StringComparison.OrdinalIgnoreCase)
                ? Convert.ToString(contact.FirstName)
                : string.Format("{0}, {1}", contact.LastName, contact.FirstName);
        }

        public override string ToString()
        {
            return Value;
        }
    }
}