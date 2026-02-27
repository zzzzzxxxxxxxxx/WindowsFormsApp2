using System;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x, y, result;

            bool isXValid = double.TryParse(textBox1.Text, out x);
            bool isYValid = double.TryParse(textBox2.Text, out y);

            if (!isXValid)
            {
                MessageBox.Show("Ошибка! Введите число для x");
                return;
            }

            if (!isYValid)
            {
                MessageBox.Show("Ошибка! Введите число для y");
                return;
            }

            result = (10 * x + 15 * y) / 2;

            label5.Text = "= " + result.ToString();
        }
    }
}