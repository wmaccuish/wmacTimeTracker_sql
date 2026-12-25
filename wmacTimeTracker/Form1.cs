using System;
using System.Windows.Forms;
using System.Xml.Linq;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Reflection;
using wmacTimeTracker.Models;
using System.Configuration;
using System.Threading.Tasks;

namespace wmacTimeTracker
{
    public partial class Form1 : Form
    {
        #region Variables

        public readonly DataAccessLayer dal = new DataAccessLayer();
        internal bool TestBool = true;

        string ExeName = Path.GetFileNameWithoutExtension(Assembly.GetEntryAssembly().Location);
        internal string ConfigFilename;
        internal XElement Config;
        DateTime LastEntryTimeStamp = DateTime.Now.Date;
        Timer UpdateGUITimer;

        internal Dictionary<int, int> ProjectComboBoxIndexLookup = new Dictionary<int, int>();
        internal Dictionary<int, int> ClientComboBoxIndexLookup = new Dictionary<int, int>();
        internal Dictionary<int, int> ContactComboBoxIndexLookup = new Dictionary<int, int>();

        public int ProjectKey { get; set; }
        public int ClientKey { get; set; }
        public int ContactKey { get; set; }
        public bool IsBillable { get; set; }
        private bool _loadingLookups;

        #endregion

        public Form1() => InitializeComponent();

