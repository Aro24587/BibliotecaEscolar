Imports MySql.Data.MySqlClient

''' <summary>
''' Formulário de Gestão de Livros
''' Permite adicionar, editar, remover e pesquisar livros
''' </summary>
Public Class FrmLivros

    ' Variável para controlar o modo (Inserir ou Editar)
    Private modoEdicao As Boolean = False
    Private idEdicao As Integer = 0

    ''' <summary>
    ''' Evento de carregamento do formulário
    ''' </summary>
    Private Sub FrmLivros_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configurar o formulário
        Me.Text = "Gestão de Livros"
        Me.StartPosition = FormStartPosition.CenterScreen

        ' Preencher ComboBox de estado
        cmbEstado.Items.Clear()
        cmbEstado.Items.Add("Disponivel")
        cmbEstado.Items.Add("Emprestado")
        cmbEstado.SelectedIndex = 0

        ' Carregar os dados na grelha
        CarregarLivros()

        ' Limpar os campos
        LimparCampos()

        ' Configurar o modo inicial
        ModoInserir()
    End Sub

    ''' <summary>
    ''' Carrega todos os livros na DataGridView
    ''' </summary>
    Private Sub CarregarLivros()
        Try
            Dim sql As String = "SELECT id, titulo, autor, ano, estado FROM livros WHERE ativo = TRUE ORDER BY titulo"
            Dim dt As DataTable = ConexaoBD.ExecutarConsulta(sql, Nothing)

            dgvLivros.DataSource = dt

            ' Configurar cabeçalhos das colunas
            dgvLivros.Columns("id").HeaderText = "ID"
            dgvLivros.Columns("id").Width = 50
            dgvLivros.Columns("titulo").HeaderText = "Título"
            dgvLivros.Columns("titulo").Width = 250
            dgvLivros.Columns("autor").HeaderText = "Autor"
            dgvLivros.Columns("autor").Width = 180
            dgvLivros.Columns("ano").HeaderText = "Ano"
            dgvLivros.Columns("ano").Width = 60
            dgvLivros.Columns("estado").HeaderText = "Estado"
            dgvLivros.Columns("estado").Width = 90

            ' Colorir linhas conforme o estado
            For Each row As DataGridViewRow In dgvLivros.Rows
                If row.Cells("estado").Value.ToString() = "Emprestado" Then
                    row.DefaultCellStyle.BackColor = Color.LightCoral
                    row.DefaultCellStyle.ForeColor = Color.DarkRed
                Else
                    row.DefaultCellStyle.BackColor = Color.LightGreen
                    row.DefaultCellStyle.ForeColor = Color.DarkGreen
                End If
            Next

            lblTotal.Text = "Total: " & dt.Rows.Count & " livro(s)"
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar livros: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Botão Guardar - Insere ou atualiza um livro
    ''' </summary>
    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        ' Validar campos obrigatórios
        If String.IsNullOrWhiteSpace(txtTitulo.Text) Then
            MessageBox.Show("O título é obrigatório.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtTitulo.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtAutor.Text) Then
            MessageBox.Show("O autor é obrigatório.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAutor.Focus()
            Return
        End If

        ' Validar ano se foi preenchido
        If Not String.IsNullOrWhiteSpace(txtAno.Text) Then
            Dim ano As Integer
            If Not Integer.TryParse(txtAno.Text, ano) OrElse ano < 1000 OrElse ano > DateTime.Now.Year Then
                MessageBox.Show("O ano deve ser um número válido entre 1000 e " & DateTime.Now.Year & ".", 
                              "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtAno.Focus()
                Return
            End If
        End If

        Try
            If modoEdicao Then
                ' Modo Edição - Atualizar
                AtualizarLivro()
            Else
                ' Modo Inserção - Novo
                InserirLivro()
            End If
        Catch ex As Exception
            MessageBox.Show("Erro: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Insere um novo livro na base de dados
    ''' </summary>
    Private Sub InserirLivro()
        Dim sql As String = "INSERT INTO livros (titulo, autor, ano, estado) VALUES (@titulo, @autor, @ano, @estado)"

        Dim parametros As New List(Of MySqlParameter) From {
            New MySqlParameter("@titulo", txtTitulo.Text.Trim()),
            New MySqlParameter("@autor", txtAutor.Text.Trim()),
            New MySqlParameter("@ano", If(String.IsNullOrWhiteSpace(txtAno.Text), DBNull.Value, CObj(Convert.ToInt32(txtAno.Text)))),
            New MySqlParameter("@estado", cmbEstado.SelectedItem.ToString())
        }

        ConexaoBD.ExecutarComando(sql, parametros)

        MessageBox.Show("Livro inserido com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Recarregar dados e limpar campos
        CarregarLivros()
        LimparCampos()
    End Sub

    ''' <summary>
    ''' Atualiza um livro existente
    ''' </summary>
    Private Sub AtualizarLivro()
        ' Verificar se o livro está emprestado e tenta mudar para disponível
        Dim estadoAtual As String = GetEstadoLivro(idEdicao)
        If estadoAtual = "Emprestado" AndAlso cmbEstado.SelectedItem.ToString() = "Disponivel" Then
            ' Verificar se há empréstimo ativo
            If TemEmprestimoAtivo(idEdicao) Then
                MessageBox.Show("Não é possível alterar o estado para 'Disponível' porque o livro está emprestado.", 
                              "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
        End If

        Dim sql As String = "UPDATE livros SET titulo = @titulo, autor = @autor, ano = @ano, estado = @estado WHERE id = @id"

        Dim parametros As New List(Of MySqlParameter) From {
            New MySqlParameter("@titulo", txtTitulo.Text.Trim()),
            New MySqlParameter("@autor", txtAutor.Text.Trim()),
            New MySqlParameter("@ano", If(String.IsNullOrWhiteSpace(txtAno.Text), DBNull.Value, CObj(Convert.ToInt32(txtAno.Text)))),
            New MySqlParameter("@estado", cmbEstado.SelectedItem.ToString()),
            New MySqlParameter("@id", idEdicao)
        }

        ConexaoBD.ExecutarComando(sql, parametros)

        MessageBox.Show("Livro atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Recarregar dados e voltar ao modo inserção
        CarregarLivros()
        LimparCampos()
        ModoInserir()
    End Sub

    ''' <summary>
    ''' Obtém o estado atual de um livro
    ''' </summary>
    Private Function GetEstadoLivro(idLivro As Integer) As String
        Dim sql As String = "SELECT estado FROM livros WHERE id = @id"
        Dim parametros As New List(Of MySqlParameter) From {
            New MySqlParameter("@id", idLivro)
        }

        Dim resultado As Object = ConexaoBD.ExecutarScalar(sql, parametros)
        Return resultado.ToString()
    End Function

    ''' <summary>
    ''' Verifica se um livro tem empréstimo ativo
    ''' </summary>
    Private Function TemEmprestimoAtivo(idLivro As Integer) As Boolean
        Dim sql As String = "SELECT COUNT(*) FROM emprestimos WHERE id_livro = @id_livro AND estado = 'Ativo'"
        Dim parametros As New List(Of MySqlParameter) From {
            New MySqlParameter("@id_livro", idLivro)
        }

        Dim resultado As Object = ConexaoBD.ExecutarScalar(sql, parametros)
        Return Convert.ToInt32(resultado) > 0
    End Function

    ''' <summary>
    ''' Botão Eliminar - Remove um livro (soft delete)
    ''' </summary>
    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If Not modoEdicao Then
            MessageBox.Show("Selecione um livro para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Verificar se o livro está emprestado
        If cmbEstado.SelectedItem.ToString() = "Emprestado" Then
            MessageBox.Show("Não é possível eliminar um livro que está emprestado.", 
                          "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim resultado As DialogResult = MessageBox.Show("Tem certeza que deseja eliminar este livro?", 
                                                       "Confirmar Eliminação", 
                                                       MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If resultado = DialogResult.Yes Then
            Try
                Dim sql As String = "UPDATE livros SET ativo = FALSE WHERE id = @id"
                Dim parametros As New List(Of MySqlParameter) From {
                    New MySqlParameter("@id", idEdicao)
                }

                ConexaoBD.ExecutarComando(sql, parametros)

                MessageBox.Show("Livro eliminado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)

                CarregarLivros()
                LimparCampos()
                ModoInserir()
            Catch ex As Exception
                MessageBox.Show("Erro ao eliminar: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ''' <summary>
    ''' Botão Limpar - Limpa os campos do formulário
    ''' </summary>
    Private Sub btnLimpar_Click(sender As Object, e As EventArgs) Handles btnLimpar.Click
        LimparCampos()
        ModoInserir()
    End Sub

    ''' <summary>
    ''' Clique na grelha - Seleciona um livro para edição
    ''' </summary>
    Private Sub dgvLivros_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLivros.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvLivros.Rows(e.RowIndex)

            idEdicao = Convert.ToInt32(row.Cells("id").Value)
            txtTitulo.Text = row.Cells("titulo").Value.ToString()
            txtAutor.Text = row.Cells("autor").Value.ToString()
            txtAno.Text = If(row.Cells("ano").Value Is DBNull.Value, "", row.Cells("ano").Value.ToString())
            cmbEstado.SelectedItem = row.Cells("estado").Value.ToString()

            ModoEditar()
        End If
    End Sub

    ''' <summary>
    ''' Botão Pesquisar - Procura livros por título ou autor
    ''' </summary>
    Private Sub btnPesquisar_Click(sender As Object, e As EventArgs) Handles btnPesquisar.Click
        Try
            Dim sql As String = "SELECT id, titulo, autor, ano, estado FROM livros WHERE ativo = TRUE AND " & 
                              "(titulo LIKE @pesquisa OR autor LIKE @pesquisa) ORDER BY titulo"
            Dim parametros As New List(Of MySqlParameter) From {
                New MySqlParameter("@pesquisa", "%" & txtPesquisa.Text.Trim() & "%")
            }

            Dim dt As DataTable = ConexaoBD.ExecutarConsulta(sql, parametros)
            dgvLivros.DataSource = dt

            ' Colorir linhas conforme o estado
            For Each row As DataGridViewRow In dgvLivros.Rows
                If row.Cells("estado").Value.ToString() = "Emprestado" Then
                    row.DefaultCellStyle.BackColor = Color.LightCoral
                    row.DefaultCellStyle.ForeColor = Color.DarkRed
                Else
                    row.DefaultCellStyle.BackColor = Color.LightGreen
                    row.DefaultCellStyle.ForeColor = Color.DarkGreen
                End If
            Next

            lblTotal.Text = "Total: " & dt.Rows.Count & " livro(s)"
        Catch ex As Exception
            MessageBox.Show("Erro ao pesquisar: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Limpa todos os campos do formulário
    ''' </summary>
    Private Sub LimparCampos()
        txtTitulo.Clear()
        txtAutor.Clear()
        txtAno.Clear()
        cmbEstado.SelectedIndex = 0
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
        dgvLivros.ClearSelection()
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

End Class
