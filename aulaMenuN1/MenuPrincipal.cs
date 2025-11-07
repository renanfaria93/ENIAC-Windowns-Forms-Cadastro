namespace aulaMenuN1
{
    public partial class menuPrincipal : Form
    {
        public menuPrincipal()
        {
            InitializeComponent();
        }

        private void sairToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void funcionáriosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cadastroFuncionario cadastro = new cadastroFuncionario();
            cadastro.ShowDialog();

        }
    }
}
