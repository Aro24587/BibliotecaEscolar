Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text

''' <summary>
''' Formulário de Login do Sistema
''' Permite aos utilizadores autenticarem-se no sistema
''' </summary>
Public Class FrmLogin

    ''' <summary>
    ''' Evento de carregamento do formulário
    ''' </summary>
    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configurar o formulário
        Me.Text = "Login - Biblioteca Escolar"
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.StartPosition = FormStartPosition.CenterScreen

        ' Limpar campos
        txtUsername.Clear()
        txtPassword.Clear()
        lblMensagem.Text = ""

        ' Focar no campo username
        txtUsername.Focus()

        ' Testar conexão com a base de dados
        If Not ConexaoBD.TestarConexao() Then
            lblMensagem.Text = "⚠ Não foi possível ligar à base de dados."
            lblMensagem.ForeColor = Color.Red
        End If
    End Sub

    ''' <summary>
    ''' Botão Entrar - Valida as credenciais do utilizador
    ''' </summary>
    Private Sub btnEntrar_Click(sender As Object, e As EventArgs) Handles btnEntrar.Click
        ' Validar campos preenchidos
        If String.IsNullOrWhiteSpace(txtUsername.Text) Then
            lblMensagem.Text = "⚠ Por favor, introduza o nome de utilizador."
            lblMensagem.ForeColor = Color.Red
            txtUsername.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            lblMensagem.Text = "⚠ Por favor, introduza a password."
            lblMensagem.ForeColor = Color.Red
            txtPassword.Focus()
            Return
        End If

        Try
            ' Verificar credenciais na base de dados
            If ValidarLogin(txtUsername.Text.Trim(), txtPassword.Text) Then
                ' Login bem-sucedido
                lblMensagem.Text = "✓ Login efetuado com sucesso!"
                lblMensagem.ForeColor = Color.Green

                ' Atualizar último login na base de dados
                AtualizarUltimoLogin(txtUsername.Text.Trim())

                ' Abrir o formulário principal
                Dim frmPrincipal As New FrmPrincipal()
                frmPrincipal.Show()

                ' Fechar o formulário de login
                Me.Hide()
            Else
                ' Login falhou
                lblMensagem.Text = "✗ Nome de utilizador ou password incorretos."
                lblMensagem.ForeColor = Color.Red
                txtPassword.Clear()
                txtPassword.Focus()
            End If
        Catch ex As Exception
            lblMensagem.Text = "✗ Erro: " & ex.Message
            lblMensagem.ForeColor = Color.Red
        End Try
    End Sub

    ''' <summary>
    ''' Botão Sair - Fecha a aplicação
    ''' </summary>
    Private Sub btnSair_Click(sender As Object, e As EventArgs) Handles btnSair.Click
        Application.Exit()
    End Sub

    ''' <summary>
    ''' Permite fazer login pressionando Enter
    ''' </summary>
    Private Sub txtPassword_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPassword.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            btnEntrar.PerformClick()
        End If
    End Sub

    Private Sub txtUsername_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtUsername.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            txtPassword.Focus()
        End If
    End Sub

    ''' <summary>
    ''' Valida o login na base de dados
    ''' </summary>
    Private Function ValidarLogin(username As String, password As String) As Boolean
        Try
            ' Gerar hash MD5 da password
            Dim passwordHash As String = GerarMD5(password)

            ' Consulta SQL para verificar credenciais
            Dim sql As String = "SELECT id, username, nome_completo, email, nivel_acesso " & 
                               "FROM usuarios_login " & 
                               "WHERE username = @username AND password_hash = @password_hash AND ativo = TRUE"

            Dim parametros As New List(Of MySqlParameter) From {
                New MySqlParameter("@username", username),
                New MySqlParameter("@password_hash", passwordHash)
            }

            Dim dt As DataTable = ConexaoBD.ExecutarConsulta(sql, parametros)

            If dt.Rows.Count > 0 Then
                ' Login válido - guardar informações do utilizador
                Dim row As DataRow = dt.Rows(0)
                UsuarioAtual.SetUsuario(
                    Convert.ToInt32(row("id")),
                    row("username").ToString(),
                    row("nome_completo").ToString(),
                    row("email").ToString(),
                    row("nivel_acesso").ToString()
                )
                Return True
            End If

            Return False
        Catch ex As Exception
            Throw New Exception("Erro ao validar login: " & ex.Message)
        End Try
    End Function

    ''' <summary>
    ''' Atualiza a data do último login
    ''' </summary>
    Private Sub AtualizarUltimoLogin(username As String)
        Try
            Dim sql As String = "UPDATE usuarios_login SET ultimo_login = NOW() WHERE username = @username"
            Dim parametros As New List(Of MySqlParameter) From {
                New MySqlParameter("@username", username)
            }
            ConexaoBD.ExecutarComando(sql, parametros)
        Catch ex As Exception
            ' Ignorar erro ao atualizar último login
        End Try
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
