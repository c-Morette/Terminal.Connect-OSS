using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Terminal.Connect.Data;
using Terminal.Connect.Dialogs;
using Terminal.Connect.Models;
using Terminal.Connect.Services;
// Apelido pros controles do WPF-UI (icones etc.), pra nao confundir com os do WPF normal.
using WpfUi = Wpf.Ui.Controls;

namespace Terminal.Connect
{
    // Esta e a janela principal. Ela mostra a arvore de pastas/pessoas, o filtro em cima
    // e os botoes de acao. A base "FluentWindow" e a janela bonita do WPF-UI (cantos, tema escuro).
    public partial class MainWindow : WpfUi.FluentWindow
    {
        // A pasta raiz (o "comeco de tudo"). Guardo aqui pra usar em qualquer metodo.
        private Folder root;

        public MainWindow()
        {
            InitializeComponent();

            // Carrego os dados salvos e desenho a arvore.
            root = DataStore.Load();
            PopularArvore();
        }

        // ---------------------------------------------------------------------
        // DESENHAR A ARVORE
        // ---------------------------------------------------------------------

        // Limpa e redesenha a arvore inteira, ja respeitando o texto do filtro.
        private void PopularArvore()
        {
            string termo = Filtro.Text;

            Arvore.Items.Clear();

            // Coloco no topo da arvore as subpastas e pessoas que estao direto na raiz.
            // Uso as versoes "Ordenadas" pra tudo aparecer em ordem alfabetica.
            foreach (Folder sub in SubPastasOrdenadas(root))
            {
                if (PastaRelevante(sub, termo))
                    Arvore.Items.Add(CriarItemPasta(sub, termo));
            }
            foreach (Person p in PessoasOrdenadas(root))
            {
                if (PessoaCasa(p, termo))
                    Arvore.Items.Add(CriarItemPessoa(p));
            }
        }

        // Cria o item de uma pasta (e, dentro dele, as subpastas e pessoas que casam com o filtro).
        // Este metodo chama ele mesmo pra cada subpasta -> isso se chama recursao.
        private TreeViewItem CriarItemPasta(Folder pasta, string termo)
        {
            TreeViewItem item = new TreeViewItem();
            item.Header = CriarCabecalho(WpfUi.SymbolRegular.Folder24, pasta.Name, null);
            item.Tag = pasta; // guardo a pasta aqui pra saber quem foi selecionado depois

            // Quando estou filtrando, ja deixo as pastas abertas pra o usuario ver os resultados.
            if (termo != "")
                item.IsExpanded = true;

            foreach (Folder sub in SubPastasOrdenadas(pasta))
            {
                if (PastaRelevante(sub, termo))
                    item.Items.Add(CriarItemPasta(sub, termo));
            }
            foreach (Person p in PessoasOrdenadas(pasta))
            {
                if (PessoaCasa(p, termo))
                    item.Items.Add(CriarItemPessoa(p));
            }

            return item;
        }

        // Devolve as SUBPASTAS de uma pasta em ordem alfabetica (faco numa copia, sem baguncar a
        // lista original nem o dados.json). O "true" no Compare e pra ignorar maiusculas/minusculas.
        private List<Folder> SubPastasOrdenadas(Folder pasta)
        {
            List<Folder> copia = new List<Folder>(pasta.SubFolders);
            copia.Sort(delegate(Folder a, Folder b) { return string.Compare(a.Name, b.Name, true); });
            return copia;
        }

        // Devolve as PESSOAS de uma pasta em ordem alfabetica (mesma ideia da de cima).
        private List<Person> PessoasOrdenadas(Folder pasta)
        {
            List<Person> copia = new List<Person>(pasta.People);
            copia.Sort(delegate(Person a, Person b) { return string.Compare(a.Name, b.Name, true); });
            return copia;
        }

        // Cria o item de uma pessoa (icone de pessoa + nome + IP).
        private TreeViewItem CriarItemPessoa(Person pessoa)
        {
            TreeViewItem item = new TreeViewItem();
            item.Header = CriarCabecalho(WpfUi.SymbolRegular.Person24, pessoa.Name, pessoa.LocalIp);
            item.Tag = pessoa;
            return item;
        }

