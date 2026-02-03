Imports MySql.Data.MySqlClient

''' <summary>
''' Formulário de Gestão de Empréstimos
''' Permite registar empréstimos, devoluções e ver livros emprestados
''' </summary>
Public Class FrmEmprestimos

    ' Variável para controlar o modo (Novo Empréstimo ou Devolução)
    Private modoEdicao As Boolean = False
    Private idEmprestimo As Integer = 0

    ''' <summary>
    ''' Evento de carregamento do formulário
    ''' </summary>
    Private Sub FrmEmprestimos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configurar o formulário
        Me.Text = "Gestão de Empréstimos"
        Me.StartPosition = FormStartPosition.CenterScreen

        ' Preencher ComboBoxes
        CarregarLivrosDisponiveis()
        CarregarUtilizadores()

        ' Configurar datas
        dtpDataEmprestimo.Value = DateTime.Now
        dtpDataDevolucao.Value = DateTime.Now.AddDays(15) ' Padrão: 15 dias

        ' Carregar lista de empréstimos
        CarregarEmprestimos()

        ' Configurar o modo inicial
        ModoNovoEmprestimo()
    End Sub

    ''' <summary>
    ''' Carrega os livros disponíveis no ComboBox
    ''' </summary>
    Private Sub CarregarLivrosDisponiveis()
        Try
            Dim sql As String = "SELECT id, CONCAT(titulo, ' - ', autor) AS descricao FROM livros WHERE estado = 'Disponivel' AND ativo = TRUE ORDER BY titulo"
            Dim dt As DataTable = ConexaoBD.ExecutarConsulta(sql, Nothing)

            cmbLivro.DataSource = dt
            cmbLivro.DisplayMember = "descricao"
            cmbLivro.ValueMember = "id"

            If dt.Rows.Count = 0 Then
                cmbLivro.Enabled = False
            Else
                cmbLivro.Enabled = True
            End If
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar livros: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Carrega todos os utilizadores no ComboBox
    ''' </summary>
    Private Sub CarregarUtilizadores()
        Try
            Dim sql As String = "SELECT id, CONCAT(nome, ' (', turma, ')') AS descricao FROM utilizadores WHERE ativo = TRUE ORDER BY nome"
            Dim dt As DataTable = ConexaoBD.ExecutarConsulta(sql, Nothing)

            cmbUtilizador.DataSource = dt
            cmbUtilizador.DisplayMember = "descricao"
            cmbUtilizador.ValueMember = "id"

            If dt.Rows.Count = 0 Then
                cmbUtilizador.Enabled = False
            Else
                cmbUtilizador.Enabled = True
            End If
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar utilizadores: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Carrega todos os empréstimos na DataGridView
    ''' </summary>
    Private Sub CarregarEmprestimos()
        Try
            Dim sql As String = "SELECT e.id, l.titulo, u.nome, u.turma, e.data_emprestimo, " & 
                              "e.data_devolucao_prevista, e.data_devolucao_real, e.estado " & 
                              "FROM emprestimos e " & 
                              "INNER JOIN livros l ON e.id_livro = l.id " & 
                              "INNER JOIN utilizadores u ON e.id_utilizador = u.id " & 
                              "ORDER BY e.data_emprestimo DESC"
            Dim dt As DataTable = ConexaoBD.ExecutarConsulta(sql, Nothing)

            dgvEmprestimos.DataSource = dt

            ' Configurar cabeçalhos das colunas
            dgvEmprestimos.Columns("id").HeaderText = "ID"
            dgvEmprestimos.Columns("id").Width = 50
            dgvEmprestimos.Columns("titulo").HeaderText = "Livro"
            dgvEmprestimos.Columns("titulo").Width = 200
            dgvEmprestimos.Columns("nome").HeaderText = "Utilizador"
            dgvEmprestimos.Columns("nome").Width = 150
            dgvEmprestimos.Columns("turma").HeaderText = "Turma"
            dgvEmprestimos.Columns("turma").Width = 60
            dgvEmprestimos.Columns("data_emprestimo").HeaderText = "Data Empréstimo"
            dgvEmprestimos.Columns("data_emprestimo").Width = 100
            dgvEmprestimos.Columns("data_devolucao_prevista").HeaderText = "Devolução Prevista"
            dgvEmprestimos.Columns("data_devolucao_prevista").Width = 100
            dgvEmprestimos.Columns("data_devolucao_real").HeaderText = "Devolução Real"
            dgvEmprestimos.Columns("data_devolucao_real").Width = 100
            dgvEmprestimos.Columns("estado").HeaderText = "Estado"
            dgvEmprestimos.Columns("estado").Width = 80

            ' Colorir linhas conforme o estado
            For Each row As DataGridViewRow In dgvEmprestimos.Rows
                If row.Cells("estado").Value.ToString() = "Ativo" Then
                    row.DefaultCellStyle.BackColor = Color.LightYellow
                    row.DefaultCellStyle.ForeColor = Color.DarkOrange
                Else
                    row.DefaultCellStyle.BackColor = Color.LightGreen
                    row.DefaultCellStyle.ForeColor = Color.DarkGreen
                End If
            Next

            lblTotal.Text = "Total: " & dt.Rows.Count & " empréstimo(s)"

            ' Contar ativos
            Dim ativos As Integer = 0
            For Each row As DataRow In dt.Rows
                If row("estado").ToString() = "Ativo" Then
                    ativos += 1
                End If
            Next
            lblAtivos.Text = "Ativos: " & ativos
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar empréstimos: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Botão Registar Empréstimo
    ''' </summary>
    Private Sub btnRegistarEmprestimo_Click(sender As Object, e As EventArgs) Handles btnRegistarEmprestimo.Click
        ' Validar seleções
        If cmbLivro.SelectedValue Is Nothing Then
            MessageBox.Show("Selecione um livro.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If cmbUtilizador.SelectedValue Is Nothing Then
            MessageBox.Show("Selecione um utilizador.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Validar datas
        If dtpDataDevolucao.Value < dtpDataEmprestimo.Value Then
            MessageBox.Show("A data de devolução não pode ser anterior à data de empréstimo.", 
                          "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ' Inserir o empréstimo
            Dim sql As String = "INSERT INTO emprestimos (id_livro, id_utilizador, data_emprestimo, data_devolucao_prevista, estado) " & 
                              "VALUES (@id_livro, @id_utilizador, @data_emprestimo, @data_devolucao_prevista, 'Ativo')"

            Dim parametros As New List(Of MySqlParameter) From {
                New MySqlParameter("@id_livro", Convert.ToInt32(cmbLivro.SelectedValue)),
                New MySqlParameter("@id_utilizador", Convert.ToInt32(cmbUtilizador.SelectedValue)),
                New MySqlParameter("@data_emprestimo", dtpDataEmprestimo.Value.Date),
                New MySqlParameter("@data_devolucao_prevista", dtpDataDevolucao.Value.Date)
            }

            ConexaoBD.ExecutarComando(sql, parametros)

            ' Atualizar estado do livro para Emprestado
            AtualizarEstadoLivro(Convert.ToInt32(cmbLivro.SelectedValue), "Emprestado")

            MessageBox.Show("Empréstimo registado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Recarregar dados
            CarregarLivrosDisponiveis()
            CarregarEmprestimos()
            LimparCampos()
        Catch ex As Exception
            MessageBox.Show("Erro ao registar empréstimo: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Botão Registar Devolução
    ''' </summary>
    Private Sub btnRegistarDevolucao_Click(sender As Object, e As EventArgs) Handles btnRegistarDevolucao.Click
        If Not modoEdicao Then
            MessageBox.Show("Selecione um empréstimo ativo na lista para registar a devolução.", 
                          "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ' Atualizar o empréstimo
            Dim sql As String = "UPDATE emprestimos SET estado = 'Devolvido', data_devolucao_real = NOW() WHERE id = @id"
            Dim parametros As New List(Of MySqlParameter) From {
                New MySqlParameter("@id", idEmprestimo)
            }

            ConexaoBD.ExecutarComando(sql, parametros)

            ' Atualizar estado do livro para Disponivel
            Dim idLivro As Integer = GetIdLivroDoEmprestimo(idEmprestimo)
            AtualizarEstadoLivro(idLivro, "Disponivel")

            MessageBox.Show("Devolução registada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Recarregar dados
            CarregarLivrosDisponiveis()
            CarregarEmprestimos()
            ModoNovoEmprestimo()
        Catch ex As Exception
            MessageBox.Show("Erro ao registar devolução: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Obtém o ID do livro associado a um empréstimo
    ''' </summary>
    Private Function GetIdLivroDoEmprestimo(idEmp As Integer) As Integer
        Dim sql As String = "SELECT id_livro FROM emprestimos WHERE id = @id"
        Dim parametros As New List(Of MySqlParameter) From {
            New MySqlParameter("@id", idEmp)
        }

        Dim resultado As Object = ConexaoBD.ExecutarScalar(sql, parametros)
        Return Convert.ToInt32(resultado)
    End Function

    ''' <summary>
    ''' Atualiza o estado de um livro
    ''' </summary>
    Private Sub AtualizarEstadoLivro(idLivro As Integer, estado As String)
        Dim sql As String = "UPDATE livros SET estado = @estado WHERE id = @id"
        Dim parametros As New List(Of MySqlParameter) From {
            New MySqlParameter("@estado", estado),
            New MySqlParameter("@id", idLivro)
        }

        ConexaoBD.ExecutarComando(sql, parametros)
    End Sub

    ''' <summary>
    ''' Botão Limpar
    ''' </summary>
    Private Sub btnLimpar_Click(sender As Object, e As EventArgs) Handles btnLimpar.Click
        LimparCampos()
        ModoNovoEmprestimo()
    End Sub

    ''' <summary>
    ''' Clique na grelha - Seleciona um empréstimo para devolução
    ''' </summary>
    Private Sub dgvEmprestimos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvEmprestimos.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvEmprestimos.Rows(e.RowIndex)
            Dim estado As String = row.Cells("estado").Value.ToString()

            If estado = "Ativo" Then
                idEmprestimo = Convert.ToInt32(row.Cells("id").Value)
                lblEmprestimoSelecionado.Text = "Empréstimo Selecionado: ID " & idEmprestimo & " - " & row.Cells("titulo").Value.ToString()
                btnRegistarDevolucao.Enabled = True
                modoEdicao = True
            Else
                MessageBox.Show("Este empréstimo já foi devolvido.", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If
    End Sub

    ''' <summary>
    ''' Botão Ver Empréstimos Ativos
    ''' </summary>
    Private Sub btnVerAtivos_Click(sender As Object, e As EventArgs) Handles btnVerAtivos.Click
        Try
            Dim sql As String = "SELECT e.id, l.titulo, u.nome, u.turma, e.data_emprestimo, " & 
                              "e.data_devolucao_prevista, e.estado " & 
                              "FROM emprestimos e " & 
                              "INNER JOIN livros l ON e.id_livro = l.id " & 
                              "INNER JOIN utilizadores u ON e.id_utilizador = u.id " & 
                              "WHERE e.estado = 'Ativo' ORDER BY e.data_devolucao_prevista"
            Dim dt As DataTable = ConexaoBD.ExecutarConsulta(sql, Nothing)

            dgvEmprestimos.DataSource = dt
            lblTotal.Text = "Total: " & dt.Rows.Count & " empréstimo(s) ativo(s)"
        Catch ex As Exception
            MessageBox.Show("Erro: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Botão Ver Todos
    ''' </summary>
    Private Sub btnVerTodos_Click(sender As Object, e As EventArgs) Handles btnVerTodos.Click
        CarregarEmprestimos()
    End Sub

    ''' <summary>
    ''' Limpa os campos do formulário
    ''' </summary>
    Private Sub LimparCampos()
        dtpDataEmprestimo.Value = DateTime.Now
        dtpDataDevolucao.Value = DateTime.Now.AddDays(15)
        idEmprestimo = 0
        lblEmprestimoSelecionado.Text = "Empréstimo Selecionado: Nenhum"
    End Sub

    ''' <summary>
    ''' Configura o formulário para o modo Novo Empréstimo
    ''' </summary>
    Private Sub ModoNovoEmprestimo()
        modoEdicao = False
        grpNovoEmprestimo.Enabled = True
        btnRegistarDevolucao.Enabled = False
        btnRegistarEmprestimo.Enabled = True

        ' Limpar seleção da grelha
        dgvEmprestimos.ClearSelection()
    End Sub

End Class
