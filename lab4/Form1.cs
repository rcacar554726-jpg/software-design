using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace lab4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // --- BASE CLASS ---
        public class Book
        {
            private string _title;
            public string Title
            {
                get { return _title; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        throw new ArgumentException("Title cannot be empty.");
                    }
                    _title = value;
                }
            }

            public string Author { get; set; }

            public virtual string GetInfo()
            {
                return $"{Title} by {Author}";
            }
        }

        // --- DERIVED CLASSES ---
        public class Magazine : Book
        {
            private int _issueNumber;
            public int IssueNumber
            {
                get { return _issueNumber; }
                set
                {
                    if (value < 0) throw new ArgumentException("Cannot be negative");
                    _issueNumber = value;
                }
            }

            public override string GetInfo()
            {
                return $"{Title} - Issue {IssueNumber}";
            }
        }

        public class EBook : Book
        {
            public double FileSizeMb { get; set; }

            public override string GetInfo()
            {
                // Updated to match the test assertion string exactly
                return $"{Title} (Ebook, {FileSizeMb}MB)";
            }
        }

        public class TextBook : Book
        {
            private string _subject;
            public string Subject
            {
                get { return _subject; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        throw new ArgumentException("Subject cannot be empty.");
                    }
                    _subject = value;
                }
            }

            public override string GetInfo()
            {
                return $"{Title} - {Subject} TextBook";
            }
        }

        public class AudioBook : Book
        {
            public string Narrator { get; set; }
            public int Duration { get; set; }

            public override string GetInfo()
            {
                return $"{Title} - {Duration} minutes with {Narrator}";
            }
        }

        // --- FORM LOGIC ---
        private void ProcessBooks(Book[] books)
        {
            listBox1.Items.Clear();
            foreach (Book book in books)
            {
                listBox1.Items.Add(book.GetInfo());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Book[] books =
            {
                new Book { Title = "Clean Code", Author = "Robert C. Martin" },
                new Magazine { Title = "Tech Weekly", IssueNumber = 45 },
                new EBook { Title = "C# in Depth", Author = "Jon Skeet", FileSizeMb = 5.2 },
                new TextBook { Title = "Solving Integrals like a Pro", Subject = "Calculus" },
                new AudioBook { Title = "The Lone Penguin", Narrator = "David Attenborough", Duration = 120 }
            };

            ProcessBooks(books);
        }
    }
}