        // Monta o "cabecalho" de um item: um icone + o nome, e (se for pessoa) o IP mais apagado ao lado.
        private StackPanel CriarCabecalho(WpfUi.SymbolRegular simbolo, string texto, string ip)
        {
            StackPanel painel = new StackPanel();
            painel.Orientation = Orientation.Horizontal;

            WpfUi.SymbolIcon icone = new WpfUi.SymbolIcon();
            icone.Symbol = simbolo;
            icone.Margin = new Thickness(0, 0, 8, 0);
            painel.Children.Add(icone);

            TextBlock nome = new TextBlock();
            nome.Text = texto;
            nome.VerticalAlignment = VerticalAlignment.Center;
            // Se for pessoa (tem IP), dou uma largura fixa pro nome. Como a fonte Virgil nao e
            // monoespacada, e essa largura fixa que faz os IPs comecarem todos na mesma coluna.
            if (ip != null)
                nome.Width = 190;
            painel.Children.Add(nome);

            if (ip != null)
            {
                TextBlock ipView = new TextBlock();
                ipView.Text = ip;
                ipView.Opacity = 0.55; // deixo o IP mais apagado pra dar hierarquia
                ipView.VerticalAlignment = VerticalAlignment.Center;
                painel.Children.Add(ipView);
            }

            return painel;
        }

        // Recarrega a arvore depois de criar/editar/excluir algo.
        // Antes de redesenhar, eu anoto quais pastas estao ABERTAS e o que esta SELECIONADO,
        // e depois deixo tudo do mesmo jeito. Sem isso, a arvore "fecharia" todas as pastas
        // toda vez que eu salvasse (o que era chato).
        private void RecarregarArvore()
        {
            HashSet<object> abertas = new HashSet<object>();
            ColetarAbertas(Arvore.Items, abertas);
            object selecionado = Selecionado();

            PopularArvore();

            RestaurarAbertas(Arvore.Items, abertas, selecionado);
        }

        // Percorre a arvore e guarda no conjunto as pastas que estao abertas (expandidas).
        private void ColetarAbertas(ItemCollection itens, HashSet<object> abertas)
        {
            foreach (object obj in itens)
            {
                TreeViewItem item = obj as TreeViewItem;
                if (item == null)
                    continue;

                if (item.IsExpanded && item.Tag != null)
                    abertas.Add(item.Tag);

                ColetarAbertas(item.Items, abertas); // desce nas subpastas (recursao)
            }
        }

        // Percorre a arvore de novo: reabre as pastas que estavam abertas e re-seleciona o item certo.
        private void RestaurarAbertas(ItemCollection itens, HashSet<object> abertas, object selecionado)
        {
            foreach (object obj in itens)
            {
                TreeViewItem item = obj as TreeViewItem;
                if (item == null)
                    continue;

                if (item.Tag != null && abertas.Contains(item.Tag))
                    item.IsExpanded = true;

                if (item.Tag != null && item.Tag == selecionado)
                    item.IsSelected = true;

                RestaurarAbertas(item.Items, abertas, selecionado);
            }
        }

        // ---------------------------------------------------------------------
        // FILTRO / SELECAO
        // ---------------------------------------------------------------------

        // Toda vez que eu digito no filtro, redesenho a arvore mostrando so o que casa.
        private void Filtro_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Seguranca: se ainda nao carreguei os dados, nao faco nada.
            if (root == null)
                return;
            PopularArvore();
        }

        // Diz se uma pessoa casa com o termo do filtro (pelo nome ou pelo IP).
        private bool PessoaCasa(Person pessoa, string termo)
        {
            if (termo == "")
                return true;
            string t = termo.ToLower();
            return pessoa.Name.ToLower().Contains(t) || pessoa.LocalIp.ToLower().Contains(t);
        }

