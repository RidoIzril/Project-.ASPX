<%@ Page Language="VB" AutoEventWireup="true" CodeFile="home.aspx.vb" Inherits="uas.home" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <title>SURABAYA FESTIVAL</title>
    <style>
        body {
            font-family: 'Arial', sans-serif;
            background-color: #f4f7fc;
            margin: 0;
            padding: 0;
        }
        .dashboard-container {
            max-width: 1200px;
            margin: 50px auto;
            padding: 20px;
        }
        .header {
            text-align: center;
            margin-bottom: 40px;
        }
        .header h1 {
            margin: 0;
            font-size: 32px;
            color: #333;
        }
        .header p {
            color: #555;
            font-size: 18px;
        }
        .cards {
            display: flex;
            flex-wrap: wrap;
            justify-content: center;
            gap: 20px;
        }
        .card {
            width: 250px;
            background: #fff;
            border-radius: 10px;
            box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
            transition: transform 0.3s, box-shadow 0.3s;
        }
        .card:hover {
            transform: translateY(-10px);
            box-shadow: 0 8px 12px rgba(0, 0, 0, 0.2);
        }
        .card img {
            width: 100%;
            height: 250px;
            margin: auto;
            border-top-left-radius: 10px;
            border-top-right-radius: 10px;
            object-fit: cover
        }
        .card-body {
            padding: 20px;
            text-align: center;
        }
        .card-body h3 {
            margin: 0;
            font-size: 20px;
            color: #333;
        }
        .card-body p {
            margin: 10px 0 20px;
            color: #555;
            font-size: 14px;
        }
        .card-body a {
            text-decoration: none;
            background-color: #007BFF;
            color: #fff;
            padding: 10px 15px;
            border-radius: 5px;
            font-size: 14px;
            transition: background-color 0.3s;
        }
        .card-body a:hover {
            background-color: #0056b3;
        }
        .logout {
            display: block;
            margin: 30px auto 0;
            text-align: center;
            color: #fff;
            background-color: #d9534f;
            padding: 10px 20px;
            border-radius: 5px;
            text-decoration: none;
            width: 120px;
            font-size: 16px;
        }
        .logout:hover {
            background-color: #c9302c;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="dashboard-container">
            <div class="header">
                <h1>SURABAYA FESTIVAL</h1>
                <p>Silahkan Pilih Menu</p>
            </div>
            <div class="cards">
                <div class="card">
                    <img src="images/pelanggan.png" alt="Pelanggan">
                    <div class="card-body">
                        <h3>Master Pelanggan</h3>
                        <p>Kelola pelanggan.</p>
                        <a href="masterpe.aspx">Go to Page</a>
                    </div>
                </div>
                <div class="card">
                    <img src="images/wahana.png" alt="Wahana">
                    <div class="card-body">
                        <h3>Wahana</h3>
                        <p>Informasi tentang wahana yang tersedia.</p>
                        <a href="mastermo.aspx">Go to Page</a>
                    </div>
                </div>
                <div class="card">
                    <img src="images/transaksi.png" alt="Transaksi">
                    <div class="card-body">
                        <h3>Transaksi</h3>
                        <p>Pemesanan Tiket.</p>
                        <a href="FormTran.aspx">Go to Page</a>
                    </div>
                </div>
                <div class="card">
                    <img src="images/reportt.png" alt="Form Report">
                    <div class="card-body">
                        <h3>Form Report</h3>
                        <p>Kelola Laporan Tiket Penjualan.</p>
                        <a href="Report.aspx">Go to Page</a>
                    </div>
                </div>
            </div>
            <a href="index.aspx" class="logout">Logout</a>
        </div>
    </form>
</body>
</html>
