using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        double num1 = 0;
        double num2 = 0;
        char operation;
        bool isOperatorClicked = false;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btn0.Click += NumberButton_Click;
            btn1.Click += NumberButton_Click;
            btn2.Click += NumberButton_Click;
            btn3.Click += NumberButton_Click;
            btn4.Click += NumberButton_Click;
            btn5.Click += NumberButton_Click;
            btn6.Click += NumberButton_Click;
            btn7.Click += NumberButton_Click;
            btn8.Click += NumberButton_Click;
            btn9.Click += NumberButton_Click;

            
            btnAdd.Click += OperatorButton_Click;
            btnSubstraction.Click += OperatorButton_Click;
            btnMultiplication.Click += OperatorButton_Click;
            btnDivision.Click += OperatorButton_Click;
        }

        private void NumberButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (isOperatorClicked)
            {
                txtDisplay.Clear();
                isOperatorClicked = false;
            }

            txtDisplay.Text += btn.Text;
        }

        private void OperatorButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (txtDisplay.Text == "") return;

            num1 = Convert.ToDouble(txtDisplay.Text);
            operation = btn.Tag.ToString()[0];
            isOperatorClicked = true;
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "") return;

            num2 = Convert.ToDouble(txtDisplay.Text);

            switch (operation)
            {
                case '+':
                    txtDisplay.Text = (num1 + num2).ToString();
                    break;

                case '-':
                    txtDisplay.Text = (num1 - num2).ToString();
                    break;

                case 'X':
                    txtDisplay.Text = (num1 * num2).ToString();
                    break;

                case '/':
                    if (num2 != 0)
                        txtDisplay.Text = (num1 / num2).ToString();
                    else
                        txtDisplay.Text = "Error";
                    break;
            }
        }

        private void btnAC_Click(object sender, EventArgs e)
        {
            txtDisplay.Clear();
            num1 = 0;
            num2 = 0;
            operation = '\0';
            isOperatorClicked = false;
        }

        private void btnDEL_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text.Length > 0)
            {
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
            }
        }

        private void btnPoint_Click(object sender, EventArgs e)
        {
            if (!txtDisplay.Text.Contains("."))
                txtDisplay.Text += ".";
        }
       
        private void btnPercentage_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text != "")
            {
                double value = Convert.ToDouble(txtDisplay.Text);
                txtDisplay.Text = (value / 100).ToString();
            }
        }

       
    }
}
