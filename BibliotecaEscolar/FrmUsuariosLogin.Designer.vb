<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmUsuariosLogin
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
        Me.lblTitulo = New System.Windows.Forms.Label()
        Me.grpDados = New System.Windows.Forms.GroupBox()
        Me.cmbNivel = New System.Windows.Forms.ComboBox()
        Me.lblNivel = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.txtNomeCompleto = New System.Windows.Forms.TextBox()
        Me.lblNomeCompleto = New System.Windows.Forms.Label()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.lblUsername = New System.Windows.Forms.Label()
        Me.btnGuardar = New System.Windows.Forms.Button()
        Me.btnEliminar = New System.Windows.Forms.Button()
        Me.btnLimpar = New System.Windows.Forms.Button()
        Me.grpLista = New System.Windows.Forms.GroupBox()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.dgvUsuarios = New System.Windows.Forms.DataGridView()
        Me.lblModo = New System.Windows.Forms.Label()
        Me.lblInfo = New System.Windows.Forms.Label()
        Me.grpDados.SuspendLayout()
        Me.grpLista.SuspendLayout()
        CType(Me.dgvUsuarios, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        ' 
        ' lblTitulo
        ' 
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTitulo.ForeColor = System.Drawing.Color.DarkOrange
        Me.lblTitulo.Location = New System.Drawing.Point(20, 15)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(328, 30)
        Me.lblTitulo.TabIndex = 0
        Me.lblTitulo.Text = "🔐 Utilizadores de Login"
        ' 
        ' grpDados
        ' 
        Me.grpDados.Controls.Add(Me.cmbNivel)
        Me.grpDados.Controls.Add(Me.lblNivel)
        Me.grpDados.Controls.Add(Me.txtPassword)
        Me.grpDados.Controls.Add(Me.lblPassword)
        Me.grpDados.Controls.Add(Me.txtEmail)
        Me.grpDados.Controls.Add(Me.lblEmail)
        Me.grpDados.Controls.Add(Me.txtNomeCompleto)
        Me.grpDados.Controls.Add(Me.lblNomeCompleto)
        Me.grpDados.Controls.Add(Me.txtUsername)
        Me.grpDados.Controls.Add(Me.lblUsername)
        Me.grpDados.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.grpDados.Location = New System.Drawing.Point(20, 60)
        Me.grpDados.Name = "grpDados"
        Me.grpDados.Size = New System.Drawing.Size(450, 260)
        Me.grpDados.TabIndex = 1
        Me.grpDados.TabStop = False
        Me.grpDados.Text = "Dados do Utilizador"
        ' 
        ' cmbNivel
        ' 
        Me.cmbNivel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbNivel.FormattingEnabled = True
        Me.cmbNivel.Location = New System.Drawing.Point(150, 210)
        Me.cmbNivel.Name = "cmbNivel"
        Me.cmbNivel.Size = New System.Drawing.Size(270, 25)
        Me.cmbNivel.TabIndex = 9
        ' 
        ' lblNivel
        ' 
        Me.lblNivel.AutoSize = True
        Me.lblNivel.Location = New System.Drawing.Point(20, 213)
        Me.lblNivel.Name = "lblNivel"
        Me.lblNivel.Size = New System.Drawing.Size(42, 19)
        Me.lblNivel.TabIndex = 8
        Me.lblNivel.Text = "Nível:"
        ' 
        ' txtPassword
        ' 
        Me.txtPassword.Location = New System.Drawing.Point(150, 130)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassword.Size = New System.Drawing.Size(270, 25)
        Me.txtPassword.TabIndex = 5
        ' 
        ' lblPassword
        ' 
        Me.lblPassword.AutoSize = True
        Me.lblPassword.Location = New System.Drawing.Point(20, 133)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(70, 19)
        Me.lblPassword.TabIndex = 4
        Me.lblPassword.Text = "Password:*"
        ' 
        ' txtEmail
        ' 
        Me.txtEmail.Location = New System.Drawing.Point(150, 170)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(270, 25)
        Me.txtEmail.TabIndex = 7
        ' 
        ' lblEmail
        ' 
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Location = New System.Drawing.Point(20, 173)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(44, 19)
        Me.lblEmail.TabIndex = 6
        Me.lblEmail.Text = "Email:"
        ' 
        ' txtNomeCompleto
        ' 
        Me.txtNomeCompleto.Location = New System.Drawing.Point(150, 90)
        Me.txtNomeCompleto.Name = "txtNomeCompleto"
        Me.txtNomeCompleto.Size = New System.Drawing.Size(270, 25)
        Me.txtNomeCompleto.TabIndex = 3
        ' 
        ' lblNomeCompleto
        ' 
        Me.lblNomeCompleto.AutoSize = True
        Me.lblNomeCompleto.Location = New System.Drawing.Point(20, 93)
        Me.lblNomeCompleto.Name = "lblNomeCompleto"
        Me.lblNomeCompleto.Size = New System.Drawing.Size(113, 19)
        Me.lblNomeCompleto.TabIndex = 2
        Me.lblNomeCompleto.Text = "Nome Completo:*"
        ' 
        ' txtUsername
        ' 
        Me.txtUsername.Location = New System.Drawing.Point(150, 50)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(270, 25)
        Me.txtUsername.TabIndex = 1
        ' 
        ' lblUsername
        ' 
        Me.lblUsername.AutoSize = True
        Me.lblUsername.Location = New System.Drawing.Point(20, 53)
        Me.lblUsername.Name = "lblUsername"
        Me.lblUsername.Size = New System.Drawing.Size(80, 19)
        Me.lblUsername.TabIndex = 0
        Me.lblUsername.Text = "Username:*"
        ' 
        ' btnGuardar
        ' 
        Me.btnGuardar.BackColor = System.Drawing.Color.DarkGreen
        Me.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGuardar.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnGuardar.ForeColor = System.Drawing.Color.White
        Me.btnGuardar.Location = New System.Drawing.Point(20, 350)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New System.Drawing.Size(140, 40)
        Me.btnGuardar.TabIndex = 2
        Me.btnGuardar.Text = "💾 Guardar"
        Me.btnGuardar.UseVisualStyleBackColor = False
        ' 
        ' btnEliminar
        ' 
        Me.btnEliminar.BackColor = System.Drawing.Color.DarkRed
        Me.btnEliminar.Enabled = False
        Me.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEliminar.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnEliminar.ForeColor = System.Drawing.Color.White
        Me.btnEliminar.Location = New System.Drawing.Point(180, 350)
        Me.btnEliminar.Name = "btnEliminar"
        Me.btnEliminar.Size = New System.Drawing.Size(140, 40)
        Me.btnEliminar.TabIndex = 3
        Me.btnEliminar.Text = "🗑 Eliminar"
        Me.btnEliminar.UseVisualStyleBackColor = False
        ' 
        ' btnLimpar
        ' 
        Me.btnLimpar.BackColor = System.Drawing.Color.Gray
        Me.btnLimpar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLimpar.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnLimpar.ForeColor = System.Drawing.Color.White
        Me.btnLimpar.Location = New System.Drawing.Point(340, 350)
        Me.btnLimpar.Name = "btnLimpar"
        Me.btnLimpar.Size = New System.Drawing.Size(130, 40)
        Me.btnLimpar.TabIndex = 4
        Me.btnLimpar.Text = "🔄 Limpar"
        Me.btnLimpar.UseVisualStyleBackColor = False
        ' 
        ' grpLista
        ' 
        Me.grpLista.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpLista.Controls.Add(Me.lblTotal)
        Me.grpLista.Controls.Add(Me.dgvUsuarios)
        Me.grpLista.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.grpLista.Location = New System.Drawing.Point(490, 60)
        Me.grpLista.Name = "grpLista"
        Me.grpLista.Size = New System.Drawing.Size(680, 420)
        Me.grpLista.TabIndex = 5
        Me.grpLista.TabStop = False
        Me.grpLista.Text = "Lista de Utilizadores"
        ' 
        ' lblTotal
        ' 
        Me.lblTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTotal.Location = New System.Drawing.Point(10, 395)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(43, 15)
        Me.lblTotal.TabIndex = 1
        Me.lblTotal.Text = "Total: 0"
        ' 
        ' dgvUsuarios
        ' 
        Me.dgvUsuarios.AllowUserToAddRows = False
        Me.dgvUsuarios.AllowUserToDeleteRows = False
        Me.dgvUsuarios.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvUsuarios.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvUsuarios.BackgroundColor = System.Drawing.Color.White
        Me.dgvUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvUsuarios.Location = New System.Drawing.Point(10, 30)
        Me.dgvUsuarios.MultiSelect = False
        Me.dgvUsuarios.Name = "dgvUsuarios"
        Me.dgvUsuarios.ReadOnly = True
        Me.dgvUsuarios.RowHeadersVisible = False
        Me.dgvUsuarios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvUsuarios.Size = New System.Drawing.Size(660, 360)
        Me.dgvUsuarios.TabIndex = 0
        ' 
        ' lblModo
        ' 
        Me.lblModo.AutoSize = True
        Me.lblModo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblModo.ForeColor = System.Drawing.Color.DarkGreen
        Me.lblModo.Location = New System.Drawing.Point(380, 25)
        Me.lblModo.Name = "lblModo"
        Me.lblModo.Size = New System.Drawing.Size(82, 15)
        Me.lblModo.TabIndex = 6
        Me.lblModo.Text = "Modo: Inserir"
        ' 
        ' lblInfo
        ' 
        Me.lblInfo.AutoSize = True
        Me.lblInfo.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point)
        Me.lblInfo.ForeColor = System.Drawing.Color.Gray
        Me.lblInfo.Location = New System.Drawing.Point(20, 400)
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.Size = New System.Drawing.Size(212, 13)
        Me.lblInfo.TabIndex = 7
        Me.lblInfo.Text = "* Campos obrigatórios (mínimo 6 caracteres para password)"
        ' 
        ' FrmUsuariosLogin
        ' 
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(1184, 501)
        Me.Controls.Add(Me.lblInfo)
        Me.Controls.Add(Me.lblModo)
        Me.Controls.Add(Me.grpLista)
        Me.Controls.Add(Me.btnLimpar)
        Me.Controls.Add(Me.btnEliminar)
        Me.Controls.Add(Me.btnGuardar)
        Me.Controls.Add(Me.grpDados)
        Me.Controls.Add(Me.lblTitulo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "FrmUsuariosLogin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Gestão de Utilizadores de Login"
        Me.grpDados.ResumeLayout(False)
        Me.grpDados.PerformLayout()
        Me.grpLista.ResumeLayout(False)
        Me.grpLista.PerformLayout()
        CType(Me.dgvUsuarios, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitulo As Label
    Friend WithEvents grpDados As GroupBox
    Friend WithEvents cmbNivel As ComboBox
    Friend WithEvents lblNivel As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtNomeCompleto As TextBox
    Friend WithEvents lblNomeCompleto As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblUsername As Label
    Friend WithEvents btnGuardar As Button
    Friend WithEvents btnEliminar As Button
    Friend WithEvents btnLimpar As Button
    Friend WithEvents grpLista As GroupBox
    Friend WithEvents dgvUsuarios As DataGridView
    Friend WithEvents lblTotal As Label
    Friend WithEvents lblModo As Label
    Friend WithEvents lblInfo As Label

End Class
