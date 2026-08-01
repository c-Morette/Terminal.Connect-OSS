using System.Collections.Generic;
using System.Windows;
using Terminal.Connect.Models;
using Wpf.Ui.Controls;

namespace Terminal.Connect.Dialogs
{
    // Caixinha pra escolher UMA pasta de uma lista (uso quando vou mover uma pessoa).
    public partial class PickFolderDialog : FluentWindow
    {
        private bool confirmou = false;

        public PickFolderDialog()
        {
            InitializeComponent();
        }

        // Abre a caixinha com a lista de pastas e devolve a pasta escolhida, ou null se cancelar.
        public static Folder Escolher(Window dono, string titulo, List<Folder> pastas)
        {
            PickFolderDialog caixa = new PickFolderDialog();
            caixa.Owner = dono;
            caixa.Titulo.Text = titulo;

            // Coloco cada pasta na lista. Guardo o objeto Folder direto, mas mostro so o Name.
            foreach (Folder pasta in pastas)
                caixa.Combo.Items.Add(pasta);
            caixa.Combo.DisplayMemberPath = "Name";

            if (caixa.Combo.Items.Count > 0)
                caixa.Combo.SelectedIndex = 0;

            caixa.ShowDialog();

            if (!caixa.confirmou)
                return null;

            return caixa.Combo.SelectedItem as Folder;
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
