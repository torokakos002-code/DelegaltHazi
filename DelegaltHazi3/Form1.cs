namespace DelegaltHazi3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        static void GreetUser(string nev)
        {
            MessageBox.Show($"Hello, {nev}!");
        }
        static void Main()
        {
            Action<string> udvozles = GreetUser;
            udvozles("Anna");
            udvozles("Béla");
            udvozles("Csilla");
        }
    }
}