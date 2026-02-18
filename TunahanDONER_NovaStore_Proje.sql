--> "1.AÞAMA: VERÝ TABANI MÝMARÝSÝ TASARLANDI." <--

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'NovaStoreDB')
BEGIN
    CREATE DATABASE NovaStoreDB;  --> Veri tabanýnýn oluþturulduðu kýsým.
END
GO

USE NovaStoreDB;
GO

-- TABLO OLUÞTURMA ÝÞLEMLERÝ
-- A. Tablo: Categories (Kategoriler) 
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) NOT NULL, -- PK: Otomatik Artan (1'den baþla, 1 artýr) 
    CategoryName VARCHAR(50) NOT NULL,     -- Boþ geçilmez.
    
    CONSTRAINT PK_Categories PRIMARY KEY (CategoryID) --> Birincil Anahtar Tanýmlamasý
);
GO

-- B. Tablo: Customers (Müþteriler) 
CREATE TABLE Customers (
    CustomerID INT IDENTITY(1,1) NOT NULL, -- PK 
    FullName VARCHAR(50) NOT NULL,         -- Müþteri Adý 
    City VARCHAR(20) NULL,                 -- Þehir 
    Email VARCHAR(100) NOT NULL,           -- E-Posta 
   
    CONSTRAINT PK_Customers PRIMARY KEY (CustomerID), --> Birincil Anahtar
    CONSTRAINT UQ_Customers_Email UNIQUE (Email) --> Unique Key: Ayný E-posta ile ikinci kayýt yapýlamaz
);
GO

-- C. Tablo: Products (Ürünler) 
CREATE TABLE Products (
    ProductID INT IDENTITY(1,1) NOT NULL,  -- PK 
    ProductName VARCHAR(100) NOT NULL,     -- Ürün Adý 
    Price DECIMAL(10,2) NOT NULL,          -- Fiyat (Kuruþ hassasiyeti için Decimal) 
    Stock INT DEFAULT 0,                   -- Stok (Varsayýlan 0) 
    CategoryID INT NOT NULL,               -- FK: Hangi kategoriye ait? 

    CONSTRAINT PK_Products PRIMARY KEY (ProductID),
    
    
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryID) --> Foreign Key: Bu ürünün kategorisi Categories tablosunda var olmalý.
        REFERENCES Categories(CategoryID),

    CONSTRAINT CK_Products_Price CHECK (Price >= 0), --> Eksi fiyat girilmesini engelle.
    CONSTRAINT CK_Products_Stock CHECK (Stock >= 0)  --> Eksik stok girilmesini engelle.
);
GO

-- D. Tablo: Orders (Sipariþler) 
CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) NOT NULL,    -- PK 
    CustomerID INT NOT NULL,               -- FK: Kim sipariþ verdi? 
    OrderDate DATETIME DEFAULT GETDATE(),  -- Sipariþ Tarihi (O anýn saati) 
    TotalAmount DECIMAL(10,2) DEFAULT 0,   -- Toplam Tutar 

    CONSTRAINT PK_Orders PRIMARY KEY (OrderID),

    
    CONSTRAINT FK_Orders_Customers FOREIGN KEY (CustomerID) --> Foreign Key: Sipariþi veren müþteri Customers tablosunda olmalý.
        REFERENCES Customers(CustomerID)
);
GO

-- E. Tablo: OrderDetails (Sipariþ Detaylarý - Ara Tablo) 
CREATE TABLE OrderDetails (
    DetailID INT IDENTITY(1,1) NOT NULL,   -- PK 
    OrderID INT NOT NULL,                  -- FK: Hangi sipariþin parçasý? 
    ProductID INT NOT NULL,                -- FK: Hangi ürün? 
    Quantity INT NOT NULL,                 -- Adet 

    CONSTRAINT PK_OrderDetails PRIMARY KEY (DetailID),

    -- Foreign Key Baðlantýlarý
    CONSTRAINT FK_OrderDetails_Orders FOREIGN KEY (OrderID) 
        REFERENCES Orders(OrderID),
    CONSTRAINT FK_OrderDetails_Products FOREIGN KEY (ProductID) 
        REFERENCES Products(ProductID),

     
    CONSTRAINT CK_OrderDetails_Quantity CHECK (Quantity > 0) -->Adet sayýsý 0 veya negatif olamaz
);
GO


