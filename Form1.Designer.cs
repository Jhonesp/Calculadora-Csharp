namespace Calculadora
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
            txtDisplay = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button4 = new Button();
            button8 = new Button();
            button7 = new Button();
            button5 = new Button();
            button9 = new Button();
            button11 = new Button();
            button12 = new Button();
            button13 = new Button();
            button15 = new Button();
            button16 = new Button();
            button3 = new Button();
            button6 = new Button();
            button10 = new Button();
            button14 = new Button();
            SuspendLayout();
            // 
            // txtDisplay
            // 
            txtDisplay.BackColor = SystemColors.GradientActiveCaption;
            txtDisplay.Font = new Font("Segoe UI", 18F);
            txtDisplay.Location = new Point(31, 55);
            txtDisplay.Name = "txtDisplay";
            txtDisplay.ReadOnly = true;
            txtDisplay.Size = new Size(347, 47);
            txtDisplay.TabIndex = 0;
            txtDisplay.TextAlign = HorizontalAlignment.Right;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 15F);
            button1.Location = new Point(32, 155);
            button1.Name = "button1";
            button1.Size = new Size(51, 45);
            button1.TabIndex = 2;
            button1.Text = "0";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 15F);
            button2.Location = new Point(131, 155);
            button2.Name = "button2";
            button2.Size = new Size(51, 45);
            button2.TabIndex = 3;
            button2.Text = "1";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI", 15F);
            button4.Location = new Point(234, 155);
            button4.Name = "button4";
            button4.Size = new Size(51, 45);
            button4.TabIndex = 5;
            button4.Text = "2";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button8
            // 
            button8.Font = new Font("Segoe UI", 15F);
            button8.Location = new Point(32, 233);
            button8.Name = "button8";
            button8.Size = new Size(51, 45);
            button8.TabIndex = 6;
            button8.Text = "3";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // button7
            // 
            button7.Font = new Font("Segoe UI", 15F);
            button7.Location = new Point(131, 233);
            button7.Name = "button7";
            button7.Size = new Size(51, 45);
            button7.TabIndex = 7;
            button7.Text = "4";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button5
            // 
            button5.Font = new Font("Segoe UI", 15F);
            button5.Location = new Point(234, 233);
            button5.Name = "button5";
            button5.Size = new Size(51, 45);
            button5.TabIndex = 9;
            button5.Text = "5";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button9
            // 
            button9.Font = new Font("Segoe UI", 15F);
            button9.Location = new Point(234, 321);
            button9.Name = "button9";
            button9.Size = new Size(51, 45);
            button9.TabIndex = 13;
            button9.Text = "8";
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click;
            // 
            // button11
            // 
            button11.Font = new Font("Segoe UI", 15F);
            button11.Location = new Point(131, 321);
            button11.Name = "button11";
            button11.Size = new Size(51, 45);
            button11.TabIndex = 11;
            button11.Text = "7";
            button11.UseVisualStyleBackColor = true;
            button11.Click += button11_Click;
            // 
            // button12
            // 
            button12.Font = new Font("Segoe UI", 15F);
            button12.Location = new Point(32, 321);
            button12.Name = "button12";
            button12.Size = new Size(51, 45);
            button12.TabIndex = 10;
            button12.Text = "6";
            button12.UseVisualStyleBackColor = true;
            button12.Click += button12_Click;
            // 
            // button13
            // 
            button13.Font = new Font("Segoe UI", 15F);
            button13.Location = new Point(234, 404);
            button13.Name = "button13";
            button13.Size = new Size(51, 45);
            button13.TabIndex = 17;
            button13.Text = "-";
            button13.UseVisualStyleBackColor = true;
            button13.Click += button13_Click;
            // 
            // button15
            // 
            button15.Font = new Font("Segoe UI", 15F);
            button15.Location = new Point(131, 404);
            button15.Name = "button15";
            button15.Size = new Size(51, 45);
            button15.TabIndex = 15;
            button15.Text = "C";
            button15.UseVisualStyleBackColor = true;
            button15.Click += button15_Click;
            // 
            // button16
            // 
            button16.Font = new Font("Segoe UI", 15F);
            button16.Location = new Point(32, 404);
            button16.Name = "button16";
            button16.Size = new Size(51, 45);
            button16.TabIndex = 14;
            button16.Text = "9";
            button16.UseVisualStyleBackColor = true;
            button16.Click += button16_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 15F);
            button3.Location = new Point(327, 404);
            button3.Name = "button3";
            button3.Size = new Size(51, 45);
            button3.TabIndex = 21;
            button3.Text = "=";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click_1;
            // 
            // button6
            // 
            button6.Font = new Font("Segoe UI", 15F);
            button6.Location = new Point(327, 321);
            button6.Name = "button6";
            button6.Size = new Size(51, 45);
            button6.TabIndex = 20;
            button6.Text = "+";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button10
            // 
            button10.Font = new Font("Segoe UI", 15F);
            button10.Location = new Point(327, 233);
            button10.Name = "button10";
            button10.Size = new Size(51, 45);
            button10.TabIndex = 19;
            button10.Text = "*";
            button10.UseVisualStyleBackColor = true;
            button10.Click += button10_Click;
            // 
            // button14
            // 
            button14.Font = new Font("Segoe UI", 15F);
            button14.Location = new Point(327, 155);
            button14.Name = "button14";
            button14.Size = new Size(51, 45);
            button14.TabIndex = 18;
            button14.Text = "/";
            button14.UseVisualStyleBackColor = true;
            button14.Click += button14_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(435, 500);
            Controls.Add(button3);
            Controls.Add(button6);
            Controls.Add(button10);
            Controls.Add(button14);
            Controls.Add(button13);
            Controls.Add(button15);
            Controls.Add(button16);
            Controls.Add(button9);
            Controls.Add(button11);
            Controls.Add(button12);
            Controls.Add(button5);
            Controls.Add(button7);
            Controls.Add(button8);
            Controls.Add(button4);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtDisplay);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtDisplay;
        private Button button1;
        private Button button2;
        private Button button4;
        private Button button8;
        private Button button7;
        private Button button5;
        private Button button9;
        private Button button11;
        private Button button12;
        private Button button13;
        private Button button15;
        private Button button16;
        private Button button3;
        private Button button6;
        private Button button10;
        private Button button14;
    }
}
