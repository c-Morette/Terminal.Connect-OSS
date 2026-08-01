using System;
using System.Collections.Generic;

namespace Terminal.Connect.Models
{
    // A pasta serve pra organizar as pessoas, igual as pastas do Windows.
    // Uma pasta pode ter outras pastas dentro (SubFolders) e tambem pessoas (People).
    public class Folder
    {
        // O nome da pasta (ex: "Clientes", "Escritorio").
        public string Name { get; set; }

        // As pastas que ficam dentro desta pasta.
        // Ja crio a lista com "new" aqui pra ela nunca comecar nula e nunca dar erro quando eu usar.
        public List<Folder> SubFolders { get; set; } = new List<Folder>();

        // As pessoas que estao diretamente dentro desta pasta.
        public List<Person> People { get; set; } = new List<Person>();
    }
}
