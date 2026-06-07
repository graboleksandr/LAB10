using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LAB10
{
    public partial class Form1 : Form
    {
        private bool createButton = true;

        public Form1()
        {
            InitializeComponent();

            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseClick);
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (createButton)
                {
                    Button newBtn = new Button();
                    newBtn.Size = new Size(90, 30);
                    newBtn.Location = e.Location;
                    newBtn.Text = "Кнопка";

                    this.Controls.Add(newBtn);
                }
                else
                {
                    Label newLbl = new Label();
                    newLbl.Size = new Size(90, 20);
                    newLbl.Location = e.Location;
                    newLbl.Text = "Мітка (Label)";

                    this.Controls.Add(newLbl);
                }

                createButton = !createButton;
            }

            else if (e.Button == MouseButtons.Right)
            {
                List<Control> buttonsToRemove = new List<Control>();

                foreach (Control c in this.Controls)
                {
                    if (c is Button)
                    {
                        buttonsToRemove.Add(c);
                    }
                }

                foreach (Control btn in buttonsToRemove)
                {
                    this.Controls.Add(btn);
                    this.Controls.Remove(btn);
                    btn.Dispose(); 
                }
            }
        }
    }
}