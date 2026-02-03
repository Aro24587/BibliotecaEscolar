Imports MySql.Data.MySqlClient

''' <summary>
''' Formulário de Gestão de Utilizadores (Alunos)
''' Permite inserir, editar, eliminar e listar utilizadores da biblioteca
''' </summary>
Public Class FrmUtilizadores

    ' Variável para controlar o modo (Inserir ou Editar)
    Private modoEdicao As Boolean = False
    Private idEdicao As Integer = 0

    ''' <summary>
    ''' Evento de carregamento do formulário
    ''' </summary>
    Private Sub FrmUtilizadores_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configurar o formulário
        Me.Text = "Gestão de Utilizadores"
        Me.StartPosition = FormStartPosition.CenterScreen

        ' Carregar os dados na grelha
        CarregarUtilizadores()

        ' Limpar os campos
        LimparCampos()

        ' Configurar o modo inicial
        ModoInserir()
    End Sub

    ''' <summary>
    ''' Carrega todos os utilizadores na DataGridView
    ''' </summary>
    Private Sub CarregarUtilizadores()
        Try
            Dim sql As String = "SELECT id, nome, turma, contacto, data_criacao FROM utilizadores WHERE ativo = TRUE ORDER BY nome"
            Dim dt As DataTable = ConexaoBD.ExecutarConsulta(sql, Nothing)

            dgvUtilizadores.DataSource = dt

            ' Configurar cabeçalhos das colunas
            dgvUtilizadores.Columns("id").HeaderText = "ID"
            dgvUtilizadores.Columns("id").Width = 50
            dgvUtilizadores.Columns("nome").HeaderText = "Nome"
            dgvUtilizadores.Columns("nome").Width = 200
            dgvUtilizadores.Columns("turma").HeaderText = "Turma"
            dgvUtilizadores.Columns("turma").Width = 80
            dgvUtilizadores.Columns("contacto").HeaderText = "Contacto"
            dgvUtilizadores.Columns("contacto").Width = 120
            dgvUtilizadores.Columns("data_criacao").HeaderText = "Data Criação"
            dgvUtilizadores.Columns("data_criacao").Width = 120

            lblTotal.Text = "Total: " & dt.Rows.Count & " utilizador(es)"
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar utilizadores: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Botão Guardar - Insere ou atualiza um utilizador
    ''' </summary>
    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        ' Validar campos obrigatórios
        If String.IsNullOrWhiteSpace(txtNome.Text) Then
            MessageBox.Show("O nome é obrigatório.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNome.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtTurma.Text) Then
            MessageBox.Show("A turma é obrigatória.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtTurma.Focus()
            Return
        End If

        Try
            If modoEdicao Then
                ' Modo Edição - Atualizar
                AtualizarUtilizador()
            Else
                ' Modo Inserção - Novo
                InserirUtilizador()
            End If
        Catch ex As Exception
            MessageBox.Show("Erro: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Insere um novo utilizador na base de dados
    ''' </summary>
    Private Sub InserirUtilizador()
        Dim sql As String = "INSERT INTO utilizadores (nome, turma, contacto) VALUES (@nome, @turma, @contacto)"

        Dim parametros As New List(Of MySqlParameter) From {
            New MySqlParameter("@nome", txtNome.Text.Trim()),
            New MySqlParameter("@turma", txtTurma.Text.Trim()),
            New MySqlParameter("@contacto", txtContacto.Text.Trim())
        }

        ConexaoBD.ExecutarComando(sql, parametros)

        MessageBox.Show("Utilizador inserido com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Recarregar dados e limpar campos
        CarregarUtilizadores()
        LimparCampos()
    End Sub

    ''' <summary>
    ''' Atualiza um utilizador existente
    ''' </summary>
    Private Sub AtualizarUtilizador()
        Dim sql As String = "UPDATE utilizadores SET nome = @nome, turma = @turma, contacto = @contacto WHERE id = @id"

        Dim parametros As New List(Of MySqlParameter) From {
            New MySqlParameter("@nome", txtNome.Text.Trim()),
            New MySqlParameter("@turma", txtTurma.Text.Trim()),
            New MySqlParameter("@contacto", txtContacto.Text.Trim()),
            New MySqlParameter("@id", idEdicao)
        }

        ConexaoBD.ExecutarComando(sql, parametros)

        MessageBox.Show("Utilizador atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Recarregar dados e voltar ao modo inserção
        CarregarUtilizadores()
        LimparCampos()
        ModoInserir()
    End Sub

    ''' <summary>
    ''' Botão Eliminar - Remove um utilizador (soft delete)
    ''' </summary>
    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If Not modoEdicao Then
            MessageBox.Show("Selecione um utilizador para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Verificar se o utilizador tem empréstimos ativos
        If TemEmprestimosAtivos(idEdicao) Then
            MessageBox.Show("Não é possível eliminar este utilizador porque tem empréstimos ativos.", 
                          "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim resultado As DialogResult = MessageBox.Show("Tem certeza que deseja eliminar este utilizador?", 
                                                       "Confirmar Eliminação", 
                                                       MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If resultado = DialogResult.Yes Then
            Try
                Dim sql As String = "UPDATE utilizadores SET ativo = FALSE WHERE id = @id"
                Dim parametros As New List(Of MySqlParameter) From {
                    New MySqlParameter("@id", idEdicao)
                }

                ConexaoBD.ExecutarComando(sql, parametros)

                MessageBox.Show("Utilizador eliminado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)

                CarregarUtilizadores()
                LimparCampos()
                ModoInserir()
            Catch ex As Exception
                MessageBox.Show("Erro ao eliminar: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ''' <summary>
    ''' Verifica se um utilizador tem empréstimos ativos
    ''' </summary>
    Private Function TemEmprestimosAtivos(idUtilizador As Integer) As Boolean
        Dim sql As String = "SELECT COUNT(*) FROM emprestimos WHERE id_utilizador = @id_utilizador AND estado = 'Ativo'"
        Dim parametros As New List(Of MySqlParameter) From {
            New MySqlParameter("@id_utilizador", idUtilizador)
        }

        Dim resultado As Object = ConexaoBD.ExecutarScalar(sql, parametros)
        Return Convert.ToInt32(resultado) > 0
    End Function

    ''' <summary>
    ''' Botão Limpar - Limpa os campos do formulário
    ''' </summary>
    Private Sub btnLimpar_Click(sender As Object, e As EventArgs) Handles btnLimpar.Click
        LimparCampos()
        ModoInserir()
    End Sub

    ''' <summary>
    ''' Clique na grelha - Seleciona um utilizador para edição
    ''' </summary>
    Private Sub dgvUtilizadores_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUtilizadores.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvUtilizadores.Rows(e.RowIndex)

            idEdicao = Convert.ToInt32(row.Cells("id").Value)
            txtNome.Text = row.Cells("nome").Value.ToString()
            txtTurma.Text = row.Cells("turma").Value.ToString()
            txtContacto.Text = row.Cells("contacto").Value.ToString()

            ModoEditar()
        End If
    End Sub

    ''' <summary>
    ''' Botão Pesquisar - Procura utilizadores por nome
    ''' </summary>
    Private Sub btnPesquisar_Click(sender As Object, e As EventArgs) Handles btnPesquisar.Click
        Try
            Dim sql As String = "SELECT id, nome, turma, contacto, data_criacao FROM utilizadores WHERE ativo = TRUE AND nome LIKE @pesquisa ORDER BY nome"
            Dim parametros As New List(Of MySqlParameter) From {
                New MySqlParameter("@pesquisa", "%" & txtPesquisa.Text.Trim() & "%")
            }

            Dim dt As DataTable = ConexaoBD.ExecutarConsulta(sql, parametros)
            dgvUtilizadores.DataSource = dt
            lblTotal.Text = "Total: " & dt.Rows.Count & " utilizador(es)"
        Catch ex As Exception
            MessageBox.Show("Erro ao pesquisar: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Limpa todos os campos do formulário
    ''' </summary>
    Private Sub LimparCampos()
        txtNome.Clear()
        txtTurma.Clear()
        txtContacto.Clear()
        txtPesquisa.Clear()
        idEdicao = 0
    End Sub

    ''' <summary>
    ''' Configura o formulário para o modo Inserir
    ''' </summary>
    Private Sub ModoInserir()
        modoEdicao = False
        lblModo.Text = "Modo: Inserir"
        lblModo.ForeColor = Color.DarkGreen
        btnGuardar.Text = "💾 Guardar"
        btnGuardar.BackColor = Color.DarkGreen
        btnEliminar.Enabled = False

        ' Limpar seleção da grelha
        dgvUtilizadores.ClearSelection()
    End Sub

    ''' <summary>
    ''' Configura o formulário para o modo Editar
    ''' </summary>
    Private Sub ModoEditar()
        modoEdicao = True
        lblModo.Text = "Modo: Editar (ID: " & idEdicao & ")"
        lblModo.ForeColor = Color.DarkBlue
        btnGuardar.Text = "🔄 Atualizar"
        btnGuardar.BackColor = Color.DarkBlue
        btnEliminar.Enabled = True
    End Sub

    ''' <summary>
    ''' Fechar a conexão quando o formulário é fechado
    ''' </summary>
    Private Sub FrmUtilizadores_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ' Não fechar a conexão aqui porque outros formulários podem estar a usar
    End Sub

End Class
