Imports MySql.Data.MySqlClient
Imports System.Data

Namespace uas
    Public Class mastermo
        Inherits System.Web.UI.Page

        Dim connStr As String = "Server=localhost;Database=sbyfest;Uid=root;Pwd=;"
        Dim conn As New MySqlConnection(connStr)

        ' Called when the page is first loaded
        Protected Sub Page_Load(sender As Object, e As EventArgs)
            ' Redirect to login if session is not set
            If Session("username") Is Nothing Then
                Response.Redirect("index.aspx")
            End If

            If Not IsPostBack Then
                BindGrid()
            End If
        End Sub

        ' Method to bind GridView with data
        Private Sub BindGrid()
            Try
                Dim cmd As New MySqlCommand("SELECT * FROM tiket", conn)
                Dim da As New MySqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)
                GridView1.EditIndex = -1 ' Ensure not in Edit Mode
                GridView1.DataSource = dt
                GridView1.DataBind()
            Catch ex As Exception
                lblMessage.Text = "Error: " & ex.Message
            End Try
        End Sub

        ' Method to save new data to the database
        Protected Sub btnSimpan_Click(sender As Object, e As EventArgs)
            Try
                Dim cmd As New MySqlCommand("INSERT INTO tiket (jenis_wahana, nama_wahana, harga_tiket, status) VALUES (@jenis_wahana, @nama_wahana, @harga_tiket, @status)", conn)
                cmd.Parameters.AddWithValue("@jenis_wahana", txtMerk.Text)
                cmd.Parameters.AddWithValue("@nama_wahana", txtModel.Text)
                cmd.Parameters.AddWithValue("@harga_tiket", txtHarga.Text)
                cmd.Parameters.AddWithValue("@status", ddlStatus.SelectedValue)

                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()

                BindGrid()
                ClearFields()
                lblMessage.Text = "Data berhasil disimpan."
            Catch ex As Exception
                lblMessage.Text = "Error: " & ex.Message
            Finally
                If conn.State = ConnectionState.Open Then
                    conn.Close()
                End If
            End Try
        End Sub

        ' Method to update data in the database
        Protected Sub btnUpdate_Click(sender As Object, e As EventArgs)
            Try
                Dim idTiket As Integer = Convert.ToInt32(ViewState("SelectedTiketId")) ' Correct ViewState key

                Dim cmd As New MySqlCommand("UPDATE tiket SET jenis_wahana=@jenis_wahana, nama_wahana=@nama_wahana, harga_tiket=@harga_tiket, status=@status WHERE id_tiket=@id", conn)
                cmd.Parameters.AddWithValue("@jenis_wahana", txtMerk.Text)
                cmd.Parameters.AddWithValue("@nama_wahana", txtModel.Text)
                cmd.Parameters.AddWithValue("@harga_tiket", txtHarga.Text)
                cmd.Parameters.AddWithValue("@status", ddlStatus.SelectedValue)
                cmd.Parameters.AddWithValue("@id", idTiket)

                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()

                BindGrid()
                ClearFields()
                lblMessage.Text = "Data berhasil diperbarui."
                btnSimpan.Enabled = True
                btnUpdate.Enabled = False
                btnDelete.Enabled = False
            Catch ex As Exception
                lblMessage.Text = "Error: " & ex.Message
            Finally
                If conn.State = ConnectionState.Open Then
                    conn.Close()
                End If
            End Try
        End Sub

        ' Method to delete data from the database
        Protected Sub btnDelete_Click(sender As Object, e As EventArgs)
            Try
                Dim idTiket As Integer = Convert.ToInt32(ViewState("SelectedTiketId")) ' Correct ViewState key

                Dim cmd As New MySqlCommand("DELETE FROM tiket WHERE id_tiket = @id", conn)
                cmd.Parameters.AddWithValue("@id", idTiket)

                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()

                BindGrid()
                ClearFields()
                lblMessage.Text = "Data berhasil dihapus."
                btnSimpan.Enabled = True
                btnUpdate.Enabled = False
                btnDelete.Enabled = False
            Catch ex As Exception
                lblMessage.Text = "Error: " & ex.Message
            Finally
                If conn.State = ConnectionState.Open Then
                    conn.Close()
                End If
            End Try
        End Sub

        ' Handle GridView row editing and store the selected id in ViewState
        Protected Sub GridView1_RowEditing(sender As Object, e As GridViewEditEventArgs)
            Dim idTiket As Integer = Convert.ToInt32(GridView1.DataKeys(e.NewEditIndex).Value)

            Dim cmd As New MySqlCommand("SELECT * FROM tiket WHERE id_tiket = @id", conn)
            cmd.Parameters.AddWithValue("@id", idTiket)

            conn.Open()
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then
                txtMerk.Text = reader("jenis_wahana").ToString()
                txtModel.Text = reader("nama_wahana").ToString()
                txtHarga.Text = reader("harga_tiket").ToString()
                ddlStatus.SelectedValue = reader("status").ToString()
            End If

            reader.Close()
            conn.Close()

            ViewState("SelectedTiketId") = idTiket ' Correct ViewState key

            btnUpdate.Enabled = True
            btnDelete.Enabled = True
            btnSimpan.Enabled = False
        End Sub

        ' Clear input fields
        Private Sub ClearFields()
            txtMerk.Text = ""
            txtModel.Text = ""
            txtHarga.Text = ""
            ddlStatus.SelectedIndex = 0
        End Sub
    End Class
End Namespace