        // Diz se uma pasta deve aparecer no filtro: se o nome dela casa,
        // ou se ela tem alguma pessoa/subpasta que casa (assim nao escondo o caminho ate o resultado).
        private bool PastaRelevante(Folder pasta, string termo)
        {
            if (termo == "")
                return true;
            if (pasta.Name.ToLower().Contains(termo.ToLower()))
                return true;
            foreach (Person p in pasta.People)
            {
                if (PessoaCasa(p, termo))
                    return true;
            }
            foreach (Folder sub in pasta.SubFolders)
            {
                if (PastaRelevante(sub, termo))
                    return true;
            }
            return false;
        }

        // Pega o objeto (Folder ou Person) que esta selecionado na arvore. Null se nada selecionado.
        private object Selecionado()
        {
            TreeViewItem item = Arvore.SelectedItem as TreeViewItem;
            if (item == null)
                return null;
            return item.Tag;
        }

        // Descobre em qual pasta a acao deve acontecer, com base no item selecionado.
        private Folder PastaAlvo()
        {
            object sel = Selecionado();

            if (sel is Folder)
                return (Folder)sel;

            if (sel is Person)
            {
                // Selecionei uma pessoa: uso a pasta onde ela esta.
                Folder pai = FolderService.FindParent(root, (Person)sel);
                if (pai != null)
                    return pai;
            }

            // Se nao deu pra decidir, uso a raiz.
            return root;
        }

        // ---------------------------------------------------------------------
        // ACOES DOS BOTOES
        // ---------------------------------------------------------------------

        private void BtnNovaPasta_Click(object sender, RoutedEventArgs e)
        {
            string nome = InputDialog.Pergunte(this, "Nova pasta", "Nome da pasta:", "");
            if (nome == null)
                return; // cancelou

            Folder nova = new Folder();
            nova.Name = nome;

            PastaAlvo().SubFolders.Add(nova);
            DataStore.Save(root);
            RecarregarArvore();
        }

        private void BtnNovaPessoa_Click(object sender, RoutedEventArgs e)
        {
            Folder alvo = PastaAlvo();

            // Abro o formulario com os campos vazios. Ele ja valida e devolve a pessoa pronta.
            Person nova = PersonDialog.Preencher(this, "Nova pessoa", "", "", "", false);
            if (nova == null)
                return; // cancelou

            alvo.People.Add(nova);
            DataStore.Save(root);
            RecarregarArvore();
        }

        private void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            object sel = Selecionado();

            if (sel is Folder)
            {
                Folder f = (Folder)sel;
                string nome = InputDialog.Pergunte(this, "Renomear pasta", "Novo nome:", f.Name);
                if (nome == null)
                    return;

                f.Name = nome;
                DataStore.Save(root);
                RecarregarArvore();
                return;
            }

            if (sel is Person)
            {
                Person p = (Person)sel;

                // Abro o mesmo formulario, so que ja preenchido com os dados atuais da pessoa.
                Person editada = PersonDialog.Preencher(this, "Editar pessoa", p.Name, p.LocalIp, p.Password, p.UsarNome);
                if (editada == null)
                    return; // cancelou

                p.Name = editada.Name;
                p.LocalIp = editada.LocalIp;
                p.Password = editada.Password;
                p.UsarNome = editada.UsarNome;
                DataStore.Save(root);
                RecarregarArvore();
                return;
            }

