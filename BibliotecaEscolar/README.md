# Sistema de Gestão de Biblioteca Escolar

Sistema completo em VB.NET Windows Forms com MySQL (XAMPP) para gestão de bibliotecas escolares.

## 📋 Funcionalidades

### ✅ Funcionalidades Implementadas

1. **Sistema de Login com Níveis de Utilizador**
   - Administrador: Acesso total ao sistema
   - Bibliotecário: Gestão de livros, utilizadores e empréstimos
   - Utilizador: Apenas consultas

2. **Gestão de Utilizadores (Alunos)**
   - Inserir novo utilizador
   - Editar dados do utilizador
   - Eliminar utilizador
   - Listar utilizadores
   - Pesquisar por nome

3. **Gestão de Livros**
   - Adicionar livros
   - Editar livros
   - Remover livros
   - Pesquisar por título ou autor
   - Estado do livro (Disponível/Emprestado)

4. **Gestão de Empréstimos**
   - Registar empréstimo de livro
   - Registar devolução
   - Ver lista de livros emprestados
   - Ver empréstimos ativos

5. **Gestão de Utilizadores de Login (Apenas Administradores)**
   - Criar novos utilizadores do sistema
   - Definir níveis de acesso
   - Desativar utilizadores

## 🗄️ Base de Dados

### Configuração do XAMPP

1. Instale o XAMPP
2. Inicie o Apache e o MySQL
3. Aceda ao phpMyAdmin (http://localhost/phpmyadmin)
4. Importe o ficheiro `Database/biblioteca_escolar.sql`

### Credenciais Padrão

| Utilizador | Password | Nível |
|------------|----------|-------|
| admin | admin123 | Administrador |
| bibliotecario | biblio123 | Bibliotecário |

## 🚀 Como Executar

### Requisitos
- Visual Studio 2022 ou superior
- .NET 10.0
- XAMPP (Apache + MySQL)

### Passos

1. Clone ou extraia o projeto
2. Abra o ficheiro `BibliotecaEscolar.slnx` no Visual Studio
3. Certifique-se que o XAMPP está a correr (MySQL na porta 3306)
4. Execute a aplicação (F5)

### Configuração da Ligação

A string de ligação está no ficheiro `ConexaoBD.vb`:
```vb
Private Const CONNECTION_STRING As String = "Server=localhost;Database=biblioteca_escolar;Uid=root;Pwd=;Port=3306;Charset=utf8mb4;"
```

Se necessário, ajuste conforme a sua configuração do XAMPP.

## 📁 Estrutura do Projeto

```
BibliotecaEscolar/
├── ConexaoBD.vb              # Módulo de conexão à base de dados
├── UsuarioAtual.vb           # Módulo com dados do utilizador logado
├── FrmLogin.vb               # Formulário de Login
├── FrmPrincipal.vb           # Formulário Principal (Menu)
├── FrmUtilizadores.vb        # Gestão de Utilizadores (Alunos)
├── FrmLivros.vb              # Gestão de Livros
├── FrmEmprestimos.vb         # Gestão de Empréstimos
├── FrmUsuariosLogin.vb       # Gestão de Utilizadores de Login
├── Database/
│   └── biblioteca_escolar.sql # Script SQL da base de dados
└── My Project/
    └── ...                    # Ficheiros de configuração
```

## 🛡️ Segurança

- As passwords são armazenadas com hash MD5
- Validação de campos obrigatórios
- Controlo de acesso baseado em níveis de utilizador
- Proteção contra eliminação do último administrador

## 📝 Notas

- O sistema utiliza "soft delete" - os registos são marcados como inativos em vez de serem eliminados fisicamente
- Não é possível eliminar utilizadores com empréstimos ativos
- Não é possível eliminar livros que estão emprestados
- Apenas administradores podem gerir utilizadores de login
