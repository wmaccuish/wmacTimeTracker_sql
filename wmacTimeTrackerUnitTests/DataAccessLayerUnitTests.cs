using Microsoft.VisualStudio.TestTools.UnitTesting;
using wmacTimeTracker;
using wmacTimeTracker.Models;
using Moq;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using wmacTimeTrackerUnitTests;

namespace wmacTimeTracker.UnitTests
{
    [TestClass()]
    public class DataAccessLayerUnitTests
    {
        #region [TestMethod()] GetClientAsyncUnitTest()

        [TestMethod()]
        public async Task GetClientAsyncUnitTest()
        {
            // Arrange
            var clientList = new List<Client>
            {
                new Client {
                    ID = 1,
                    ClientName = "Client1",
                    },
                new Client {
                    ID = 2,
                    ClientName = "Client2",
                    },
                new Client {
                    ID = 3,
                    ClientName = "Client3",
                    },
            }.AsQueryable();

            var mockSet = new Mock<DbSet<Client>>();
            mockSet.As<IDbAsyncEnumerable<Client>>()
                .Setup(m => m.GetAsyncEnumerator())
                .Returns(new MockDbAsyncEnumerator<Client>(clientList.GetEnumerator()));

            mockSet.As<IQueryable<Client>>()
                .Setup(m => m.Provider)
                .Returns(new MockDbAsyncQueryProvider<Client>(clientList.Provider));

            mockSet.As<IQueryable<Client>>().Setup(m => m.Expression).Returns(clientList.Expression);
            mockSet.As<IQueryable<Client>>().Setup(m => m.ElementType).Returns(clientList.ElementType);
            mockSet.As<IQueryable<Client>>().Setup(m => m.GetEnumerator()).Returns(clientList.GetEnumerator());

            var mockContext = new Mock<wmacWidgetsEntities>();
            mockContext.Setup(c => c.Clients).Returns(mockSet.Object);

            // Action
            var dal = new DataAccessLayer(mockContext.Object);
            var client = await dal.GetClientAsync(1);

            // Assert
            Assert.AreEqual("Client1", client.ClientName);
        }

        #endregion

        #region [TestMethod()] GetClientListAsyncUnitTest()

        [TestMethod()]
        public async Task GetClientListAsyncUnitTest()
        {
            // Arrange
            var clientList = new List<Client>
            {
                new Client {
                    ID = 1,
                    ClientName = "Client1",
                    },
                new Client {
                    ID = 2,
                    ClientName = "Client2",
                    },
                new Client {
                    ID = 3,
                    ClientName = "Client3",
                    },
            }.AsQueryable();

            var mockSet = new Mock<DbSet<Client>>();
            mockSet.As<IDbAsyncEnumerable<Client>>()
                .Setup(m => m.GetAsyncEnumerator())
                .Returns(new MockDbAsyncEnumerator<Client>(clientList.GetEnumerator()));

            mockSet.As<IQueryable<Client>>()
                .Setup(m => m.Provider)
                .Returns(new MockDbAsyncQueryProvider<Client>(clientList.Provider));

            mockSet.As<IQueryable<Client>>().Setup(m => m.Expression).Returns(clientList.Expression);
            mockSet.As<IQueryable<Client>>().Setup(m => m.ElementType).Returns(clientList.ElementType);
            mockSet.As<IQueryable<Client>>().Setup(m => m.GetEnumerator()).Returns(clientList.GetEnumerator());

            var mockContext = new Mock<wmacWidgetsEntities>();
            mockContext.Setup(c => c.Clients).Returns(mockSet.Object);

            // Action
            var dal = new DataAccessLayer(mockContext.Object);
            var clients = await dal.GetClientListAsync();

            // Assert
            Assert.AreEqual(3, clients.Count);
            Assert.AreEqual("Client1", clients[0].ClientName);
            Assert.AreEqual("Client2", clients[1].ClientName);
            Assert.AreEqual("Client3", clients[2].ClientName);
        }

        #endregion

        [TestMethod()]
        public void AddNewClientUnitTest()
        {
            Assert.Fail();
        }

        #region [TestMethod()] GetContactAsyncUnitTest()

