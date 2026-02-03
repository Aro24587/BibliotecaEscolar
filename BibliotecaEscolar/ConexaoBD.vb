Imports MySql.Data.MySqlClient

''' <summary>
''' Módulo de conexão à base de dados MySQL
''' Responsável por gerir todas as ligações à base de dados da biblioteca
''' </summary>
Public Module ConexaoBD

    ' String de conexão - Ajustar conforme a configuração do XAMPP
    Private Const CONNECTION_STRING As String = "Server=localhost;Database=biblioteca_escolar;Uid=root;Pwd=;Port=3306;Charset=utf8mb4;"

    ' Variável que guarda a conexão ativa
    Private conexao As MySqlConnection = Nothing

    ''' <summary>
    ''' Obtém uma conexão aberta com a base de dados
    ''' </summary>
    Public Function GetConexao() As MySqlConnection
        Try
            If conexao Is Nothing Then
                conexao = New MySqlConnection(CONNECTION_STRING)
            End If

            If conexao.State = ConnectionState.Closed Then
                conexao.Open()
            End If

            Return conexao
        Catch ex As Exception
            Throw New Exception("Erro ao conectar à base de dados: " & ex.Message)
        End Try
    End Function

    ''' <summary>
    ''' Fecha a conexão com a base de dados
    ''' </summary>
    Public Sub FecharConexao()
        Try
            If conexao IsNot Nothing AndAlso conexao.State = ConnectionState.Open Then
                conexao.Close()
            End If
        Catch ex As Exception
            ' Ignora erros ao fechar
        End Try
    End Sub

    ''' <summary>
    ''' Testa a ligação à base de dados
    ''' </summary>
    Public Function TestarConexao() As Boolean
        Try
            Using conn As New MySqlConnection(CONNECTION_STRING)
                conn.Open()
                Return True
            End Using
        Catch ex As Exception
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Executa um comando SQL que não retorna dados (INSERT, UPDATE, DELETE)
    ''' </summary>
    Public Function ExecutarComando(sql As String, parametros As List(Of MySqlParameter)) As Integer
        Dim conn As MySqlConnection = Nothing
        Try
            conn = GetConexao()
            Using cmd As New MySqlCommand(sql, conn)
                If parametros IsNot Nothing Then
                    cmd.Parameters.AddRange(parametros.ToArray())
                End If
                Return cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            Throw New Exception("Erro ao executar comando: " & ex.Message)
        End Try
    End Function

    ''' <summary>
    ''' Executa um comando SQL que retorna dados (SELECT)
    ''' </summary>
    Public Function ExecutarConsulta(sql As String, parametros As List(Of MySqlParameter)) As DataTable
        Dim conn As MySqlConnection = Nothing
        Try
            conn = GetConexao()
            Using cmd As New MySqlCommand(sql, conn)
                If parametros IsNot Nothing Then
                    cmd.Parameters.AddRange(parametros.ToArray())
                End If

                Dim dt As New DataTable()
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
                Return dt
            End Using
        Catch ex As Exception
            Throw New Exception("Erro ao executar consulta: " & ex.Message)
        End Try
    End Function

    ''' <summary>
    ''' Executa um comando SQL que retorna um único valor (COUNT, MAX, etc.)
    ''' </summary>
    Public Function ExecutarScalar(sql As String, parametros As List(Of MySqlParameter)) As Object
        Dim conn As MySqlConnection = Nothing
        Try
            conn = GetConexao()
            Using cmd As New MySqlCommand(sql, conn)
                If parametros IsNot Nothing Then
                    cmd.Parameters.AddRange(parametros.ToArray())
                End If
                Return cmd.ExecuteScalar()
            End Using
        Catch ex As Exception
            Throw New Exception("Erro ao executar comando scalar: " & ex.Message)
        End Try
    End Function

End Module