--> "2. AÞAMA: DATA SEEDÝNG -> VERÝ EKLEME KISMI YAPILDI."  <--

USE NovaStoreDB;
GO

-- 1. KATEGORÝLERÝ EKLEME 
-- ID'ler --> 1=Elektronik, 2=Giyim, 3=Kitap, 4=Kozmetik, 5=Ev
INSERT INTO Categories (CategoryName) VALUES 
('Elektronik'),
('Giyim'),
('Kitap & Kýrtasiye'),
('Kozmetik & Bakým'),
('Ev & Yaþam');
GO
-- 2. ÜRÜNLERÝ EKLEME 
-- Ürünleri yukarýdaki Kategori ID'lerine (FK) göre baðlandý.

-- Kategori 1: Elektronik
INSERT INTO Products (ProductName, Price, Stock, CategoryID) VALUES
('iPhone 15 Pro Max 256GB', 89999.00, 15, 1),
('Samsung Galaxy S24 Ultra', 74000.00, 20, 1),
('MacBook Air M3 13 Ýnç', 42500.00, 10, 1),
('Sony WH-1000XM5 Kulaklýk', 11500.00, 50, 1),
('ESP32 Geliþtirme Kartý', 250.00, 100, 1); 

-- Kategori 2: Giyim
INSERT INTO Products (ProductName, Price, Stock, CategoryID) VALUES
('Nike Sportswear Hoodie', 2400.00, 60, 2),
('Levi''s 501 Original Jean', 3200.00, 40, 2), -- Levi''s yapýlmasý ' iþaretinin bitiþ olmadýðýný göstermek içindi. Metnin parçasý yani.
('Adidas Stan Smith Ayakkabý', 3800.00, 30, 2);

-- Kategori 3: Kitap 
INSERT INTO Products (ProductName, Price, Stock, CategoryID) VALUES
('Satranç - Stefan Zweig', 65.00, 200, 3),
('Bilinmeyen Bir Kadýnýn Mektubu', 55.00, 150, 3),
('Amok Koþucusu', 60.00, 120, 3);

-- Kategori 4: Kozmetik
INSERT INTO Products (ProductName, Price, Stock, CategoryID) VALUES
('Estee Lauder Advanced Night Repair', 4500.00, 25, 4),
('La Roche-Posay Güneþ Kremi', 650.00, 80, 4);

-- Kategori 5: Ev & Yaþam
INSERT INTO Products (ProductName, Price, Stock, CategoryID) VALUES
('Philips Airfryer XXL', 8500.00, 35, 5),
('Roborock S8 Robot Süpürge', 19000.00, 12, 5);
GO

-- 3. MÜÞTERÝLERÝ EKLEME [cite: 43]
INSERT INTO Customers (FullName, City, Email) VALUES
('Ahmet Yýlmaz', 'Ýstanbul', 'ahmet.yilmaz@email.com'),
('Ayþe Demir', 'Ankara', 'ayse.demir@email.com'),
('Mehmet Kaya', 'Ýzmir', 'mehmet.kaya@email.com'), 
('Zeynep Çelik', 'Bursa', 'zeynep.celik@email.com'),
('Caner Erkin', 'Ýstanbul', 'caner.erkin@email.com'),
('Fatma Þahin', 'Gaziantep', 'fatma.sahin@email.com');
GO

-- 4. SÝPARÝÞLERÝ VE DETAYLARINI EKLEME 
-- Burada senaryo gereði geçmiþe dönük sipariþler oluþturacaðýz.