        [TestMethod()]
        public async Task GetContactAsyncUnitTest()
        {
            // Arrange
            var contactList = new List<Contact>
            {
                new Contact {
                    ID = 1,
                    FirstName = "ContactFirstName1",
                    MiddleName = "ContactMiddleName1",
                    LastName = "ContactLastName1",
                },
                new Contact {
                    ID = 2,
                    FirstName = "ContactFirstName2",
                    MiddleName = "ContactMiddleName2",
                    LastName = "ContactLastName2",
                    },
                new Contact {
                    ID = 3,
                    FirstName = "ContactFirstName3",
                    MiddleName = "ContactMiddleName3",
                    LastName = "ContactLastName3",
                    },
            }.AsQueryable();

            var mockSet = new Mock<DbSet<Contact>>();
            mockSet.As<IDbAsyncEnumerable<Contact>>()
                .Setup(m => m.GetAsyncEnumerator())
                .Returns(new MockDbAsyncEnumerator<Contact>(contactList.GetEnumerator()));

            mockSet.As<IQueryable<Client>>()
                .Setup(m => m.Provider)
                .Returns(new MockDbAsyncQueryProvider<Contact>(contactList.Provider));

            mockSet.As<IQueryable<Contact>>().Setup(m => m.Expression).Returns(contactList.Expression);
            mockSet.As<IQueryable<Contact>>().Setup(m => m.ElementType).Returns(contactList.ElementType);
            mockSet.As<IQueryable<Contact>>().Setup(m => m.GetEnumerator()).Returns(contactList.GetEnumerator());

            var mockContext = new Mock<wmacWidgetsEntities>();
            mockContext.Setup(c => c.Contacts).Returns(mockSet.Object);

            // Action
            var dal = new DataAccessLayer(mockContext.Object);
            var contact = await dal.GetContactAsync(1);

            // Assert
            Assert.AreEqual("ContactFirstName1", contact.FirstName);
        }

        #endregion

        #region [TestMethod()] GetContactListAsyncUnitTest()

        [TestMethod()]
        public async Task GetContactListAsyncUnitTest()
        {
            // Arrange
            var contactList = new List<Contact>
            {
                new Contact {
                    ID = 1,
                    FirstName = "ContactFirstName1",
                    MiddleName = "ContactMiddleName1",
                    LastName = "ContactLastName1",
                },
                new Contact {
                    ID = 2,
                    FirstName = "ContactFirstName2",
                    MiddleName = "ContactMiddleName2",
                    LastName = "ContactLastName2",
                    },
                new Contact {
                    ID = 3,
                    FirstName = "ContactFirstName3",
                    MiddleName = "ContactMiddleName3",
                    LastName = "ContactLastName3",
                    },
            }.AsQueryable();

            var mockSet = new Mock<DbSet<Contact>>();
            mockSet.As<IDbAsyncEnumerable<Contact>>()
                .Setup(m => m.GetAsyncEnumerator())
                .Returns(new MockDbAsyncEnumerator<Contact>(contactList.GetEnumerator()));

            mockSet.As<IQueryable<Client>>()
                .Setup(m => m.Provider)
                .Returns(new MockDbAsyncQueryProvider<Contact>(contactList.Provider));

            mockSet.As<IQueryable<Contact>>().Setup(m => m.Expression).Returns(contactList.Expression);
            mockSet.As<IQueryable<Contact>>().Setup(m => m.ElementType).Returns(contactList.ElementType);
            mockSet.As<IQueryable<Contact>>().Setup(m => m.GetEnumerator()).Returns(contactList.GetEnumerator());

            var mockContext = new Mock<wmacWidgetsEntities>();
            mockContext.Setup(c => c.Contacts).Returns(mockSet.Object);

            // Action
            var dal = new DataAccessLayer(mockContext.Object);
            var contacts = await dal.GetContactListAsync();

            // Assert
            Assert.AreEqual(3, contacts.Count);
            Assert.AreEqual("ContactFirstName1", contacts[0].FirstName);
            Assert.AreEqual("ContactFirstName2", contacts[1].FirstName);
            Assert.AreEqual("ContactFirstName3", contacts[2].FirstName);
        }

        #endregion

        [TestMethod()]
        public void AddNewContactUnitTest()
        {
            Assert.Fail();
        }

        #region [TestMethod()] GetProjectAsyncUnitTest()

