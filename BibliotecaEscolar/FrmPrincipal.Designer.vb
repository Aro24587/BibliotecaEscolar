<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPrincipal
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.menuStrip = New System.Windows.Forms.MenuStrip()
        Me.ficheiroToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.gestãoDeUtilizadoresToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.gestãoDeLivrosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.gestãoDeEmpréstimosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.toolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.utilizadoresDeLoginToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.toolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.sairToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ajudaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.sobreToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.statusStrip = New System.Windows.Forms.StatusStrip()
        Me.lblUtilizador = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblNivel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblData = New System.Windows.Forms.ToolStripStatusLabel()
        Me.panelMenu = New System.Windows.Forms.Panel()
        Me.btnSair = New System.Windows.Forms.Button()
        Me.btnUsuariosLogin = New System.Windows.Forms.Button()
        Me.btnEmprestimos = New System.Windows.Forms.Button()
        Me.btnLivros = New System.Windows.Forms.Button()
        Me.btnUtilizadores = New System.Windows.Forms.Button()
        Me.lblMenuTitulo = New System.Windows.Forms.Label()
        Me.timerRelogio = New System.Windows.Forms.Timer(Me.components)
        Me.menuStrip.SuspendLayout()
        Me.statusStrip.SuspendLayout()
        Me.panelMenu.SuspendLayout()
        Me.SuspendLayout()
        ' 
        ' menuStrip
        ' 
        Me.menuStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ficheiroToolStripMenuItem, Me.ajudaToolStripMenuItem})
        Me.menuStrip.Location = New System.Drawing.Point(0, 0)
        Me.menuStrip.Name = "menuStrip"
        Me.menuStrip.Size = New System.Drawing.Size(1008, 24)
        Me.menuStrip.TabIndex = 0
        Me.menuStrip.Text = "MenuStrip"
        ' 
        ' ficheiroToolStripMenuItem
        ' 
        Me.ficheiroToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.gestãoDeUtilizadoresToolStripMenuItem, Me.gestãoDeLivrosToolStripMenuItem, Me.gestãoDeEmpréstimosToolStripMenuItem, Me.toolStripSeparator1, Me.utilizadoresDeLoginToolStripMenuItem, Me.toolStripSeparator2, Me.sairToolStripMenuItem})
        Me.ficheiroToolStripMenuItem.Name = "ficheiroToolStripMenuItem"
        Me.ficheiroToolStripMenuItem.Size = New System.Drawing.Size(61, 20)
        Me.ficheiroToolStripMenuItem.Text = "Ficheiro"
        ' 
        ' gestãoDeUtilizadoresToolStripMenuItem
        ' 
        Me.gestãoDeUtilizadoresToolStripMenuItem.Name = "gestãoDeUtilizadoresToolStripMenuItem"
        Me.gestãoDeUtilizadoresToolStripMenuItem.Size = New System.Drawing.Size(199, 22)
        Me.gestãoDeUtilizadoresToolStripMenuItem.Text = "Gestão de Utilizadores"
        ' 
        ' gestãoDeLivrosToolStripMenuItem
        ' 
        Me.gestãoDeLivrosToolStripMenuItem.Name = "gestãoDeLivrosToolStripMenuItem"
        Me.gestãoDeLivrosToolStripMenuItem.Size = New System.Drawing.Size(199, 22)
        Me.gestãoDeLivrosToolStripMenuItem.Text = "Gestão de Livros"
        ' 
        ' gestãoDeEmpréstimosToolStripMenuItem
        ' 
        Me.gestãoDeEmpréstimosToolStripMenuItem.Name = "gestãoDeEmpréstimosToolStripMenuItem"
        Me.gestãoDeEmpréstimosToolStripMenuItem.Size = New System.Drawing.Size(199, 22)
        Me.gestãoDeEmpréstimosToolStripMenuItem.Text = "Gestão de Empréstimos"
        ' 
        ' toolStripSeparator1
        ' 
        Me.toolStripSeparator1.Name = "toolStripSeparator1"
        Me.toolStripSeparator1.Size = New System.Drawing.Size(196, 6)
        ' 
        ' utilizadoresDeLoginToolStripMenuItem
        ' 
        Me.utilizadoresDeLoginToolStripMenuItem.Name = "utilizadoresDeLoginToolStripMenuItem"
        Me.utilizadoresDeLoginToolStripMenuItem.Size = New System.Drawing.Size(199, 22)
        Me.utilizadoresDeLoginToolStripMenuItem.Text = "Utilizadores de Login"
        ' 
        ' toolStripSeparator2
        ' 
        Me.toolStripSeparator2.Name = "toolStripSeparator2"
        Me.toolStripSeparator2.Size = New System.Drawing.Size(196, 6)
        ' 
        ' sairToolStripMenuItem
        ' 
        Me.sairToolStripMenuItem.Name = "sairToolStripMenuItem"
        Me.sairToolStripMenuItem.Size = New System.Drawing.Size(199, 22)
        Me.sairToolStripMenuItem.Text = "Sair"
        ' 
        ' ajudaToolStripMenuItem
        ' 
        Me.ajudaToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.sobreToolStripMenuItem})
        Me.ajudaToolStripMenuItem.Name = "ajudaToolStripMenuItem"
        Me.ajudaToolStripMenuItem.Size = New System.Drawing.Size(50, 20)
        Me.ajudaToolStripMenuItem.Text = "Ajuda"
        ' 
        ' sobreToolStripMenuItem
        ' 
        Me.sobreToolStripMenuItem.Name = "sobreToolStripMenuItem"
        Me.sobreToolStripMenuItem.Size = New System.Drawing.Size(113, 22)
        Me.sobreToolStripMenuItem.Text = "Sobre..."
        ' 
        ' statusStrip
        ' 
        Me.statusStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblUtilizador, Me.lblNivel, Me.lblData})
        Me.statusStrip.Location = New System.Drawing.Point(0, 707)
        Me.statusStrip.Name = "statusStrip"
        Me.statusStrip.Size = New System.Drawing.Size(1008, 22)
        Me.statusStrip.TabIndex = 1
        Me.statusStrip.Text = "StatusStrip"
        ' 
        ' lblUtilizador
        ' 
        Me.lblUtilizador.Name = "lblUtilizador"
        Me.lblUtilizador.Size = New System.Drawing.Size(63, 17)
        Me.lblUtilizador.Text = "Utilizador: "
        ' 
        ' lblNivel
        ' 
        Me.lblNivel.Name = "lblNivel"
        Me.lblNivel.Size = New System.Drawing.Size(37, 17)
        Me.lblNivel.Text = "Nível: "
        ' 
        ' lblData
        ' 
        Me.lblData.Name = "lblData"
        Me.lblData.Size = New System.Drawing.Size(34, 17)
        Me.lblData.Text = "Data: "
        ' 
        ' panelMenu
        ' 
        Me.panelMenu.BackColor = System.Drawing.Color.SteelBlue
        Me.panelMenu.Controls.Add(Me.btnSair)
        Me.panelMenu.Controls.Add(Me.btnUsuariosLogin)
        Me.panelMenu.Controls.Add(Me.btnEmprestimos)
        Me.panelMenu.Controls.Add(Me.btnLivros)
        Me.panelMenu.Controls.Add(Me.btnUtilizadores)
        Me.panelMenu.Controls.Add(Me.lblMenuTitulo)
        Me.panelMenu.Dock = System.Windows.Forms.DockStyle.Left
        Me.panelMenu.Location = New System.Drawing.Point(0, 24)
        Me.panelMenu.Name = "panelMenu"
        Me.panelMenu.Size = New System.Drawing.Size(250, 683)
        Me.panelMenu.TabIndex = 2
        ' 
        ' btnSair
        ' 
        Me.btnSair.BackColor = System.Drawing.Color.DarkRed
        Me.btnSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSair.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnSair.ForeColor = System.Drawing.Color.White
        Me.btnSair.Location = New System.Drawing.Point(25, 520)
        Me.btnSair.Name = "btnSair"
        Me.btnSair.Size = New System.Drawing.Size(200, 50)
        Me.btnSair.TabIndex = 5
        Me.btnSair.Text = "🚪 Sair"
        Me.btnSair.UseVisualStyleBackColor = False
        ' 
        ' btnUsuariosLogin
        ' 
        Me.btnUsuariosLogin.BackColor = System.Drawing.Color.DarkOrange
        Me.btnUsuariosLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUsuariosLogin.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnUsuariosLogin.ForeColor = System.Drawing.Color.White
        Me.btnUsuariosLogin.Location = New System.Drawing.Point(25, 380)
        Me.btnUsuariosLogin.Name = "btnUsuariosLogin"
        Me.btnUsuariosLogin.Size = New System.Drawing.Size(200, 50)
        Me.btnUsuariosLogin.TabIndex = 4
        Me.btnUsuariosLogin.Text = "🔐 Utilizadores Login"
        Me.btnUsuariosLogin.UseVisualStyleBackColor = False
        ' 
        ' btnEmprestimos
        ' 
        Me.btnEmprestimos.BackColor = System.Drawing.Color.ForestGreen
        Me.btnEmprestimos.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEmprestimos.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnEmprestimos.ForeColor = System.Drawing.Color.White
        Me.btnEmprestimos.Location = New System.Drawing.Point(25, 290)
        Me.btnEmprestimos.Name = "btnEmprestimos"
        Me.btnEmprestimos.Size = New System.Drawing.Size(200, 50)
        Me.btnEmprestimos.TabIndex = 3
        Me.btnEmprestimos.Text = "📚 Empréstimos"
        Me.btnEmprestimos.UseVisualStyleBackColor = False
        ' 
        ' btnLivros
        ' 
        Me.btnLivros.BackColor = System.Drawing.Color.RoyalBlue
        Me.btnLivros.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLivros.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnLivros.ForeColor = System.Drawing.Color.White
        Me.btnLivros.Location = New System.Drawing.Point(25, 200)
        Me.btnLivros.Name = "btnLivros"
        Me.btnLivros.Size = New System.Drawing.Size(200, 50)
        Me.btnLivros.TabIndex = 2
        Me.btnLivros.Text = "📖 Livros"
        Me.btnLivros.UseVisualStyleBackColor = False
        ' 
        ' btnUtilizadores
        ' 
        Me.btnUtilizadores.BackColor = System.Drawing.Color.Teal
        Me.btnUtilizadores.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUtilizadores.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnUtilizadores.ForeColor = System.Drawing.Color.White
        Me.btnUtilizadores.Location = New System.Drawing.Point(25, 110)
        Me.btnUtilizadores.Name = "btnUtilizadores"
        Me.btnUtilizadores.Size = New System.Drawing.Size(200, 50)
        Me.btnUtilizadores.TabIndex = 1
        Me.btnUtilizadores.Text = "👥 Utilizadores"
        Me.btnUtilizadores.UseVisualStyleBackColor = False
        ' 
        ' lblMenuTitulo
        ' 
        Me.lblMenuTitulo.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblMenuTitulo.ForeColor = System.Drawing.Color.White
        Me.lblMenuTitulo.Location = New System.Drawing.Point(10, 20)
        Me.lblMenuTitulo.Name = "lblMenuTitulo"
        Me.lblMenuTitulo.Size = New System.Drawing.Size(230, 60)
        Me.lblMenuTitulo.TabIndex = 0
        Me.lblMenuTitulo.Text = "📚 MENU PRINCIPAL"
        Me.lblMenuTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        ' 
        ' timerRelogio
        ' 
        Me.timerRelogio.Enabled = True
        Me.timerRelogio.Interval = 1000
        ' 
        ' FrmPrincipal
        ' 
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(1008, 729)
        Me.Controls.Add(Me.panelMenu)
        Me.Controls.Add(Me.statusStrip)
        Me.Controls.Add(Me.menuStrip)
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.menuStrip
        Me.Name = "FrmPrincipal"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sistema de Gestão de Biblioteca Escolar"
        Me.menuStrip.ResumeLayout(False)
        Me.menuStrip.PerformLayout()
        Me.statusStrip.ResumeLayout(False)
        Me.statusStrip.PerformLayout()
        Me.panelMenu.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents menuStrip As MenuStrip
    Friend WithEvents ficheiroToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents gestãoDeUtilizadoresToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents gestãoDeLivrosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents gestãoDeEmpréstimosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents toolStripSeparator1 As ToolStripSeparator
    Friend WithEvents utilizadoresDeLoginToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents toolStripSeparator2 As ToolStripSeparator
    Friend WithEvents sairToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ajudaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents sobreToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents statusStrip As StatusStrip
    Friend WithEvents lblUtilizador As ToolStripStatusLabel
    Friend WithEvents lblNivel As ToolStripStatusLabel
    Friend WithEvents lblData As ToolStripStatusLabel
    Friend WithEvents panelMenu As Panel
    Friend WithEvents lblMenuTitulo As Label
    Friend WithEvents btnUtilizadores As Button
    Friend WithEvents btnLivros As Button
    Friend WithEvents btnEmprestimos As Button
    Friend WithEvents btnUsuariosLogin As Button
    Friend WithEvents btnSair As Button
    Friend WithEvents timerRelogio As Timer

End Class
