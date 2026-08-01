using System;

namespace Terminal.Connect.Models
{
    // Aqui eu represento uma pessoa (na pratica, um computador que eu quero acessar).
    // Guardo o nome pra eu reconhecer, o IP da maquina e a senha do TeamViewer dela.
    public class Person
    {
        // O nome que aparece na lista (ex: "PC do Joao", "Recepcao").
        public string Name { get; set; }

        // O "endereco" da maquina: normalmente o IP local (ex: "192.168.0.15"), MAS pode ser o
        // NOME do PC (ex: "PC-RECEPCAO-01") quando UsarNome estiver ligado. Guardo os dois casos aqui
        // porque, pro TeamViewer, tanto faz: o "-i" aceita IP ou nome do host no mesmo lugar.
        public string LocalIp { get; set; }

        // Quando true, o campo LocalIp e um NOME de PC em vez de um IP. Uso isso pra maquinas que
        // pegam IP automatico (DHCP), onde o IP vive mudando e so da pra achar pelo nome.
        // (Comeca como false; cadastros antigos no dados.json continuam funcionando como IP.)
        public bool UsarNome { get; set; }

        // A senha do TeamViewer daquela maquina.
        public string Password { get; set; }
    }
}
