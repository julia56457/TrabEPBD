namespace TrabEPBD
{
    public partial class Form1 : Form
    {
        StreamWriter swt = new StreamWriter("C:\\Users\\Aluno\\Downloads\\extrato.csv");
        double saldo = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCredito_Click(object sender, EventArgs e)
        {
            try
            {
                saldo = double.Parse(txbValor.Text) + double.Parse(lblSaldo2.Text);
                swt.WriteLine("Credito - Descricao: " + txbDescricao.Text + "\n" + "Valor: " + txbValor.Text + "\n" + "Data: " + txbData.Text + "\n");
                MessageBox.Show("Valor adcionado com sucesso!");

                lblSaldo2.Text = saldo.ToString();

                txbDescricao.Text = "";
                txbValor.Text = "";
                txbData.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "Erro ao adcionar valor.");
            }
        }

        private void btnDebito_Click(object sender, EventArgs e)
        {
            try
            {
                saldo = double.Parse(lblSaldo2.Text) - double.Parse(txbValor.Text);
                swt.WriteLine("Debito - Descricao: " + txbDescricao.Text + "\n" + "Valor: " + txbValor.Text + "\n" + "Data: " + txbData.Text + "\n");
                MessageBox.Show("Valor removido com sucesso!");

                lblSaldo2.Text = saldo.ToString();

                txbDescricao.Text = "";
                txbValor.Text = "";
                txbData.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "Erro ao remover valor.");
            }
        }

        private void btnExtrato_Click(object sender, EventArgs e)
        {
            swt.Close();
            MessageBox.Show("Extrato criado com sucesso!");
        }
    }
}
