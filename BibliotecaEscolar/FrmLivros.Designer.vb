<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmLivros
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
        Me.cmbEstado = New System.Windows.Forms.ComboBox()
        Me.lblEstado = New System.Windows.Forms.Label()
        Me.txtAno = New System.Windows.Forms.TextBox()
        Me.lblAno = New System.Windows.Forms.Label()
        Me.txtAutor = New System.Windows.Forms.TextBox()
        Me.lblAutor = New System.Windows.Forms.Label()
        Me.txtTitulo = New System.Windows.Forms.TextBox()
        Me.lblTituloLivro = New System.Windows.Forms.Label()
        Me.btnGuardar = New System.Windows.Forms.Button()
        Me.btnEliminar = New System.Windows.Forms.Button()
        Me.btnLimpar = New System.Windows.Forms.Button()
        Me.grpLista = New System.Windows.Forms.GroupBox()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.dgvLivros = New System.Windows.Forms.DataGridView()
        Me.grpPesquisa = New System.Windows.Forms.GroupBox()
        Me.btnPesquisar = New System.Windows.Forms.Button()
        Me.txtPesquisa = New System.Windows.Forms.TextBox()
        Me.lblPesquisa = New System.Windows.Forms.Label()
        Me.lblModo = New System.Windows.Forms.Label()
        Me.grpDados.SuspendLayout()
        Me.grpLista.SuspendLayout()
        CType(Me.dgvLivros, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpPesquisa.SuspendLayout()
        Me.SuspendLayout()
        ' 
        ' lblTitulo
        ' 
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTitulo.ForeColor = System.Drawing.Color.RoyalBlue
        Me.lblTitulo.Location = New System.Drawing.Point(20, 15)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(229, 30)
        Me.lblTitulo.TabIndex = 0
        Me.lblTitulo.Text = "📖 Gestão de Livros"
        ' 
        ' grpDados
        ' 
        Me.grpDados.Controls.Add(Me.cmbEstado)
        Me.grpDados.Controls.Add(Me.lblEstado)
        Me.grpDados.Controls.Add(Me.txtAno)
        Me.grpDados.Controls.Add(Me.lblAno)
        Me.grpDados.Controls.Add(Me.txtAutor)
        Me.grpDados.Controls.Add(Me.lblAutor)
        Me.grpDados.Controls.Add(Me.txtTitulo)
        Me.grpDados.Controls.Add(Me.lblTituloLivro)
        Me.grpDados.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.grpDados.Location = New System.Drawing.Point(20, 60)
        Me.grpDados.Name = "grpDados"
        Me.grpDados.Size = New System.Drawing.Size(450, 220)
        Me.grpDados.TabIndex = 1
        Me.grpDados.TabStop = False
        Me.grpDados.Text = "Dados do Livro"
        ' 
        ' cmbEstado
        ' 
        Me.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbEstado.FormattingEnabled = True
        Me.cmbEstado.Location = New System.Drawing.Point(120, 160)
        Me.cmbEstado.Name = "cmbEstado"
        Me.cmbEstado.Size = New System.Drawing.Size(150, 25)
        Me.cmbEstado.TabIndex = 7
        ' 
        ' lblEstado
        ' 
        Me.lblEstado.AutoSize = True
        Me.lblEstado.Location = New System.Drawing.Point(20, 163)
        Me.lblEstado.Name = "lblEstado"
        Me.lblEstado.Size = New System.Drawing.Size(53, 19)
        Me.lblEstado.TabIndex = 6
        Me.lblEstado.Text = "Estado:"
        ' 
        ' txtAno
        ' 
        Me.txtAno.Location = New System.Drawing.Point(320, 120)
        Me.txtAno.Name = "txtAno"
        Me.txtAno.Size = New System.Drawing.Size(100, 25)
        Me.txtAno.TabIndex = 5
        ' 
        ' lblAno
        ' 
        Me.lblAno.AutoSize = True
        Me.lblAno.Location = New System.Drawing.Point(280, 123)
        Me.lblAno.Name = "lblAno"
        Me.lblAno.Size = New System.Drawing.Size(36, 19)
        Me.lblAno.TabIndex = 4
        Me.lblAno.Text = "Ano:"
        ' 
        ' txtAutor
        ' 
        Me.txtAutor.Location = New System.Drawing.Point(120, 80)
        Me.txtAutor.Name = "txtAutor"
        Me.txtAutor.Size = New System.Drawing.Size(300, 25)
        Me.txtAutor.TabIndex = 3
        ' 
        ' lblAutor
        ' 
        Me.lblAutor.AutoSize = True
        Me.lblAutor.Location = New System.Drawing.Point(20, 83)
        Me.lblAutor.Name = "lblAutor"
        Me.lblAutor.Size = New System.Drawing.Size(46, 19)
        Me.lblAutor.TabIndex = 2
        Me.lblAutor.Text = "Autor:"
        ' 
        ' txtTitulo
        ' 
        Me.txtTitulo.Location = New System.Drawing.Point(120, 40)
        Me.txtTitulo.Name = "txtTitulo"
        Me.txtTitulo.Size = New System.Drawing.Size(300, 25)
        Me.txtTitulo.TabIndex = 1
        ' 
        ' lblTituloLivro
        ' 
        Me.lblTituloLivro.AutoSize = True
        Me.lblTituloLivro.Location = New System.Drawing.Point(20, 43)
        Me.lblTituloLivro.Name = "lblTituloLivro"
        Me.lblTituloLivro.Size = New System.Drawing.Size(47, 19)
        Me.lblTituloLivro.TabIndex = 0
        Me.lblTituloLivro.Text = "Título:"
        ' 
        ' btnGuardar
        ' 
        Me.btnGuardar.BackColor = System.Drawing.Color.DarkGreen
        Me.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGuardar.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnGuardar.ForeColor = System.Drawing.Color.White
        Me.btnGuardar.Location = New System.Drawing.Point(20, 300)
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
        Me.btnEliminar.Location = New System.Drawing.Point(180, 300)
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
        Me.btnLimpar.Location = New System.Drawing.Point(340, 300)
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
        Me.grpLista.Controls.Add(Me.dgvLivros)
        Me.grpLista.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.grpLista.Location = New System.Drawing.Point(490, 60)
        Me.grpLista.Name = "grpLista"
        Me.grpLista.Size = New System.Drawing.Size(480, 420)
        Me.grpLista.TabIndex = 5
        Me.grpLista.TabStop = False
        Me.grpLista.Text = "Lista de Livros"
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
        ' dgvLivros
        ' 
        Me.dgvLivros.AllowUserToAddRows = False
        Me.dgvLivros.AllowUserToDeleteRows = False
        Me.dgvLivros.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvLivros.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvLivros.BackgroundColor = System.Drawing.Color.White
        Me.dgvLivros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLivros.Location = New System.Drawing.Point(10, 30)
        Me.dgvLivros.MultiSelect = False
        Me.dgvLivros.Name = "dgvLivros"
        Me.dgvLivros.ReadOnly = True
        Me.dgvLivros.RowHeadersVisible = False
        Me.dgvLivros.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvLivros.Size = New System.Drawing.Size(460, 360)
        Me.dgvLivros.TabIndex = 0
        ' 
        ' grpPesquisa
        ' 
        Me.grpPesquisa.Controls.Add(Me.btnPesquisar)
        Me.grpPesquisa.Controls.Add(Me.txtPesquisa)
        Me.grpPesquisa.Controls.Add(Me.lblPesquisa)
        Me.grpPesquisa.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.grpPesquisa.Location = New System.Drawing.Point(20, 360)
        Me.grpPesquisa.Name = "grpPesquisa"
        Me.grpPesquisa.Size = New System.Drawing.Size(450, 100)
        Me.grpPesquisa.TabIndex = 6
        Me.grpPesquisa.TabStop = False
        Me.grpPesquisa.Text = "Pesquisa"
        ' 
        ' btnPesquisar
        ' 
        Me.btnPesquisar.BackColor = System.Drawing.Color.SteelBlue
        Me.btnPesquisar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPesquisar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnPesquisar.ForeColor = System.Drawing.Color.White
        Me.btnPesquisar.Location = New System.Drawing.Point(340, 40)
        Me.btnPesquisar.Name = "btnPesquisar"
        Me.btnPesquisar.Size = New System.Drawing.Size(100, 30)
        Me.btnPesquisar.TabIndex = 2
        Me.btnPesquisar.Text = "🔍 Procurar"
        Me.btnPesquisar.UseVisualStyleBackColor = False
        ' 
        ' txtPesquisa
        ' 
        Me.txtPesquisa.Location = New System.Drawing.Point(80, 42)
        Me.txtPesquisa.Name = "txtPesquisa"
        Me.txtPesquisa.Size = New System.Drawing.Size(250, 25)
        Me.txtPesquisa.TabIndex = 1
        ' 
        ' lblPesquisa
        ' 
        Me.lblPesquisa.AutoSize = True
        Me.lblPesquisa.Location = New System.Drawing.Point(20, 45)
        Me.lblPesquisa.Name = "lblPesquisa"
        Me.lblPesquisa.Size = New System.Drawing.Size(48, 19)
        Me.lblPesquisa.TabIndex = 0
        Me.lblPesquisa.Text = "Título:"
        ' 
        ' lblModo
        ' 
        Me.lblModo.AutoSize = True
        Me.lblModo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblModo.ForeColor = System.Drawing.Color.DarkGreen
        Me.lblModo.Location = New System.Drawing.Point(330, 25)
        Me.lblModo.Name = "lblModo"
        Me.lblModo.Size = New System.Drawing.Size(82, 15)
        Me.lblModo.TabIndex = 7
        Me.lblModo.Text = "Modo: Inserir"
        ' 
        ' FrmLivros
        ' 
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(984, 501)
        Me.Controls.Add(Me.lblModo)
        Me.Controls.Add(Me.grpPesquisa)
        Me.Controls.Add(Me.grpLista)
        Me.Controls.Add(Me.btnLimpar)
        Me.Controls.Add(Me.btnEliminar)
        Me.Controls.Add(Me.btnGuardar)
        Me.Controls.Add(Me.grpDados)
        Me.Controls.Add(Me.lblTitulo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "FrmLivros"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Gestão de Livros"
        Me.grpDados.ResumeLayout(False)
        Me.grpDados.PerformLayout()
        Me.grpLista.ResumeLayout(False)
        Me.grpLista.PerformLayout()
        CType(Me.dgvLivros, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpPesquisa.ResumeLayout(False)
        Me.grpPesquisa.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitulo As Label
    Friend WithEvents grpDados As GroupBox
    Friend WithEvents cmbEstado As ComboBox
    Friend WithEvents lblEstado As Label
    Friend WithEvents txtAno As TextBox
    Friend WithEvents lblAno As Label
    Friend WithEvents txtAutor As TextBox
    Friend WithEvents lblAutor As Label
    Friend WithEvents txtTitulo As TextBox
    Friend WithEvents lblTituloLivro As Label
    Friend WithEvents btnGuardar As Button
    Friend WithEvents btnEliminar As Button
    Friend WithEvents btnLimpar As Button
    Friend WithEvents grpLista As GroupBox
    Friend WithEvents dgvLivros As DataGridView
    Friend WithEvents lblTotal As Label
    Friend WithEvents grpPesquisa As GroupBox
    Friend WithEvents btnPesquisar As Button
    Friend WithEvents txtPesquisa As TextBox
    Friend WithEvents lblPesquisa As Label
    Friend WithEvents lblModo As Label

End Class
