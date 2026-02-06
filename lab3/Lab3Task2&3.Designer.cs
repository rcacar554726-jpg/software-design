using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace lab3
{
    partial class Lab3Task2_3

    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBoxShow = new ListBox();
            buttonShow = new Button();
            SuspendLayout();
            // 
            // listBoxShow
            // 
            listBoxShow.FormattingEnabled = true;
            listBoxShow.ItemHeight = 15;
            listBoxShow.Location = new Point(31, 34);
            listBoxShow.Name = "listBoxShow";
            listBoxShow.Size = new Size(720, 244);
            listBoxShow.TabIndex = 0;
            // 
            // buttonShow
            // 
            buttonShow.Location = new Point(31, 312);
            buttonShow.Name = "buttonShow";
            buttonShow.Size = new Size(129, 23);
            buttonShow.TabIndex = 1;
            buttonShow.Text = "Show Items";
            buttonShow.UseVisualStyleBackColor = true;
            buttonShow.Click += button1_Click;
            // 
            // Lab3Task2_3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonShow);
            Controls.Add(listBoxShow);
            Name = "Lab3Task2_3";
            Text = "Task2";
            ResumeLayout(false);
        }

        #endregion

        private ListBox listBoxShow;
        private Button buttonShow;
    }
}