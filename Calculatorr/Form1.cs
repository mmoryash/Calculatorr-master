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

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        float num, ans;
        int count;
        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                num = float.Parse(textBox1.Text);
                textBox1.Clear();
                textBox1.Focus();
                count = 3;                        
                label1.Text = num.ToString() + "*";
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button18_Click(object sender, EventArgs e)
        {
            Form2 newForm = new Form2();
            newForm.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 1;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 2;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 3;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 4;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 5;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 6;
        }

        private void button16_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 7;
        }

        private void button15_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 8;
        }

        private void button14_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 9;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 0;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox1.Text = textBox1.Text + 0;

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void plusbutton_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                num = float.Parse(textBox1.Text); 
                textBox1.Clear();                 
                textBox1.Focus();                
                count = 1;                        
                label1.Text = num.ToString() + "+";
            }
        }

        private void minusbutton_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                num = float.Parse(textBox1.Text);
                textBox1.Clear();
                textBox1.Focus();
                count = 2;                       
                label1.Text = num.ToString() + "-";
            }
        }

        private void razdelitbutton_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                num = float.Parse(textBox1.Text);
                textBox1.Clear();
                textBox1.Focus();
                count = 4;                        
                label1.Text = num.ToString() + "/";
            }
        }

        private void ravnobutton_Click(object sender, EventArgs e)
        {
            compute();       
            label1.Text = ""; 
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 newForm = new Form3();
            newForm.Show();
        }

        public void compute()
        {
            
            if (textBox1.Text == "") return;

            switch (count)
            {
                case 1: 
                    ans = num + float.Parse(textBox1.Text);
                    textBox1.Text = ans.ToString();
                    break;
                case 2: 
                    ans = num - float.Parse(textBox1.Text);
                    textBox1.Text = ans.ToString();
                    break;
                case 3: 
                    ans = num * float.Parse(textBox1.Text);
                    textBox1.Text = ans.ToString();
                    break;
                case 4: 
                    float divisor = float.Parse(textBox1.Text);
                    if (divisor == 0)
                    {
                        textBox1.Text = "Ошибка"; 
                    }
                    else
                    {
                        ans = num / divisor;
                        textBox1.Text = ans.ToString();
                    }
                    break;
                default:
                    break;
            }
        }
    }

}
