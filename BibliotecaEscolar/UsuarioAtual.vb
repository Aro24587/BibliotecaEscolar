''' <summary>
''' Módulo que guarda as informações do utilizador atualmente logado
''' </summary>
Public Module UsuarioAtual

    ' Propriedades do utilizador logado
    Public Property Id As Integer = 0
    Public Property Username As String = ""
    Public Property NomeCompleto As String = ""
    Public Property Email As String = ""
    Public Property NivelAcesso As String = ""
    Public Property Logado As Boolean = False

    ''' <summary>
    ''' Define os dados do utilizador após login bem-sucedido
    ''' </summary>
    Public Sub SetUsuario(id As Integer, username As String, nomeCompleto As String, 
                          email As String, nivelAcesso As String)
        UsuarioAtual.Id = id
        UsuarioAtual.Username = username
        UsuarioAtual.NomeCompleto = nomeCompleto
        UsuarioAtual.Email = email
        UsuarioAtual.NivelAcesso = nivelAcesso
        UsuarioAtual.Logado = True
    End Sub

    ''' <summary>
    ''' Limpa os dados do utilizador no logout
    ''' </summary>
    Public Sub Logout()
        UsuarioAtual.Id = 0
        UsuarioAtual.Username = ""
        UsuarioAtual.NomeCompleto = ""
        UsuarioAtual.Email = ""
        UsuarioAtual.NivelAcesso = ""
        UsuarioAtual.Logado = False
    End Sub

    ''' <summary>
    ''' Verifica se o utilizador é administrador
    ''' </summary>
    Public Function IsAdministrador() As Boolean
        Return NivelAcesso = "Administrador"
    End Function

    ''' <summary>
    ''' Verifica se o utilizador é bibliotecário ou superior
    ''' </summary>
    Public Function IsBibliotecarioOuSuperior() As Boolean
        Return NivelAcesso = "Administrador" OrElse NivelAcesso = "Bibliotecario"
    End Function

End Module
