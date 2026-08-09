Imports MySql.Data.MySqlClient
Imports System.Data
Namespace uas
    Public Class FromTran
        Inherits System.Web.UI.Page
        Dim connStr As String = "Server=localhost;Database=sbyfest;Uid=root;Pwd=;"
        Dim conn As New MySqlConnection(connStr)

        Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
            ' Redirect to login if session is not set
            If Session("username") Is Nothing Then
                Response.Redirect("index.aspx")
            End If

            If Not IsPostBack Then
                LoadDropDownData()
            End If
        End Sub

        Private Sub LoadDropDownData()
            ' Load pelanggan
            Dim cmdPelanggan As New MySqlCommand("SELECT id_pelanggan, nama FROM pelanggan", conn)
            Dim cmdTiket As New MySqlCommand("SELECT id_tiket, nama_wahana FROM tiket WHERE status='Tersedia'", conn)

            ' Load pelanggan
            Dim daPelanggan As New MySqlDataAdapter(cmdPelanggan)
            Dim dtPelanggan As New DataTable()
            daPelanggan.Fill(dtPelanggan)

            ddlPelanggan.DataSource = dtPelanggan
            ddlPelanggan.DataTextField = "nama"
            ddlPelanggan.DataValueField = "id_pelanggan"
            ddlPelanggan.DataBind()

            Dim daTiket As New MySqlDataAdapter(cmdTiket)
            Dim dtTiket As New DataTable()
            daTiket.Fill(dtTiket)

            ddlTiket.DataSource = dtTiket
            ddlTiket.DataTextField = "nama_wahana"
            ddlTiket.DataValueField = "id_tiket"
            ddlTiket.DataBind()
        End Sub

        Protected Sub btnHitung_Click(sender As Object, e As EventArgs)
            Try
                ' Ambil harga dan nama mobil
                Dim cmd As New MySqlCommand("SELECT nama_wahana, harga_tiket FROM tiket WHERE id_tiket=@id", conn)
                cmd.Parameters.AddWithValue("@id", ddlTiket.SelectedValue)
                conn.Open()

                Dim reader As MySqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Dim harga As Decimal = Convert.ToDecimal(reader("harga_tiket"))
                    txtTotalHarga.Text = (harga * Convert.ToInt32(txtjumlahtiket.Text)).ToString()
                End If

                conn.Close()
            Catch ex As Exception
                Response.Write("<script>alert('Error: " & ex.Message & "');</script>")
            Finally
                If conn.State = ConnectionState.Open Then
                    conn.Close()
                End If
            End Try
        End Sub


        Protected Sub btnSimpan_Click(sender As Object, e As EventArgs)
            Try

                Dim tanggalBeli As DateTime = CalendarTanggalSewa.SelectedDate
                If CalendarTanggalSewa.SelectedDate < Now.Date Then
                    MsgBox("tanggal tidak sesuai")
                    Exit Sub
                End If

                If tanggalBeli = DateTime.MinValue Then
                    Response.Write("<script>alert('Pilih tanggal beli terlebih dahulu!');</script>")
                    Return
                End If


                Dim query As String = "SELECT p.nama AS nama_pelanggan, nama_wahana 
                               FROM pelanggan p, tiket m 
                               WHERE p.id_pelanggan = @idPelanggan AND m.id_tiket = @idTiket"
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@idPelanggan", ddlPelanggan.SelectedValue)
                cmd.Parameters.AddWithValue("@idTiket", ddlTiket.SelectedValue)

                conn.Open()
                Dim reader As MySqlDataReader = cmd.ExecuteReader()
                Dim namaPelanggan As String = ""
                Dim namaWahana As String = ""

                If reader.Read() Then
                    namaPelanggan = reader("nama_pelanggan").ToString()
                    namaWahana = reader("nama_wahana").ToString()
                End If
                conn.Close()

                ' Simpan transaksi ke database
                Dim insertQuery As String = "INSERT INTO transaksi (nama_pelanggan, nama_wahana, tanggal_beli, jumlah_tiket, total_harga) 
                             VALUES (@pelanggan, @tiket, @tanggal_beli, @jumlah, @total)"
                Dim insertCmd As New MySqlCommand(insertQuery, conn)
                insertCmd.Parameters.AddWithValue("@pelanggan", namaPelanggan)
                insertCmd.Parameters.AddWithValue("@tiket", namaWahana)
                insertCmd.Parameters.AddWithValue("@tanggal_beli", tanggalBeli)
                insertCmd.Parameters.AddWithValue("@jumlah", txtjumlahtiket.Text)
                insertCmd.Parameters.AddWithValue("@total", txtTotalHarga.Text)

                conn.Open()
                insertCmd.ExecuteNonQuery()
                conn.Close()

                ' Ubah status mobil menjadi 'Disewa'
                Dim updateQuery As String = "UPDATE tiket SET status='Dibeli' WHERE id_tiket=@idTiket"
                Dim updateCmd As New MySqlCommand(updateQuery, conn)
                updateCmd.Parameters.AddWithValue("@idTiket", ddlTiket.SelectedValue)

                conn.Open()
                updateCmd.ExecuteNonQuery()
                conn.Close()

                ' Perbarui dropdown data
                LoadDropDownData()

                Response.Write("<script>alert('Transaksi berhasil disimpan, dan status mobil telah diperbarui menjadi Disewa!');</script>")
            Catch ex As Exception
                Response.Write("<script>alert('Error: " & ex.Message & "');</script>")
            Finally
                If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            End Try
        End Sub
    End Class
End Namespace
