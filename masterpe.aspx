<%@ Page Language="VB" AutoEventWireup="true" CodeFile="masterpe.aspx.vb" Inherits="uas.masterpe" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Pelangan</title>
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
            text-align: center;
            color: #333;
            margin-bottom: 20px;
        }
        p {
            text-align: center;
            opacity: 30%;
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
        .gridview {
            margin-top: 20px;
        }
        table {
            border: 1px solid #ddd;
        }
        table {
            width: 100%;
            border-collapse: collapse;
        }
        th {
            background-color: #007BFF;
            color: white;
        }
        th {
            padding: 10px;
            text-align: center;
        }
        th {
            border: 1px solid #ddd;
        }
        td {
            padding: 10px;
            text-align: center;
        }
        td {
            border: 1px solid #ddd;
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
            <h2>Data Pelanggan</h2><hr />

            <div class="form-group">
                <label for="txtNama">Nama Pelanggan:</label>
                <asp:TextBox ID="txtNama" runat="server" CssClass="form-input" required="Requiered" placeholder="Nama Pelanggan"></asp:TextBox>
            </div>

            <div class="form-group">
                <label for="txtAlamat">Alamat:</label>
                <asp:TextBox ID="txtAlamat" runat="server" CssClass="form-input" required="Requiered" placeholder="Alamat Pelanggan"></asp:TextBox>
            </div>

            <div class="form-group">
                <label for="txtNoTelepon">No. Telepon:</label>
                <asp:TextBox ID="txtNoTelepon" runat="server" CssClass="form-input" required="Requiered" placeholder="No. Telepon"></asp:TextBox>
            </div>

            <asp:Button ID="btnSimpan" runat="server" CssClass="btn-save" Text="Simpan" OnClick="btnSimpan_Click" />
            <asp:Button ID="btnUpdate" runat="server" CssClass="btn-save" Text="Update" OnClick="btnUpdate_Click" OnClientClick="return confirm('Yakin ingin mengupdate data??');" />
            <asp:Button ID="btnDelete" runat="server" CssClass="btn-save" Text="Delete" OnClick="btnDelete_Click" OnClientClick="return confirm('Yakin ingin menghapus?');" />

            <asp:Label ID="lblMessage" runat="server" CssClass="form-label" Text=""></asp:Label>


            <div class="gridview">
                <asp:GridView ID="GridView1" runat="server" CssClass="table" AutoGenerateColumns="False" OnRowEditing="GridView1_RowEditing" DataKeyNames="id_pelanggan">
                    <Columns>
                        <asp:BoundField DataField="id_pelanggan" HeaderText="ID Pelanggan" SortExpression="id_pelanggan" />
                        <asp:BoundField DataField="nama" HeaderText="Nama" SortExpression="nama" />
                        <asp:BoundField DataField="alamat" HeaderText="Alamat" SortExpression="alamat" />
                        <asp:BoundField DataField="no_telepon" HeaderText="No. Telepon" SortExpression="no_telepon" />
                        <asp:CommandField ShowEditButton="True" ButtonType="Button" EditText="Edit" />
                    </Columns>
                </asp:GridView>
            </div>
            <p>&copy; Kelompok 18 | PBF </p>
        </div>
    </form>
</body>
</html>
