''' <summary>
''' Formulário Principal - Menu do Sistema
''' Apresenta as opções de navegação para os diferentes módulos
''' </summary>
Public Class FrmPrincipal

    ''' <summary>
    ''' Evento de carregamento do formulário
    ''' </summary>
    Private Sub FrmPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configurar o formulário
        Me.Text = "Sistema de Gestão de Biblioteca Escolar"
        Me.WindowState = FormWindowState.Maximized
        Me.StartPosition = FormStartPosition.CenterScreen

        ' Verificar se há utilizador logado
        If Not UsuarioAtual.Logado Then
            MessageBox.Show("É necessário efetuar login para aceder ao sistema.", "Acesso Negado", 
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Application.Exit()
            Return
        End If

        ' Atualizar barra de status com informações do utilizador
        AtualizarStatusBar()

        ' Configurar permissões baseadas no nível de acesso
        ConfigurarPermissoes()
    End Sub

    ''' <summary>
    ''' Atualiza a barra de status com informações do utilizador
    ''' </summary>
    Private Sub AtualizarStatusBar()
        lblUtilizador.Text = "Utilizador: " & UsuarioAtual.NomeCompleto
        lblNivel.Text = "Nível: " & UsuarioAtual.NivelAcesso
        lblData.Text = "Data: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm")
    End Sub

    ''' <summary>
    ''' Configura as permissões dos botões baseado no nível de acesso
    ''' </summary>
    Private Sub ConfigurarPermissoes()
        ' Todos os utilizadores podem consultar
        ' Apenas bibliotecários e administradores podem gerir
        ' Apenas administradores podem aceder à gestão de utilizadores de login

        If Not UsuarioAtual.IsBibliotecarioOuSuperior() Then
            ' Utilizador comum - apenas consultas
            btnUtilizadores.Enabled = False
            btnLivros.Enabled = False
            btnEmprestimos.Enabled = False
            gestãoDeUtilizadoresToolStripMenuItem.Enabled = False
            gestãoDeLivrosToolStripMenuItem.Enabled = False
            gestãoDeEmpréstimosToolStripMenuItem.Enabled = False
        End If

        If Not UsuarioAtual.IsAdministrador() Then
            ' Bibliotecário - não pode gerir utilizadores de login
            btnUsuariosLogin.Enabled = False
            utilizadoresDeLoginToolStripMenuItem.Enabled = False
        End If
    End Sub

    ' =====================================================
    ' BOTÕES DO MENU PRINCIPAL
    ' =====================================================

    ''' <summary>
    ''' Abre o formulário de gestão de utilizadores (alunos)
    ''' </summary>
    Private Sub btnUtilizadores_Click(sender As Object, e As EventArgs) Handles btnUtilizadores.Click
        Dim frm As New FrmUtilizadores()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    ''' <summary>
    ''' Abre o formulário de gestão de livros
    ''' </summary>
    Private Sub btnLivros_Click(sender As Object, e As EventArgs) Handles btnLivros.Click
        Dim frm As New FrmLivros()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    ''' <summary>
    ''' Abre o formulário de gestão de empréstimos
    ''' </summary>
    Private Sub btnEmprestimos_Click(sender As Object, e As EventArgs) Handles btnEmprestimos.Click
        Dim frm As New FrmEmprestimos()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    ''' <summary>
    ''' Abre o formulário de gestão de utilizadores de login
    ''' </summary>
    Private Sub btnUsuariosLogin_Click(sender As Object, e As EventArgs) Handles btnUsuariosLogin.Click
        Dim frm As New FrmUsuariosLogin()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    ''' <summary>
    ''' Botão Sair - Faz logout e volta ao login
    ''' </summary>
    Private Sub btnSair_Click(sender As Object, e As EventArgs) Handles btnSair.Click
        FazerLogout()
    End Sub

    ' =====================================================
    ' MENU STRIP
    ' =====================================================

    Private Sub gestãoDeUtilizadoresToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles gestãoDeUtilizadoresToolStripMenuItem.Click
        btnUtilizadores.PerformClick()
    End Sub

    Private Sub gestãoDeLivrosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles gestãoDeLivrosToolStripMenuItem.Click
        btnLivros.PerformClick()
    End Sub

    Private Sub gestãoDeEmpréstimosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles gestãoDeEmpréstimosToolStripMenuItem.Click
        btnEmprestimos.PerformClick()
    End Sub

    Private Sub utilizadoresDeLoginToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles utilizadoresDeLoginToolStripMenuItem.Click
        btnUsuariosLogin.PerformClick()
    End Sub

    Private Sub sairToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles sairToolStripMenuItem.Click
        FazerLogout()
    End Sub

    Private Sub sobreToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles sobreToolStripMenuItem.Click
        MessageBox.Show("Sistema de Gestão de Biblioteca Escolar" & vbCrLf & 
                       "Versão 1.0" & vbCrLf & vbCrLf &
                       "Desenvolvido em VB.NET com MySQL" & vbCrLf &
                       "© 2025 Escola", 
                       "Sobre", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' =====================================================
    ' MÉTODOS AUXILIARES
    ' =====================================================

    ''' <summary>
    ''' Realiza o logout do utilizador
    ''' </summary>
    Private Sub FazerLogout()
        Dim resultado As DialogResult = MessageBox.Show("Tem certeza que deseja sair do sistema?", 
                                                        "Confirmar Saída", 
                                                        MessageBoxButtons.YesNo, 
                                                        MessageBoxIcon.Question)
        If resultado = DialogResult.Yes Then
            ' Limpar dados do utilizador atual
            UsuarioAtual.Logout()

            ' Fechar todos os formulários filhos
            For Each frm As Form In Me.MdiChildren
                frm.Close()
            Next

            ' Fechar a conexão com a base de dados
            ConexaoBD.FecharConexao()

            ' Mostrar formulário de login novamente
            Dim frmLogin As New FrmLogin()
            frmLogin.Show()

            ' Fechar este formulário
            Me.Close()
        End If
    End Sub

    ''' <summary>
    ''' Atualiza o relógio a cada segundo
    ''' </summary>
    Private Sub timerRelogio_Tick(sender As Object, e As EventArgs) Handles timerRelogio.Tick
        lblData.Text = "Data: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")
    End Sub

    ''' <summary>
    ''' Impede fechar o formulário sem fazer logout
    ''' </summary>
    Private Sub FrmPrincipal_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ' Se o utilizador ainda estiver logado, confirmar saída
        If UsuarioAtual.Logado AndAlso e.CloseReason = CloseReason.UserClosing Then
            Dim resultado As DialogResult = MessageBox.Show("Deseja realmente fechar a aplicação?", 
                                                            "Confirmar", 
                                                            MessageBoxButtons.YesNo, 
                                                            MessageBoxIcon.Question)
            If resultado = DialogResult.No Then
                e.Cancel = True
            Else
                ConexaoBD.FecharConexao()
            End If
        End If
    End Sub

End Class
