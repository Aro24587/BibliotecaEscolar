-- =====================================================
-- Sistema de Gestão de Biblioteca Escolar
-- Script SQL para MySQL (XAMPP)
-- =====================================================

-- Criar a base de dados
CREATE DATABASE IF NOT EXISTS biblioteca_escolar 
CHARACTER SET utf8mb4 
COLLATE utf8mb4_unicode_ci;

USE biblioteca_escolar;

-- =====================================================
-- TABELA: utilizadores
-- Guarda informações dos alunos/utilizadores da biblioteca
-- =====================================================
CREATE TABLE IF NOT EXISTS utilizadores (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    turma VARCHAR(20) NOT NULL,
    contacto VARCHAR(50),
    data_criacao TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    ativo BOOLEAN DEFAULT TRUE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =====================================================
-- TABELA: livros
-- Guarda informações dos livros da biblioteca
-- =====================================================
CREATE TABLE IF NOT EXISTS livros (
    id INT AUTO_INCREMENT PRIMARY KEY,
    titulo VARCHAR(200) NOT NULL,
    autor VARCHAR(100) NOT NULL,
    ano INT,
    estado ENUM('Disponivel', 'Emprestado') DEFAULT 'Disponivel',
    data_criacao TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    ativo BOOLEAN DEFAULT TRUE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =====================================================
-- TABELA: emprestimos
-- Regista os empréstimos e devoluções de livros
-- =====================================================
CREATE TABLE IF NOT EXISTS emprestimos (
    id INT AUTO_INCREMENT PRIMARY KEY,
    id_livro INT NOT NULL,
    id_utilizador INT NOT NULL,
    data_emprestimo DATE NOT NULL,
    data_devolucao_prevista DATE,
    data_devolucao_real DATE,
    estado ENUM('Ativo', 'Devolvido') DEFAULT 'Ativo',
    observacoes TEXT,
    data_criacao TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (id_livro) REFERENCES livros(id) ON DELETE CASCADE,
    FOREIGN KEY (id_utilizador) REFERENCES utilizadores(id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =====================================================
-- TABELA: usuarios_login (Sistema de Login)
-- Guarda os utilizadores do sistema com níveis de acesso
-- =====================================================
CREATE TABLE IF NOT EXISTS usuarios_login (
    id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    nome_completo VARCHAR(100) NOT NULL,
    email VARCHAR(100),
    nivel_acesso ENUM('Administrador', 'Bibliotecario', 'Utilizador') DEFAULT 'Utilizador',
    ultimo_login DATETIME,
    ativo BOOLEAN DEFAULT TRUE,
    data_criacao TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =====================================================
-- INSERIR DADOS INICIAIS
-- =====================================================

-- Utilizador administrador padrão (password: admin123)
-- A password é guardada com hash MD5 para simplificar
INSERT INTO usuarios_login (username, password_hash, nome_completo, email, nivel_acesso) VALUES
('admin', MD5('admin123'), 'Administrador do Sistema', 'admin@escola.pt', 'Administrador');

-- Utilizador bibliotecário padrão (password: biblio123)
INSERT INTO usuarios_login (username, password_hash, nome_completo, email, nivel_acesso) VALUES
('bibliotecario', MD5('biblio123'), 'Bibliotecário', 'biblio@escola.pt', 'Bibliotecario');

-- Alguns utilizadores de exemplo
INSERT INTO utilizadores (nome, turma, contacto) VALUES
('Ana Silva', '10ºA', '912345678'),
('Bruno Santos', '10ºB', '923456789'),
('Carla Oliveira', '11ºA', '934567890'),
('David Pereira', '11ºB', '945678901'),
('Elena Costa', '12ºA', '956789012');

-- Alguns livros de exemplo
INSERT INTO livros (titulo, autor, ano, estado) VALUES
('Dom Quixote', 'Miguel de Cervantes', 1605, 'Disponivel'),
('Os Lusíadas', 'Luís de Camões', 1572, 'Disponivel'),
('O Principezinho', 'Antoine de Saint-Exupéry', 1943, 'Emprestado'),
('1984', 'George Orwell', 1949, 'Disponivel'),
('O Alquimista', 'Paulo Coelho', 1988, 'Disponivel'),
('A Metamorfose', 'Franz Kafka', 1915, 'Emprestado'),
('Harry Potter e a Pedra Filosofal', 'J.K. Rowling', 1997, 'Disponivel'),
('O Senhor dos Anéis', 'J.R.R. Tolkien', 1954, 'Disponivel');

-- Alguns empréstimos de exemplo
INSERT INTO emprestimos (id_livro, id_utilizador, data_emprestimo, data_devolucao_prevista, estado) VALUES
(3, 1, '2025-01-15', '2025-02-15', 'Ativo'),
(6, 3, '2025-01-20', '2025-02-20', 'Ativo');

-- Atualizar estado dos livros emprestados
UPDATE livros SET estado = 'Emprestado' WHERE id IN (3, 6);

-- =====================================================
-- VIEWS ÚTEIS
-- =====================================================

-- View para ver todos os empréstimos ativos com detalhes
CREATE OR REPLACE VIEW vw_emprestimos_ativos AS
SELECT 
    e.id AS id_emprestimo,
    l.titulo AS titulo_livro,
    l.autor AS autor_livro,
    u.nome AS nome_utilizador,
    u.turma AS turma_utilizador,
    e.data_emprestimo,
    e.data_devolucao_prevista,
    DATEDIFF(CURDATE(), e.data_devolucao_prevista) AS dias_atraso
FROM emprestimos e
INNER JOIN livros l ON e.id_livro = l.id
INNER JOIN utilizadores u ON e.id_utilizador = u.id
WHERE e.estado = 'Ativo';

-- View para estatísticas de empréstimos por livro
CREATE OR REPLACE VIEW vw_livros_mais_emprestados AS
SELECT 
    l.id,
    l.titulo,
    l.autor,
    COUNT(e.id) AS total_emprestimos
FROM livros l
LEFT JOIN emprestimos e ON l.id = e.id_livro AND e.estado = 'Devolvido'
WHERE l.ativo = TRUE
GROUP BY l.id, l.titulo, l.autor
ORDER BY total_emprestimos DESC;
