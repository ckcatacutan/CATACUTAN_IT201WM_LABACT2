using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CATACUTAN_IT201WM_LABACT2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            double num1 = double.Parse(textBox1.Text);
            double num2 = double.Parse(textBox2.Text);
            double num3 = double.Parse(textBox3.Text);
            double num4 = double.Parse(textBox4.Text);
            double num5 = double.Parse(textBox5.Text);

            double abs1 = Math.Abs(num1);
            double abs2 = Math.Abs(num2);
            double abs3 = Math.Abs(num3);
            double abs4 = Math.Abs(num4);
            double abs5 = Math.Abs(num5);

            double sqrt1 = Math.Sqrt(num1);
            double sqrt2 = Math.Sqrt(num2);
            double sqrt3 = Math.Sqrt(num3);
            double sqrt4 = Math.Sqrt(num4);
            double sqrt5 = Math.Sqrt(num5);

            double floor1 = Math.Floor(num1);
            double floor2 = Math.Floor(num2);
            double floor3 = Math.Floor(num3);
            double floor4 = Math.Floor(num4);
            double floor5 = Math.Floor(num5);

            double max = Math.Max(Math.Max(Math.Max(num1, num2), Math.Max(num3, num4)), num5);
            double min = Math.Max(Math.Max(Math.Max(num1, num2), Math.Max(num3, num4)), num5);

            labelResult.Text = 
            "Absolute Values: " + abs1 + ", " + abs2 + ", " + abs3 + ", " + abs4 + ", " + abs5 +
            "\nSquare Roots: " + Math.Round(sqrt1, 2) + ", " + Math.Round(sqrt2, 2) + ", " + Math.Round(sqrt3, 2) + ", " + Math.Round(sqrt4, 2) + ", " + Math.Round(sqrt5, 2) +
            "\nFloor Values" + floor1 + ", " + floor2 + ", " + floor3 + ", " + floor4 + ", " + floor5 +
            "\nMaxmimum Value" + max +
            "\nMinimum Value" + min;

        }

        private void labelResult_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
