using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Whack_a_Mole
{
    public partial class Form2 : Form
    {
        private int seconds = 0;
        private Timer timer;
        int conter = 0;
        int Record = 0;
        int test = 0;
        public Form2()
        {
            InitializeComponent();
            timer1 = new Timer();
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            label4.Text="Time : zero seconds ";
           
        }
        Random random = new Random();
        int r = 0;
        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox8_Click(object sender, EventArgs e)
        {
            conter++;
            guna2TextBox1.Text = conter.ToString();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (conter > Record) {
                Record = conter;
                guna2TextBox2.Text = Record.ToString();
            }
            seconds++;
            label4.Text=$"Time : {seconds} seconds ";
            if (seconds % 2 == 0)
            {
                test ++;
                guna2PictureBox2.Visible = false;
                guna2PictureBox3.Visible = false;
                guna2PictureBox4.Visible = false;
                guna2PictureBox5.Visible = false;
                guna2PictureBox6.Visible = false;
                guna2PictureBox7.Visible = false;
                guna2PictureBox8.Visible = false;
                guna2PictureBox9.Visible = false;
                guna2PictureBox10.Visible = false;

                r = random.Next(1, 10);
                replace();
            }
            if (guna2RatingStar7.Value == 0) 
            {
                guna2RatingStar7.Value = 5;
                MessageBox.Show("GG \n try again :( ..");
                conter = 0;
                seconds = 0;
                timer1.Stop();
                guna2TextBox1.Text=conter.ToString();


            }
            if (conter < test)
            {
                guna2RatingStar7.Value = guna2RatingStar7.Value - 1;
                 test=conter;
            }

            }
        private void replace ()
        {
            switch (r)
            {
                case 1:
                    guna2PictureBox2.Visible = true; break;
                case 2:
                    guna2PictureBox3.Visible = true; break;
                case 3:
                    guna2PictureBox4.Visible = true; break;
                case 4:
                    guna2PictureBox5.Visible = true; break;
                case 5:
                    guna2PictureBox6.Visible = true; break;
                case 6:
                    guna2PictureBox7.Visible = true; break;
                case 7:
                    guna2PictureBox8.Visible = true; break;
                case 8:
                    guna2PictureBox9.Visible = true; break;
                case 9:
                    guna2PictureBox10.Visible = true; break;
            }
            }
        private void guna2CircleButton2_Click(object sender, EventArgs e)
        {
            guna2Panel2.Visible = true;
            timer1.Start();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {
            conter++;
            guna2TextBox1.Text = conter.ToString();
        }

        private void guna2PictureBox3_Click(object sender, EventArgs e)
        {
            conter++;
            guna2TextBox1.Text = conter.ToString();
        }

        private void guna2RatingStar7_ValueChanged(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox4_Click(object sender, EventArgs e)
        {
            conter++;
            guna2TextBox1.Text = conter.ToString();
        }

        private void guna2PictureBox5_Click(object sender, EventArgs e)
        {
            conter++;
            guna2TextBox1.Text = conter.ToString();
        }

        private void guna2PictureBox9_Click(object sender, EventArgs e)
        {
            conter++;
            guna2TextBox1.Text = conter.ToString();
        }

        private void guna2PictureBox10_Click(object sender, EventArgs e)
        {
           conter++;
           guna2TextBox1.Text = conter.ToString();
        }

        private void guna2PictureBox6_Click(object sender, EventArgs e)
        {
            conter++;
            guna2TextBox1.Text = conter.ToString();
        }

        private void guna2PictureBox7_Click(object sender, EventArgs e)
        {
            conter++;
            guna2TextBox1.Text = conter.ToString();
        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {
            guna2RatingStar7.Value = guna2RatingStar7.Value - 1;
        }

        private void guna2CirclePictureBox6_Click(object sender, EventArgs e)
        {
            guna2RatingStar7.Value = guna2RatingStar7.Value - 1;

        }

        private void guna2CirclePictureBox9_Click(object sender, EventArgs e)
        {
            guna2RatingStar7.Value = guna2RatingStar7.Value - 1;
        }

        private void guna2CirclePictureBox2_Click(object sender, EventArgs e)
        {
            guna2RatingStar7.Value = guna2RatingStar7.Value - 1;
        }

        private void guna2CirclePictureBox5_Click(object sender, EventArgs e)
        {
            guna2RatingStar7.Value = guna2RatingStar7.Value - 1;
        }

        private void guna2CirclePictureBox8_Click(object sender, EventArgs e)
        {
            guna2RatingStar7.Value = guna2RatingStar7.Value - 1;
        }

        private void guna2CirclePictureBox3_Click(object sender, EventArgs e)
        {
            guna2RatingStar7.Value = guna2RatingStar7.Value - 1;
        }

        private void guna2CirclePictureBox4_Click(object sender, EventArgs e)
        {
            guna2RatingStar7.Value = guna2RatingStar7.Value - 1;
        }

        private void guna2CirclePictureBox7_Click(object sender, EventArgs e)
        {
            guna2RatingStar7.Value = guna2RatingStar7.Value - 1;
        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
