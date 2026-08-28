//DBTest.cs
using NUnit.Framework;
using School;
using System;

namespace SchoolNUnit
{
    public class ConnectionTests
    {
        [SetUp]
        public void Setup()
        { 
            Database.SetParameters(conn.Default.Login,
                conn.Default.Password,
                conn.Default.Database);
        }

        [Test]
        public void TestConnect()
        {
            Assert.AreEqual(Database.GetInstance().connection.State,
                System.Data.ConnectionState.Open);
        }

        [Test]
        public void TestClear()
        {
            Database.GetInstance().Clear();
            Assert.Throws<Exception>(() => Database.GetInstance());
        }
        [Test]
        public void TestCheckPass()
        {
            Assert.IsTrue(Database.GetInstance().CheckPassword(conn.Default.Password));
        }
        [Test]
        public void TestCheckLogin()
        {
            Assert.IsTrue(Database.GetInstance().CheckLogin(conn.Default.Login));
        }
        [TestCase(null)]
        [TestCase("WRONGLOGIN")]
        public void TestCheckWrongLogin(string login)
        {
            Assert.IsFalse(Database.GetInstance().CheckLogin(login));
        }
    }
}