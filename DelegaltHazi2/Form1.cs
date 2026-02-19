using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DelegaltHazi2
{
    public partial class Form1 : Form
    {
        static void Main()
        {
            Func<int, int, int> OsszeadasFunc = Osszeadas;
            Func<int, int, int> SzorzasFunc = Multiply;
            MessageBox.Show($"{Calculate(OsszeadasFunc, 4, 6)}");
            MessageBox.Show($"{Calculate(SzorzasFunc, 4, 6)}");
        }
        static int Osszeadas(int a, int b)
        {
            return a + b;
        }
        static int Multiply(int a, int b)
        {
            return a * b;
        }
        static int Calculate(Func<int, int, int> operation, int a, int b)
        {
            return operation(a, b);
        }
    }
}

