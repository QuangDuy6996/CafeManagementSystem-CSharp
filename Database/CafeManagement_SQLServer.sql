-- ============================================================================
-- HỆ THỐNG QUẢN LÝ QUÁN CÀ PHÊ (CAFE MANAGEMENT SYSTEM)
-- Môn học: Ngôn ngữ lập trình C# - GVGD: TS. Đỗ Như Tài
-- Hệ quản trị CSDL: Microsoft SQL Server (2019 / 2022 / LocalDB)
-- Chuẩn hóa: Đạt chuẩn 3NF (7 bảng nghiệp vụ dùng chung cho Web & Desktop)
-- ============================================================================

-- Bắt buộc cho cột tính toán PERSISTED (OrderDetails.LineTotal) khi chạy script bằng sqlcmd
-- hoặc công cụ khác SSMS (SSMS bật sẵn các tùy chọn này).
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

USE master;
GO

IF DB_ID(N'CafeManagementDB') IS NOT NULL
BEGIN
    ALTER DATABASE CafeManagementDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CafeManagementDB;
END
GO

CREATE DATABASE CafeManagementDB;
GO

USE CafeManagementDB;
GO

-- 1. Bảng Roles (Vai trò / Phân quyền)
CREATE TABLE Roles (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(255) NULL
);
GO

-- 2. Bảng Users (Tài khoản quản trị & nhân viên)
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NULL,
    Email NVARCHAR(100) NULL,
    RoleId INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);
GO

-- 3. Bảng Categories (Danh mục đồ uống / bánh)
CREATE TABLE Categories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(255) NULL,
    IsActive BIT NOT NULL DEFAULT 1
);
GO

-- 4. Bảng Products (Sản phẩm / Thực đơn)
CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(150) NOT NULL,
    CategoryId INT NOT NULL,
    Price DECIMAL(18, 0) NOT NULL CHECK (Price >= 0),
    ImageUrl NVARCHAR(500) NULL,
    Description NVARCHAR(500) NULL,
    IsAvailable BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
);
GO

-- 5. Bảng CafeTables (Bàn phục vụ tại quán)
CREATE TABLE CafeTables (
    TableId INT IDENTITY(1,1) PRIMARY KEY,
    TableName NVARCHAR(50) NOT NULL UNIQUE,
    Area NVARCHAR(50) NOT NULL DEFAULT N'Tầng 1',
    Capacity INT NOT NULL CHECK (Capacity > 0 AND Capacity <= 20),
    Status NVARCHAR(20) NOT NULL DEFAULT N'Trống'
        CHECK (Status IN (N'Trống', N'Đang phục vụ', N'Đã đặt'))
);
GO

-- 6. Bảng Orders (Đơn hàng - dùng chung cho khách đặt Web & thu ngân Desktop)
CREATE TABLE Orders (
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    OrderCode NVARCHAR(30) NOT NULL UNIQUE,
    TableId INT NULL,
    UserId INT NULL,
    CustomerName NVARCHAR(100) NOT NULL DEFAULT N'Khách lẻ',
    CustomerPhone NVARCHAR(20) NULL,
    OrderType NVARCHAR(20) NOT NULL DEFAULT N'Tại quán'
        CHECK (OrderType IN (N'Tại quán', N'Mang về', N'Đặt Web')),
    OrderDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    TotalAmount DECIMAL(18, 0) NOT NULL DEFAULT 0 CHECK (TotalAmount >= 0),
    Status NVARCHAR(30) NOT NULL DEFAULT N'Chờ xác nhận'
        CHECK (Status IN (N'Chờ xác nhận', N'Đang pha chế', N'Đã thanh toán', N'Đã hủy')),
    Note NVARCHAR(500) NULL,
    CONSTRAINT FK_Orders_CafeTables FOREIGN KEY (TableId) REFERENCES CafeTables(TableId),
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserId) REFERENCES Users(UserId)
);
GO

