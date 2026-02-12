using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Instant_Math_Analyzer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            double num1, num2, num3, num4, num5;

            double.TryParse(textBox1.Text, out num1);
            double.TryParse(textBox2.Text, out num2);
            double.TryParse(textBox2.Text, out num3);
            double.TryParse(textBox2.Text, out num4);
            double.TryParse(textBox2.Text, out num5);

            double max = Math.Max(Math.Max(Math.Max(Math.Max(num1,num2), num3), num4), num5);
            double min = Math.Min(Math.Min(Math.Min(Math.Min(num1,num2), num3), num4), num5);

            double absoluteValue1 = Math.Abs(num1);
            double absoluteValue2 = Math.Abs(num2);
            double absoluteValue3 = Math.Abs(num3);
            double absoluteValue4 = Math.Abs(num4);
            double absoluteValue5 = Math.Abs(num5);


            double squareRoot1 = Math.Round(Math.Sqrt(num1), 2);
            double squareRoot2 = Math.Round(Math.Sqrt(num2), 2);
            double squareRoot3 = Math.Round(Math.Sqrt(num3), 2);
            double squareRoot4 = Math.Round(Math.Sqrt(num4), 2);
            double squareRoot5 = Math.Round(Math.Sqrt(num5), 2);


            double floorValue1 = Math.Floor(num1);
            double floorValue2 = Math.Floor(num2);
            double floorValue3 = Math.Floor(num3);
            double floorValue4 = Math.Floor(num4);
            double floorValue5 = Math.Floor(num5);


            label7.Text =
                $"Absolute Value:  {absoluteValue1} , {absoluteValue2}, {absoluteValue3}, {absoluteValue4}, {absoluteValue5}" +
                $"\nSquare Root: {squareRoot1}, {squareRoot2}, {squareRoot3}, {squareRoot4}, {squareRoot5}" +
                $"\nFloor Value: {floorValue1}, {floorValue2}, {floorValue3}, {floorValue4}, {floorValue5}" +
                $"\nMaximum Value: {max}" +
                $"\nMinimum Value: {min}" ;

        }

        private void label6_Click(object sender, EventArgs e)
        {
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox1.Focus();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            label7.Text = "Absolute Values:\nSquare Root:\nFloor Value:\nMaximum Value:\nMinimum Value:";
        }

        private void label6_Click_1(object sender, EventArgs e)
        {

        }
    }
}
