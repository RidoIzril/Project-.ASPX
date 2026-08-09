Imports MySql.Data.MySqlClient
Imports System.Data

Namespace uas
    Public Class Report
        Inherits System.Web.UI.Page
        Dim connStr As String = "Server=localhost;Database=sbyfest;Uid=root;Pwd=;"
        Dim conn As New MySqlConnection(connStr)

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            ' Redirect to login if session is not set
            If Session("username") Is Nothing Then
                Response.Redirect("index.aspx")
            End If

            If Not IsPostBack Then
                BindGrid()
            End If
        End Sub

        Private Sub BindGrid()
            Try
                Dim cmd As New MySqlCommand("SELECT * FROM transaksi", conn)
                Dim da As New MySqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)
                GridView1.DataSource = dt
                GridView1.DataBind()
            Catch ex As Exception
                Response.Write("<script>alert('Error: " & ex.Message & "');</script>")
            End Try
        End Sub

        Protected Sub GridView1_RowCommand(sender As Object, e As GridViewCommandEventArgs)
            If e.CommandName = "Remove" Then
                Try
                    Dim idTransaksi As Integer = Convert.ToInt32(e.CommandArgument)
                    Dim query As String = "DELETE FROM transaksi WHERE id_transaksi = @id_transaksi"

                    Using conn As New MySqlConnection(connStr)
                        Using cmd As New MySqlCommand(query, conn)
                            cmd.Parameters.AddWithValue("@id_transaksi", idTransaksi)
                            conn.Open()
                            cmd.ExecuteNonQuery()
                        End Using
                    End Using

                    BindGrid()
                    Response.Write("<script>alert('Data berhasil dihapus!');</script>")
                Catch ex As Exception
                    Response.Write("<script>alert('Error: " & ex.Message & "');</script>")
                End Try
            End If
        End Sub
    End Class
End Namespace