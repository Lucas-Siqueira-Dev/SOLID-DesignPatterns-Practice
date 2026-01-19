# SOLID & Design Patterns Practice (C#)

### 🚀 Sobre o Repositório
Este repositório documenta a minha evolução nos estudos de **Princípios de Design (SOLID)** e **Design Patterns** aplicados em C#. O objetivo aqui é registrar a transição de implementações teóricas isoladas para uma aplicação sistêmica e integrada.

### 📂 Estrutura do Projeto

O repositório está organizado em módulos que acompanham a linha de aprendizado:

#### 1. Práticas Iniciais (Princípios Atômicos)
Pastas focadas na refatoração e aplicação individual dos princípios:
* **SRP (Single Responsibility Principle):** Separação de responsabilidades em classes distintas.
* **OCP (Open/Closed Principle):** Uso de abstrações para permitir extensão sem alteração do código original.
* **LSP (Liskov Substitution Principle):** Garantia de que classes derivadas possam substituir suas bases sem efeitos colaterais.

> **Nota:** Os princípios **ISP (I)** e **DIP (D)** não possuem pastas exclusivas porque foram integrados de forma transversal ao longo do progresso. A segregação de interfaces e a inversão de dependência tornaram-se práticas padrão na arquitetura a partir do estudo de substituição de Liskov.

#### 2. Library Challenge (Integração de Conceitos)
Aqui todos os conceitos SOLID convergem com padrões de projeto comportamentais e criacionais:
* **Strategy Pattern:** Implementado para flexibilizar algoritmos de notificação e cálculos.
* **Factory Method:** Utilizado para centralizar a criação de tipos de itens (Livros, Ebooks, etc.).
* **Injeção de Dependência:** Aplicação prática do DIP para garantir o **Baixo Acoplamento** entre os motores de regra e as interfaces de serviço.

### 🛠️ Tecnologias e Padrões Técnicos
* **Linguagem:** C# (.NET).
* **Encapsulamento:** Uso rigoroso de modificadores de acesso (`private`, `readonly`) para proteger o estado das classes.
* **Imutabilidade:** Dependências injetadas via construtor para garantir a integridade do ciclo de vida dos objetos.

### 💻 Como Executar
Para rodar o projeto de integração principal:
1. Navegue até a pasta: `cd Library_SOLID_Challenge`
2. Execute o comando: `dotnet run`
