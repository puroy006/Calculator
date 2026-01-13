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
    public partial class Calculator : Form
    {
        double result = 0;
        double input1, input2;
        string operationType = "";
        bool answerState = false;
        bool zeroState = false;

        public Calculator()
        {
            InitializeComponent();
        }

        private void textLcd_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnPercentage_Click(object sender, EventArgs e)
        {


        }


        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (textLcd.Text.Length > 0)
            {
                textLcd.Text = textLcd.Text.Remove(textLcd.Text.Length - 1); 


            }

            else
            {
                MessageBox.Show("Please Input Number");
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            textLcd.Text = " ";
            textLcd2.Text = " ";
            zeroState = true;

        }

        private void btnNum1_Click_1(object sender, EventArgs e)
        {
            if (answerState == true)
            {
                textLcd2.Text = " ";
                answerState = false;
                textLcd2.Text += "1";
            } 
            else
            {
                textLcd2.Text += "1";
            }
                
        }

        private void btnNum2_Click(object sender, EventArgs e)
        {
            if (answerState == true)
            {
                textLcd2.Text = " ";
                answerState = false;
                textLcd2.Text += "2";
            }

            else
            {
                textLcd2.Text += "2";
            }

        }

        private void btnNum3_Click(object sender, EventArgs e)
        {

            if (answerState == true)
            {
                textLcd2.Text = " ";
                answerState = false;
                textLcd2.Text += "3";
            }
            else
            {
                textLcd2.Text += "3";
            }
        }

        private void btnNum4_Click(object sender, EventArgs e)
        {

            if(answerState == true )
            {
                textLcd2.Text = " ";
                answerState = false;
                textLcd2.Text += "4";
            }
            else
            {
                textLcd2.Text += "4";
            }
        }

        private void btnNum5_Click(object sender, EventArgs e)
        {

            if (answerState == true)
            {
                textLcd2.Text = " ";
                answerState = false;
                textLcd2.Text += "5";
            }
            else
            {
                textLcd2.Text += "5";
            }
        }

        private void btnNum6_Click(object sender, EventArgs e)
        {

            if (answerState == true)
            {
                textLcd2.Text = " ";
                answerState = false;
                textLcd2.Text += "6";
            }
            else
            {
                textLcd2.Text += "6";
            }
        }

        private void btnNum7_Click(object sender, EventArgs e)
        {

            if (answerState == true)
            {
                textLcd2.Text = " ";
                answerState = false;
                textLcd2.Text += "7";
            }
            else
            {
                textLcd2.Text += "7";
            }
        }

        private void btnNum8_Click(object sender, EventArgs e)
        {

            if (answerState == true)
            {
                textLcd2.Text = " ";
                answerState = false;
                textLcd2.Text += "8";
            }
            else
            {
                textLcd2.Text += "8";
            }
        }

        private void btnNum9_Click(object sender, EventArgs e)
        {

            if (answerState == true)
            {
                textLcd2.Text = " ";
                answerState = false;
                textLcd2.Text += "9";
            }
            else
            {
                textLcd2.Text += "9";
            }
        }

        private void btnNum0_Click(object sender, EventArgs e)
        {

            if (answerState == true)
            {
                if (textLcd2.Text != "0" && zeroState == false)
                {
                    textLcd2.Text += " ";
                    answerState = false;
                    textLcd2.Text += "0";
                }


            }
            else
            {
                if (textLcd2.Text != "0")
                {
                    textLcd2.Text += "0";
                    answerState = false;
                }
                
            }

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            input1 = double.Parse(textLcd2.Text);
            operationType = "+";
            textLcd.Text = input1.ToString();
            textLcd.Text += " + ";
            textLcd2.Text = " ";
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            
            input1 = double.Parse(textLcd2.Text);
            operationType = "-";
            textLcd.Text = input1.ToString();
            textLcd.Text += " - ";
            textLcd2.Text = " ";
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            
            input1 = double.Parse(textLcd2.Text);
            operationType = "x";
            textLcd.Text = input1.ToString();
            textLcd.Text += " x ";
            textLcd2.Text = " ";
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            
            input1 = double.Parse(textLcd2.Text);
            operationType = "÷";
            textLcd.Text = input1.ToString();
            textLcd.Text += " ÷ ";
            textLcd2.Text = " ";
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
           
            input2 = double.Parse(textLcd2.Text);
            operation(operationType);
            textLcd2.Text = result.ToString();
            //textLcd.Text += input2;
            //textLcd.Text += " = ";
            textLcd.Text = result.ToString();
            answerState = true;
            zeroState = true;


        }

        private void btnDecimal_Click(object sender, EventArgs e)
        {
            if (answerState == true)
            {
                textLcd2.Text = " ";
                answerState = false;
                textLcd2.Text += ".";
            }
            else
            {
                textLcd2.Text += ".";
            }
        }

        private void btnSign_Click(object sender, EventArgs e)
        {
            textLcd2.Text = (double.Parse(textLcd2.Text) * -1).ToString();

            
        }

        private void operation(string opr)
        {
            opr = operationType;

            switch (opr)
            {
                case "+":
                    result = input1 + input2;
                    break;
                case "-":
                    result = input1 - input2;
                    break;
                case "x":
                    result = input1 * input2;
                    break;
                case "÷":
                    result = input1 / input2;
                    break;
                default:
                    
                    break;

                // KUPAL KABA HAHAHAHAHAHHA GAGO
                // TARANTADO
            }
        }
    }
}