        [TestMethod()]
        public async Task GetProjectAsyncUnitTest()
        {
            // Arrange
            var projectList = new List<Project>
            {
                new Project {
                    ID = 1,
                    ProjectName = "ProjectName1",
                },
                new Project {
                    ID = 2,
                    ProjectName = "ProjectName2",
                    },
                new Project {
                    ID = 3,
                    ProjectName = "ProjectName3",
                    },
            }.AsQueryable();

            var mockSet = new Mock<DbSet<Project>>();
            mockSet.As<IDbAsyncEnumerable<Project>>()
                .Setup(m => m.GetAsyncEnumerator())
                .Returns(new MockDbAsyncEnumerator<Project>(projectList.GetEnumerator()));

            mockSet.As<IQueryable<Client>>()
                .Setup(m => m.Provider)
                .Returns(new MockDbAsyncQueryProvider<Project>(projectList.Provider));

            mockSet.As<IQueryable<Project>>().Setup(m => m.Expression).Returns(projectList.Expression);
            mockSet.As<IQueryable<Project>>().Setup(m => m.ElementType).Returns(projectList.ElementType);
            mockSet.As<IQueryable<Project>>().Setup(m => m.GetEnumerator()).Returns(projectList.GetEnumerator());

            var mockContext = new Mock<wmacWidgetsEntities>();
            mockContext.Setup(p => p.Projects).Returns(mockSet.Object);

            // Action
            var dal = new DataAccessLayer(mockContext.Object);
            var project = await dal.GetProjectAsync(1);

            // Assert
            Assert.AreEqual("ProjectName1", project.ProjectName);
        }

        #endregion

        #region [TestMethod()] GetProjectListAsyncUnitTest()

        [TestMethod()]
        public async Task GetProjectListAsyncUnitTest()
        {
            // Arrange
            var projectList = new List<Project>
            {
                new Project {
                    ID = 1,
                    ProjectName = "ProjectName1",
                },
                new Project {
                    ID = 2,
                    ProjectName = "ProjectName2",
                    },
                new Project {
                    ID = 3,
                    ProjectName = "ProjectName3",
                    },
            }.AsQueryable();

            var mockSet = new Mock<DbSet<Project>>();
            mockSet.As<IDbAsyncEnumerable<Project>>()
                .Setup(m => m.GetAsyncEnumerator())
                .Returns(new MockDbAsyncEnumerator<Project>(projectList.GetEnumerator()));

            mockSet.As<IQueryable<Client>>()
                .Setup(m => m.Provider)
                .Returns(new MockDbAsyncQueryProvider<Project>(projectList.Provider));

            mockSet.As<IQueryable<Project>>().Setup(m => m.Expression).Returns(projectList.Expression);
            mockSet.As<IQueryable<Project>>().Setup(m => m.ElementType).Returns(projectList.ElementType);
            mockSet.As<IQueryable<Project>>().Setup(m => m.GetEnumerator()).Returns(projectList.GetEnumerator());

            var mockContext = new Mock<wmacWidgetsEntities>();
            mockContext.Setup(p => p.Projects).Returns(mockSet.Object);

            // Action
            var dal = new DataAccessLayer(mockContext.Object);
            var projects = await dal.GetProjectListAsync();

            // Assert
            Assert.AreEqual(3, projects.Count);
            Assert.AreEqual("ProjectName1", projects[0].ProjectName);
            Assert.AreEqual("ProjectName2", projects[1].ProjectName);
            Assert.AreEqual("ProjectName3", projects[2].ProjectName);
        }

        #endregion

        [TestMethod()]
        public async Task GetProjectListByClientAsync_FiltersByClientAndUser()
        {
            var projects = new List<Project>
            {
                new Project { ID = 1, ProjectName = "Selected client project", ClientKey = 10, AspNetUserId = "user-1" },
                new Project { ID = 2, ProjectName = "Other client project", ClientKey = 20, AspNetUserId = "user-1" },
                new Project { ID = 3, ProjectName = "Other user's project", ClientKey = 10, AspNetUserId = "user-2" }
            }.AsQueryable();

            var mockSet = new Mock<DbSet<Project>>();
            mockSet.As<IDbAsyncEnumerable<Project>>()
                .Setup(set => set.GetAsyncEnumerator())
                .Returns(new MockDbAsyncEnumerator<Project>(projects.GetEnumerator()));
            mockSet.As<IQueryable<Project>>()
                .Setup(set => set.Provider)
                .Returns(new MockDbAsyncQueryProvider<Project>(projects.Provider));
            mockSet.As<IQueryable<Project>>().Setup(set => set.Expression).Returns(projects.Expression);
            mockSet.As<IQueryable<Project>>().Setup(set => set.ElementType).Returns(projects.ElementType);
            mockSet.As<IQueryable<Project>>().Setup(set => set.GetEnumerator()).Returns(projects.GetEnumerator());

            var mockContext = new Mock<wmacWidgetsEntities>();
            mockContext.Setup(context => context.Projects).Returns(mockSet.Object);
            var dal = new DataAccessLayer(mockContext.Object);

            var result = await dal.GetProjectListByClientAsync(10, "user-1");

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Selected client project", result[0].ProjectName);
        }

