using System;
using System.Configuration;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.Entity;
using System.Data.Entity.Core.EntityClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using wmacTimeTracker.Models;
using wmacTimeTracker.Extensions;
using System.Data.Entity.Core.Objects;

namespace wmacTimeTracker
{
    /// <summary>
    /// Class: DataAccessLayer
    /// </summary>
    public class DataAccessLayer :IDisposable
    {
        #region Properties and Constructors

        /// <summary>
        /// Property: wmacWidgetsEntities _appDb
        /// </summary>
        private readonly wmacWidgetsEntities _appDb;

        /// <summary>
        /// Constructor: DataAccessLayer ()
        /// </summary>
        public DataAccessLayer()
        {
            _appDb = new wmacWidgetsEntities();
        }

        /// <summary>
        /// Constructor: DataAccessLayer (wmacWidgetsEntities appDb)
        /// </summary>
        /// <param name="appDb">wmacWidgetsEntities</param>
        public DataAccessLayer (wmacWidgetsEntities appDb)
        {
            _appDb = appDb;
        }

        #endregion

        #region Method: DatabaseExists()

        /// <summary>
        /// Method: DatabaseExists()
        /// </summary>
        /// <returns>bool</returns>
        public bool DatabaseExists()
        {
            try
            {
                return _appDb.Database.Exists();
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.DatabaseIsAvailable(): {ex.Message}");

                return false;
            }
        }

        #endregion

        #region Method: DatabaseIsAvailable()

        /// <summary>
        /// Method: DatabaseIsAvailable()
        /// </summary>
        /// <returns>bool</returns>
        public bool DatabaseIsAvailable()
        {
            try
            {
                _appDb.Database.Connection.Open();
                _appDb.Database.Connection.Close();

                return true;
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.DatabaseIsAvailable(): {ex.Message}");

                return false;
            }
        }

        #endregion

        #region Method: GetClientAsync(int Id)

