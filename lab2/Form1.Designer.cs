namespace lab2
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
            txtInput = new TextBox();
            lblResult = new TextBox();
            btnFactorialCalculate = new Button();
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            lblSumResult = new TextBox();
            txtArrayInput = new TextBox();
            label3 = new Label();
            button2 = new Button();
            lblResultPower = new TextBox();
            txtBaseNum = new TextBox();
            label4 = new Label();
            button3 = new Button();
            lblResultFibo = new TextBox();
            txtInputFibo = new TextBox();
            txtExponentNum = new TextBox();
            SuspendLayout();
            // 
            // txtInput
            // 
            txtInput.Location = new Point(37, 54);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(163, 23);
            txtInput.TabIndex = 1;
            txtInput.Text = "Input Here";
            // 
            // lblResult
            // 
            lblResult.Location = new Point(37, 99);
            lblResult.Name = "lblResult";
            lblResult.ReadOnly = true;
            lblResult.Size = new Size(163, 23);
            lblResult.TabIndex = 2;
            // 
            // btnFactorialCalculate
            // 
            btnFactorialCalculate.Location = new Point(78, 151);
            btnFactorialCalculate.Name = "btnFactorialCalculate";
            btnFactorialCalculate.Size = new Size(75, 23);
            btnFactorialCalculate.TabIndex = 3;
            btnFactorialCalculate.Text = "Calculate";
            btnFactorialCalculate.UseVisualStyleBackColor = true;
            btnFactorialCalculate.Click += btnCalculateFactorial_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 22);
            label1.Name = "label1";
            label1.Size = new Size(112, 15);
            label1.TabIndex = 4;
            label1.Text = "Factorial Calculator:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(253, 22);
            label2.Name = "label2";
            label2.Size = new Size(91, 15);
            label2.TabIndex = 8;
            label2.Text = "Sum Calculator:";
            // 
            // button1
            // 
            button1.Location = new Point(294, 151);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 7;
            button1.Text = "Calculate";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnCalculateSum_Click;
            // 
            // lblSumResult
            // 
            lblSumResult.Location = new Point(253, 99);
            lblSumResult.Name = "lblSumResult";
            lblSumResult.ReadOnly = true;
            lblSumResult.Size = new Size(163, 23);
            lblSumResult.TabIndex = 6;
            // 
            // txtArrayInput
            // 
            txtArrayInput.Location = new Point(253, 54);
            txtArrayInput.Name = "txtArrayInput";
            txtArrayInput.Size = new Size(163, 23);
            txtArrayInput.TabIndex = 5;
            txtArrayInput.Text = "Input Here";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(253, 229);
            label3.Name = "label3";
            label3.Size = new Size(100, 15);
            label3.TabIndex = 16;
            label3.Text = "Power Calculator:";
            // 
            // button2
            // 
            button2.Location = new Point(294, 358);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 15;
            button2.Text = "Calculate";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnCalculatePower_Click;
            // 
            // lblResultPower
            // 
            lblResultPower.Location = new Point(253, 306);
            lblResultPower.Name = "lblResultPower";
            lblResultPower.ReadOnly = true;
            lblResultPower.Size = new Size(163, 23);
            lblResultPower.TabIndex = 14;
            // 
            // txtBaseNum
            // 
            txtBaseNum.Location = new Point(253, 261);
            txtBaseNum.Name = "txtBaseNum";
            txtBaseNum.Size = new Size(100, 23);
            txtBaseNum.TabIndex = 13;
            txtBaseNum.Text = "Input Base Here";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(37, 229);
            label4.Name = "label4";
            label4.Size = new Size(125, 15);
            label4.TabIndex = 12;
            label4.Text = "Fibbonacci Calculator:";
            // 
            // button3
            // 
            button3.Location = new Point(78, 358);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 11;
            button3.Text = "Calculate";
            button3.UseVisualStyleBackColor = true;
            button3.Click += btnCalculateFibonacci;
            // 
            // lblResultFibo
            // 
            lblResultFibo.Location = new Point(37, 306);
            lblResultFibo.Name = "lblResultFibo";
            lblResultFibo.ReadOnly = true;
            lblResultFibo.Size = new Size(163, 23);
            lblResultFibo.TabIndex = 10;
            // 
            // txtInputFibo
            // 
            txtInputFibo.Location = new Point(37, 261);
            txtInputFibo.Name = "txtInputFibo";
            txtInputFibo.Size = new Size(163, 23);
            txtInputFibo.TabIndex = 9;
            txtInputFibo.Text = "Input Here";
            // 
            // txtExponentNum
            // 
            txtExponentNum.Location = new Point(389, 261);
            txtExponentNum.Name = "txtExponentNum";
            txtExponentNum.Size = new Size(105, 23);
            txtExponentNum.TabIndex = 17;
            txtExponentNum.Text = "Input Power Here";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtExponentNum);
            Controls.Add(label3);
            Controls.Add(button2);
            Controls.Add(lblResultPower);
            Controls.Add(txtBaseNum);
            Controls.Add(label4);
            Controls.Add(button3);
            Controls.Add(lblResultFibo);
            Controls.Add(txtInputFibo);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(lblSumResult);
            Controls.Add(txtArrayInput);
            Controls.Add(label1);
            Controls.Add(btnFactorialCalculate);
            Controls.Add(lblResult);
            Controls.Add(txtInput);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtInput;
        private TextBox lblResult;
        private Button btnFactorialCalculate;
        private Label label1;
        private Label label2;
        private Button button1;
        private TextBox lblSumResult;
        private TextBox txtArrayInput;
        private Label label3;
        private Button button2;
        private TextBox lblResultPower;
        private TextBox txtBaseNum;
        private Label label4;
        private Button button3;
        private TextBox lblResultFibo;
        private TextBox txtInputFibo;
        private TextBox txtExponentNum;
    }
}
