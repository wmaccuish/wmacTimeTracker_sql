using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using wmacTimeTracker.Models;

namespace wmacTimeTracker
{
    class LoadComboBoxClass
    {
        private readonly DataAccessLayer dal = new DataAccessLayer();
        private readonly Form1 Form1;
        private readonly ComboBox ComboBoxName;
        private readonly Dictionary<int, int> IndexLookup;
        private readonly string TableName, AppUserGuid;
        private readonly int KeyValue = int.MinValue;

        internal LoadComboBoxClass(Form1 formName, ComboBox comboBoxName, Dictionary<int, int> indexLookup, string tableName, string appUserGuid)
        {
            Form1 = formName;
            ComboBoxName = comboBoxName;
            IndexLookup = indexLookup;
            TableName = tableName;
            AppUserGuid = appUserGuid;

            LoadComboBox();
        }

        internal LoadComboBoxClass(Form1 formName, ComboBox comboBoxName, Dictionary<int, int> indexLookup, string tableName, string appUserGuid, int keyValue)
        {
            Form1 = formName;
            ComboBoxName = comboBoxName;
            IndexLookup = indexLookup;
            TableName = tableName;
            AppUserGuid = appUserGuid;
            KeyValue = keyValue;

            LoadComboBox();
        }

        void LoadComboBox()
        {
            try
            {
                List<ComboBoxItem> items;
                if (TableName == "Project")
                {
                    items = dal.GetProjectListAsync().GetAwaiter().GetResult()
                        .Where(project => project.AspNetUserId == AppUserGuid)
                        .Select(project => new ComboBoxItem(project))
                        .OrderBy(item => item.Value)
                        .ToList();
                }
                else if (TableName == "Client")
                {
                    items = dal.GetClientListAsync().GetAwaiter().GetResult()
                        .Where(client => client.AspNetUserId == AppUserGuid)
                        .Select(client => new ComboBoxItem(client))
                        .OrderBy(item => item.Value)
                        .ToList();
                }
                else
                {
                    throw new ArgumentOutOfRangeException("TableName", TableName, "Only Project and Client lookup lists are supported.");
                }

                ComboBoxName.BeginUpdate();
                try
                {
                    ComboBoxName.Items.Clear();
                    ComboBoxName.Items.AddRange(items.Cast<object>().ToArray());
                    IndexLookup.Clear();
                    for (int index = 0; index < items.Count; index++)
                        IndexLookup.Add(items[index].Key, index);
                    ComboBoxName.SelectedIndex = KeyValue != int.MinValue && IndexLookup.ContainsKey(KeyValue)
                        ? IndexLookup[KeyValue]
                        : -1;
                }
                finally
                {
                    ComboBoxName.EndUpdate();
                }
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling LoadComboBoxClass.LoadComboBox(): " + ex.Message);
                throw;
            }
        }
    }
}