        /// <summary>
        /// Method: GetClientAsync(int Id)
        /// </summary>
        /// <param name="Id">int</param>
        /// <returns><![CDATA[async Task<Client>]]></returns>
        public async Task<Client> GetClientAsync(int Id)
        {
            try
            {
                return await Task.Run(() => _appDb.Clients.Where(c => c.ID == Id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.GetClientAsync({Id}): {ex.Message}");

                throw ex;
            }
        }

        #endregion

        #region Method: GetClientListAsync()

        /// <summary>
        /// Method: GetClientListAsync()
        /// </summary>
        /// <returns><![CDATA[async Task<List<Client>>]]></returns>
        public async Task<List<Client>> GetClientListAsync()
        {
            try
            {
                return await _appDb.Clients.ToListAsync();
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.GetClientListAsync(): " + ex.Message);

                throw ex;
            }
        }

        #endregion

        #region Method: AddNewClient(Client client)

        /// <summary>
        /// Method: AddNewClient(Client client)
        /// </summary>
        /// <param name="client">Client</param>
        /// <returns>int</returns>
        public int AddNewClient(Client client)
        {
            try
            {
                var newClient = _appDb.Clients.Add(client);
                _appDb.SaveChanges();

                return newClient.ID;
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.AddNewClient(Client client): {ex.Message}");

                throw ex;
            }
        }

        public void UpdateClient(Client client)
        {
            var existing = _appDb.Clients.SingleOrDefault(item => item.ID == client.ID && item.AspNetUserId == client.AspNetUserId);
            if (existing == null)
                throw new InvalidOperationException("The client could not be found for this user.");

            existing.ClientName = client.ClientName;
            existing.Address1 = client.Address1;
            existing.Address2 = client.Address2;
            existing.City = client.City;
            existing.State = client.State;
            existing.ZipCode = client.ZipCode;
            existing.Country = client.Country;
            existing.Phone = client.Phone;
            existing.Fax = client.Fax;
            _appDb.SaveChanges();
        }

        #endregion

        #region Method: GetContactAsync(int Id)

        /// <summary>
        /// Method: GetContactAsync()
        /// </summary>
        /// <param name="Id">int</param>
        /// <returns><![CDATA[async Task<Contact>]]></returns>
        public async Task<Contact> GetContactAsync(int Id)
        {
            try
            {
                return await Task.Run(() => _appDb.Contacts.Where(c => c.ID == Id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.GetContactAsync({Id}): {ex.Message}");

                throw ex;
            }
}

        #endregion

        #region Method: GetContactListAsync()

        /// <summary>
        /// Method: GetContactListAsync()
        /// </summary>
        /// <returns><![CDATA[async Task<List<Contacts>>]]></returns>
        public async Task<List<Contact>> GetContactListAsync()
        {
            try
            {
                return await _appDb.Contacts.ToListAsync();
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.GetContactListAsync(): " + ex.Message);

                throw ex;
            }
        }

        #endregion

        #region Method: AddNewContact(Contact client)

        /// <summary>
        /// Method: AddNewContact(Contact client)
        /// </summary>
        /// <param name="client">Contact</param>
        /// <returns>int</returns>
        public int AddNewContact(Contact contact)
        {
            try
            {
                var newContact = _appDb.Contacts.Add(contact);
                _appDb.SaveChanges();

                return newContact.ID;
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.AddNewContact(Contact contact): {ex.Message}");

                throw ex;
            }
        }

        public void UpdateContact(Contact contact)
        {
            var existing = _appDb.Contacts.SingleOrDefault(item => item.ID == contact.ID && item.AspNetUserId == contact.AspNetUserId);
            if (existing == null)
                throw new InvalidOperationException("The contact could not be found for this user.");

            existing.FirstName = contact.FirstName;
            existing.MiddleName = contact.MiddleName;
            existing.LastName = contact.LastName;
            existing.ClientKey = contact.ClientKey;
            existing.PrefixKey = contact.PrefixKey;
            existing.SuffixKey = contact.SuffixKey;
            existing.GenderKey = contact.GenderKey;
            _appDb.SaveChanges();
        }

        #endregion

        #region Method: GetProjectAsync(int Id)

        /// <summary>
        /// Method: GetProjectAsync(int Id)
        /// </summary>
        /// <param name="Id">int</param>
        /// <returns><![CDATA[async Task<Project>]]></returns>
        public async Task<Project> GetProjectAsync(int Id)
        {
            try
            {
                return await Task.Run(() => _appDb.Projects.Where(p => p.ID == Id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.GetProjectAsync({Id}): {ex.Message}");

                throw ex;
            }
        }

        #endregion

        #region Method: GetProjectListAsync()

        /// <summary>
        /// Method: GetProjectListAsync()
        /// </summary>
        /// <returns><![CDATA[async Task<List<Project>>]]></returns>
        public async Task<List<Project>> GetProjectListAsync()
        {
            try
            {
                return await _appDb.Projects.ToListAsync();
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.GetProjectListAsync(): {ex.Message}");

                throw ex;
            }
        }

        #endregion

        #region Method: AddNewProject(Project project)

        /// <summary>
        /// Method: AddNewProject(Project project)
        /// </summary>
        /// <param name="project">Project</param>
        /// <returns>int</returns>
        public int AddNewProject(Project project)
        {
            try
            {
                var newProject = _appDb.Projects.Add(project);
                _appDb.SaveChanges();

                return newProject.ID;
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.AddNewProject(Project project): {ex.Message}");

                throw ex;
            }
        }

        public async Task<List<Project>> GetProjectListByClientAsync(int clientKey, string userKey)
        {
            try
            {
                return await _appDb.Projects
                    .Where(project => project.ClientKey == clientKey && project.AspNetUserId == userKey)
                    .OrderBy(project => project.ProjectName)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer.GetProjectListByClientAsync({clientKey}): {ex.Message}");
                throw;
            }
        }

        public void UpdateProject(Project project)
        {
            var existing = _appDb.Projects.SingleOrDefault(item => item.ID == project.ID && item.AspNetUserId == project.AspNetUserId);
            if (existing == null)
                throw new InvalidOperationException("The project could not be found for this user.");

            existing.ProjectName = project.ProjectName;
            existing.CompleteDate = project.CompleteDate;
            existing.Rate = project.Rate;
            existing.Multiplier = project.Multiplier;
            existing.ClientKey = project.ClientKey;
            _appDb.SaveChanges();
        }

        #endregion

        #region Method: GetTimeTracker()

        /// <summary>
        /// Method: GetTimeTracker()
        /// </summary>
        /// <returns>TimeTracker</returns>
        public TimeTracker GetTimeTracker(string userKey)
        {
            try
            {
                return _appDb.TimeTrackers
                    .Where(t => t.AspNetUserId == userKey)
                    .OrderByDescending(t => t.ID)
                    .FirstOrDefault();
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.GetTimeTracker(): {ex.Message}");

                throw ex;
            }
        }

        #endregion

        #region Method: GetTimeTrackerListAsync()

        /// <summary>
        /// Method: GetTimeTrackeryListAsync()
        /// </summary>
        /// <returns><![CDATA[async Task<List<TimeTracker>>]]></returns>
        public async Task<List<TimeTracker>> GetTimeTrackerListAsync()
        {
            try
            {
                return await Task.Run(() => _appDb.TimeTrackers.ToList());
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.GetTimeTrackerListAsync(): {ex.Message}");

                throw ex;
            }
        }

        #endregion

        #region Method: GetTimeTrackerByIdAsync(int Id)

        /// <summary>
        /// Method: GetTimeTrackerByIdAsync(int Id)
        /// </summary>
        /// <param name="Id">int</param>
        /// <returns><![CDATA[async Task<TimeTracker>]]></returns>
        public async Task<TimeTracker> GetTimeTrackerByIdAsync(int Id)
        {
            try
            {
                return await Task.Run(() => _appDb.TimeTrackers.Where(t => t.ID == Id).OrderByDescending(t => t.EntryDate).FirstOrDefault());
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.GetTimeTrackerByIdAsync({Id}): {ex.Message}");

                throw ex;
            }
        }

        #endregion

        #region Method: GetTimeEntryReportByUserGuidAsync(string AspNetUserGuid)

        /// <summary>
        /// Method: GetTimeEntryReportByUserGuidAsync(string AspNetUserGuid)
        /// </summary>
        /// <param name="AspNetUserGuid">string</param>
        /// <returns><![CDATA[async Task<List<TimeEntry>>]]></returns>
        public List<TimeEntry> GetTimeEntryReportByUserGuidAsync(string AspNetUserGuid)
        {
            try
            {
                return (from timeTracker in _appDb.TimeTrackers
                        join client in _appDb.Clients
                        on timeTracker.ClientKey equals client.ID
                        join project in _appDb.Projects
                        on timeTracker.ProjectKey equals project.ID
                        join contact in _appDb.Contacts
                        on timeTracker.ContactKey equals contact.ID
                        where timeTracker.AspNetUserId == AspNetUserGuid
                        select new TimeEntry()
                        {
                            ClientName = client.ClientName,
                            ProjectName = project.ProjectName,
                            ContactName = contact.FirstName == contact.LastName
                                ? contact.FirstName
                                : string.Concat(contact.LastName, ", ", contact.FirstName),
                            Entry = timeTracker.Entry,
                            EntryDate = timeTracker.EntryDate,
                            Duration = timeTracker.Duration,
                            Billable = timeTracker.Billable,
                        }).ToList();
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.GetTimeEntryReportByUserGuidAsync({AspNetUserGuid}): {ex.Message}");

                throw ex;
            }
        }

        #endregion
        #region Method: GetTimeTrackerListByProjectKeyAsync(int ProjectKey)

        /// <summary>
        /// Method: GetTimeTrackerListByProjectKeyAsync(int ProjectKey)
        /// </summary>
        /// <param name="ProjectKey">int</param>
        /// <returns><![CDATA[async Task<List<TimeTracker>>]]></returns>
        public async Task<List<TimeTracker>> GetTimeTrackerListByProjectKeyAsync(int ProjectKey)
        {
            try
            {
                return await Task.Run(() => _appDb.TimeTrackers.Where(t => t.ProjectKey == ProjectKey).ToList());
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.GetTimeTrackerListByProjectKeyAsync({ProjectKey}): {ex.Message}");

                throw ex;
            }
        }

        #endregion

        #region Method: GetTimeTrackerListByClientKeyAsync(int ClientKey)

        /// <summary>
        /// Method: GetTimeTrackerListByClientKeyAsync(int ClientKey)
        /// </summary>
        /// <param name="ClientKey">int</param>
        /// <returns><![CDATA[async Task<List<TimeTracker>>]]></returns>
        public async Task<List<TimeTracker>> GetTimeTrackerListByClientKeyAsync(int ClientKey)
        {
            try
            {
                return await Task.Run(() => _appDb.TimeTrackers.Where(t => t.ClientKey == ClientKey).ToList());
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.GetTimeTrackerListByClientKeyAsync({ClientKey}): {ex.Message}");

                throw ex;
            }
        }

        #endregion

        #region Method: GetTimeTrackerListByContactKeyAsync(int ContactKey)

        /// <summary>
        /// Method: GetTimeTrackerListByContactKeyAsync(int ContactKey)
        /// </summary>
        /// <param name="ContactKey">int</param>
        /// <returns><![CDATA[async Task<List<TimeTracker>>]]></returns>
        public async Task<List<TimeTracker>> GetTimeTrackerListByContactKeyAsync(int ContactKey)
        {
            try
            {
                return await Task.Run(() => _appDb.TimeTrackers.Where(t => t.ContactKey == ContactKey).ToList());
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.GetTimeTrackerListByContactKeyAsync({ContactKey}): {ex.Message}");

                throw ex;
            }
        }

        #endregion

        #region Method: AddNewTimeTracker()

        /// <summary>
        /// Method: AddNewTimeTracker(TimeTracker timeTracker)
        /// </summary>
        /// <param name="timeTracker">TimeTracker</param>
        /// <returns>TimeTracker</returns>
        public TimeTracker AddNewTimeTracker(TimeTracker timeTracker)
        {
            try
            {
                var newTimeTracker = _appDb.TimeTrackers.Add(timeTracker);
                _appDb.SaveChanges();

                return newTimeTracker;
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.AddTimeEntry(TimeTracker timeTracker): {ex.Message}");

                throw ex;
            }
        }

        #endregion

        #region Method: DynamicTableQuery (string TableName)

        /// <summary>
        /// Method: DynamicTableQuery (string TableName)
        /// </summary>
        /// <param name="TableName">string</param>
        /// <returns></returns>
        public IQueryable<object> DynamicTableQuery(string tableName)
        {
            try
            {
                IQueryable<object> result = (IQueryable<object>)_appDb.GetDbSet(tableName).AsQueryable();

                return result;
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling DataAccessLayer in TimeTracker.DynamicTableQuery({tableName}): {ex.Message}");

                throw ex;
            }
        }

        #endregion

        #region Dispose()

        // Flag: Has Dispose already been called?
        bool disposed = false;

        /// <summary>
        /// void Dispose()
        /// </summary>
        // Public implementation of Dispose pattern callable by consumers.
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// void Dispose(bool disposing)
        /// </summary>
        /// <param name="disposing"></param>
        // Protected implementation of Dispose pattern.
        protected virtual void Dispose(bool disposing)
        {
            if (disposed)
                return;

            if (disposing)
                _appDb.Dispose();

            disposed = true;
        }

        #endregion
    }
}