        private async void Form1_Load(object sender, EventArgs e)
        {
            LoadConfig();
            SetSizeAndLocation();
            SetFormText();
            Messages.Add($@"Info|{Environment.MachineName}|{Environment.UserName}|Form opening");

            try
            {
                bool databaseAvailable = await Task.Run(() => dal.DatabaseExists() && dal.DatabaseIsAvailable());
                if (!databaseAvailable)
                    throw new InvalidOperationException("The configured database is unavailable. Check the SQL Server instance and database setup.");

                await GetLastEntryFromDBAsync();
                await LoadComboBoxesAsync();
                UpdateGUITimer = new Timer();
                UpdateGUITimer.Tick += new EventHandler(Timer1_Tick);
                UpdateGUITimer.Interval = 1000;
                UpdateGUITimer.Enabled = true;
                WindowState = FormWindowState.Normal;
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Form initialization failed: {ex.Message}");
                MessageBox.Show(this, "The tracker could not finish loading: " + ex.Message,
                    "Database initialization", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        #region Form generics

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
            {
                Hide();
            }
            else
            {
                EntryTextBox.Focus();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (UpdateGUITimer != null)
                UpdateGUITimer.Dispose();

            notifyIcon1.Visible = false;
            dal.Dispose();
        }

        private void SetFormText()
        {
            StringBuilder Builder = new StringBuilder();
            Builder.Append(ExeName + " - ");
            List<string> Parts = new List<string>();
            Parts.Add(Environment.UserName);
            Parts.Add(Environment.MachineName);
            Parts.Add(ConfigurationManager.AppSettings["Source"] + "." + ConfigurationManager.AppSettings["Catalog"]);
            Builder.Append(string.Join(", ", Parts));
            Text = Builder.ToString();
        }

        private void LoadConfig()
        {
            ConfigFilename = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "wmac\\Configs\\Personal\\" + ExeName + " Config.xml");
            if (File.Exists(ConfigFilename))
                Config = XElement.Load(ConfigFilename);
            else
            {
                if (!Directory.Exists(Path.GetDirectoryName(ConfigFilename)))
                    Directory.CreateDirectory(Path.GetDirectoryName(ConfigFilename));
                Config = new XElement(ToXMLName(ExeName));
            }
        }

        private void SetSizeAndLocation()
        {
            string FormName = ToXMLName(Name);
            if (Config.Element(FormName) != null)
            {
                int ConfigWidth = Int32.MinValue, ConfigHeight = Int32.MinValue, ConfigTop = Int32.MinValue, ConfigLeft = Int32.MinValue;
                if (Config.Element(FormName).Element("Width") != null)
                    Int32.TryParse(Config.Element(FormName).Element("Width").Value, out ConfigWidth);
                else
                {
                    Config.Element(FormName).Add(new XElement("Width"));
                    ConfigWidth = Width;
                }
                if (Config.Element(FormName).Element("Height") != null)
                    Int32.TryParse(Config.Element(FormName).Element("Height").Value, out ConfigHeight);
                else
                {
                    Config.Element(FormName).Add(new XElement("Height"));
                    ConfigHeight = Height;
                }
                if (Config.Element(FormName).Element("Top") != null)
                    Int32.TryParse(Config.Element(FormName).Element("Top").Value, out ConfigTop);
                else
                {
                    Config.Element(FormName).Add(new XElement("Top"));
                    ConfigTop = Top;
                }
                if (Config.Element(FormName).Element("Left") != null)
                    Int32.TryParse(Config.Element(FormName).Element("Left").Value, out ConfigLeft);
                else
                {
                    Config.Element(FormName).Add(new XElement("Left"));
                    ConfigLeft = Left;
                }
                if (ConfigLeft <= 0)
                {
                    Left = Screen.PrimaryScreen.WorkingArea.Left + 40;
                    Config.Element(FormName).Element("Left").Value = Left.ToString("F0");
                }
                else
                    Left = ConfigLeft;
                if (ConfigTop <= 0)
                {
                    Top = Screen.PrimaryScreen.WorkingArea.Top + 30;
                    Config.Element(FormName).Element("Top").Value = Top.ToString("F0");
                }
                else
                    Top = ConfigTop;
                if (ConfigWidth <= 100)
                {
                    Width = Screen.PrimaryScreen.WorkingArea.Width - 80;
                    Config.Element(FormName).Element("Width").Value = Width.ToString("F0");
                }
                else
                    Width = ConfigWidth;
                if (ConfigHeight <= 100)
                {
                    Height = Screen.PrimaryScreen.WorkingArea.Height - 75;
                    Config.Element(FormName).Element("Height").Value = Height.ToString("F0");
                }
                else
                    Height = ConfigHeight;
            }
            SizeChanged += new EventHandler(Form_SizeChanged);
            LocationChanged += new EventHandler(Form_LocationChanged);
        }

        void Form_LocationChanged(object sender, EventArgs e)
        {
            string FormName = ToXMLName(Name);
            if (Config.Element(FormName) == null)
                Config.Add(new XElement(FormName));
            if (Config.Element(FormName).Element("Left") == null)
                Config.Element(FormName).Add(new XElement("Left"));
            Config.Element(FormName).Element("Left").Value = Left.ToString("F0");
            if (Config.Element(FormName).Element("Top") == null)
                Config.Element(FormName).Add(new XElement("Top"));
            Config.Element(FormName).Element("Top").Value = Top.ToString("F0");
            Config.Save(ConfigFilename);
        }

        void Form_SizeChanged(object sender, EventArgs e)
        {
            string FormName = ToXMLName(Name);
            if (Config.Element(FormName) == null)
                Config.Add(new XElement(FormName));
            if (Config.Element(FormName).Element("Width") == null)
                Config.Element(FormName).Add(new XElement("Width"));
            Config.Element(FormName).Element("Width").Value = Width.ToString("F0");
            if (Config.Element(FormName).Element("Height") == null)
                Config.Element(FormName).Add(new XElement("Height"));
            Config.Element(FormName).Element("Height").Value = Height.ToString("F0");
            Config.Save(ConfigFilename);
        }

        private string ToXMLName(string NameIn)
        {
            NameIn = Regex.Replace(NameIn, "[^\\w\\d_]", "");
            NameIn = Regex.Replace(NameIn, "^[^A-Za-z]+", "");
            return NameIn;
        }

        #endregion

        #region Method: Timer1_Tick(object sender, EventArgs e)

        void Timer1_Tick(object sender, EventArgs e)
        {
            TimeSpan remaining = TimeSpan.FromMinutes(15) - (DateTime.Now - LastEntryTimeStamp);
            if (remaining > TimeSpan.Zero)
            {
                PromptLabel.Text = string.Format("Time until reminder: {0:00}:{1:00}:{2:00}",
                    (int)remaining.TotalHours, remaining.Minutes, remaining.Seconds);
                return;
            }

            PromptLabel.Text = "Time entry reminder is due";
            Show();
            WindowState = FormWindowState.Normal;
            TopMost = true;
        }

        #endregion

        #region Method: LoadComboBoxes()

        private async Task LoadComboBoxesAsync()
        {
            string userGuid = ConfigurationManager.AppSettings["AppUserGuid"];
            var clients = await dal.GetClientListAsync();
            var clientItems = clients.Where(client => client.AspNetUserId == userGuid)
                .Select(client => new ComboBoxItem(client)).OrderBy(item => item.Value).ToList();

            _loadingLookups = true;
            try
            {
                SetLookupItems(ClientComboBox, ClientComboBoxIndexLookup, clientItems, ClientKey);
                SetLookupItems(ProjectComboBox, ProjectComboBoxIndexLookup, new List<ComboBoxItem>(), 0);
                SetLookupItems(ContactComboBox, ContactComboBoxIndexLookup, new List<ComboBoxItem>(), 0);
            }
            finally
            {
                _loadingLookups = false;
            }

            if (ClientComboBox.SelectedItem is ComboBoxItem selectedClient)
                await LoadClientLookupsAsync(selectedClient.Key, ContactKey, ProjectKey);
        }

        private async Task LoadClientLookupsAsync(int clientKey, int selectedContactKey, int selectedProjectKey)
        {
            string userGuid = ConfigurationManager.AppSettings["AppUserGuid"];
            var projects = await dal.GetProjectListByClientAsync(clientKey, userGuid);
            var contacts = (await dal.GetContactListAsync())
                .Where(clientContact => clientContact.AspNetUserId == userGuid && clientContact.ClientKey == clientKey)
                .OrderBy(clientContact => clientContact.LastName).ThenBy(clientContact => clientContact.FirstName)
                .Select(clientContact => new ComboBoxItem(clientContact)).ToList();

            _loadingLookups = true;
            try
            {
                SetLookupItems(ProjectComboBox, ProjectComboBoxIndexLookup,
                    projects.Select(clientProject => new ComboBoxItem(clientProject)).ToList(), selectedProjectKey);
                SetLookupItems(ContactComboBox, ContactComboBoxIndexLookup, contacts, selectedContactKey);
            }
            finally
            {
                _loadingLookups = false;
            }

            ProjectKey = ProjectComboBox.SelectedItem is ComboBoxItem project ? project.Key : 0;
            ContactKey = ContactComboBox.SelectedItem is ComboBoxItem contact ? contact.Key : 0;
        }

        private static void SetLookupItems(ComboBox comboBox, Dictionary<int, int> indexLookup,
            List<ComboBoxItem> items, int selectedKey)
        {
            comboBox.BeginUpdate();
            try
            {
                comboBox.Items.Clear();
                comboBox.Items.AddRange(items.Cast<object>().ToArray());
                indexLookup.Clear();
                for (int index = 0; index < items.Count; index++)
                    indexLookup.Add(items[index].Key, index);
                comboBox.SelectedIndex = indexLookup.ContainsKey(selectedKey) ? indexLookup[selectedKey] : -1;
            }
            finally
            {
                comboBox.EndUpdate();
            }
        }

        private static void AddLookupItem(ComboBox comboBox, Dictionary<int, int> indexLookup, ComboBoxItem item)
        {
            var items = comboBox.Items.Cast<ComboBoxItem>().Where(existing => existing.Key != item.Key)
                .Concat(new[] { item }).OrderBy(existing => existing.Value).ToList();
            SetLookupItems(comboBox, indexLookup, items, item.Key);
        }

        #endregion

        #region Click methods

        private void NotifyIcon1_MouseClick(object sender, MouseEventArgs e)
        {
            Show();
            WindowState = FormWindowState.Normal;
        }

        private void ResetTimerButton_Click(object sender, EventArgs e)
        {
            DateTime Now = DateTime.Now;
            LastEntryTimeStamp = Now;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ProjectComboBox.Text) ||
                string.IsNullOrWhiteSpace(ClientComboBox.Text) ||
                string.IsNullOrWhiteSpace(ContactComboBox.Text) ||
                string.IsNullOrWhiteSpace(EntryTextBox.Text))
            {
                MessageBox.Show("Enter a description and select or enter a project, client, and contact. For a new contact, enter a name or use Last name, First name.");
                return;
            }

            if (OverrideCheckBox.Checked)
            {
                decimal duration;
                if (!decimal.TryParse(DurationTextBox.Text, out duration) || duration <= 0)
                {
                    MessageBox.Show("Enter a duration greater than zero (hours) when overriding the time entry.");
                    return;
                }
            }

            if (!SaveEntry())
                return;

            EntryTextBox.Focus();
            TopMost = false;
            Hide();
        }