-- Sipariþ 1: Ahmet Yýlmaz (ID:1) - Bugün sipariþ vermiþ
INSERT INTO Orders (CustomerID, OrderDate, TotalAmount) VALUES (1, GETDATE(), 0);
-- Son eklenen OrderID'yi yakalamak yerine manuel 1 kabul ediyoruz (DB yeni olduðu için).
INSERT INTO OrderDetails (OrderID, ProductID, Quantity) VALUES 
(1, 1, 1), -- 1 adet iPhone 15
(1, 4, 1); -- 1 adet Sony Kulaklýk

-- Sipariþ 2: Ayþe Demir (ID:2) - 3 Gün önce sipariþ vermiþ -> GETDATE()-3 olduðundan anlaþýlýyor.
INSERT INTO Orders (CustomerID, OrderDate, TotalAmount) VALUES (2, GETDATE()-3, 0);
INSERT INTO OrderDetails (OrderID, ProductID, Quantity) VALUES 
(2, 6, 2), -- 2 adet Nike Hoodie
(2, 7, 1); -- 1 adet Levis Jean

-- Sipariþ 3: Mehmet Kaya (ID:3) 
INSERT INTO Orders (CustomerID, OrderDate, TotalAmount) VALUES (3, GETDATE()-10, 0);
INSERT INTO OrderDetails (OrderID, ProductID, Quantity) VALUES 
(3, 9, 5), -- 5 adet Satranç kitabý 
(3, 10, 1); -- 1 adet Bilinmeyen Bir Kadýnýn Mektubu

-- Sipariþ 4: Zeynep Çelik (ID:4) 
INSERT INTO Orders (CustomerID, OrderDate, TotalAmount) VALUES (4, GETDATE()-1, 0);
INSERT INTO OrderDetails (OrderID, ProductID, Quantity) VALUES 
(4, 13, 1), -- 1 adet Philips Airfryer
(4, 5, 2);  -- 2 adet ESP32 

-- Sipariþ 5: Ahmet Yýlmaz (ID:1) - Tekrar sipariþ vermiþ
INSERT INTO Orders (CustomerID, OrderDate, TotalAmount) VALUES (1, GETDATE()-5, 0);
INSERT INTO OrderDetails (OrderID, ProductID, Quantity) VALUES 
(5, 3, 1); -- 1 adet MacBook Air

-- Sipariþ 6: Caner Erkin (ID:5)
INSERT INTO Orders (CustomerID, OrderDate, TotalAmount) VALUES (5, GETDATE()-2, 0);
INSERT INTO OrderDetails (OrderID, ProductID, Quantity) VALUES 
(6, 12, 1); -- 1 adet Güneþ kremi
GO


-- Sipariþ Tutarýný Otomatik Hesaplama (Normalde Trigger ile yapýlýr ama manuel update yapacaðýz)
-- OrderDetails tablosundaki (Fiyat * Adet) bilgisini alýp Orders tablosundaki TotalAmount'a yazýyoruz.
UPDATE Orders 
SET TotalAmount = (
    SELECT SUM(od.Quantity * p.Price)
    FROM OrderDetails od
    JOIN Products p ON od.ProductID = p.ProductID
    WHERE od.OrderID = Orders.OrderID
);
GO


--> "3.AÞAMA: SORGULAR ve RAPORLAMA KISMI YAPILDI." <--


USE NovaStoreDB;
GO

-- 1. TEMEL LÝSTELEME 
-- Soru: Stok miktarý 20'den az olan ürünlerin adýný ve stok miktarýný, stok miktarýna göre "AZALAN" sýrada listeleyin. 
SELECT 
    ProductName AS [Ürün Adý], 
    Stock AS [Stok Adedi],
    Price AS [Birim Fiyat]
FROM Products
WHERE Stock < 20
ORDER BY Stock ASC; -- Azalan sýrada (Az stok en baþta)
GO

