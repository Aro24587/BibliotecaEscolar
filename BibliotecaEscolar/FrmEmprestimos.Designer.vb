<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmEmprestimos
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
        Me.grpNovoEmprestimo = New System.Windows.Forms.GroupBox()
        Me.dtpDataDevolucao = New System.Windows.Forms.DateTimePicker()
        Me.lblDataDevolucao = New System.Windows.Forms.Label()
        Me.dtpDataEmprestimo = New System.Windows.Forms.DateTimePicker()
        Me.lblDataEmprestimo = New System.Windows.Forms.Label()
        Me.cmbUtilizador = New System.Windows.Forms.ComboBox()
        Me.lblUtilizador = New System.Windows.Forms.Label()
        Me.cmbLivro = New System.Windows.Forms.ComboBox()
        Me.lblLivro = New System.Windows.Forms.Label()
        Me.btnRegistarEmprestimo = New System.Windows.Forms.Button()
        Me.btnRegistarDevolucao = New System.Windows.Forms.Button()
        Me.btnLimpar = New System.Windows.Forms.Button()
        Me.grpLista = New System.Windows.Forms.GroupBox()
        Me.lblAtivos = New System.Windows.Forms.Label()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.dgvEmprestimos = New System.Windows.Forms.DataGridView()
        Me.lblEmprestimoSelecionado = New System.Windows.Forms.Label()
        Me.btnVerAtivos = New System.Windows.Forms.Button()
        Me.btnVerTodos = New System.Windows.Forms.Button()
        Me.grpNovoEmprestimo.SuspendLayout()
        Me.grpLista.SuspendLayout()
        CType(Me.dgvEmprestimos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        ' 
        ' lblTitulo
        ' 
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTitulo.ForeColor = System.Drawing.Color.ForestGreen
        Me.lblTitulo.Location = New System.Drawing.Point(20, 15)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(282, 30)
        Me.lblTitulo.TabIndex = 0
        Me.lblTitulo.Text = "📚 Gestão de Empréstimos"
        ' 
        ' grpNovoEmprestimo
        ' 
        Me.grpNovoEmprestimo.Controls.Add(Me.dtpDataDevolucao)
        Me.grpNovoEmprestimo.Controls.Add(Me.lblDataDevolucao)
        Me.grpNovoEmprestimo.Controls.Add(Me.dtpDataEmprestimo)
        Me.grpNovoEmprestimo.Controls.Add(Me.lblDataEmprestimo)
        Me.grpNovoEmprestimo.Controls.Add(Me.cmbUtilizador)
        Me.grpNovoEmprestimo.Controls.Add(Me.lblUtilizador)
        Me.grpNovoEmprestimo.Controls.Add(Me.cmbLivro)
        Me.grpNovoEmprestimo.Controls.Add(Me.lblLivro)
        Me.grpNovoEmprestimo.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.grpNovoEmprestimo.Location = New System.Drawing.Point(20, 60)
        Me.grpNovoEmprestimo.Name = "grpNovoEmprestimo"
        Me.grpNovoEmprestimo.Size = New System.Drawing.Size(450, 220)
        Me.grpNovoEmprestimo.TabIndex = 1
        Me.grpNovoEmprestimo.TabStop = False
        Me.grpNovoEmprestimo.Text = "Novo Empréstimo"
        ' 
        ' dtpDataDevolucao
        ' 
        Me.dtpDataDevolucao.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpDataDevolucao.Location = New System.Drawing.Point(230, 165)
        Me.dtpDataDevolucao.Name = "dtpDataDevolucao"
        Me.dtpDataDevolucao.Size = New System.Drawing.Size(190, 25)
        Me.dtpDataDevolucao.TabIndex = 7
        ' 
        ' lblDataDevolucao
        ' 
        Me.lblDataDevolucao.AutoSize = True
        Me.lblDataDevolucao.Location = New System.Drawing.Point(230, 143)
        Me.lblDataDevolucao.Name = "lblDataDevolucao"
        Me.lblDataDevolucao.Size = New System.Drawing.Size(128, 19)
        Me.lblDataDevolucao.TabIndex = 6
        Me.lblDataDevolucao.Text = "Devolução Prevista:"
        ' 
        ' dtpDataEmprestimo
        ' 
        Me.dtpDataEmprestimo.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpDataEmprestimo.Location = New System.Drawing.Point(20, 165)
        Me.dtpDataEmprestimo.Name = "dtpDataEmprestimo"
        Me.dtpDataEmprestimo.Size = New System.Drawing.Size(190, 25)
        Me.dtpDataEmprestimo.TabIndex = 5
        ' 
        ' lblDataEmprestimo
        ' 
        Me.lblDataEmprestimo.AutoSize = True
        Me.lblDataEmprestimo.Location = New System.Drawing.Point(20, 143)
        Me.lblDataEmprestimo.Name = "lblDataEmprestimo"
        Me.lblDataEmprestimo.Size = New System.Drawing.Size(113, 19)
        Me.lblDataEmprestimo.TabIndex = 4
        Me.lblDataEmprestimo.Text = "Data Empréstimo:"
        ' 
        ' cmbUtilizador
        ' 
        Me.cmbUtilizador.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbUtilizador.FormattingEnabled = True
        Me.cmbUtilizador.Location = New System.Drawing.Point(20, 105)
        Me.cmbUtilizador.Name = "cmbUtilizador"
        Me.cmbUtilizador.Size = New System.Drawing.Size(400, 25)
        Me.cmbUtilizador.TabIndex = 3
        ' 
        ' lblUtilizador
        ' 
        Me.lblUtilizador.AutoSize = True
        Me.lblUtilizador.Location = New System.Drawing.Point(20, 83)
        Me.lblUtilizador.Name = "lblUtilizador"
        Me.lblUtilizador.Size = New System.Drawing.Size(75, 19)
        Me.lblUtilizador.TabIndex = 2
        Me.lblUtilizador.Text = "Utilizador:"
        ' 
        ' cmbLivro
        ' 
        Me.cmbLivro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbLivro.FormattingEnabled = True
        Me.cmbLivro.Location = New System.Drawing.Point(20, 45)
        Me.cmbLivro.Name = "cmbLivro"
        Me.cmbLivro.Size = New System.Drawing.Size(400, 25)
        Me.cmbLivro.TabIndex = 1
        ' 
        ' lblLivro
        ' 
        Me.lblLivro.AutoSize = True
        Me.lblLivro.Location = New System.Drawing.Point(20, 23)
        Me.lblLivro.Name = "lblLivro"
        Me.lblLivro.Size = New System.Drawing.Size(43, 19)
        Me.lblLivro.TabIndex = 0
        Me.lblLivro.Text = "Livro:"
        ' 
        ' btnRegistarEmprestimo
        ' 
        Me.btnRegistarEmprestimo.BackColor = System.Drawing.Color.DarkGreen
        Me.btnRegistarEmprestimo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRegistarEmprestimo.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnRegistarEmprestimo.ForeColor = System.Drawing.Color.White
        Me.btnRegistarEmprestimo.Location = New System.Drawing.Point(20, 300)
        Me.btnRegistarEmprestimo.Name = "btnRegistarEmprestimo"
        Me.btnRegistarEmprestimo.Size = New System.Drawing.Size(200, 40)
        Me.btnRegistarEmprestimo.TabIndex = 2
        Me.btnRegistarEmprestimo.Text = "📥 Registar Empréstimo"
        Me.btnRegistarEmprestimo.UseVisualStyleBackColor = False
        ' 
        ' btnRegistarDevolucao
        ' 
        Me.btnRegistarDevolucao.BackColor = System.Drawing.Color.DarkBlue
        Me.btnRegistarDevolucao.Enabled = False
        Me.btnRegistarDevolucao.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRegistarDevolucao.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnRegistarDevolucao.ForeColor = System.Drawing.Color.White
        Me.btnRegistarDevolucao.Location = New System.Drawing.Point(240, 300)
        Me.btnRegistarDevolucao.Name = "btnRegistarDevolucao"
        Me.btnRegistarDevolucao.Size = New System.Drawing.Size(180, 40)
        Me.btnRegistarDevolucao.TabIndex = 3
        Me.btnRegistarDevolucao.Text = "📤 Registar Devolução"
        Me.btnRegistarDevolucao.UseVisualStyleBackColor = False
        ' 
        ' btnLimpar
        ' 
        Me.btnLimpar.BackColor = System.Drawing.Color.Gray
        Me.btnLimpar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLimpar.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnLimpar.ForeColor = System.Drawing.Color.White
        Me.btnLimpar.Location = New System.Drawing.Point(20, 360)
        Me.btnLimpar.Name = "btnLimpar"
        Me.btnLimpar.Size = New System.Drawing.Size(140, 40)
        Me.btnLimpar.TabIndex = 4
        Me.btnLimpar.Text = "🔄 Limpar"
        Me.btnLimpar.UseVisualStyleBackColor = False
        ' 
        ' grpLista
        ' 
        Me.grpLista.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpLista.Controls.Add(Me.lblAtivos)
        Me.grpLista.Controls.Add(Me.lblTotal)
        Me.grpLista.Controls.Add(Me.dgvEmprestimos)
        Me.grpLista.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.grpLista.Location = New System.Drawing.Point(490, 60)
        Me.grpLista.Name = "grpLista"
        Me.grpLista.Size = New System.Drawing.Size(680, 450)
        Me.grpLista.TabIndex = 5
        Me.grpLista.TabStop = False
        Me.grpLista.Text = "Lista de Empréstimos"
        ' 
        ' lblAtivos
        ' 
        Me.lblAtivos.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblAtivos.AutoSize = True
        Me.lblAtivos.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblAtivos.ForeColor = System.Drawing.Color.DarkOrange
        Me.lblAtivos.Location = New System.Drawing.Point(150, 425)
        Me.lblAtivos.Name = "lblAtivos"
        Me.lblAtivos.Size = New System.Drawing.Size(56, 15)
        Me.lblAtivos.TabIndex = 2
        Me.lblAtivos.Text = "Ativos: 0"
        ' 
        ' lblTotal
        ' 
        Me.lblTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTotal.Location = New System.Drawing.Point(10, 425)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(43, 15)
        Me.lblTotal.TabIndex = 1
        Me.lblTotal.Text = "Total: 0"
        ' 
        ' dgvEmprestimos
        ' 
        Me.dgvEmprestimos.AllowUserToAddRows = False
        Me.dgvEmprestimos.AllowUserToDeleteRows = False
        Me.dgvEmprestimos.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvEmprestimos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvEmprestimos.BackgroundColor = System.Drawing.Color.White
        Me.dgvEmprestimos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvEmprestimos.Location = New System.Drawing.Point(10, 30)
        Me.dgvEmprestimos.MultiSelect = False
        Me.dgvEmprestimos.Name = "dgvEmprestimos"
        Me.dgvEmprestimos.ReadOnly = True
        Me.dgvEmprestimos.RowHeadersVisible = False
        Me.dgvEmprestimos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvEmprestimos.Size = New System.Drawing.Size(660, 390)
        Me.dgvEmprestimos.TabIndex = 0
        ' 
        ' lblEmprestimoSelecionado
        ' 
        Me.lblEmprestimoSelecionado.AutoSize = True
        Me.lblEmprestimoSelecionado.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblEmprestimoSelecionado.ForeColor = System.Drawing.Color.DarkBlue
        Me.lblEmprestimoSelecionado.Location = New System.Drawing.Point(180, 375)
        Me.lblEmprestimoSelecionado.Name = "lblEmprestimoSelecionado"
        Me.lblEmprestimoSelecionado.Size = New System.Drawing.Size(213, 15)
        Me.lblEmprestimoSelecionado.TabIndex = 6
        Me.lblEmprestimoSelecionado.Text = "Empréstimo Selecionado: Nenhum"
        ' 
        ' btnVerAtivos
        ' 
        Me.btnVerAtivos.BackColor = System.Drawing.Color.DarkOrange
        Me.btnVerAtivos.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnVerAtivos.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnVerAtivos.ForeColor = System.Drawing.Color.White
        Me.btnVerAtivos.Location = New System.Drawing.Point(330, 420)
        Me.btnVerAtivos.Name = "btnVerAtivos"
        Me.btnVerAtivos.Size = New System.Drawing.Size(120, 35)
        Me.btnVerAtivos.TabIndex = 7
        Me.btnVerAtivos.Text = "Ver Ativos"
        Me.btnVerAtivos.UseVisualStyleBackColor = False
        ' 
        ' btnVerTodos
        ' 
        Me.btnVerTodos.BackColor = System.Drawing.Color.SteelBlue
        Me.btnVerTodos.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnVerTodos.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnVerTodos.ForeColor = System.Drawing.Color.White
        Me.btnVerTodos.Location = New System.Drawing.Point(180, 420)
        Me.btnVerTodos.Name = "btnVerTodos"
        Me.btnVerTodos.Size = New System.Drawing.Size(130, 35)
        Me.btnVerTodos.TabIndex = 8
        Me.btnVerTodos.Text = "Ver Todos"
        Me.btnVerTodos.UseVisualStyleBackColor = False
        ' 
        ' FrmEmprestimos
        ' 
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(1184, 531)
        Me.Controls.Add(Me.btnVerTodos)
        Me.Controls.Add(Me.btnVerAtivos)
        Me.Controls.Add(Me.lblEmprestimoSelecionado)
        Me.Controls.Add(Me.grpLista)
        Me.Controls.Add(Me.btnLimpar)
        Me.Controls.Add(Me.btnRegistarDevolucao)
        Me.Controls.Add(Me.btnRegistarEmprestimo)
        Me.Controls.Add(Me.grpNovoEmprestimo)
        Me.Controls.Add(Me.lblTitulo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "FrmEmprestimos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Gestão de Empréstimos"
        Me.grpNovoEmprestimo.ResumeLayout(False)
        Me.grpNovoEmprestimo.PerformLayout()
        Me.grpLista.ResumeLayout(False)
        Me.grpLista.PerformLayout()
        CType(Me.dgvEmprestimos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitulo As Label
    Friend WithEvents grpNovoEmprestimo As GroupBox
    Friend WithEvents dtpDataDevolucao As DateTimePicker
    Friend WithEvents lblDataDevolucao As Label
    Friend WithEvents dtpDataEmprestimo As DateTimePicker
    Friend WithEvents lblDataEmprestimo As Label
    Friend WithEvents cmbUtilizador As ComboBox
    Friend WithEvents lblUtilizador As Label
    Friend WithEvents cmbLivro As ComboBox
    Friend WithEvents lblLivro As Label
    Friend WithEvents btnRegistarEmprestimo As Button
    Friend WithEvents btnRegistarDevolucao As Button
    Friend WithEvents btnLimpar As Button
    Friend WithEvents grpLista As GroupBox
    Friend WithEvents dgvEmprestimos As DataGridView
    Friend WithEvents lblTotal As Label
    Friend WithEvents lblEmprestimoSelecionado As Label
    Friend WithEvents lblAtivos As Label
    Friend WithEvents btnVerAtivos As Button
    Friend WithEvents btnVerTodos As Button

End Class
