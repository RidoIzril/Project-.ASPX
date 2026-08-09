<%@ Page Language="VB" AutoEventWireup="true" CodeFile="mastermo.aspx.vb" Inherits="uas.mastermo" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Tiket</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            margin: 0;
            background-color: #f8f9fa;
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
            margin-bottom: 20px;
            color: #333;
            text-align: center;
        }
        .form-group {
            margin-bottom: 15px;
        }
        .form-input, .form-dropdown {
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
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div style=" justify-content: space-between; align-items: center;">
                <asp:Button ID="btnKembali" runat="server" CssClass="btn-save" Text="Kembali" 
                    OnClientClick="window.location.href='home.aspx'; return false;" />
            </div>
            <h2>Data Tiket</h2><hr />
            
            <div class="form-group">
                <label for="txtMerk">Jenis Wahana:</label>
                <asp:TextBox ID="txtMerk" runat="server" CssClass="form-input" required="Requiered" placeholder="Jenis Wahana"></asp:TextBox>
            </div>

            <div class="form-group">
                <label for="txtModel">Nama Wahana:</label>
                <asp:TextBox ID="txtModel" runat="server" CssClass="form-input" required="Requiered" placeholder="Nama Wahana"></asp:TextBox>
            </div>

            <div class="form-group">
                <label for="txtHarga">Harga Tiket:</label>
                <asp:TextBox ID="txtHarga" runat="server" CssClass="form-input" required="Requiered" placeholder="Harga Tiket"></asp:TextBox>
            </div>

            <div class="form-group">
                <label for="ddlStatus">Status:</label>
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-dropdown">
                    <asp:ListItem Text="Tersedia" Value="Tersedia"></asp:ListItem>
                    <asp:ListItem Text="Dibeli" Value="Dibeli"></asp:ListItem>
                </asp:DropDownList>
            </div>

            <asp:Button ID="btnSimpan" runat="server" CssClass="btn-save" Text="Simpan" OnClick="btnSimpan_Click" />
            <asp:Button ID="btnUpdate" runat="server" CssClass="btn-save" Text="Update" OnClick="btnUpdate_Click" OnClientClick="return confirm('Yakin ingin mengupdate data??');" />
            <asp:Button ID="btnDelete" runat="server" CssClass="btn-save" Text="Delete" OnClick="btnDelete_Click" OnClientClick="return confirm('Yakin ingin menghapus?');" />

            <asp:Label ID="lblMessage" runat="server" CssClass="form-label" Text=""></asp:Label>

            <div class="gridview">
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnRowEditing="GridView1_RowEditing" DataKeyNames="id_tiket">
                    <Columns>
                        <asp:BoundField DataField="id_tiket" HeaderText="ID Tiket" SortExpression="id_tiket" />
                        <asp:BoundField DataField="jenis_wahana" HeaderText="Jenis Wahana" SortExpression="jenis_wahana" />
                        <asp:BoundField DataField="nama_wahana" HeaderText="Nama Wahana" SortExpression="nama_wahana" />
                        <asp:BoundField DataField="harga_tiket" HeaderText="Harga Tiket" SortExpression="harga_tiket" />
                        <asp:BoundField DataField="status" HeaderText="Status" SortExpression="status" />
                        <asp:CommandField ShowEditButton="True" ButtonType="Button" EditText="Edit" />
                    </Columns>
                </asp:GridView>
            </div>
            <p>&copy; Kelompok 18 | PBF </p>
        </div>
        <br class="Apple-interchange-newline">
    </form>
</body>
</html>
