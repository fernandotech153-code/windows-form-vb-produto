Imports System.Data.SqlClient
Imports Dapper

Public Class ProdutoRepository
    ' Use a string de conexão da sua API C#
    Private ReadOnly _connectionString As String = "Server=.\SQLDEV2025;Database=SistemaGeral;Trusted_Connection=True;"

    Public Async Function ListarTodos() As Task(Of IEnumerable(Of Produto))
        Using conn As New SqlConnection(_connectionString)
            ' Garanta que o banco está aberto
            Await conn.OpenAsync()

            ' Use o método de extensão direto na conexão
            Return Await conn.QueryAsync(Of Produto)("SELECT * FROM Produtos")
        End Using
    End Function
    Public Async Function Inserir(novo As Produto) As Task
        Using conn As New SqlConnection(_connectionString)
            Dim sql = "INSERT INTO Produtos (Nome, Preco, Estoque, Ativo) VALUES (@Nome, @Preco, @Estoque, 1)"
            Await conn.ExecuteAsync(sql, novo)
        End Using
    End Function

    ' Método para Excluir (Delete)
    Public Async Function Excluir(id As Integer) As Task
        Using conn As New SqlConnection(_connectionString)
            Dim sql = "DELETE FROM Produtos WHERE Id = @Id"
            Await conn.ExecuteAsync(sql, New With {.Id = id})
        End Using
    End Function

    ' Método para Alterar incluindo Estoque
    Public Async Function Alterar(p As Produto) As Task
        Using conn As New SqlConnection(_connectionString)
            ' Adicionada a coluna Estoque no SET
            Dim sql = "UPDATE Produtos SET Nome = @Nome, Preco = @Preco, Estoque = @Estoque WHERE Id = @Id"
            Await conn.ExecuteAsync(sql, p)
        End Using
    End Function
End Class