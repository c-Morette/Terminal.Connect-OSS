using System;
using System.Diagnostics;
using Terminal.Connect.Models;

namespace Terminal.Connect.Services
{
    // Esta classe e quem realmente ABRE o TeamViewer ja conectando na pessoa escolhida.
    public static class TeamViewerLauncher
    {
        // Recebo o caminho do TeamViewer.exe e a pessoa, e disparo a conexao.
        public static void Connect(string caminhoTeamViewer, Person pessoa)
        {
            // Monto os argumentos que o TeamViewer entende pela linha de comando:
            //   -i {IP}    => o IP/ID que eu quero conectar
            //   -P {senha} => a senha, pra entrar direto sem precisar digitar na mao
            //   --Minimize => pede pro TeamViewer abrir minimizado em vez de jogar a janela
            //                 principal na tela. (Se "Iniciar com o Windows" estiver ligado, ele
            //                 vai direto pra bandeja do lado do relogio.)
            string argumentos = "-i " + pessoa.LocalIp + " -P " + pessoa.Password + " --Minimize";

            // Aqui eu de fato executo o TeamViewer.exe passando esses argumentos.
            Process.Start(caminhoTeamViewer, argumentos);
        }
    }
}
