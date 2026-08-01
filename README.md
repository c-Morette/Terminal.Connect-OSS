# Terminal.Connect

Gerenciador de acessos remotos por **TeamViewer**: cadastre pessoas em pastas, organize numa árvore
e conecte com um duplo-clique.

![Windows 10/11](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4?logo=windows)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![License MIT](https://img.shields.io/badge/License-MIT-yellow)

---

## Para que serve

Quem dá suporte acaba com uma lista solta de IPs e senhas em papel, planilha ou bloco de notas. Este
app guarda essa lista organizada em pastas e dispara o TeamViewer já com o endereço e a senha,
evitando o copiar-e-colar a cada atendimento.

## Funcionalidades

- **Árvore de pastas e pessoas**, com subpastas em qualquer profundidade
- **Conectar com duplo-clique** ou pelo menu de contexto
- **Filtro ao vivo** — digita e a árvore mostra só quem casa, mantendo as pastas do caminho
- **Endereço por IP ou por nome do PC** — útil em rede com DHCP, onde o IP muda
- **Mover** pessoas e pastas, com trava contra mover uma pasta para dentro de si mesma
- **Senha mascarada** com botão de revelar
- Ordenação alfabética automática na exibição
- Localiza o TeamViewer sozinho pelo **registro do Windows**, com caminhos fixos como último recurso

## ⚠️ Sobre as senhas

Os dados ficam num **`dados.json` ao lado do executável**, e **as senhas são gravadas em texto
puro**. Isso é adequado para uma máquina de uso pessoal e **não** é adequado para pasta
compartilhada, drive sincronizado ou máquina com vários usuários.

O `.gitignore` deste repositório bloqueia `dados.json` e derivados justamente para esse arquivo nunca
ser versionado por acidente.

## Stack

| Camada | Tecnologia |
|---|---|
| Interface | WPF (`net10.0-windows`) com **WPF-UI 4.3.0** (Lepoco) — visual Fluent, tema escuro |
| Dados | `System.Text.Json` num arquivo local |
| Integração | `Microsoft.Win32.Registry` para achar o TeamViewer, `Process.Start` para disparar |

A interface passou por três formatos antes de virar WPF: começou em `Spectre.Console`, foi para
`Terminal.Gui v2` e terminou aqui — a lógica de pastas, busca e persistência foi reaproveitada
inteira nas três.

## Compilar

Pré-requisito: **.NET 10 SDK**.

```powershell
dotnet build Terminal.Connect.slnx -c Release
```

Executável único, sem exigir .NET instalado na máquina de destino:

```powershell
dotnet publish Terminal.Connect/Terminal.Connect.csproj -c Release -r win-x64 --self-contained `
  -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true -o bin/publish
```

## Fonte

A interface usa a **[Excalifont](https://github.com/excalidraw/excalifont)**, embutida no
executável e distribuída sob a **SIL Open Font License 1.1** — o texto da licença está em
[`Terminal.Connect/Fonts/OFL.txt`](Terminal.Connect/Fonts/OFL.txt).

## Licença

Código-fonte sob licença **MIT** — veja [`LICENSE`](LICENSE). A fonte embutida tem licença própria,
descrita acima.
