using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculatorr
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            SetupApp();
        }

        string[] units = { "Метры", "Сантиметры", "Километры", "Мили" };

        private void SetupApp()
        {
            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            cmbFrom.Items.AddRange(units);
            cmbTo.Items.AddRange(units);

            cmbFrom.SelectedIndex = 0;
            cmbTo.SelectedIndex = 2;

            txtInput.TextChanged -= ConvertLength;
            cmbFrom.SelectedIndexChanged -= ConvertLength;
            cmbTo.SelectedIndexChanged -= ConvertLength;

            txtInput.TextChanged += ConvertLength;
            cmbFrom.SelectedIndexChanged += ConvertLength;
            cmbTo.SelectedIndexChanged += ConvertLength;
        }

        private void ConvertLength(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtInput.Text))
            {
                txtOutput.Text = "";
                return;
            }

            if (double.TryParse(txtInput.Text, out double value))
            {
                double valueInMeters = 0;
                string fromUnit = cmbFrom.SelectedItem.ToString();

                switch (fromUnit)
                {
                    case "Метры":
                        valueInMeters = value;
                        break;
                    case "Сантиметры":
                        valueInMeters = value / 100.0;
                        break;
                    case "Километры":
                        valueInMeters = value * 1000.0;
                        break;
                    case "Мили":
                        valueInMeters = value * 1609.344;
                        break;
                }

                double result = 0;
                string toUnit = cmbTo.SelectedItem.ToString();

                switch (toUnit)
                {
                    case "Метры":
                        result = valueInMeters;
                        break;
                    case "Сантиметры":
                        result = valueInMeters * 100.0;
                        break;
                    case "Километры":
                        result = valueInMeters / 1000.0;
                        break;
                    case "Мили":
                        result = valueInMeters / 1609.344;
                        break;
                }

                txtOutput.Text = Math.Round(result, 6).ToString();
            }
            else
            {
                txtOutput.Text = "Ошибка";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtInput.Text = txtInput.Text + 1;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            txtInput.Text = txtInput.Text + 2;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtInput.Text = txtInput.Text + 3;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            txtInput.Text = txtInput.Text + 4;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            txtInput.Text = txtInput.Text + 5;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            txtInput.Text = txtInput.Text + 6;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            txtInput.Text = txtInput.Text + 7;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            txtInput.Text = txtInput.Text + 8;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }
       

        private void button10_Click(object sender, EventArgs e)
        {
            txtInput.Text = txtInput.Text + 0;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (!txtInput.Text.Contains(","))
            {
                txtInput.Text = txtInput.Text + ",";
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            txtInput.Clear();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

        
