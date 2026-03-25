INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro)
VALUES (N'admin', N'123', N'Admin');

INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro)
VALUES (N'nv1', N'123', N'NhanVien');

ALTER TABLE dbo.MayTinh
ADD MaMay NVARCHAR(50) NOT NULL DEFAULT('');
select * from dbo.MayTinh

EXEC sp_rename 'dbo.MayTinh.DangSuDung', 'TrangThai', 'COLUMN';

INSERT INTO MayTinh (MaMay, TenMay, KhuVuc)
VALUES ('M01', 'Máy 01', 'Khu A');

USE QLQuanNet;


SELECT * FROM MayTinh;

ALTER TABLE MayTinh ADD KhuVuc VARCHAR(50);

ALTER TABLE MayTinh
ADD CONSTRAINT DF_TrangThai DEFAULT N'Trống' FOR TrangThai;

INSERT INTO KhuVuc (TenKhuVuc)
VALUES (N'Khu A');

INSERT INTO MayTinh (MaMay, TenMay, KhuVucID, TrangThai)
VALUES ('M01', N'Máy 01', 1, 0);