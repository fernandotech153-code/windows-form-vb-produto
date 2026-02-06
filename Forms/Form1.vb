Public Class Form1
    ' Instancia o repositório que acabamos de corrigir
    Private ReadOnly _repositorio As New ProdutoRepository()

    Private Async Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue
        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.ReadOnly = True
        Await CarregarDados()
    End Sub

    Private Async Sub btnSalvar_Click(sender As Object, e As EventArgs) Handles btnSalvar.Click
        Dim p As New Produto With {
            .Nome = txtNome.Text,
            .Preco = Decimal.Parse(txtPreco.Text),
            .Estoque = Integer.Parse(txtEstoque.Text)
        }

        If _idEdicao = 0 Then
            Await _repositorio.Inserir(p) ' Novo
        Else
            p.Id = _idEdicao
            Await _repositorio.Alterar(p) ' Editando existente
            _idEdicao = 0
            btnSalvar.Text = "Salvar"
        End If

        LimparCampos()
        Await CarregarDados() ' Função que criamos para atualizar a grade
    End Sub

    Private Async Sub btnExcluir_Click(sender As Object, e As EventArgs) Handles btnExcluir.Click, btnExcluir.Click
        If DataGridView1.SelectedRows.Count > 0 Then
            Dim id = Convert.ToInt32(DataGridView1.SelectedRows(0).Cells("Id").Value)

            If MessageBox.Show("Excluir produto #" & id & "?", "Confirmação", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                Await _repositorio.Excluir(id)
                Await CarregarDados()
            End If
        End If
    End Sub

    Private Sub btnNovo_Click(sender As Object, e As EventArgs) Handles btnNovo.Click
        _idEdicao = 0 ' Reseta o ID para zero (indica novo cadastro)
        LimparCampos() ' Limpa as caixas de texto
        btnSalvar.Text = "Salvar" ' Volta o texto original do botão
        txtNome.Focus() ' Coloca o cursor no campo Nome
    End Sub

    Private Sub txtPreco_Leave(sender As Object, e As EventArgs) Handles txtPreco.Leave
        If Decimal.TryParse(txtPreco.Text, Nothing) Then
            ' Formata como moeda local (R$) sem o símbolo para facilitar o Parse posterior
            txtPreco.Text = Format(CDbl(txtPreco.Text), "N2")
        End If
    End Sub

    Private Sub txtPreco_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPreco.KeyPress
        ' Permite apenas números, a vírgula (decimal) e o Backspace
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "," AndAlso e.KeyChar <> ControlChars.Back Then
            e.Handled = True
        End If

        ' Impede que o usuário digite mais de uma vírgula
        If e.KeyChar = "," AndAlso txtPreco.Text.Contains(",") Then
            e.Handled = True
        End If
    End Sub

    Private Sub LimparCampos()
        txtNome.Clear()
        txtPreco.Clear()
    End Sub

    Private Async Function CarregarDados() As Task
        Try
            ' Chama o método do seu ProdutoRepository que já está funcionando
            Dim produtos = Await _repositorio.ListarTodos()

            ' Atualiza a interface (a grade cinza)
            DataGridView1.DataSource = produtos.ToList()
        Catch ex As Exception
            MessageBox.Show("Erro ao atualizar lista: " & ex.Message)
        End Try
    End Function

    Private _idEdicao As Integer = 0

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim linha = DataGridView1.Rows(e.RowIndex)

            ' Preenche os campos com os valores da linha selecionada
            _idEdicao = Convert.ToInt32(linha.Cells("Id").Value)
            txtNome.Text = linha.Cells("Nome").Value.ToString()
            txtPreco.Text = linha.Cells("Preco").Value.ToString()
            txtEstoque.Text = linha.Cells("Estoque").Value.ToString()

            btnSalvar.Text = "Atualizar" ' Muda o texto do botão para indicar edição
        End If
    End Sub
End Class
