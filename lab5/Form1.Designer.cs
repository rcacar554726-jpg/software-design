namespace lab5
{
    partial class BookStore
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBoxBooks = new ListBox();
            txtBookId = new TextBox();
            btnUpdateBook = new Button();
            txtBookTitle = new TextBox();
            txtAuthorName = new TextBox();
            btnAddBook = new Button();
            btnShowBooks = new Button();
            btnDeleteBook = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // listBoxBooks
            // 
            listBoxBooks.FormattingEnabled = true;
            listBoxBooks.ItemHeight = 15;
            listBoxBooks.Location = new Point(23, 28);
            listBoxBooks.Margin = new Padding(3, 2, 3, 2);
            listBoxBooks.Name = "listBoxBooks";
            listBoxBooks.Size = new Size(355, 274);
            listBoxBooks.TabIndex = 0;
            // 
            // txtBookId
            // 
            txtBookId.Location = new Point(433, 79);
            txtBookId.Margin = new Padding(3, 2, 3, 2);
            txtBookId.Name = "txtBookId";
            txtBookId.PlaceholderText = "Book ID";
            txtBookId.Size = new Size(229, 23);
            txtBookId.TabIndex = 1;
            // 
            // btnUpdateBook
            // 
            btnUpdateBook.BackColor = Color.Green;
            btnUpdateBook.Location = new Point(564, 230);
            btnUpdateBook.Margin = new Padding(3, 2, 3, 2);
            btnUpdateBook.Name = "btnUpdateBook";
            btnUpdateBook.Size = new Size(105, 23);
            btnUpdateBook.TabIndex = 2;
            btnUpdateBook.Text = "Update";
            btnUpdateBook.UseVisualStyleBackColor = false;
            btnUpdateBook.Click += btnUpdateBook_Click;
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(433, 115);
            txtBookTitle.Margin = new Padding(3, 2, 3, 2);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.PlaceholderText = "Book Title";
            txtBookTitle.Size = new Size(229, 23);
            txtBookTitle.TabIndex = 3;
            // 
            // txtAuthorName
            // 
            txtAuthorName.Location = new Point(433, 153);
            txtAuthorName.Margin = new Padding(3, 2, 3, 2);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.PlaceholderText = "Author Name";
            txtAuthorName.Size = new Size(229, 23);
            txtAuthorName.TabIndex = 4;
            // 
            // btnAddBook
            // 
            btnAddBook.BackColor = Color.AliceBlue;
            btnAddBook.BackgroundImageLayout = ImageLayout.Zoom;
            btnAddBook.ImageAlign = ContentAlignment.MiddleLeft;
            btnAddBook.Location = new Point(433, 230);
            btnAddBook.Margin = new Padding(3, 2, 3, 2);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(105, 23);
            btnAddBook.TabIndex = 5;
            btnAddBook.Text = "Add Book";
            btnAddBook.UseVisualStyleBackColor = false;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // btnShowBooks
            // 
            btnShowBooks.BackColor = Color.AliceBlue;
            btnShowBooks.Location = new Point(433, 269);
            btnShowBooks.Margin = new Padding(3, 2, 3, 2);
            btnShowBooks.Name = "btnShowBooks";
            btnShowBooks.Size = new Size(105, 23);
            btnShowBooks.TabIndex = 6;
            btnShowBooks.Text = "Show Books";
            btnShowBooks.UseVisualStyleBackColor = false;
            btnShowBooks.Click += btnShowBooks_Click;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.BackColor = Color.Firebrick;
            btnDeleteBook.Location = new Point(564, 269);
            btnDeleteBook.Margin = new Padding(3, 2, 3, 2);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(105, 23);
            btnDeleteBook.TabIndex = 7;
            btnDeleteBook.Text = "Delete";
            btnDeleteBook.UseVisualStyleBackColor = false;
            btnDeleteBook.Click += btnDeleteBook_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(433, 40);
            label1.Name = "label1";
            label1.Size = new Size(101, 21);
            label1.TabIndex = 8;
            label1.Text = "Information:";
            // 
            // BookStore
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(700, 338);
            Controls.Add(label1);
            Controls.Add(btnDeleteBook);
            Controls.Add(btnShowBooks);
            Controls.Add(btnAddBook);
            Controls.Add(txtAuthorName);
            Controls.Add(txtBookTitle);
            Controls.Add(btnUpdateBook);
            Controls.Add(txtBookId);
            Controls.Add(listBoxBooks);
            Margin = new Padding(3, 2, 3, 2);
            Name = "BookStore";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Book Store";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxBooks;
        private TextBox txtBookId;
        private Button btnUpdateBook;
        private TextBox txtBookTitle;
        private TextBox txtAuthorName;
        private Button btnAddBook;
        private Button btnShowBooks;
        private Button btnDeleteBook;
        private Label label1;
    }
}