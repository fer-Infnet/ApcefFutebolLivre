# ⚽ APCEF/AL Futebol Livre — Sistema de Gestão Esportiva

Aplicação web desenvolvida em **ASP.NET Core MVC (.NET 10.0)** e **Azure Cosmos DB (NoSQL)** para gestão completa de elenco, controle de presença em partidas, prancheta tática para Futebol Society (Fut9) e ranking de estatísticas da temporada.

🔗 **Aplicação em Produção (Azure):** [https://apcef-al-futebol-livre-cshpg7hegthdckgf.centralus-01.azurewebsites.net](https://apcef-al-futebol-livre-cshpg7hegthdckgf.centralus-01.azurewebsites.net)

---

## 🛠️ Tecnologias Utilizadas
* **Back-end:** C#, .NET 10.0, ASP.NET Core MVC
* **Front-end:** Razor Views, HTML5, CSS3, Bootstrap 5, JavaScript (ES6)
* **Banco de Dados:** Azure Cosmos DB (API para NoSQL)
* **Cloud & Deploy:** Microsoft Azure App Service (Windows / .NET 10 LTS)

---

## ⚙️ Funcionalidades Principais
1. **Gestão de Atletas (CRUD):** Cadastro, edição, ativação/inativação, posição em campo e numeração de camisa.
2. **Lista de Presença por Data:** Controle de confirmação dos atletas por partida com geração automática de lista formatada para compartilhamento via **WhatsApp**.
3. **Prancheta Tática Interativa (Fut9):** Campo visual com 1 goleiro + 8 jogadores de linha, suporte a **9 esquemas táticos** (`2-4-2`, `1-5-2`, `3-3-2`, `3-4-1`, `1-6-1`, `4-3-1`, `1-4-3`, `2-3-3`, `3-2-3`), algoritmo de auto-escalação por posição e exportação da escalação oficial.
4. **Estatísticas e Rankings:** Contabilização de gols, assistências, partidas jogadas e participações diretas (`G+A`) com destaque dinâmico para artilheiro e líder de assistências.

---

## 🏗️ Arquitetura e Otimização em Nuvem (FinOps)
Para manter a operação 100% dentro da camada gratuita do Microsoft Azure (**Free Tier**), o projeto utiliza o padrão **Single-Container / Document Discriminator** no Cosmos DB: documentos de atletas e registros de estatísticas compartilham o mesmo contêiner lógico diferenciados pela propriedade `"tipo"` (`"atleta"` vs `"estatistica"`), mantendo o consumo abaixo do limite gratuito de 1.000 RU/s sem perda de performance ou tipagem.

---

## 🚀 Como Executar Localmente
1. Clone este repositório:
   ```bash
   git clone [https://github.com/fer-Infnet/ApcefFutebolLivre.git](https://github.com/fer-Infnet/ApcefFutebolLivre.git)