using System.Windows;
using Wpf.Ui.Controls;

namespace Terminal.Connect.Dialogs
{
    // Uma caixinha simples pra perguntar um texto (nome, IP, senha...).
    // Herda "FluentWindow" pra ficar com a mesma cara bonita da janela principal.
    public partial class InputDialog : FluentWindow
    {
        // Marca se o usuario clicou OK (true) ou Cancelar/fechou (false).
        private bool confirmou = false;

        public InputDialog()
        {
            InitializeComponent();
        }

        // Jeito pratico de usar: abre a caixinha e ja devolve o texto digitado,
        // ou null se o usuario cancelar. Exemplo: InputDialog.Pergunte(this, "Titulo", "Nome:", "");
        public static string Pergunte(Window dono, string titulo, string rotulo, string valorInicial)
        {
            InputDialog caixa = new InputDialog();
            caixa.Owner = dono;               // deixa a caixinha centralizada em cima da janela principal
            caixa.Titulo.Text = titulo;
            caixa.Rotulo.Text = rotulo;
            caixa.Campo.Text = valorInicial;
            caixa.Campo.Focus();

            // ShowDialog "trava" aqui ate a caixinha fechar.
            caixa.ShowDialog();

            if (!caixa.confirmou)
                return null;

            return caixa.Campo.Text;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            confirmou = true;
            Close();
        }

        private void Cancelar_Click(object sender, RoutedEventArgs e)
        {
            confirmou = false;
            Close();
        }
    }
}