            Avisar("Nada selecionado", "Selecione uma pasta ou pessoa primeiro.");
        }

        private void BtnConectar_Click(object sender, RoutedEventArgs e)
        {
            object sel = Selecionado();

            if (sel is Person)
                ConectarPessoa((Person)sel);
            else
                Avisar("Selecione uma pessoa", "O Conectar so funciona em cima de uma pessoa.");
        }

        // Faz a conexao de verdade: acha o TeamViewer e manda ele conectar.
        private void ConectarPessoa(Person pessoa)
        {
            string caminho = TeamViewerLocator.Locate();
            if (caminho == null)
            {
                Avisar("TeamViewer nao encontrado", "Nao achei o TeamViewer instalado neste PC.");
                return;
            }

            TeamViewerLauncher.Connect(caminho, pessoa);
        }

        // ---------------------------------------------------------------------
        // DUPLO-CLIQUE E MENU DO BOTAO DIREITO
        // ---------------------------------------------------------------------

        // Duplo-clique numa pessoa = conectar direto (atalho pratico).
        private void Arvore_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            object sel = Selecionado();
            if (sel is Person)
            {
                ConectarPessoa((Person)sel);
                e.Handled = true; // ja tratei o clique, nao deixo ele expandir/recolher a pasta
            }
        }

        // Ao clicar com o botao direito, seleciono o item que esta embaixo do cursor,
        // pra o menu (Conectar/Editar/Mover/Excluir) agir no item certo.
        private void Arvore_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Subo a "arvore visual" a partir de onde cliquei ate achar o TreeViewItem.
            DependencyObject obj = e.OriginalSource as DependencyObject;
            while (obj != null && !(obj is TreeViewItem))
                obj = VisualTreeHelper.GetParent(obj);

            if (obj is TreeViewItem)
                ((TreeViewItem)obj).IsSelected = true;
        }

        // Ao clicar numa AREA VAZIA da arvore (fora de qualquer item), DESSELECIONO o que estava
        // selecionado. Isso resolve aquele problema de nao conseguir "sair" de uma pasta pra criar
        // outra na raiz: e so clicar no vazio, ai a proxima "Nova pasta" cai na raiz de novo.
        private void Arvore_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Subo a arvore visual a partir de onde cliquei. Se achar um TreeViewItem, foi clique
            // num item -> nao mexo. Se chegar na propria TreeView sem achar item, foi clique no vazio.
            DependencyObject obj = e.OriginalSource as DependencyObject;
            while (obj != null)
            {
                if (obj is TreeViewItem)
                    return; // cliquei num item, deixo a selecao como esta
                if (obj is TreeView)
                    break;  // cliquei no vazio
                obj = VisualTreeHelper.GetParent(obj);
            }

            LimparSelecao();
        }

        // Apertar ESC tira a selecao. Este e o jeito mais confiavel de "sair" de uma pasta quando a
        // lista esta cheia e nao sobra area vazia pra clicar. Depois do ESC, "Nova pasta" cria na raiz.
        private void Janela_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
                LimparSelecao();
        }

        // Tira a selecao atual da arvore (se houver alguma).
        private void LimparSelecao()
        {
            TreeViewItem selecionado = Arvore.SelectedItem as TreeViewItem;
            if (selecionado != null)
                selecionado.IsSelected = false;
        }

        // Os itens do menu do botao direito reaproveitam as mesmas acoes dos botoes de cima.
        private void Menu_NovaPasta_Click(object sender, RoutedEventArgs e) { BtnNovaPasta_Click(sender, e); }
        private void Menu_NovaPessoa_Click(object sender, RoutedEventArgs e) { BtnNovaPessoa_Click(sender, e); }
        private void Menu_Conectar_Click(object sender, RoutedEventArgs e) { BtnConectar_Click(sender, e); }
        private void Menu_Editar_Click(object sender, RoutedEventArgs e) { BtnEditar_Click(sender, e); }
        private void Menu_Mover_Click(object sender, RoutedEventArgs e)
        {
            // O "Mover" agora serve pros dois: se selecionei uma pessoa, movo a pessoa;
            // se selecionei uma pasta, movo a pasta.
            object sel = Selecionado();
            if (sel is Person)
                MoverPessoa();
            else if (sel is Folder)
                MoverPasta((Folder)sel);
            else
                Avisar("Nada selecionado", "Selecione uma pasta ou pessoa pra mover.");
        }
        private void Menu_Excluir_Click(object sender, RoutedEventArgs e) { Excluir(); }

        // Move a pessoa selecionada pra outra pasta.
        private void MoverPessoa()
        {
            object sel = Selecionado();
            if (!(sel is Person))
            {
                Avisar("Selecione uma pessoa", "Mover so funciona em cima de uma pessoa.");
                return;
            }

            Person pessoa = (Person)sel;
            Folder atual = FolderService.FindParent(root, pessoa);

            // Pego todas as pastas e tiro a pasta onde a pessoa ja esta (nao faz sentido mover pra ela mesma).
            List<Folder> pastas = FolderService.GetAllFolders(root);
            if (atual != null)
                pastas.Remove(atual);

            if (pastas.Count == 0)
            {
                Avisar("Sem destino", "Nao existe outra pasta pra mover.");
                return;
            }

            Folder destino = PickFolderDialog.Escolher(this, "Mover pessoa", pastas);
            if (destino == null)
                return; // cancelou

            if (atual != null)
                atual.People.Remove(pessoa);
            destino.People.Add(pessoa);
            DataStore.Save(root);
            RecarregarArvore();
        }

        // Move a pasta selecionada pra DENTRO de outra pasta.
        private void MoverPasta(Folder pasta)
        {
            // Comeco com todas as pastas como destino possivel.
            List<Folder> destinos = FolderService.GetAllFolders(root);

            // Tiro as pastas onde nao posso soltar: a propria pasta e tudo que esta DENTRO dela.
            // (Se eu movesse uma pasta pra dentro dela mesma, criaria um "loop" sem fim.)
            List<Folder> proibidas = FolderService.GetAllFolders(pasta);
            List<Folder> permitidas = new List<Folder>();
            foreach (Folder f in destinos)
            {
                if (!proibidas.Contains(f))
                    permitidas.Add(f);
            }

            if (permitidas.Count == 0)
            {
                Avisar("Sem destino", "Nao existe outra pasta pra mover.");
                return;
            }

            Folder destino = PickFolderDialog.Escolher(this, "Mover pasta", permitidas);
            if (destino == null)
                return; // cancelou

            // Tiro a pasta do pai atual e coloco dentro do destino.
            Folder paiAtual = FolderService.FindFolderParent(root, pasta);
            if (paiAtual != null)
                paiAtual.SubFolders.Remove(pasta);
            destino.SubFolders.Add(pasta);

            DataStore.Save(root);
            RecarregarArvore();
        }

        // Exclui a pasta ou pessoa selecionada (sempre confirmando antes).
        private void Excluir()
        {
            object sel = Selecionado();

            if (sel is Person)
            {
                Person p = (Person)sel;
                if (!Confirmar("Excluir pessoa", "Excluir a pessoa \"" + p.Name + "\"?"))
                    return;

                Folder pai = FolderService.FindParent(root, p);
                if (pai != null)
                    pai.People.Remove(p);
                DataStore.Save(root);
                RecarregarArvore();
                return;
            }

            if (sel is Folder)
            {
                Folder f = (Folder)sel;
                if (!Confirmar("Excluir pasta", "Excluir a pasta \"" + f.Name + "\" e tudo dentro dela?"))
                    return;

                Folder pai = FolderService.FindFolderParent(root, f);
                if (pai != null)
                {
                    pai.SubFolders.Remove(f);
                    DataStore.Save(root);
                    RecarregarArvore();
                }
                else
                {
                    // Se nao achei o pai, e porque essa e a propria raiz (nao da pra excluir a raiz).
                    Avisar("Nao da pra excluir", "Essa e a pasta principal.");
                }
                return;
            }

            Avisar("Nada selecionado", "Selecione uma pasta ou pessoa primeiro.");
        }

        // ---------------------------------------------------------------------
        // AJUDANTES
        // ---------------------------------------------------------------------

        // Mostra um aviso simples numa caixinha.
        private void Avisar(string titulo, string mensagem)
        {
            System.Windows.MessageBox.Show(mensagem, titulo);
        }

        // Pergunta "sim ou nao". Devolve true se o usuario clicar em Sim.
        private bool Confirmar(string titulo, string mensagem)
        {
            MessageBoxResult resposta = System.Windows.MessageBox.Show(
                mensagem, titulo, MessageBoxButton.YesNo, MessageBoxImage.Question);
            return resposta == MessageBoxResult.Yes;
        }
    }
}
