namespace DelegaltHazi4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        static void PrintHello()
        {
            MessageBox.Show("Hello!");
        }
        static void PrintGoodbye()
        {
            MessageBox.Show("Goodbye!");
        }
        static void Main()
        {
            Action greetings = PrintHello;
            greetings = PrintGoodbye;
        }
    }
}