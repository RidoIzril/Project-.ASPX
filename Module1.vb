Imports MySql.Data.MySqlClient

Module Module1
    ' Deklarasi koneksi
    Public cn As New MySqlConnection

    ' Metode untuk membuka koneksi
    Public Sub koneksi()
        Try
            ' Menutup koneksi jika sebelumnya sudah terbuka
            If cn.State = ConnectionState.Open Then
                cn.Close()
            End If

            ' Inisialisasi string koneksi
            cn = New MySqlConnection("Server=localhost;Database=sbyfest;User ID=root;Password=;")
            cn.Open()

            ' Informasi jika koneksi berhasil
            Console.WriteLine("Koneksi ke database berhasil.")
        Catch ex As MySqlException
            ' Menampilkan pesan error
            Console.WriteLine("Error saat menghubungkan ke database: " & ex.Message)
        End Try
    End Sub
End Module