        private void ReportsButton_Click(object sender, EventArgs e)
        {
            new ExcelFileGenerator(ConfigurationManager.AppSettings["AppUserGuid"]);
        }

        private async void ManageDataButton_Click(object sender, EventArgs e)
        {
            using (var form = new SupportingDataForm(ConfigurationManager.AppSettings["AppUserGuid"]))
                form.ShowDialog(this);

            try
            {
                await LoadComboBoxesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not refresh the lookup lists: " + ex.Message,
                    "Refresh lookup data", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Method: GetLastEntryFromDB()

        private async Task GetLastEntryFromDBAsync()
        {
            TimeTracker timeTracker = await Task.Run(() => dal.GetTimeTracker(ConfigurationManager.AppSettings["AppUserGuid"]));
            LastEntryTimeStamp = DateTime.Now;
            if (timeTracker == null)
            {
                EntryTextBox.Text = string.Empty;
                ProjectKey = 0;
                ClientKey = 0;
                ContactKey = 0;
                IsBillable = true;
            }
            else
            {
                EntryTextBox.Text = timeTracker.Entry;
                ProjectKey = timeTracker.ProjectKey;
                ClientKey = timeTracker.ClientKey;
                ContactKey = timeTracker.ContactKey;
                IsBillable = timeTracker.Billable;
            }
            BillableCheckBox.Checked = IsBillable;
        }

        #endregion

        #region Save entry values

        private bool SaveEntry()
        {
            try
            {
                int itemIndex = ClientComboBox.FindStringExact(ClientComboBox.Text.Trim());
                if (itemIndex >= 0)
                    ClientKey = ((ComboBoxItem)ClientComboBox.Items[itemIndex]).Key;
                else
                    SaveClient();

                itemIndex = ProjectComboBox.FindStringExact(ProjectComboBox.Text.Trim());
                if (itemIndex >= 0)
                    ProjectKey = ((ComboBoxItem)ProjectComboBox.Items[itemIndex]).Key;
                else
                    SaveProject();

                itemIndex = ContactComboBox.FindStringExact(ContactComboBox.Text.Trim());
                if (itemIndex >= 0)
                    ContactKey = ((ComboBoxItem)ContactComboBox.Items[itemIndex]).Key;
                else
                    SaveContact();

                DateTime entryDate;
                decimal duration;
                if (OverrideCheckBox.Checked)
                {
                    entryDate = RemoveMS(OverRideTimePicker.Value.Date);
                    duration = decimal.Parse(DurationTextBox.Text);
                }
                else
                {
                    entryDate = RemoveMS(DateTime.Now);
                    duration = Convert.ToDecimal((entryDate - LastEntryTimeStamp).TotalHours);
                    if (duration <= 0)
                        throw new InvalidOperationException("The elapsed time must be greater than zero. Use Override to enter time manually.");
                }

                var timeTracker = new TimeTracker
                {
                    EntryDate = entryDate,
                    Duration = duration,
                    Entry = EntryTextBox.Text.Trim(),
                    ProjectKey = ProjectKey,
                    ClientKey = ClientKey,
                    ContactKey = ContactKey,
                    Billable = BillableCheckBox.Checked,
                    AspNetUserId = ConfigurationManager.AppSettings["AppUserGuid"]
                };

                dal.AddNewTimeTracker(timeTracker);
                LastEntryTimeStamp = DateTime.Now;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the time entry: " + ex.Message);
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Could not save the time entry: {ex.Message}");
                return false;
            }
        }

        private void SaveProject()
        {
            if (ClientKey <= 0)
                throw new InvalidOperationException("Select a client before adding a project.");

            var newProject = new Project
            {
                CreateDate = DateTime.Now,
                ProjectName = ProjectComboBox.Text.Trim(),
                ClientKey = ClientKey,
                AspNetUserId = ConfigurationManager.AppSettings["AppUserGuid"]
            };

            ProjectKey = dal.AddNewProject(newProject);
            AddLookupItem(ProjectComboBox, ProjectComboBoxIndexLookup, new ComboBoxItem(newProject) { Key = ProjectKey });
        }

        private void SaveClient()
        {
            var newClient = new Client
            {
                CreateDate = DateTime.Now,
                ClientName = ClientComboBox.Text.Trim(),
                AspNetUserId = ConfigurationManager.AppSettings["AppUserGuid"]
            };

            ClientKey = dal.AddNewClient(newClient);
            _loadingLookups = true;
            try
            {
                AddLookupItem(ClientComboBox, ClientComboBoxIndexLookup, new ComboBoxItem(newClient) { Key = ClientKey });
                SetLookupItems(ContactComboBox, ContactComboBoxIndexLookup, new List<ComboBoxItem>(), 0);
                ContactKey = 0;
            }
            finally
            {
                _loadingLookups = false;
            }
        }

        private void SaveContact()
        {
            string enteredName = ContactComboBox.Text.Trim();
            string[] contactName = enteredName.Split(new[] { ',' }, 2);
            string firstName;
            string lastName;
            if (contactName.Length == 2)
            {
                lastName = contactName[0].Trim();
                firstName = contactName[1].Trim();
                if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
                    throw new InvalidOperationException("Enter a contact name, or use Last name, First name.");
            }
            else
            {
                firstName = enteredName;
                lastName = enteredName;
            }

            var newContact = new Contact
            {
                CreateDate = DateTime.Now,
                LastName = lastName,
                FirstName = firstName,
                ClientKey = ClientKey,
                AspNetUserId = ConfigurationManager.AppSettings["AppUserGuid"]
            };

            ContactKey = dal.AddNewContact(newContact);
            AddLookupItem(ContactComboBox, ContactComboBoxIndexLookup, new ComboBoxItem(newContact) { Key = ContactKey });
        }

        private DateTime RemoveMS(DateTime Now)
        {
            return new DateTime(Now.Year, Now.Month, Now.Day, Now.Hour, Now.Minute, Now.Second);
        }
        #endregion

        #region Hotkey methods

        private void PromptLabel_Enter(object sender, EventArgs e) => EntryTextBox.Focus();

        private void ProjectLabel_Enter(object sender, EventArgs e) => ProjectComboBox.Focus();

        private void ClientLabel_Enter(object sender, EventArgs e) => ClientComboBox.Focus();

        private void ContactLabel_Enter(object sender, EventArgs e) => ContactComboBox.Focus();

        private void BillableLabel_Enter(object sender, EventArgs e) => BillableCheckBox.Checked = true;

        private void OverRideLabel_Enter(object sender, EventArgs e) => ContactComboBox.Focus();

        private void OverRideDateLabel_Enter(object sender, EventArgs e) => OverrideCheckBox.Checked = true;

        private void DurationLabel_Enter(object sender, EventArgs e) =>  DurationTextBox.Focus();

        #endregion

        #region SelectedIndexChanged methods

        private void ProjectComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ProjectComboBox.SelectedItem is ComboBoxItem item)
                ProjectKey = item.Key;
        }

