using System;
using System.Windows.Forms;
namespace WinFormsApp2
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
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            textBox3 = new TextBox();
            age = new TextBox();
            homeaddress = new TextBox();
            fullname = new TextBox();
            Box1 = new ListBox();
            panel1 = new Panel();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            textBox1 = new TextBox();
            Female = new CheckBox();
            Male = new CheckBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(129, 382);
            button1.Name = "button1";
            button1.Size = new Size(61, 23);
            button1.TabIndex = 0;
            button1.Text = "Update";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(71, 382);
            button2.Name = "button2";
            button2.Size = new Size(52, 23);
            button2.TabIndex = 2;
            button2.Text = "Delete";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(13, 382);
            button3.Name = "button3";
            button3.Size = new Size(52, 23);
            button3.TabIndex = 3;
            button3.Text = "ADD";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(13, 270);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "Contact Number";
            textBox3.Size = new Size(177, 23);
            textBox3.TabIndex = 6;
            // 
            // age
            // 
            age.Location = new Point(13, 212);
            age.Name = "age";
            age.PlaceholderText = "Age";
            age.Size = new Size(52, 23);
            age.TabIndex = 7;
            // 
            // homeaddress
            // 
            homeaddress.Location = new Point(13, 241);
            homeaddress.Name = "homeaddress";
            homeaddress.PlaceholderText = "Home Address";
            homeaddress.Size = new Size(177, 23);
            homeaddress.TabIndex = 8;
            // 
            // fullname
            // 
            fullname.Location = new Point(13, 183);
            fullname.Name = "fullname";
            fullname.PlaceholderText = "Full Name";
            fullname.Size = new Size(177, 23);
            fullname.TabIndex = 9;
            fullname.Tag = "";
            // 
            // Box1
            // 
            Box1.FormattingEnabled = true;
            Box1.ItemHeight = 15;
            Box1.Location = new Point(212, 1);
            Box1.Name = "Box1";
            Box1.Size = new Size(527, 214);
            Box1.TabIndex = 10;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(Female);
            panel1.Controls.Add(Male);
            panel1.Controls.Add(fullname);
            panel1.Controls.Add(age);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(textBox3);
            panel1.Controls.Add(homeaddress);
            panel1.Location = new Point(-1, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(216, 522);
            panel1.TabIndex = 11;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ControlDark;
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(3, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(213, 141);
            panel2.TabIndex = 17;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.ControlLight;
            pictureBox1.Image = Properties.Resources.Gemini_Generated_Image_c4f61ic4f61ic4f6;
            pictureBox1.Location = new Point(-3, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(216, 141);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(13, 299);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Reason";
            textBox1.Size = new Size(177, 77);
            textBox1.TabIndex = 15;
            // 
            // Female
            // 
            Female.AutoSize = true;
            Female.Location = new Point(129, 212);
            Female.Name = "Female";
            Female.Size = new Size(64, 19);
            Female.TabIndex = 14;
            Female.Text = "Female";
            Female.UseVisualStyleBackColor = true;
            // 
            // Male
            // 
            Male.AutoSize = true;
            Male.Location = new Point(71, 212);
            Male.Name = "Male";
            Male.Size = new Size(52, 19);
            Male.TabIndex = 13;
            Male.Text = "Male";
            Male.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(739, 523);
            Controls.Add(panel1);
            Controls.Add(Box1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox age;
        private TextBox homeaddress;
        private TextBox fullname;
        private ListBox Box1;
        private Panel panel1;
        private CheckBox Female;
        private CheckBox Male;
        private TextBox textBox1;
        private Panel panel2;
        private PictureBox pictureBox1;
    }
}
