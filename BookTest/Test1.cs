using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using lab4;
using static lab4.Form1;

namespace BookTest
{
    [TestClass]
    public class PolymorphismTests
    {
        [TestMethod]
        public void TestPolymorphism_GetInfo_Method()
        {
           
            Book[] books = new Book[]
            {
                new Book { Title = "Generic Book", Author = "John Smith" },
                new Magazine { Title = "Tech Weekly", Author = "Jane Doe", IssueNumber = 12 },
                new EBook { Title = "Learn C#", Author = "Mark Jones", FileSizeMb = 5 }
            };

            Assert.AreEqual("Generic Book by John Smith", books[0].GetInfo());
            Assert.AreEqual("Tech Weekly - Issue 12", books[1].GetInfo());
            Assert.AreEqual("Learn C# (Ebook, 5MB)", books[2].GetInfo());
        }

        [TestMethod]
        public void TestInvalidMagazineCreation()
        {
            Assert.ThrowsException<ArgumentException>(() =>
            {
                var magazine = new Magazine { Title = "Invalid", Author = "Jane Doe", IssueNumber = -1 };
            });
        }
        [TestMethod]
        public void TestInvalidBookCreation_EmptyTitle()
        {
            // Use ThrowsException instead of Throws for MSTest compatibility
            Assert.ThrowsException<ArgumentException>(() =>
            {
                _ = new Book { Title = "", Author = "Unknown" };
            });
        }


        [TestMethod]
        public void TestInvalidTextBookCreation_EmptySubject()
        {
            // Validating that the system correctly rejects empty Subject properties
            Assert.ThrowsException<ArgumentException>(() =>
            {
                _ = new TextBook { Title = "Calculus 101", Subject = "" };
            });
        }
    }
}