<%@ Page Language="VB" AutoEventWireup="true" CodeFile="FormTran.aspx.vb" Inherits="uas.FromTran" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <title>Form Transaksi - Rental Mobil</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f0f2f5;
        }
        .container {
            width: 80%;
            margin: 20px auto;
            background-color: #fff;
            border-radius: 8px;
            box-shadow: 0px 0px 10px rgba(0, 0, 0, 0.1);
            padding: 20px;
        }
        h2 {
            text-align: center;
            color: #333;
            margin-bottom: 20px;
        }
        .form-group {
            margin-bottom: 15px;
        }
        label {
            font-weight: bold;
        }
        .form-input {
            width: calc(100% - 22px);
            padding: 10px;
            border: 1px solid #ccc;
            border-radius: 5px;
        }
        .btn-save {
            padding: 10px 20px;
            background-color: #007BFF;
            color: white;
            border: none;
            border-radius: 5px;
            cursor: pointer;
        }
        .btn-save:hover {
            background-color: #0056b3;
        }
        .calendar-container {
            display: flex;
            justify-content: center;
        }
        p {
            text-align: center;
            opacity: 30%;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div style=" justify-content: space-between; align-items: center;">
                <asp:Button ID="btnKembali" runat="server" CssClass="btn-save" Text="Kembali" 
                    OnClientClick="window.location.href='home.aspx'; return false;" />
            </div>
            <h2>Transaksi Tiket</h2><hr />
            <div class="form-group">
                <label for="ddlPelanggan">Pilih Pelanggan:</label>
                <asp:DropDownList ID="ddlPelanggan" runat="server" CssClass="form-input"></asp:DropDownList>
            </div>

            <div class="form-group">
                <label for="ddlTiket">Pilih Wahana:</label>
                <asp:DropDownList ID="ddlTiket" runat="server" CssClass="form-input"></asp:DropDownList>
            </div>

            <div class="form-group">
                <label for="CalendarTanggalSewa">Tanggal Sewa:</label>
                <div class="calendar-container">
                    <asp:Calendar ID="CalendarTanggalSewa" runat="server"></asp:Calendar>
                </div>
            </div>

            <div class="form-group">
                <label for="txtjumlahtiket">Jumlah Tiket:</label>
                <asp:TextBox ID="txtjumlahtiket" runat="server" CssClass="form-input"></asp:TextBox>
            </div>

            <div class="form-group">
                <label for="txtTotalHarga">Total Harga:</label>
                <asp:TextBox ID="txtTotalHarga" runat="server" CssClass="form-input" ReadOnly="True"></asp:TextBox>
            </div>

            <asp:Button ID="btnHitung" runat="server" CssClass="btn-save" Text="Hitung Harga" OnClick="btnHitung_Click" />
            <asp:Button ID="btnSimpan" runat="server" CssClass="btn-save" Text="Simpan Transaksi" OnClick="btnSimpan_Click" />
            <p>&copy; Kelompok 18 | PBF </p>
        </div>
    </form>
</body>
</html>
