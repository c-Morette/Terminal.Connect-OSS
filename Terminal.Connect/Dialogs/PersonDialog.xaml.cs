using System.Windows;
using Terminal.Connect.Models;
using Terminal.Connect.Services;
using Wpf.Ui.Controls;

namespace Terminal.Connect.Dialogs
{
    // Formulario unico pra cadastrar OU editar uma pessoa: Nome, IP (ou nome do PC) e Senha.
    public partial class PersonDialog : FluentWindow
    {
        private bool confirmou = false;

        public PersonDialog()
        {
            InitializeComponent();
        }

        // Abre o formulario ja preenchido com os valores atuais (passo tudo vazio pra cadastro novo).
        // "usarNome" diz se o endereco e um nome de PC (true) ou um IP (false).
        // Devolve uma Person com os dados digitados, ou null se o usuario cancelar.
        public static Person Preencher(Window dono, string titulo, string nome, string ip, string senha, bool usarNome)
        {
            PersonDialog form = new PersonDialog();
            form.Owner = dono;
            form.Titulo.Text = titulo;
            form.CampoNome.Text = nome;
            form.CampoIp.Text = ip;
            form.CampoSenha.Password = senha;
            form.ChkUsarNome.IsChecked = usarNome;
            form.AtualizarRotulo(); // deixa o rotulo/dica do campo de acordo com o checkbox
            form.CampoNome.Focus();

            form.ShowDialog();

            if (!form.confirmou)
                return null;

            Person p = new Person();
            p.Name = form.CampoNome.Text;
            p.LocalIp = form.CampoIp.Text;
            p.Password = form.CampoSenha.Password;
            p.UsarNome = (form.ChkUsarNome.IsChecked == true);
            return p;
        }

        // Quando o usuario marca/desmarca o checkbox, troco o texto do rotulo e a dica do campo.
        private void UsarNome_Changed(object sender, RoutedEventArgs e)
        {
            AtualizarRotulo();
        }

        private void AtualizarRotulo()
        {
            if (ChkUsarNome.IsChecked == true)
            {
                RotuloEndereco.Text = "Nome do PC (ID)";
                CampoIp.PlaceholderText = "Ex: PC-RECEPCAO-01";
            }
            else
            {
                RotuloEndereco.Text = "IP local";
                CampoIp.PlaceholderText = "192.168.0.15";
            }
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (ChkUsarNome.IsChecked == true)
            {
                // Estou usando o NOME do PC: nao valido formato de IP, so exijo que nao esteja vazio.
                if (string.IsNullOrWhiteSpace(CampoIp.Text))
                {
                    System.Windows.MessageBox.Show("Digite o nome do PC.", "Faltou o nome");
                    return;
                }
            }
            else
            {
                // Estou usando IP: confiro o formato (4 numeros de 0 a 255).
                if (!Validation.IsValidIp(CampoIp.Text))
                {
                    System.Windows.MessageBox.Show("IP invalido. Use algo como 192.168.0.15", "IP invalido");
                    return;
                }
            }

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
