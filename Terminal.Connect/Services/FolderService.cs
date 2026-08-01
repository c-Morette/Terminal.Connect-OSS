using System;
using System.Collections.Generic;
using Terminal.Connect.Models;

namespace Terminal.Connect.Services
{
    // Aqui eu junto umas funcoes que ajudam a mexer nas pastas:
    // achar a pasta "pai" de uma pessoa e listar todas as pastas de uma vez.
    public static class FolderService
    {
        // Descubro em qual pasta uma pessoa esta guardada.
        // Preciso disso pra excluir ou mover a pessoa (quem tem a lista dela e a pasta pai).
        public static Folder FindParent(Folder pasta, Person pessoa)
        {
            // Se a pessoa esta na lista desta pasta, entao esta pasta e a "pai" dela.
            if (pasta.People.Contains(pessoa))
                return pasta;

            // Se nao, procuro dentro de cada subpasta (recursao).
            foreach (Folder subpasta in pasta.SubFolders)
            {
                Folder achou = FindParent(subpasta, pessoa);
                if (achou != null)
                    return achou;
            }

            // Nao achei em lugar nenhum.
            return null;
        }

        // Descubro qual pasta CONTEM uma outra pasta (a "pai" dela).
        // Preciso disso pra excluir uma pasta (removo ela da lista de subpastas do pai).
        public static Folder FindFolderParent(Folder pasta, Folder procurada)
        {
            // Se a pasta procurada esta na lista desta pasta, entao esta e a pai dela.
            if (pasta.SubFolders.Contains(procurada))
                return pasta;

            // Se nao, procuro dentro de cada subpasta (recursao).
            foreach (Folder subpasta in pasta.SubFolders)
            {
                Folder achou = FindFolderParent(subpasta, procurada);
                if (achou != null)
                    return achou;
            }

            return null;
        }

        // Devolvo uma lista com TODAS as pastas (a raiz, as subpastas, as subpastas das subpastas...).
        // Uso isso na hora de escolher pra onde mover uma pessoa.
        public static List<Folder> GetAllFolders(Folder raiz)
        {
            List<Folder> todas = new List<Folder>();
            Coletar(raiz, todas);
            return todas;
        }

        // Metodo auxiliar: coloco a pasta na lista e depois desco em cada subpasta (recursao).
        private static void Coletar(Folder pasta, List<Folder> todas)
        {
            todas.Add(pasta);
            foreach (Folder subpasta in pasta.SubFolders)
                Coletar(subpasta, todas);
        }
    }
}
