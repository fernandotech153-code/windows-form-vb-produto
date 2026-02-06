<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
        DataGridView1 = New DataGridView()
        btnSalvar = New Button()
        btnExcluir = New Button()
        txtNome = New TextBox()
        txtPreco = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        btnNovo = New Button()
        Label3 = New Label()
        txtEstoque = New TextBox()
        Panel1 = New Panel()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(12, 9)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(454, 303)
        DataGridView1.TabIndex = 0
        ' 
        ' btnSalvar
        ' 
        btnSalvar.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnSalvar.Location = New Point(472, 263)
        btnSalvar.Name = "btnSalvar"
        btnSalvar.Size = New Size(100, 23)
        btnSalvar.TabIndex = 1
        btnSalvar.Text = "Salvar"
        btnSalvar.UseVisualStyleBackColor = True
        ' 
        ' btnExcluir
        ' 
        btnExcluir.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnExcluir.Location = New Point(472, 292)
        btnExcluir.Name = "btnExcluir"
        btnExcluir.Size = New Size(100, 23)
        btnExcluir.TabIndex = 2
        btnExcluir.Text = "Excluir"
        btnExcluir.UseVisualStyleBackColor = True
        ' 
        ' txtNome
        ' 
        txtNome.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        txtNome.Location = New Point(472, 30)
        txtNome.Name = "txtNome"
        txtNome.Size = New Size(100, 23)
        txtNome.TabIndex = 3
        ' 
        ' txtPreco
        ' 
        txtPreco.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        txtPreco.Location = New Point(472, 86)
        txtPreco.Name = "txtPreco"
        txtPreco.Size = New Size(100, 23)
        txtPreco.TabIndex = 4
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Label1.AutoSize = True
        Label1.Location = New Point(472, 12)
        Label1.Name = "Label1"
        Label1.Size = New Size(40, 15)
        Label1.TabIndex = 5
        Label1.Text = "Nome"
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Label2.AutoSize = True
        Label2.Location = New Point(472, 68)
        Label2.Name = "Label2"
        Label2.Size = New Size(37, 15)
        Label2.TabIndex = 6
        Label2.Text = "Preço"
        ' 
        ' btnNovo
        ' 
        btnNovo.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnNovo.Location = New Point(472, 234)
        btnNovo.Name = "btnNovo"
        btnNovo.Size = New Size(100, 23)
        btnNovo.TabIndex = 7
        btnNovo.Text = "Novo"
        btnNovo.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Label3.AutoSize = True
        Label3.Location = New Point(472, 125)
        Label3.Name = "Label3"
        Label3.Size = New Size(49, 15)
        Label3.TabIndex = 9
        Label3.Text = "Estoque"
        ' 
        ' txtEstoque
        ' 
        txtEstoque.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        txtEstoque.Location = New Point(472, 143)
        txtEstoque.Name = "txtEstoque"
        txtEstoque.Size = New Size(100, 23)
        txtEstoque.TabIndex = 8
        ' 
        ' Panel1
        ' 
        Panel1.Anchor = AnchorStyles.Right
        Panel1.Location = New Point(472, 9)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(100, 306)
        Panel1.TabIndex = 10
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(581, 327)
        Controls.Add(Label3)
        Controls.Add(txtEstoque)
        Controls.Add(btnNovo)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtPreco)
        Controls.Add(txtNome)
        Controls.Add(btnExcluir)
        Controls.Add(btnSalvar)
        Controls.Add(DataGridView1)
        Controls.Add(Panel1)
        Name = "Form1"
        ShowIcon = False
        StartPosition = FormStartPosition.CenterScreen
        Text = "Gestão de Produtos - Beltis"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents btnSalvar As Button
    Friend WithEvents btnExcluir As Button
    Friend WithEvents txtNome As TextBox
    Friend WithEvents txtPreco As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnNovo As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents txtEstoque As TextBox
    Friend WithEvents Panel1 As Panel

End Class
