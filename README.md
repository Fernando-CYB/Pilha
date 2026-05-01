# 📚 Sistema de Pilha com Objetos - C#

Aplicação Console desenvolvida para praticar **estrutura de dados (Pilha)** utilizando **Programação Orientada a Objetos em C#**.

O sistema permite inserir, remover e visualizar elementos em uma pilha implementada manualmente com **listas encadeadas**.

---

## 📌 Funcionalidades

- Inserção de elementos na pilha (*Push*)
- Remoção de elementos da pilha (*Pop*)
- Consulta do elemento no topo
- Listagem de todos os elementos da pilha
- Verificação de pilha vazia
- Menu interativo via console

---

## 🛠️ Tecnologias Utilizadas

- C#
- .NET
- Console Application

---

## 🧠 Conceitos Aplicados

- Programação Orientada a Objetos
- Estrutura de Dados (**Pilha - LIFO**)
- Lista Encadeada
- Manipulação de referências
- Encapsulamento
- Métodos com `ref`
- Estruturas condicionais (`if`, `switch`)
- Laços de repetição (`while`, `do-while`)
- Interação com usuário via `Console`

---

## ⚙️ Estrutura do Código

### 🔹 Classe `Pilha`

Responsável por representar cada nó da pilha.

**Atributos:**
- `info` → valor armazenado
- `next` → referência para o próximo elemento

**Métodos:**

- `Push(int n, ref Pilha TOPO)`  
  Insere um novo elemento no topo da pilha.

- `Pop(ref Pilha TOPO)`  
  Remove o elemento do topo da pilha.

- `Consultar(Pilha TOPO)`  
  Mostra o elemento que está no topo.

- `Listar(Pilha TOPO)`  
  Exibe todos os elementos da pilha.

---

### 🔹 Classe `Program`

Contém o menu principal que permite interação com o usuário.

**Opções disponíveis:**

1. Inserir elemento  
2. Remover elemento  
3. Consultar topo  
4. Listar pilha  
5. Sair  

---

## 🚀 Como executar

```bash
dotnet run