-- 7. Bảng OrderDetails (Chi tiết đơn hàng)
CREATE TABLE OrderDetails (
    OrderDetailId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(18, 0) NOT NULL CHECK (UnitPrice >= 0),
    LineTotal AS (CAST(Quantity AS DECIMAL(18,0)) * UnitPrice) PERSISTED,
    CONSTRAINT FK_OrderDetails_Orders FOREIGN KEY (OrderId) REFERENCES Orders(OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderDetails_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);
GO

-- Tạo Index tối ưu truy vấn tìm kiếm và thống kê
CREATE INDEX IX_Products_CategoryId ON Products(CategoryId);
CREATE INDEX IX_Orders_OrderDate_Status ON Orders(OrderDate, Status);
CREATE INDEX IX_OrderDetails_OrderId ON OrderDetails(OrderId);
GO

-- ============================================================================
-- DỮ LIỆU MẪU (SAMPLE DATA)
-- Mật khẩu mẫu (băm SHA-256 + salt 'CafeSGU2026'; ứng dụng tự nâng cấp lên PBKDF2
-- ở lần đăng nhập thành công đầu tiên):
--   admin      / Admin@123
--   nhanvien01 / Staff@123
--   nhanvien02 / Staff@123
-- ============================================================================

INSERT INTO Roles (RoleName, Description) VALUES
(N'Admin', N'Quản trị viên toàn quyền hệ thống'),
(N'Staff', N'Nhân viên thu ngân và phục vụ');
GO

INSERT INTO Users (Username, PasswordHash, FullName, Phone, Email, RoleId, IsActive) VALUES
(N'admin', N'CafeSGU2026$f11a5bc0f4b9a6d1fed47d526f72a8b1e191a58faefb2828283418e68898346a', N'Nguyễn Minh Quản Trị', N'0901234567', N'admin@cafesgu.vn', 1, 1),
(N'nhanvien01', N'CafeSGU2026$97fad2d2d611348abdbe4686fec29c7ad81dd931b424a15c48dba9aaa2ae7b9f', N'Trần Thị Thu Ngân', N'0902345678', N'thungan01@cafesgu.vn', 2, 1),
(N'nhanvien02', N'CafeSGU2026$97fad2d2d611348abdbe4686fec29c7ad81dd931b424a15c48dba9aaa2ae7b9f', N'Lê Hoàng Pha Chế', N'0903456789', N'phache02@cafesgu.vn', 2, 1);
GO

INSERT INTO Categories (CategoryName, Description, IsActive) VALUES
(N'Cà phê truyền thống', N'Cà phê phin rang xay nguyên chất hương vị Việt Nam', 1),
(N'Cà phê máy (Espresso)', N'Các dòng cà phê pha máy chuẩn Ý: Espresso, Latte, Cappuccino', 1),
(N'Trà trái cây', N'Trà ủ lạnh kết hợp trái cây tươi thanh mát', 1),
(N'Đá xay & Matcha', N'Thức uống đá xay mịn và bột trà xanh Nhật Bản', 1),
(N'Bánh ngọt', N'Bánh nướng thủ công dùng kèm cà phê và trà', 1);
GO

INSERT INTO Products (ProductName, CategoryId, Price, ImageUrl, Description, IsAvailable) VALUES
(N'Cà phê đen đá', 1, 25000, N'/images/products/ca-phe-den.jpg', N'Cà phê Robusta pha phin đậm đà, hậu vị ngọt.', 1),
(N'Cà phê sữa đá', 1, 29000, N'/images/products/ca-phe-sua.jpg', N'Cà phê phin hòa quyện sữa đặc béo ngậy.', 1),
(N'Bạc xỉu đá', 1, 32000, N'/images/products/bac-xiu.jpg', N'Sữa tươi và sữa đặc kết hợp chút cà phê thơm nhẹ.', 1),
(N'Cà phê muối', 1, 35000, N'/images/products/ca-phe-muoi.jpg', N'Lớp kem muối béo mặn hài hòa cùng cà phê phin.', 1),
(N'Espresso nóng', 2, 35000, N'/images/products/espresso.jpg', N'Chiết xuất 100% Arabica Cầu Đất nguyên bản.', 1),
(N'Americano đá', 2, 38000, N'/images/products/americano.jpg', N'Espresso pha loãng với nước tinh khiết và đá viên.', 1),
(N'Cappuccino nóng', 2, 45000, N'/images/products/cappuccino.jpg', N'Espresso kết hợp sữa nóng và lớp bọt sữa mịn.', 1),
(N'Latte nghệ thuật', 2, 48000, N'/images/products/latte.jpg', N'Vị cà phê êm dịu cùng sữa tươi đánh nóng tạo hình.', 1),
(N'Trà đào cam sả', 3, 45000, N'/images/products/tra-dao.jpg', N'Trà đen ủ thơm, đào miếng giòn và hương sả tươi.', 1),
(N'Trà vải hoa hồng', 3, 45000, N'/images/products/tra-vai.jpg', N'Trà ô long thanh nhẹ cùng vải thiều và hương hoa hồng.', 1),
(N'Trà dâu tằm mật ong', 3, 42000, N'/images/products/tra-dau-tam.jpg', N'Mứt dâu tằm nhà làm chua ngọt tự nhiên.', 1),
(N'Matcha Latte đá', 4, 49000, N'/images/products/matcha-latte.jpg', N'Bột Matcha Uji Nhật Bản kết hợp sữa tươi thanh béo.', 1),
(N'Chocolate đá xay', 4, 52000, N'/images/products/choco-freeze.jpg', N'Sô-cô-la nguyên chất xay mịn phủ kem tươi.', 1),
(N'Bánh Tiramisu', 5, 42000, N'/images/products/tiramisu.jpg', N'Bánh kem phô mai Mascarpone thấm hương cà phê.', 1),
(N'Bánh Croissant bơ tỏi', 5, 35000, N'/images/products/croissant.jpg', N'Bánh sừng bò vỏ giòn thơm lừng bơ Pháp.', 1);
GO

INSERT INTO CafeTables (TableName, Area, Capacity, Status) VALUES
(N'Bàn 01', N'Tầng 1', 2, N'Trống'),
(N'Bàn 02', N'Tầng 1', 2, N'Đang phục vụ'),
(N'Bàn 03', N'Tầng 1', 4, N'Trống'),
(N'Bàn 04', N'Tầng 1', 4, N'Trống'),
(N'Bàn 05', N'Tầng 2', 4, N'Trống'),
(N'Bàn 06', N'Tầng 2', 6, N'Trống'),
(N'Bàn 07', N'Tầng 2', 6, N'Đã đặt'),
(N'Bàn 08', N'Tầng 2', 8, N'Trống'),
(N'Bàn SV01', N'Sân vườn', 2, N'Trống'),
(N'Bàn SV02', N'Sân vườn', 4, N'Trống');
GO

-- Đơn hàng mẫu (bao gồm đơn đã thanh toán và đơn đang chờ xử lý)
INSERT INTO Orders (OrderCode, TableId, UserId, CustomerName, CustomerPhone, OrderType, OrderDate, TotalAmount, Status, Note) VALUES
(N'ORD20261128001', 1, 2, N'Nguyễn Văn An', N'0912345001', N'Tại quán', DATEADD(DAY, -4, SYSDATETIME()), 103000, N'Đã thanh toán', N'Ít đường'),
(N'ORD20261129002', 3, 2, N'Lê Thị Bích', N'0912345002', N'Tại quán', DATEADD(DAY, -3, SYSDATETIME()), 135000, N'Đã thanh toán', NULL),
(N'ORD20261130003', NULL, 2, N'Phạm Quốc Cường', N'0912345003', N'Đặt Web', DATEADD(DAY, -2, SYSDATETIME()), 142000, N'Đã thanh toán', N'Giao lúc 9h sáng'),
(N'ORD20261201004', 2, 2, N'Trần Minh Đức', N'0912345004', N'Tại quán', DATEADD(DAY, -1, SYSDATETIME()), 93000, N'Đang pha chế', N'Không đá'),
(N'ORD20261202005', NULL, NULL, N'Hoàng Mỹ Linh', N'0912345005', N'Đặt Web', SYSDATETIME(), 126000, N'Chờ xác nhận', N'Đặt qua trang Web khách hàng');
GO

INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice) VALUES
(1, 2, 2, 29000),  -- 2 Cà phê sữa đá
(1, 9, 1, 45000),  -- 1 Trà đào cam sả
(2, 7, 2, 45000),  -- 2 Cappuccino nóng
(2, 9, 1, 45000),  -- 1 Trà đào cam sả
(3, 12, 2, 49000), -- 2 Matcha Latte đá
(3, 14, 1, 44000), -- 1 Bánh Tiramisu (giá tại thời điểm mua)
(4, 8, 1, 48000),  -- 1 Latte nghệ thuật
(4, 10, 1, 45000), -- 1 Trà vải hoa hồng
(5, 4, 2, 35000),  -- 2 Cà phê muối
(5, 15, 1, 35000), -- 1 Croissant
(5, 1, 1, 21000);  -- Giả sử khuyến mãi tại thời điểm đặt -> cập nhật lại tổng chuẩn bên dưới
GO

