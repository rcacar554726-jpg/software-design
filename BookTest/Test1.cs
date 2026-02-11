using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using lab4;
using static lab4.Form1; // This allows the test to "see" Book, Magazine, etc.

namespace BookTest
{
    [TestClass]
    public class PolymorphismTests
    {
        [TestMethod]
        public void TestPolymorphism_GetInfo_Method()
        {
            // Create the array using the nested classes from Form1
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
            // Use ThrowsException to fix error CS0117
            Assert.ThrowsException<ArgumentException>(() =>
            {
                var magazine = new Magazine { Title = "Invalid", Author = "Jane Doe", IssueNumber = -1 };
            });
        }
    }
}