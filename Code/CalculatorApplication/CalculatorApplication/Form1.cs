using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculatorApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        static dynamic total = 0;
        public bool CheckValidation()
        {
            try
            {
                dynamic num1 = txt1.Text;
                dynamic num2 = txt2.Text;

                if (num1 != "" && num2 != "")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                lblErrMsg.Text = "Please enter only numeric value";
                return false;
            }
        }

        private void Add_Click(object sender, EventArgs e)
        {
            try
            {
                bool result = false;
                result = CheckValidation();
                if (result == true)
                {
                    double num1 = Convert.ToDouble(txt1.Text);
                    double num2 = Convert.ToDouble(txt2.Text);
                    total = CalculatorLibrary.Calculator.Addition(num1, num2);
                    lblResult.Text = total.ToString();
                }
                else
                {
                    lblErrMsg.Text = "Values cannot be blank";
                }
            }
            catch (Exception ex)
            {
                lblErrMsg.Text = "Please enter only numeric value";
            }
        }

        private void Sub_Click(object sender, EventArgs e)
        {
            try
            {
                bool result = false;
                result = CheckValidation();
                if (result == true)
                {
                    double num1 = Convert.ToDouble(txt1.Text);
                    double num2 = Convert.ToDouble(txt2.Text);
                    total = CalculatorLibrary.Calculator.Subtraction(num1, num2);
                    lblResult.Text = total.ToString();
                }
                else
                {
                    lblErrMsg.Text = "Values cannot be blank";
                }
            }
            catch (Exception ex)
            {
                lblErrMsg.Text = "Please enter only numeric value";
            }
        }

        private void Mul_Click(object sender, EventArgs e)
        {
            try
            {
                bool result = false;
                result = CheckValidation();
                if (result == true)
                {
                    double num1 = Convert.ToDouble(txt1.Text);
                    double num2 = Convert.ToDouble(txt2.Text);
                    total = CalculatorLibrary.Calculator.Multiplication(num1, num2);
                    lblResult.Text = total.ToString();
                }
                else
                {
                    lblErrMsg.Text = "Values cannot be blank";
                }
            }
            catch (Exception ex)
            {
                lblErrMsg.Text = "Please enter only numeric value";
            }
        }

        private void Div_Click(object sender, EventArgs e)
            {
            try
            {
                bool result = false;
                result = CheckValidation();
                if (result == true)
                {
                    double num1 = Convert.ToDouble(txt1.Text);
                    double num2 = Convert.ToDouble(txt2.Text);
                    if (num2 == 0.00)
                    {
                        lblErrMsg.Text = "Cannot be divided by 0";
                    }
                    else
                    {
                        total = CalculatorLibrary.Calculator.Divide(num1, num2);
                        lblResult.Text = total.ToString();
                    }
                }
                else
                {
                    lblErrMsg.Text = "Values cannot be blank";
                }
            }
            catch (Exception ex)
            {
                lblErrMsg.Text = "Please enter only numeric value";
            }

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            lblErrMsg.Text = string.Empty;
            lblResult.Text = string.Empty;
            txt1.Text = string.Empty;
            txt2.Text = string.Empty;
        }
    }
}
