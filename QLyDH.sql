USE QLDH
GO

CREATE TABLE DHDAN
(
    MaDon INT IDENTITY(1,1) PRIMARY KEY,
    TenKhach NVARCHAR(100),
    Ngay DATETIME,
    TongTien FLOAT,
    TrangThai NVARCHAR(50)
)
GO

INSERT INTO DHDAN(TenKhach, Ngay, TongTien, TrangThai)
VALUES
(N'Nguyễn Văn A', '2026-05-07', 1500000, N'Hoàn thành'),

(N'Trần Thị B', '2026-05-03', 2200000, N'Đang giao'),

(N'Lê Văn C', '2026-05-03', 500000, N'Hoàn thành'),

(N'PHG', '2026-05-17', 500000, N'Hoàn thành'),

(N'PPĐ', '2026-05-06', 100000, N'Đang giao'),

(N'NTL', '2026-05-09', 5000000, N'Hoàn thành'),

(N'PHG', '2026-05-21', 100000, N'Hoàn thành'),

(N'PHG', '2026-05-15', 100000, N'Hoàn thành')

