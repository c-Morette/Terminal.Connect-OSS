using System;
using System.Collections.Generic;
using Terminal.Connect.Models;

namespace Terminal.Connect.Services
{
    // Esta classe procura pessoas pelo nome, olhando em TODAS as pastas e subpastas de uma vez.
    public static class PersonSearch
    {
        // Recebo a pasta raiz e um termo digitado, e devolvo a lista de pessoas que combinam.
        public static List<Person> Filter(Folder raiz, string termo)
        {
            // Crio uma lista vazia pra ir guardando as pessoas que eu encontrar.
            List<Person> encontradas = new List<Person>();

            // Deixo o termo em minusculo pra a busca nao diferenciar maiuscula de minuscula.
            string termoMinusculo = termo.ToLower();

            // Chamo o metodo que vasculha a pasta (e as subpastas) de forma recursiva.
            Procurar(raiz, termoMinusculo, encontradas);

            return encontradas;
        }

        // Este metodo olha UMA pasta: confere as pessoas dela e depois entra nas subpastas.
        // Repare que ele chama ele mesmo pra cada subpasta -> isso se chama recursao.
        private static void Procurar(Folder pasta, string termo, List<Person> encontradas)
        {
            // Primeiro, olho as pessoas que estao nesta pasta.
            foreach (Person pessoa in pasta.People)
            {
                // Se o nome da pessoa contem o que eu digitei, guardo ela na lista.
                if (pessoa.Name.ToLower().Contains(termo))
                    encontradas.Add(pessoa);
            }

            // Agora entro em cada subpasta e repito o mesmo processo la dentro.
            foreach (Folder subpasta in pasta.SubFolders)
            {
                Procurar(subpasta, termo, encontradas);
            }
        }
    }
}
