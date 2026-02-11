using Microsoft.VisualStudio.TestTools.UnitTesting;
using lab3;

namespace BookstoreTests
{
    [TestClass]
    public class PolymorphismTests
    {
        [TestMethod]
        public void TestPolymorphism_GetInfo_Method()
        {
            // We use Lab3Task2_3.Book because the class is INSIDE the Form class
            lab3.Lab3Task2_3.Book[] books = new lab3.Lab3Task2_3.Book[]
            {
                new lab3.Lab3Task2_3.Book { Title = "Generic Book", Author = "John Smith" },
                new lab3.Lab3Task2_3.Magazine { Title = "Tech Weekly", Author = "Jane Doe", IssueNum = 12 },
                new lab3.Lab3Task2_3.EBook { Title = "Learn C#", Author = "Mark Jones", FileSizeMb = 5 }
            };

            // Assertions matching your Week 3 GetInfo() logic
            Assert.AreEqual("Generic Book by John Smith", books[0].GetInfo());
            Assert.AreEqual("Tech Weekly - Issue 12", books[1].GetInfo());
            Assert.AreEqual("Learn C# - (Ebook - 5 MB)", books[2].GetInfo());
        }
    }
}