namespace Gyenes_meheszet
{
    public partial class Fooldal : Form
    {
        public Fooldal()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Rendelesek rendelesek = new Rendelesek();
            rendelesek.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Termekek termekek = new Termekek();
            termekek.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Raktar raktar = new Raktar();
            raktar.Show();
        }
    }
}
