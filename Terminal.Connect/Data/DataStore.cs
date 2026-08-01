using System;
using System.IO;
using System.Text.Json;
using Terminal.Connect.Models;

namespace Terminal.Connect.Data
{
    // Esta classe cuida de ler e gravar os dados no arquivo dados.json.
    // Assim, quando eu fecho o programa e abro de novo, tudo que cadastrei continua salvo.
    public static class DataStore
    {
        // O nome do arquivo. Ele fica na mesma pasta do programa (ao lado do .exe).
        private static readonly string CaminhoArquivo = "dados.json";

        // Aqui eu leio o dados.json e transformo o texto de volta em objetos (Folder/Person).
        public static Folder Load()
        {
            // Se o arquivo ainda nao existe (primeira vez que abro o programa),
            // devolvo uma pasta raiz vazia chamada "Inicio".
            if (!File.Exists(CaminhoArquivo))
            {
                Folder raizNova = new Folder();
                raizNova.Name = "Inicio";
                return raizNova;
            }

            // Leio todo o texto do arquivo...
            string json = File.ReadAllText(CaminhoArquivo);

            // ...e converto esse texto (que esta em formato JSON) de volta pra um objeto Folder.
            Folder raiz = JsonSerializer.Deserialize<Folder>(json);

            // Seguranca: se por algum motivo vier nulo, devolvo uma pasta vazia pra nao quebrar.
            if (raiz == null)
            {
                raiz = new Folder();
                raiz.Name = "Inicio";
            }

            return raiz;
        }

        // Aqui eu pego a pasta raiz (com tudo dentro dela) e gravo no arquivo.
        public static void Save(Folder raiz)
        {
            // Esta opcao deixa o JSON "identado" (bonito e facil de ler no bloco de notas).
            JsonSerializerOptions opcoes = new JsonSerializerOptions();
            opcoes.WriteIndented = true;

            // Transformo o objeto em texto JSON...
            string json = JsonSerializer.Serialize(raiz, opcoes);

            // ...e gravo esse texto no arquivo dados.json.
            File.WriteAllText(CaminhoArquivo, json);
        }
    }
}
