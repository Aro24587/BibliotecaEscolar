Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text

''' <summary>
''' Formulário de Gestão de Utilizadores de Login
''' Permite gerir os utilizadores que acedem ao sistema (apenas Administradores)
''' </summary>
Public Class FrmUsuariosLogin

    ' Variável para controlar o modo (Inserir ou Editar)
    Private modoEdicao As Boolean = False
    Private idEdicao As Integer = 0

    ''' <summary>
    ''' Evento de carregamento do formulário
    ''' </summary>
    Private Sub FrmUsuariosLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configurar o formulário
        Me.Text = "Gestão de Utilizadores de Login"
        Me.StartPosition = FormStartPosition.CenterScreen

        ' Preencher ComboBox de níveis
        cmbNivel.Items.Clear()
        cmbNivel.Items.Add("Administrador")
        cmbNivel.Items.Add("Bibliotecario")
        cmbNivel.Items.Add("Utilizador")
        cmbNivel.SelectedIndex = 2 ' Padrão: Utilizador

        ' Carregar os dados na grelha
        CarregarUsuarios()

        ' Limpar os campos
        LimparCampos()

        ' Configurar o modo inicial
        ModoInserir()
    End Sub

    ''' <summary>
    ''' Carrega todos os utilizadores de login na DataGridView
    ''' </summary>
    Private Sub CarregarUsuarios()
        Try
            Dim sql As String = "SELECT id, username, nome_completo, email, nivel_acesso, ultimo_login, ativo FROM usuarios_login ORDER BY nome_completo"
            Dim dt As DataTable = ConexaoBD.ExecutarConsulta(sql, Nothing)

            dgvUsuarios.DataSource = dt

            ' Configurar cabeçalhos das colunas
            dgvUsuarios.Columns("id").HeaderText = "ID"
            dgvUsuarios.Columns("id").Width = 40
            dgvUsuarios.Columns("username").HeaderText = "Username"
            dgvUsuarios.Columns("username").Width = 100
            dgvUsuarios.Columns("nome_completo").HeaderText = "Nome Completo"
            dgvUsuarios.Columns("nome_completo").Width = 180
            dgvUsuarios.Columns("email").HeaderText = "Email"
            dgvUsuarios.Columns("email").Width = 150
            dgvUsuarios.Columns("nivel_acesso").HeaderText = "Nível"
            dgvUsuarios.Columns("nivel_acesso").Width = 90
            dgvUsuarios.Columns("ultimo_login").HeaderText = "Último Login"
            dgvUsuarios.Columns("ultimo_login").Width = 120
            dgvUsuarios.Columns("ativo").HeaderText = "Ativo"
            dgvUsuarios.Columns("ativo").Width = 50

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
        If String.IsNullOrWhiteSpace(txtUsername.Text) Then
            MessageBox.Show("O nome de utilizador é obrigatório.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtNomeCompleto.Text) Then
            MessageBox.Show("O nome completo é obrigatório.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNomeCompleto.Focus()
            Return
        End If

        If Not modoEdicao Then
            ' No modo inserção, a password é obrigatória
            If String.IsNullOrWhiteSpace(txtPassword.Text) Then
                MessageBox.Show("A password é obrigatória.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPassword.Focus()
                Return
            End If

            If txtPassword.Text.Length < 6 Then
                MessageBox.Show("A password deve ter pelo menos 6 caracteres.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPassword.Focus()
                Return
            End If
        End If

        ' Validar username (apenas letras, números e underscore)
        If Not System.Text.RegularExpressions.Regex.IsMatch(txtUsername.Text.Trim(), "^[a-zA-Z0-9_]+$") Then
            MessageBox.Show("O nome de utilizador só pode conter letras, números e underscore.", 
                          "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Return
        End If

        Try
            If modoEdicao Then
                ' Modo Edição - Atualizar
                AtualizarUsuario()
            Else
                ' Modo Inserção - Novo
                InserirUsuario()
            End If
        Catch ex As Exception
            MessageBox.Show("Erro: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Insere um novo utilizador na base de dados
    ''' </summary>
    Private Sub InserirUsuario()
        ' Verificar se o username já existe
        If UsernameExiste(txtUsername.Text.Trim()) Then
            MessageBox.Show("Este nome de utilizador já existe.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtUsername.Focus()
            Return
        End If

        Dim sql As String = "INSERT INTO usuarios_login (username, password_hash, nome_completo, email, nivel_acesso) " & 
                           "VALUES (@username, @password_hash, @nome_completo, @email, @nivel_acesso)"

        Dim passwordHash As String = GerarMD5(txtPassword.Text)

        Dim parametros As New List(Of MySqlParameter) From {
            New MySqlParameter("@username", txtUsername.Text.Trim().ToLower()),
            New MySqlParameter("@password_hash", passwordHash),
            New MySqlParameter("@nome_completo", txtNomeCompleto.Text.Trim()),
            New MySqlParameter("@email", txtEmail.Text.Trim()),
            New MySqlParameter("@nivel_acesso", cmbNivel.SelectedItem.ToString())
        }

        ConexaoBD.ExecutarComando(sql, parametros)

        MessageBox.Show("Utilizador inserido com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Recarregar dados e limpar campos
        CarregarUsuarios()
        LimparCampos()
    End Sub

    ''' <summary>
    ''' Atualiza um utilizador existente
    ''' </summary>
    Private Sub AtualizarUsuario()
        Dim sql As String
        Dim parametros As List(Of MySqlParameter)

        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            ' Atualizar sem mudar a password
            sql = "UPDATE usuarios_login SET nome_completo = @nome_completo, email = @email, " & 
                  "nivel_acesso = @nivel_acesso WHERE id = @id"

            parametros = New List(Of MySqlParameter) From {
                New MySqlParameter("@nome_completo", txtNomeCompleto.Text.Trim()),
                New MySqlParameter("@email", txtEmail.Text.Trim()),
                New MySqlParameter("@nivel_acesso", cmbNivel.SelectedItem.ToString()),
                New MySqlParameter("@id", idEdicao)
            }
        Else
            ' Atualizar com nova password
            If txtPassword.Text.Length < 6 Then
                MessageBox.Show("A password deve ter pelo menos 6 caracteres.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPassword.Focus()
                Return
            End If

            sql = "UPDATE usuarios_login SET nome_completo = @nome_completo, email = @email, " & 
                  "nivel_acesso = @nivel_acesso, password_hash = @password_hash WHERE id = @id"

            Dim passwordHash As String = GerarMD5(txtPassword.Text)

            parametros = New List(Of MySqlParameter) From {
                New MySqlParameter("@nome_completo", txtNomeCompleto.Text.Trim()),
                New MySqlParameter("@email", txtEmail.Text.Trim()),
                New MySqlParameter("@nivel_acesso", cmbNivel.SelectedItem.ToString()),
                New MySqlParameter("@password_hash", passwordHash),
                New MySqlParameter("@id", idEdicao)
            }
        End If

        ConexaoBD.ExecutarComando(sql, parametros)

        MessageBox.Show("Utilizador atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Recarregar dados e voltar ao modo inserção
        CarregarUsuarios()
        LimparCampos()
        ModoInserir()
    End Sub

    ''' <summary>
    ''' Botão Eliminar - Desativa um utilizador (não elimina fisicamente)
    ''' </summary>
    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If Not modoEdicao Then
            MessageBox.Show("Selecione um utilizador para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Não permitir eliminar o próprio utilizador
        If idEdicao = UsuarioAtual.Id Then
            MessageBox.Show("Não pode eliminar o seu próprio utilizador.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Não permitir eliminar o último administrador
        If cmbNivel.SelectedItem.ToString() = "Administrador" AndAlso ContarAdministradores() <= 1 Then
            MessageBox.Show("Não pode eliminar o último administrador do sistema.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim resultado As DialogResult = MessageBox.Show("Tem certeza que deseja eliminar este utilizador?", 
                                                       "Confirmar Eliminação", 
                                                       MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If resultado = DialogResult.Yes Then
            Try
                Dim sql As String = "UPDATE usuarios_login SET ativo = FALSE WHERE id = @id"
                Dim parametros As New List(Of MySqlParameter) From {
                    New MySqlParameter("@id", idEdicao)
                }

                ConexaoBD.ExecutarComando(sql, parametros)

                MessageBox.Show("Utilizador eliminado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)

                CarregarUsuarios()
                LimparCampos()
                ModoInserir()
            Catch ex As Exception
                MessageBox.Show("Erro ao eliminar: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ''' <summary>
    ''' Conta quantos administradores ativos existem
    ''' </summary>
    Private Function ContarAdministradores() As Integer
        Dim sql As String = "SELECT COUNT(*) FROM usuarios_login WHERE nivel_acesso = 'Administrador' AND ativo = TRUE"
        Dim resultado As Object = ConexaoBD.ExecutarScalar(sql, Nothing)
        Return Convert.ToInt32(resultado)
    End Function

    ''' <summary>
    ''' Verifica se um username já existe
    ''' </summary>
    Private Function UsernameExiste(username As String) As Boolean
        Dim sql As String = "SELECT COUNT(*) FROM usuarios_login WHERE username = @username"
        Dim parametros As New List(Of MySqlParameter) From {
            New MySqlParameter("@username", username.ToLower())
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
    Private Sub dgvUsuarios_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsuarios.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvUsuarios.Rows(e.RowIndex)

            idEdicao = Convert.ToInt32(row.Cells("id").Value)
            txtUsername.Text = row.Cells("username").Value.ToString()
            txtNomeCompleto.Text = row.Cells("nome_completo").Value.ToString()
            txtEmail.Text = If(row.Cells("email").Value Is DBNull.Value, "", row.Cells("email").Value.ToString())
            cmbNivel.SelectedItem = row.Cells("nivel_acesso").Value.ToString()

            ModoEditar()
        End If
    End Sub

    ''' <summary>
    ''' Limpa todos os campos do formulário
    ''' </summary>
    Private Sub LimparCampos()
        txtUsername.Clear()
        txtNomeCompleto.Clear()
        txtEmail.Clear()
        txtPassword.Clear()
        cmbNivel.SelectedIndex = 2 ' Utilizador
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
        txtUsername.Enabled = True
        lblPassword.Text = "Password:*"

        ' Limpar seleção da grelha
        dgvUsuarios.ClearSelection()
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
        txtUsername.Enabled = False ' Não permitir alterar username
        lblPassword.Text = "Password: (deixe vazio para não alterar)"
    End Sub

    ''' <summary>
    ''' Gera o hash MD5 de uma string
    ''' </summary>
    Private Function GerarMD5(input As String) As String
        Using md5 As MD5 = MD5.Create()
            Dim inputBytes As Byte() = Encoding.UTF8.GetBytes(input)
            Dim hashBytes As Byte() = md5.ComputeHash(inputBytes)

            Dim sb As New StringBuilder()
            For Each b As Byte In hashBytes
                sb.Append(b.ToString("x2"))
            Next

            Return sb.ToString()
        End Using
    End Function

End Class
