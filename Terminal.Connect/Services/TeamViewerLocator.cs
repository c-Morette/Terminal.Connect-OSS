using System;
using System.IO;
using Microsoft.Win32;

namespace Terminal.Connect.Services
{
    // Antes de conectar, eu preciso descobrir ONDE o TeamViewer esta instalado neste PC.
    // Esta classe tenta achar o caminho do TeamViewer.exe de varias formas, uma apos a outra.
    public static class TeamViewerLocator
    {
        // Devolve o caminho completo do TeamViewer.exe, ou null se nao achar de jeito nenhum.
        public static string Locate()
        {
            // 1) Primeiro tento ler no registro do Windows (instalacao de 64 bits).
            string caminho = LerDoRegistro(@"SOFTWARE\TeamViewer");
            if (caminho != null)
                return caminho;

            // 2) Se nao achei, tento no registro da versao 32 bits (fica no WOW6432Node).
            caminho = LerDoRegistro(@"SOFTWARE\WOW6432Node\TeamViewer");
            if (caminho != null)
                return caminho;

            // 3) Se ainda nao achei, tento os caminhos padrao onde ele costuma ser instalado.
            string padrao64 = @"C:\Program Files\TeamViewer\TeamViewer.exe";
            if (File.Exists(padrao64))
                return padrao64;

            string padrao32 = @"C:\Program Files (x86)\TeamViewer\TeamViewer.exe";
            if (File.Exists(padrao32))
                return padrao32;

            // Nao achei em lugar nenhum. Devolvo null pra quem me chamou tratar o erro.
            return null;
        }

        // Metodo auxiliar: abre uma chave do registro e le a pasta de instalacao do TeamViewer.
        private static string LerDoRegistro(string chave)
        {
            // O "using" aqui garante que a chave do registro sera fechada sozinha no final.
            using (RegistryKey registro = Registry.LocalMachine.OpenSubKey(chave))
            {
                // Se a chave nem existe, nao tem o que ler.
                if (registro == null)
                    return null;

                // Leio o valor "InstallationDirectory" (a pasta onde o TeamViewer esta).
                object valor = registro.GetValue("InstallationDirectory");
                if (valor == null)
                    return null;

                // Junto a pasta + o nome do arquivo pra formar o caminho completo do .exe.
                string pasta = valor.ToString();
                string exe = Path.Combine(pasta, "TeamViewer.exe");

                // So devolvo se o arquivo realmente existir naquele caminho.
                if (File.Exists(exe))
                    return exe;

                return null;
            }
        }
    }
}
