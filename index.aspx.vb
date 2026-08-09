Imports MySql.Data.MySqlClient
Imports System.Data

Namespace uas
    Public Class index
        Inherits System.Web.UI.Page

        Protected Sub btnLogin_Click(sender As Object, e As EventArgs)
            Dim connStr As String = "Server=localhost;Database=sbyfest;Uid=root;Pwd=;"
            Dim conn As New MySqlConnection(connStr)
            Dim cmd As New MySqlCommand("SELECT * FROM users WHERE username=@username AND password=@password", conn)
            cmd.Parameters.AddWithValue("@username", txtUsername.Text)
            cmd.Parameters.AddWithValue("@password", txtPassword.Text)

            Try
                conn.Open()
                Dim reader As MySqlDataReader = cmd.ExecuteReader()
                If reader.HasRows Then
                    Session("username") = txtUsername.Text
                    Response.Redirect("Home.aspx")
                Else
                    lblError.Text = "Username atau Password salah!"
                End If
            Catch ex As Exception
                lblError.Text = "Terjadi kesalahan: " & ex.Message
            Finally
                conn.Close()
            End Try
        End Sub
    End Class
End Namespace