        [TestMethod()]
        public void UpdateProject_ChangesNameAndClientAssociation()
        {
            var existingProject = new Project
            {
                ID = 7,
                ProjectName = "Old name",
                ClientKey = 10,
                AspNetUserId = "user-1"
            };
            var projects = new List<Project> { existingProject }.AsQueryable();
            var mockSet = new Mock<DbSet<Project>>();
            mockSet.As<IQueryable<Project>>()
                .Setup(set => set.Provider)
                .Returns(new MockDbAsyncQueryProvider<Project>(projects.Provider));
            mockSet.As<IQueryable<Project>>().Setup(set => set.Expression).Returns(projects.Expression);
            mockSet.As<IQueryable<Project>>().Setup(set => set.ElementType).Returns(projects.ElementType);
            mockSet.As<IQueryable<Project>>().Setup(set => set.GetEnumerator()).Returns(projects.GetEnumerator());

            var mockContext = new Mock<wmacWidgetsEntities>();
            mockContext.Setup(context => context.Projects).Returns(mockSet.Object);
            mockContext.Setup(context => context.SaveChanges()).Returns(1);
            var dal = new DataAccessLayer(mockContext.Object);

            dal.UpdateProject(new Project
            {
                ID = 7,
                ProjectName = "Updated name",
                ClientKey = 20,
                AspNetUserId = "user-1"
            });

            Assert.AreEqual("Updated name", existingProject.ProjectName);
            Assert.AreEqual(20, existingProject.ClientKey);
            mockContext.Verify(context => context.SaveChanges(), Times.Once());
        }

        [TestMethod()]
        public void AddNewProjectUnitTest()
        {
            Assert.Fail();
        }

        #region [TestMethod()] GetTimeTrackerByIdAsyncUnitTest()

        [TestMethod()]
        public void GetTimeTrackerByIdAsyncUnitTest()
        {
            Assert.Fail();
        }

        #endregion

        #region [TestMethod()] GetTimeTrackerListByProjectKeyAsyncUnitTest()

        [TestMethod()]
        public void GetTimeTrackerListByProjectKeyAsyncUnitTest()
        {
            Assert.Fail();
        }

        #endregion

        #region [TestMethod()] GetTimeTrackerListByClientKeyAsyncUnitTest()

        [TestMethod()]
        public void GetTimeTrackerListByClientKeyAsyncUnitTest()
        {
            Assert.Fail();
        }

        #endregion

        #region [TestMethod()] GetTimeTrackerListByContactKeyAsyncUnitTest()

        [TestMethod()]
        public void GetTimeTrackerListByContactKeyAsyncUnitTest()
        {
            Assert.Fail();
        }

        #endregion

        #region [TestMethod()] GetTimeTrackerListAsyncUnitTest()

        [TestMethod()]
        public void GetTimeTrackerListAsyncUnitTest()
        {
            Assert.Fail();
        }

        #endregion

        [TestMethod()]
        public void GetTimeTrackerUnitTest()
        {
            Assert.Fail();
        }

        #region [TestMethod()] AddNewTimeEntryUnitTest()

        [TestMethod()]
        public void AddNewTimeEntryUnitTest()
        {
            // Arrange
            var mockSet = new Mock<DbSet<TimeTracker>>();

            var mockContext = new Mock<wmacWidgetsEntities>();
            mockContext.Setup(t => t.TimeTrackers).Returns(mockSet.Object);

            var dal = new DataAccessLayer(mockContext.Object);
            var newTimeTracker = new TimeTracker
            {
                ID = 1,
                EntryDate = DateTime.Now,
                Duration = 1,
                ProjectKey = 1,
                ClientKey = 1,
                ContactKey = 1,
                Entry = "Test Entry",
                Billable = true,
                AspNetUserId = "",
            };

            //Action
            dal.AddNewTimeTracker(newTimeTracker);

            // Assert
            mockSet.Verify(t => t.Add(It.IsAny<TimeTracker>()), Times.Once());
            mockContext.Verify(t => t.SaveChanges(), Times.Once());
        }

        #endregion

        [TestMethod()]
        public void ReportFormatting_UsesRequestedDateAndElapsedDurationFormats()
        {
            Assert.AreEqual("yyyy-mm-dd", TimeEntry.EntryDateExcelNumberFormat);
            Assert.AreEqual("[h]:mm:ss", TimeEntry.DurationExcelNumberFormat);
            Assert.AreEqual(1.1458333333333333, TimeEntry.DurationToExcelDays(27.5m), 0.0000000001);
            Assert.AreEqual(0.0208333333333333, TimeEntry.DurationToExcelDays(0.5m), 0.0000000001);
        }

        [TestMethod()]
        public void DynamicTableQueryUnitTest()
        {
            Assert.Fail();
        }
    }
}