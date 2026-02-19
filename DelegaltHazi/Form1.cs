namespace DelegaltHazi
{
    public partial class Form1 : Form
    {
        delegate void NumberProcessor(int a);
        public Form1()
        {
            InitializeComponent();
            NumberProcessor szamok = PrintSquare;
            szamok(5);
            szamok(10);
        }
        void PrintSquare(int a)
        {
           MessageBox.Show($"{a * a}");
        }
    }
}
