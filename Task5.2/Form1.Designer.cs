namespace Task5._2
{
    partial class Form1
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
            listBoxResults = new MaterialSkin.Controls.MaterialListBox();
            btnSort = new MaterialSkin.Controls.MaterialButton();
            materialLabel1 = new MaterialSkin.Controls.MaterialLabel();
            SuspendLayout();
            // 
            // listBoxResults
            // 
            listBoxResults.BackColor = Color.White;
            listBoxResults.BorderColor = Color.LightGray;
            listBoxResults.Depth = 0;
            listBoxResults.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            listBoxResults.Location = new Point(250, 146);
            listBoxResults.MouseState = MaterialSkin.MouseState.HOVER;
            listBoxResults.Name = "listBoxResults";
            listBoxResults.SelectedIndex = -1;
            listBoxResults.SelectedItem = null;
            listBoxResults.Size = new Size(462, 283);
            listBoxResults.TabIndex = 2;
            // 
            // btnSort
            // 
            btnSort.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSort.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnSort.Depth = 0;
            btnSort.HighEmphasis = true;
            btnSort.Icon = null;
            btnSort.Location = new Point(110, 162);
            btnSort.Margin = new Padding(4, 6, 4, 6);
            btnSort.MouseState = MaterialSkin.MouseState.HOVER;
            btnSort.Name = "btnSort";
            btnSort.NoAccentTextColor = Color.Empty;
            btnSort.Size = new Size(64, 36);
            btnSort.TabIndex = 3;
            btnSort.Text = "Sort";
            btnSort.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnSort.UseAccentColor = false;
            btnSort.UseVisualStyleBackColor = true;
            btnSort.Click += btnSort_Click;
            // 
            // materialLabel1
            // 
            materialLabel1.AutoSize = true;
            materialLabel1.Depth = 0;
            materialLabel1.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel1.Location = new Point(315, 91);
            materialLabel1.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel1.Name = "materialLabel1";
            materialLabel1.Size = new Size(126, 19);
            materialLabel1.TabIndex = 4;
            materialLabel1.Text = "Descending Order";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(materialLabel1);
            Controls.Add(btnSort);
            Controls.Add(listBoxResults);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MaterialSkin.Controls.MaterialListBox listBoxResults;
        private MaterialSkin.Controls.MaterialButton btnSort;
        private MaterialSkin.Controls.MaterialLabel materialLabel1;
    }
}
