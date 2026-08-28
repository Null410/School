using NUnit.Framework;
using School;
using System;

namespace SchoolNUnit
{
    public class PasswordTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        [TestCase(0)]
        [TestCase(1)]
        [TestCase(4)]
        [TestCase(5)]
        public void TestLength(int len)
        {
            Assert.IsFalse(UpdatePassword.PasswordStrength("".PadRight(len)));
        }
        [Test]
        public void TestNull()
        {
            string password = null;
            Assert.Throws<NullReferenceException>(() => 
                        UpdatePassword.PasswordStrength(password));
        }

        [Test]
        [TestCase("aA1")]
        [TestCase("11111")]
        [TestCase("aaaaa")]
        [TestCase("AAAAA")]
        [TestCase("aaaa1")]
        [TestCase("AAAA1")]
        [TestCase("*****")]
        [TestCase("aaaaaa")]
        public void TestWeek(string password)
        {
            Assert.IsFalse(UpdatePassword.PasswordStrength(password));
        }

        [Test]
        [TestCase("sssS1")]
        [TestCase("111sS")]
        [TestCase("ÙÙÙ‘1")]
        [TestCase("111Ù‘")]
        public void TestStrong(string password)
        {
            Assert.IsTrue(UpdatePassword.PasswordStrength(password));
        }
    }
}