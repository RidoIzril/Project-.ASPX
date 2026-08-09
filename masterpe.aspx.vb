Imports MySql.Data.MySqlClient
Imports System.Data

Namespace uas
    Public Class masterpe
        Inherits System.Web.UI.Page

        Dim connStr As String = "Server=localhost;Database=sbyfest;Uid=root;Pwd=;"
        Dim conn As New MySqlConnection(connStr)

        Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
            ' Redirect to login if session is not set
            If Session("username") Is Nothing Then
                Response.Redirect("index.aspx")
            End If

            If Not IsPostBack Then
                BindGrid()
            End If
        End Sub

        ' Mengisi data ke dalam GridView
        Private Sub BindGrid()
            Try
                Dim cmd As New MySqlCommand("SELECT * FROM pelanggan", conn)
                Dim da As New MySqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)
                GridView1.EditIndex = -1 ' Pastikan tidak dalam Edit Mode
                GridView1.DataSource = dt
                GridView1.DataBind()
            Catch ex As Exception
                lblMessage.Text = "Error: " & ex.Message
            End Try
        End Sub

        ' Menyimpan data baru
        Protected Sub btnSimpan_Click(sender As Object, e As EventArgs)
            Try
                Dim cmd As New MySqlCommand("INSERT INTO pelanggan (nama, alamat, no_telepon) VALUES (@nama, @alamat, @no_telepon)", conn)
                cmd.Parameters.AddWithValue("@nama", txtNama.Text)
                cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text)
                cmd.Parameters.AddWithValue("@no_telepon", txtNoTelepon.Text)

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

        ' Method to handle the update process
        Protected Sub btnUpdate_Click(sender As Object, e As EventArgs)
            Try
                ' Get the ID of the pelanggan from ViewState
                Dim idPelanggan As Integer = Convert.ToInt32(ViewState("SelectedPelangganId"))

                ' Execute the update query
                Dim cmd As New MySqlCommand("UPDATE pelanggan SET nama=@nama, alamat=@alamat, no_telepon=@telp WHERE id_pelanggan=@id", conn)
                cmd.Parameters.AddWithValue("@nama", txtNama.Text)
                cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text)
                cmd.Parameters.AddWithValue("@telp", txtNoTelepon.Text)
                cmd.Parameters.AddWithValue("@id", idPelanggan)

                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()

                ' Refresh the grid and clear the fields
                BindGrid()
                ClearFields()
                lblMessage.Text = "Data berhasil diperbarui."

                ' Exit the edit mode of GridView
                GridView1.EditIndex = -1

                ' Rebind the gridview to reflect changes
                BindGrid()

                ' Disable the Update button and enable the Save button again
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

        Protected Sub btnDelete_Click(sender As Object, e As EventArgs)
            Try
                ' Retrieve the ID of the selected pelanggan from ViewState
                Dim idPelanggan As Integer = Convert.ToInt32(ViewState("SelectedPelangganId"))

                ' Execute the delete query
                Dim cmd As New MySqlCommand("DELETE FROM pelanggan WHERE id_pelanggan = @id", conn)
                cmd.Parameters.AddWithValue("@id", idPelanggan)

                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()

                ' Refresh the grid and clear the fields
                BindGrid()
                ClearFields()
                lblMessage.Text = "Data berhasil dihapus."

                ' Exit the edit mode of GridView
                GridView1.EditIndex = -1

                ' Disable the Update and Delete buttons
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

        ' Menangani perintah pada GridView (Edit dan Delete)
        Protected Sub GridView1_RowEditing(sender As Object, e As GridViewEditEventArgs)
            ' Get the ID of the selected row
            Dim idPelanggan As Integer = Convert.ToInt32(GridView1.DataKeys(e.NewEditIndex).Value)

            ' Create command to get data based on the selected ID
            Dim cmd As New MySqlCommand("SELECT * FROM pelanggan WHERE id_pelanggan = @id", conn)
            cmd.Parameters.AddWithValue("@id", idPelanggan)

            conn.Open()
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then
                ' Populate TextBox and DropDownList with the data
                txtNama.Text = reader("nama").ToString()
                txtAlamat.Text = reader("alamat").ToString()
                txtNoTelepon.Text = reader("no_telepon").ToString()
            End If

            reader.Close()
            conn.Close()

            ' Store the selected pelanggan id in ViewState for update later
            ViewState("SelectedPelangganId") = idPelanggan

            ' Set button to Update mode
            btnUpdate.Enabled = True
            btnDelete.Enabled = True
            btnSimpan.Enabled = False
        End Sub
        Private Sub ClearFields()
            txtNama.Text = ""
            txtAlamat.Text = ""
            txtNoTelepon.Text = ""
        End Sub
    End Class
End Namespace