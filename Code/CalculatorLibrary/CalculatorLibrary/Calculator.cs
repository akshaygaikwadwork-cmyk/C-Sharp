using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorLibrary
{
    public class Calculator
    {
        public static double Addition(double x, double y)
        {
            try
            {
                return x + y;
            }
            catch (Exception ex)
            {
                throw ex.InnerException;
            }
        }

        public static double Subtraction(double x, double y)
        {
            try
            {
                return x - y;
            }
            catch (Exception ex)
            {
                throw ex.InnerException;
            }
        }

        public static double Multiplication(double x, double y)
        {
            try
            {
                return x * y;
            }
            catch (Exception ex)
            {
                throw ex.InnerException;
            }
        }

        public static double Divide(double x, double y)
        {
            try
            {
                return x / y;
            }
            catch (Exception ex)
            {
                throw ex.InnerException;
            }
        }
    }
}
