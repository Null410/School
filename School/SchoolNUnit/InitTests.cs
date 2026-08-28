//InitTests.cs
using NUnit.Framework;
using School;

namespace SchoolNUnit
{
    public class InitTests
    {
        [SetUp]
        public void Setup()
        {
            Database.SetParameters(conn.Default.Login, conn.Default.Password, conn.Default.Database);
        }

        [Test]
        public void InitAdmicUC()
        {
            var uc = new AdminUC();
            Assert.DoesNotThrow(() => {
                uc.Initialize();
            });
        }
        [Test]
        public void InitDirectoriesUC()
        {
            var uc = new DirectoriesUC();
            Assert.DoesNotThrow(() => {
                uc.Initialize();
            });
        }
        [Test]
        public void InitEmployeesUC()
        {
            var uc = new EmployeesUC();
            Assert.DoesNotThrow(() => {
                uc.Initialize();
            });
        }
        [Test]
        public void InitParentsUC()
        {
            var uc = new ParentsUC();
            Assert.DoesNotThrow(() => {
                uc.Initialize();
            });
        }
        [Test]
        public void InitPupilsUC()
        {
            var uc = new PupilsUC();
            Assert.DoesNotThrow(() => {
                uc.Initialize();
            });
        }
        [Test]
        public void InitTimetableUC()
        {
            var uc = new TimetableUC();
            Assert.DoesNotThrow(() => {
                uc.Initialize();
            });
        }
        [TestCase()]
        [TestCase("")]
        [TestCase("", false)]
        [TestCase("1,2,3,4,5")]
        [TestCase("1")]
        [TestCase("1,2")]
        [TestCase("1,2,3")]
        public void InitDGV(string headers = null, bool showFirst = true)
        {
            var uc = new DataGridViewUC();
            string sql = "SELECT * FROM users_roles";
            Assert.DoesNotThrow(() => {
                uc.InitializeTable(sql, headers, showFirst);
            });
        }
        [Test]
        public void InitUserAdd()
        {
            Assert.DoesNotThrow(() => {
                _ = new UserAddUpdate();
            });
        }
        [TestCase("", "")]
        [TestCase("", "nonrole")]
        [TestCase("user", "")]
        [TestCase("user", "user")]
        public void InitUserUpdate(string login, string role)
        {
            Assert.DoesNotThrow(() => {
                _ = new UserAddUpdate(login, role);
            });
        }
        [TestCase(true)]
        [TestCase(false)]
        public void InitEmployeeInfo(bool tmp)
        {
            Assert.DoesNotThrow(() => {
                _ = new EmployeeInfoUC(tmp);
            });
        }
        [TestCase(true)]
        [TestCase(false)]
        public void InitOpenEstimates(bool tmp)
        {
            var form = new OpenEstimates(tmp);
            Assert.DoesNotThrow(() => {
                form.Initialize();
            });
        }
        [TestCase(true)]
        [TestCase(false)]
        public void InitParentsUC(bool tmp)
        {
            var form = new ParentsUC(tmp);
            Assert.DoesNotThrow(() => {
                form.Initialize();
            });
        }

        [TestCase(true, true)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(false, false)]
        public void InitPupilsUC(bool v1, bool v2)
        {
            var form = new PupilsUC(v1, v2);
            Assert.DoesNotThrow(() => {
                form.Initialize();
            });
        }
    }
}