-- Đồng bộ chính xác TotalAmount theo SUM(LineTotal)
UPDATE o
SET o.TotalAmount = ISNULL(d.Total, 0)
FROM Orders o
LEFT JOIN (
    SELECT OrderId, SUM(LineTotal) AS Total
    FROM OrderDetails
    GROUP BY OrderId
) d ON o.OrderId = d.OrderId;
GO

-- ============================================================================
-- VIEWS & STORED PROCEDURES THỐNG KÊ NGHIỆP VỤ
-- ============================================================================

CREATE VIEW vw_OrderSummary AS
SELECT
    o.OrderId,
    o.OrderCode,
    ISNULL(t.TableName, N'Mang về / Web') AS TableName,
    ISNULL(u.FullName, N'Khách tự đặt Web') AS StaffName,
    o.CustomerName,
    o.CustomerPhone,
    o.OrderType,
    o.OrderDate,
    o.TotalAmount,
    o.Status
FROM Orders o
LEFT JOIN CafeTables t ON o.TableId = t.TableId
LEFT JOIN Users u ON o.UserId = u.UserId;
GO

CREATE PROCEDURE sp_GetRevenueByDateRange
    @FromDate DATETIME2,
    @ToDate DATETIME2
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        CAST(OrderDate AS DATE) AS ReportDate,
        COUNT(OrderId) AS TotalOrders,
        SUM(TotalAmount) AS TotalRevenue
    FROM Orders
    WHERE Status = N'Đã thanh toán'
      AND OrderDate >= @FromDate
      AND OrderDate <= @ToDate
    GROUP BY CAST(OrderDate AS DATE)
    ORDER BY ReportDate ASC;
END
GO

CREATE PROCEDURE sp_GetBestSellingProducts
    @TopN INT = 5
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@TopN)
        p.ProductId,
        p.ProductName,
        c.CategoryName,
        SUM(od.Quantity) AS TotalQuantitySold,
        SUM(od.LineTotal) AS TotalSalesAmount
    FROM OrderDetails od
    INNER JOIN Orders o ON od.OrderId = o.OrderId
    INNER JOIN Products p ON od.ProductId = p.ProductId
    INNER JOIN Categories c ON p.CategoryId = c.CategoryId
    WHERE o.Status = N'Đã thanh toán'
    GROUP BY p.ProductId, p.ProductName, c.CategoryName
    ORDER BY TotalQuantitySold DESC;
END
GO

PRINT N'Khởi tạo cơ sở dữ liệu CafeManagementDB thành công!';
GO