-- 2. VERÝ BÝRLEÞTÝRME (JOIN) 
-- Soru: Hangi müþteri, hangi tarihte sipariþ vermiþ? Sonuçta Müþteri Adý, Þehir, Sipariþ Tarihi ve Toplam Tutar gözüksün. 
SELECT 
    c.FullName AS [Müþteri Adý],
    c.City AS [Þehir],
    o.OrderDate AS [Sipariþ Tarihi],
    o.TotalAmount AS [Sipariþ Tutarý (TL)]
FROM Orders o
INNER JOIN Customers c ON o.CustomerID = c.CustomerID; --> INNER JOIN kullanýlmasýnýn sebebi sipariþi olmayan müþteriyi görmek istememek.
GO

-- 3. ÇOKLU BÝRLEÞTÝRME VE DETAY RAPORU 
-- Soru: "Ahmet Yýlmaz" (veya verinizdeki bir müþteri) isimli müþterinin aldýðý ürünlerin isimlerini, fiyatlarýný ve kategorilerini listeleyin. 
SELECT 
    c.FullName AS [Müþteri],
    p.ProductName AS [Satýn Alýnan Ürün],
    cat.CategoryName AS [Kategori],
    od.Quantity AS [Adet],
    p.Price AS [Birim Fiyat]
FROM Customers c
JOIN Orders o ON c.CustomerID = o.CustomerID
JOIN OrderDetails od ON o.OrderID = od.OrderID
JOIN Products p ON od.ProductID = p.ProductID
JOIN Categories cat ON p.CategoryID = cat.CategoryID  --> Zincirleme JOIN yapýldý. Customers -> Orders -> OrderDetails -> Products -> Categories
WHERE c.FullName = 'Ahmet Yýlmaz'; -- Filtreleme
GO

-- 4. GRUPLAMA (GROUP BY) 
-- Soru: Hangi kategoride toplam kaç adet ürünümüz var? (Örn: Elektronik - 5 ürün). 
SELECT 
    cat.CategoryName AS [Kategori],
    COUNT(p.ProductID) AS [Ürün Sayýsý]
FROM Categories cat
LEFT JOIN Products p ON cat.CategoryID = p.CategoryID
GROUP BY cat.CategoryName;
GO

-- 5. CÝRO ANALÝZÝ  
-- Soru: Her müþterinin þirkete kazandýrdýðý toplam ciro nedir? En çok harcama yapan müþteriden en aza doðru sýralayýn.
SELECT 
    c.FullName AS [Müþteri Adý],
    SUM(o.TotalAmount) AS [Toplam Ciro (TL)]
FROM Customers c
JOIN Orders o ON c.CustomerID = o.CustomerID
GROUP BY c.FullName
ORDER BY [Toplam Ciro (TL)] DESC; -- En çok kazandýran en üstte
GO

-- 6. ZAMAN ANALÝZÝ 
-- Soru: Bugünün tarihine göre, sipariþlerin üzerinden kaç gün geçtiðini hesaplayan bir sorgu yazýn. 
SELECT 
    o.OrderID AS [Sipariþ No],
    c.FullName AS [Müþteri],
    o.OrderDate AS [Sipariþ Tarihi],
    DATEDIFF(DAY, o.OrderDate, GETDATE()) AS [Geçen Gün Sayýsý] --> DATEDIFF(day, Baþlangýç, Bitiþ) þeklinde  kullanýlýr.
FROM Orders o
JOIN Customers c ON o.CustomerID = c.CustomerID;
GO



-- Sürekli uzun JOIN yazmamak için sanal tablo oluþturucam. 
GO
CREATE VIEW vw_SiparisOzet AS
SELECT 
    c.FullName AS [Müþteri Adý],
    o.OrderDate AS [Sipariþ Tarihi],
    p.ProductName AS [Ürün Adý],
    od.Quantity AS [Adet],
    (od.Quantity * p.Price) AS [Satýr Toplamý]
FROM Customers c
JOIN Orders o ON c.CustomerID = o.CustomerID
JOIN OrderDetails od ON o.OrderID = od.OrderID
JOIN Products p ON od.ProductID = p.ProductID;
GO

-- View'i Test Etme
SELECT * FROM vw_SiparisOzet;
GO