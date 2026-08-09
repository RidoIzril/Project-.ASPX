<%@ Page Language="VB" AutoEventWireup="true" CodeFile="Report.aspx.vb" Inherits="uas.Report" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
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
        .calendar-container {
            display: flex;
            justify-content: center;
        }
        .gridview {
            margin-top: 20px;
        }
        table {
            width: 100%;
            border-collapse: collapse;
        }
        table, th, td {
            border: 1px solid #ddd;
        }
        th, td {
            padding: 10px;
            text-align: center;
        }
        th {
            background-color: #007BFF;
            color: white;
        }
        p {
            text-align: center;
            opacity: 30%;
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
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div style=" justify-content: space-between; align-items: center;">
                <asp:Button ID="btnKembali" runat="server" CssClass="btn-save" Text="Kembali" 
                    OnClientClick="window.location.href='home.aspx'; return false;" />
            </div>
            <h2>
                Form Report
            </h2><hr />
            <div class="gridview">
                <asp:GridView ID="GridView1" runat="server" CssClass="table" AutoGenerateColumns="False" DataKeyNames="id_transaksi" OnRowCommand="GridView1_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="id_transaksi" HeaderText="ID Transaksi" SortExpression="id_transaksi" />
                        <asp:BoundField DataField="nama_wahana" HeaderText="Nama Wahana" SortExpression="nama_wahanal" />
                        <asp:BoundField DataField="nama_pelanggan" HeaderText="Nama Customer" SortExpression="nama_pelanggan" />
                        <asp:BoundField DataField="tanggal_beli" HeaderText="Tanggal" SortExpression="tanggal_beli" />
                        <asp:BoundField DataField="jumlah_tiket" HeaderText="Jumlah" SortExpression="jumlah_tiket" />
                        <asp:BoundField DataField="total_harga" HeaderText="Total" SortExpression="total_harga" />
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Button ID="btnDelete" runat="server" CommandName="Remove" CommandArgument='<%# Eval("id_transaksi") %>' Text="Delete" OnClientClick="return confirm('Yakin ingin menghapus data ini?');" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
            <p>&copy; Kelompok 18 | PBF </p>
        </div>
    </form>
</body>
</html>