        private async void ClientComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loadingLookups)
                return;

            if (!(ClientComboBox.SelectedItem is ComboBoxItem item))
            {
                ClientKey = 0;
                ProjectKey = 0;
                ContactKey = 0;
                SetLookupItems(ProjectComboBox, ProjectComboBoxIndexLookup, new List<ComboBoxItem>(), 0);
                SetLookupItems(ContactComboBox, ContactComboBoxIndexLookup, new List<ComboBoxItem>(), 0);
                return;
            }

            ClientKey = item.Key;
            ProjectKey = 0;
            ContactKey = 0;
            try
            {
                await LoadClientLookupsAsync(item.Key, 0, 0);
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Could not load client lookups: {ex.Message}");
                MessageBox.Show(this, "Could not load projects and contacts for this client: " + ex.Message,
                    "Client lookup", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ContactComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ContactComboBox.SelectedItem is ComboBoxItem item)
                ContactKey = item.Key;
        }

        private void OverrideCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            OverRideTimePicker.Enabled = OverrideCheckBox.Checked;
            DurationTextBox.Enabled = OverrideCheckBox.Checked;
        }

        #endregion
    }

    internal sealed class SupportingDataForm : Form
    {
        private readonly string _appUserGuid;
        private readonly TabControl _tabs;
        private readonly DataGridView _clientsGrid;
        private readonly DataGridView _projectsGrid;
        private readonly DataGridView _contactsGrid;
        private readonly ComboBox _contactClient;
        private readonly ComboBox _projectClient;
        private readonly List<Client> _clients = new List<Client>();
        private int _editingClientId;
        private int _editingContactId;
        private int _editingProjectId;
        private Button _clientSaveButton;
        private Button _contactSaveButton;
        private Button _projectSaveButton;

        private readonly TextBox _clientName = new TextBox();
        private readonly TextBox _address1 = new TextBox();
        private readonly TextBox _address2 = new TextBox();
        private readonly TextBox _city = new TextBox();
        private readonly TextBox _state = new TextBox();
        private readonly TextBox _zipCode = new TextBox();
        private readonly TextBox _country = new TextBox();
        private readonly TextBox _phone = new TextBox();
        private readonly TextBox _fax = new TextBox();
        private readonly TextBox _projectName = new TextBox();
        private readonly TextBox _rate = new TextBox();
        private readonly TextBox _multiplier = new TextBox();
        private readonly TextBox _firstName = new TextBox();
        private readonly TextBox _middleName = new TextBox();
        private readonly TextBox _lastName = new TextBox();

        internal SupportingDataForm(string appUserGuid)
        {
            _appUserGuid = appUserGuid;
            Text = "Manage Clients, Projects, and Contacts";
            StartPosition = FormStartPosition.CenterParent;
            Width = 900;
            Height = 600;
            MinimumSize = new System.Drawing.Size(700, 450);

            _tabs = new TabControl { Dock = DockStyle.Fill };
            _clientsGrid = CreateGrid();
            _projectsGrid = CreateGrid();
            _contactsGrid = CreateGrid();
            _contactClient = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
            _projectClient = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };

            _tabs.TabPages.Add(CreatePage("Clients", _clientsGrid,
                new[] { Field("Client name", _clientName), Field("Address 1", _address1), Field("Address 2", _address2),
                    Field("City", _city), Field("State", _state), Field("ZIP code", _zipCode),
                    Field("Country", _country), Field("Phone", _phone), Field("Fax", _fax) }, SaveClient,
                CancelClient, button => _clientSaveButton = button));
            _tabs.TabPages.Add(CreatePage("Contacts", _contactsGrid,
                new[] { Field("Client", _contactClient), Field("First name", _firstName),
                    Field("Middle name", _middleName), Field("Last name", _lastName) }, SaveContact,
                CancelContact, button => _contactSaveButton = button));
            _tabs.TabPages.Add(CreatePage("Projects", _projectsGrid,
                new[] { Field("Client", _projectClient), Field("Project name", _projectName),
                    Field("Hourly rate", _rate), Field("Multiplier", _multiplier) }, SaveProject,
                CancelProject, button => _projectSaveButton = button));

            _clientsGrid.CellClick += ClientsGrid_CellDoubleClick;
            _contactsGrid.CellClick += ContactsGrid_CellDoubleClick;
            _projectsGrid.CellClick += ProjectsGrid_CellDoubleClick;

            Controls.Add(_tabs);
            Load += SupportingDataForm_Load;
        }

        private static DataGridView CreateGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
                AutoGenerateColumns = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
        }

        private static Control Field(string label, Control input)
        {
            var panel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                Margin = new Padding(4)
            };
            panel.Controls.Add(new Label { Text = label, AutoSize = true });
            panel.Controls.Add(input);
            return panel;
        }

        private static TabPage CreatePage(string title, DataGridView grid, Control[] fields,
            EventHandler saveHandler, EventHandler cancelHandler, Action<Button> captureSaveButton)
        {
            var page = new TabPage(title);
            var editor = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 150,
                AutoScroll = true,
                WrapContents = true,
                Padding = new Padding(6)
            };
            editor.Controls.AddRange(fields);
            var saveButton = new Button { Text = "Add " + title.TrimEnd('s'), AutoSize = true, Margin = new Padding(8, 18, 4, 4) };
            saveButton.Click += saveHandler;
            editor.Controls.Add(saveButton);
            captureSaveButton(saveButton);
            var cancelButton = new Button { Text = "Cancel", AutoSize = true, Margin = new Padding(4, 18, 4, 4) };
            cancelButton.Click += cancelHandler;
            editor.Controls.Add(cancelButton);
            page.Controls.Add(grid);
            page.Controls.Add(editor);
            return page;
        }

        private async void SupportingDataForm_Load(object sender, EventArgs e)
        {
            try
            {
                await RefreshDataAsync();
            }
            catch (Exception ex)
            {
                ShowError("Could not load the supporting data", ex);
            }
        }

        private async Task RefreshDataAsync()
        {
            using (var dal = new DataAccessLayer())
            {
                var clients = await dal.GetClientListAsync();
                var projects = await dal.GetProjectListAsync();
                var contacts = await dal.GetContactListAsync();

                _clients.Clear();
                _clients.AddRange(clients.Where(client => client.AspNetUserId == _appUserGuid)
                    .OrderBy(client => client.ClientName));
                _clientsGrid.DataSource = _clients.ToList();
                _projectsGrid.DataSource = projects.Where(project => project.AspNetUserId == _appUserGuid)
                    .OrderBy(project => project.ProjectName).ToList();
                _contactsGrid.DataSource = contacts.Where(contact => contact.AspNetUserId == _appUserGuid)
                    .OrderBy(contact => contact.LastName).ThenBy(contact => contact.FirstName).ToList();
            }

            HideColumns(_clientsGrid, "AspNetUserId", "CreateDate");
            HideColumns(_projectsGrid, "AspNetUserId", "CreateDate", "CompleteDate");
            HideColumns(_contactsGrid, "AspNetUserId", "CreateDate", "PrefixKey", "SuffixKey", "GenderKey");
            AddClientNameColumn(_projectsGrid);
            AddClientNameColumn(_contactsGrid);

            int selectedContactClientId = _contactClient.SelectedValue is int ? (int)_contactClient.SelectedValue : 0;
            int selectedProjectClientId = _projectClient.SelectedValue is int ? (int)_projectClient.SelectedValue : 0;
            BindClientCombo(_contactClient, selectedContactClientId);
            BindClientCombo(_projectClient, selectedProjectClientId);
        }

        private void BindClientCombo(ComboBox combo, int selectedClientId)
        {
            combo.DataSource = _clients.ToList();
            combo.DisplayMember = "ClientName";
            combo.ValueMember = "ID";
            if (_clients.Any(client => client.ID == selectedClientId))
                combo.SelectedValue = selectedClientId;
        }

        private void AddClientNameColumn(DataGridView grid)
        {
            if (!grid.Columns.Contains("ClientName"))
            {
                grid.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "ClientName",
                    HeaderText = "Client Name",
                    ReadOnly = true
                });
            }

            foreach (DataGridViewRow row in grid.Rows)
            {
                int? clientKey = row.Cells["ClientKey"].Value as int?;
                Client client = clientKey.HasValue ? _clients.FirstOrDefault(item => item.ID == clientKey.Value) : null;
                row.Cells["ClientName"].Value = client == null ? string.Empty : client.ClientName;
            }
        }

        private void ClientsGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !(_clientsGrid.Rows[e.RowIndex].DataBoundItem is Client client))
                return;

            _editingClientId = client.ID;
            _clientName.Text = client.ClientName;
            _address1.Text = client.Address1;
            _address2.Text = client.Address2;
            _city.Text = client.City;
            _state.Text = client.State;
            _zipCode.Text = client.ZipCode;
            _country.Text = client.Country;
            _phone.Text = client.Phone;
            _fax.Text = client.Fax;
            _clientSaveButton.Text = "Update Client";
            _tabs.SelectedIndex = 0;
        }

        private void ContactsGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !(_contactsGrid.Rows[e.RowIndex].DataBoundItem is Contact contact))
                return;

            _editingContactId = contact.ID;
            _contactClient.SelectedValue = contact.ClientKey;
            _firstName.Text = contact.FirstName;
            _middleName.Text = contact.MiddleName;
            _lastName.Text = contact.LastName;
            _contactSaveButton.Text = "Update Contact";
            _tabs.SelectedIndex = 1;
        }

        private void ProjectsGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !(_projectsGrid.Rows[e.RowIndex].DataBoundItem is Project project))
                return;

            _editingProjectId = project.ID;
            _projectClient.SelectedValue = project.ClientKey;
            _projectName.Text = project.ProjectName;
            _rate.Text = project.Rate.HasValue ? project.Rate.Value.ToString(CultureInfo.CurrentCulture) : string.Empty;
            _multiplier.Text = project.Multiplier.HasValue ? project.Multiplier.Value.ToString(CultureInfo.CurrentCulture) : string.Empty;
            _projectSaveButton.Text = "Update Project";
            _tabs.SelectedIndex = 2;
        }

        private void CancelClient(object sender, EventArgs e)
        {
            Clear(_clientName, _address1, _address2, _city, _state, _zipCode, _country, _phone, _fax);
            _editingClientId = 0;
            _clientSaveButton.Text = "Add Client";
        }

        private void CancelContact(object sender, EventArgs e)
        {
            Clear(_firstName, _middleName, _lastName);
            _contactClient.SelectedIndex = -1;
            _editingContactId = 0;
            _contactSaveButton.Text = "Add Contact";
        }

        private void CancelProject(object sender, EventArgs e)
        {
            Clear(_projectName, _rate, _multiplier);
            _projectClient.SelectedIndex = -1;
            _editingProjectId = 0;
            _projectSaveButton.Text = "Add Project";
        }

        private static void HideColumns(DataGridView grid, params string[] names)
        {
            foreach (string name in names)
            {
                if (grid.Columns.Contains(name))
                    grid.Columns[name].Visible = false;
            }
        }

        private async void SaveClient(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_clientName.Text))
            {
                ShowValidation("Enter a client name.");
                return;
            }

            int editingClientId = _editingClientId;
            try
            {
                var client = new Client
                {
                    ID = editingClientId,
                    CreateDate = DateTime.Now,
                    ClientName = _clientName.Text.Trim(),
                    Address1 = OptionalText(_address1),
                    Address2 = OptionalText(_address2),
                    City = OptionalText(_city),
                    State = OptionalText(_state),
                    ZipCode = OptionalText(_zipCode),
                    Country = OptionalText(_country),
                    Phone = OptionalText(_phone),
                    Fax = OptionalText(_fax),
                    AspNetUserId = _appUserGuid
                };
                await Task.Run(() =>
                {
                    using (var dal = new DataAccessLayer())
                    {
                        if (editingClientId == 0)
                            dal.AddNewClient(client);
                        else
                            dal.UpdateClient(client);
                    }
                });
                Clear(_clientName, _address1, _address2, _city, _state, _zipCode, _country, _phone, _fax);
                _editingClientId = 0;
                _clientSaveButton.Text = "Add Client";
                await RefreshDataAsync();
            }
            catch (Exception ex)
            {
                ShowError("Could not save the client", ex);
            }
        }

        private async void SaveProject(object sender, EventArgs e)
        {
            if (!(_projectClient.SelectedItem is Client selectedClient))
            {
                ShowValidation("Select a client for this project.");
                return;
            }
            if (string.IsNullOrWhiteSpace(_projectName.Text))
            {
                ShowValidation("Enter a project name.");
                return;
            }

            decimal? rate;
            decimal? multiplier;
            if (!TryParseOptionalDecimal(_rate, out rate) || !TryParseOptionalDecimal(_multiplier, out multiplier))
            {
                ShowValidation("Hourly rate and multiplier must be valid non-negative numbers, or left blank.");
                return;
            }

            int editingProjectId = _editingProjectId;
            try
            {
                var project = new Project
                {
                    ID = editingProjectId,
                    CreateDate = DateTime.Now,
                    ProjectName = _projectName.Text.Trim(),
                    Rate = rate,
                    Multiplier = multiplier,
                    ClientKey = selectedClient.ID,
                    AspNetUserId = _appUserGuid
                };
                await Task.Run(() =>
                {
                    using (var dal = new DataAccessLayer())
                    {
                        if (editingProjectId == 0)
                            dal.AddNewProject(project);
                        else
                            dal.UpdateProject(project);
                    }
                });
                Clear(_projectName, _rate, _multiplier);
                _projectClient.SelectedIndex = -1;
                _editingProjectId = 0;
                _projectSaveButton.Text = "Add Project";
                await RefreshDataAsync();
            }
            catch (Exception ex)
            {
                ShowError("Could not save the project", ex);
            }
        }

        private async void SaveContact(object sender, EventArgs e)
        {
            if (!(_contactClient.SelectedItem is Client client) ||
                string.IsNullOrWhiteSpace(_firstName.Text) || string.IsNullOrWhiteSpace(_lastName.Text))
            {
                ShowValidation("Select a client and enter the contact's first and last names.");
                return;
            }

            int editingContactId = _editingContactId;
            try
            {
                var contact = new Contact
                {
                    ID = editingContactId,
                    CreateDate = DateTime.Now,
                    FirstName = _firstName.Text.Trim(),
                    MiddleName = OptionalText(_middleName),
                    LastName = _lastName.Text.Trim(),
                    ClientKey = client.ID,
                    AspNetUserId = _appUserGuid
                };
                await Task.Run(() =>
                {
                    using (var dal = new DataAccessLayer())
                    {
                        if (editingContactId == 0)
                            dal.AddNewContact(contact);
                        else
                            dal.UpdateContact(contact);
                    }
                });
                Clear(_firstName, _middleName, _lastName);
                _editingContactId = 0;
                _contactSaveButton.Text = "Add Contact";
                await RefreshDataAsync();
            }
            catch (Exception ex)
            {
                ShowError("Could not save the contact", ex);
            }
        }

        private static bool TryParseOptionalDecimal(TextBox field, out decimal? value)
        {
            value = null;
            if (string.IsNullOrWhiteSpace(field.Text))
                return true;

            decimal parsed;
            if (!decimal.TryParse(field.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out parsed) || parsed < 0)
                return false;

            value = parsed;
            return true;
        }

        private static string OptionalText(TextBox field)
        {
            return string.IsNullOrWhiteSpace(field.Text) ? null : field.Text.Trim();
        }

        private static void Clear(params TextBox[] fields)
        {
            foreach (TextBox field in fields)
                field.Clear();
        }

        private void ShowValidation(string message)
        {
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowError(string message, Exception exception)
        {
            MessageBox.Show(this, message + ": " + exception.Message, Text,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
