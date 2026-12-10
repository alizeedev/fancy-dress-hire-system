SET QUOTED_IDENTIFIER ON;
-- Fancy dress hire system sql server database

--Drop tables

DROP TABLE IF EXISTS Rentals;
DROP TABLE IF EXISTS Users;
DROP TABLE IF EXISTS Customers;
DROP TABLE IF EXISTS Costumes;
DROP TABLE IF EXISTS StorageEdge;
DROP TABLE IF EXISTS StorageNode;

GO

--Create Users table for admin and customers who will log in
CREATE TABLE Users (
	UserId NVARCHAR(10) NOT NULL PRIMARY KEY,
	UserName NVARCHAR(20) NOT NULL UNIQUE,
	PasswordHash NVARCHAR(256) NOT NULL,
	PasswordSalt NVARCHAR(64) NOT NULL,
	UserRole NVARCHAR(15) NOT NULL,
	CustomerId NVARCHAR(10) NULL,
    CONSTRAINT check_userName_length CHECK (LEN(UserName) BETWEEN 3 and 20),
	CONSTRAINT check_userRole CHECK (UserRole IN ('Admin', 'Customer')),
    CONSTRAINT check_user_customer_link CHECK ( (UserRole = 'Admin' AND CustomerId IS NULL ) OR (UserRole = 'Customer' AND CustomerId IS NOT NULL))
);

--Storeroom map for the shortest route (Dijkstra)
--A node is a place in the storeroom (counter, corridor, aisle, rack)
CREATE TABLE StorageNode (
	NodeId NVARCHAR(10) NOT NULL PRIMARY KEY,
	Name NVarChar(50) NOT NULL
	
);

-- An edge is a walkable place between 2 places
CREATE TABLE StorageEdge (
    FromNodeId NVARCHAR(10) NOT NULL,
    ToNodeId NVARCHAR(10) NOT NULL,
    Metres INT NOT NULL,
    CONSTRAINT pk_storage_edge PRIMARY KEY (FromNodeId, ToNodeId),
    CONSTRAINT fk_edge_from FOREIGN KEY (FromNodeId) REFERENCES StorageNode(NodeId),
    CONSTRAINT fk_edge_to FOREIGN KEY (ToNodeId) REFERENCES StorageNode(NodeId),
    CONSTRAINT check_edge_metres CHECK (Metres > 0),
    CONSTRAINT check_edge_not_self CHECK (FromNodeId <> ToNodeId)
);


--Create costumes table
CREATE Table Costumes (
	CostumeId NVARCHAR(10) NOT NULL PRIMARY KEY,
	CostumeName NVARCHAR(120) NOT NULL,
	Category NVARCHAR(30) NOT NULL,
	Era NVARCHAR(40) NOT NULL,
	Size NVARCHAR(10) NOT NULL,
	DailyHirePrice DECIMAL(8,2) NOT NULL,
	TotalQuantity INT NOT NULL,
	AvailableQuantity INT NOT NULL,
    StorageLocation NVARCHAR(10) NOT NULL DEFAULT N'N01',
	CONSTRAINT check_costume_category CHECK (Category IN ('Royal','Historical','Masquerade','Decades','After Dark','Festive','Party')),
	CONSTRAINT check_costume_size CHECK (Size IN ('XS','S','M','L','XL','XXL')),
	CONSTRAINT check_costume_price CHECK (DailyHirePrice > 0),
	CONSTRAINT check_costume_quantity CHECK (TotalQuantity >=0 AND AvailableQuantity BETWEEN 0 AND TotalQuantity),
    CONSTRAINT fk_costume_location FOREIGN KEY (StorageLocation) REFERENCES StorageNode(NodeId),
);		

--Create customers table
CREATE TABLE Customers(
	CustomerId NVARCHAR(10) NOT NULL PRIMARY KEY,
	FullName NVARCHAR(100) NOT NULL,
	Email NVARCHAR(100) NOT NULL UNIQUE,
	Phone NVARCHAR(15) NOT NULL,
	CONSTRAINT check_customer_email CHECK (Email LIKE '%@%.%'),
	CONSTRAINT check_customer_phone CHECK (LEN(Phone) BETWEEN 7 AND 15 AND Phone NOT LIKE '%[^0-9]%')
);

--Each customer login points to a real customer
ALTER TABLE Users ADD CONSTRAINT fk_users_customer
    FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId);
-- One login per customer
CREATE UNIQUE INDEX ux_users_customer ON Users(CustomerId) WHERE CustomerId IS NOT NULL;


--Rental Table
CREATE TABLE Rentals(
	RentalId NVARCHAR(10) NOT NULL PRIMARY KEY,
	CostumeId NVARCHAR(10) NOT NULL,
	CustomerId NVARCHAR(10) NOT NULL,
	StartDate DATE NOT NULL,
	DueDate DATE NOT NULL,
	ReturnDate DATE NULL,
	TotalCost DECIMAL(8,2) NOT NULL DEFAULT 0,
	LateFee DECIMAL(8,2) NOT NULL DEFAULT 0,
	LateFeePaid BIT NOT NULL DEFAULT 0,
	CONSTRAINT foreign_key_rentals_costume FOREIGN KEY (CostumeId) REFERENCES Costumes(CostumeId),
	CONSTRAINT foreign_key_customer FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId),
	CONSTRAINT check_rental_due_date CHECK (DueDate >= StartDate),
	CONSTRAINT check_rental_return_date CHECK (ReturnDate IS NULL OR ReturnDate >= StartDate),
	CONSTRAINT check_rental_costs CHECK (TotalCost >= 0 AND LateFee >=0)

);

GO

--Storeroom places (24).Every route starts at the counter(N01)
INSERT INTO StorageNode (NodeId, Name) VALUES
    (N'N01', N'Counter'),
    (N'N02', N'Main Corridor'),
    (N'N03', N'Back Corridor'),
    (N'N04', N'Royal Aisle'),
    (N'N05', N'Historical Aisle'),
    (N'N06', N'Masquerade Aisle'),
    (N'N07', N'Royal Rack A'),
    (N'N08', N'Royal Rack B'),
    (N'N09', N'Historical Rack A'),
    (N'N10', N'Historical Rack B'),
    (N'N11', N'Masquerade Rack A'),
    (N'N12', N'Masquerade Rack B'),
    (N'N13', N'Decades Aisle'),
    (N'N14', N'After Dark Aisle'),
    (N'N15', N'Festive Aisle'),
    (N'N16', N'Party Aisle'),
    (N'N17', N'Decades Rack A'),
    (N'N18', N'Decades Rack B'),
    (N'N19', N'After Dark Rack A'),
    (N'N20', N'After Dark Rack B'),
    (N'N21', N'Festive Rack A'),
    (N'N22', N'Festive Rack B'),
    (N'N23', N'Party Rack A'),
    (N'N24', N'Party Rack B');
---Paths between places, in meters
INSERT INTO StorageEdge (FromNodeId, ToNodeId, Metres) VALUES
    (N'N01', N'N02', 5),
    (N'N01', N'N06', 18),   -- side passage: fewer steps but longer
    (N'N02', N'N03', 9),
    (N'N02', N'N04', 4),
    (N'N02', N'N05', 6),
    (N'N02', N'N06', 8),
    (N'N04', N'N07', 3),
    (N'N04', N'N08', 6),
    (N'N05', N'N09', 3),
    (N'N05', N'N10', 6),
    (N'N06', N'N11', 3),
    (N'N06', N'N12', 6),
    (N'N03', N'N08', 2),
    (N'N03', N'N10', 2),
    (N'N03', N'N12', 2),
    (N'N02', N'N13', 10),
    (N'N02', N'N15', 12),
    (N'N03', N'N14', 3),
    (N'N03', N'N16', 4),
    (N'N13', N'N17', 3),
    (N'N13', N'N18', 6),
    (N'N14', N'N19', 3),
    (N'N14', N'N20', 6),
    (N'N15', N'N21', 3),
    (N'N15', N'N22', 6),
    (N'N16', N'N23', 3),
    (N'N16', N'N24', 6),
    (N'N03', N'N18', 3),
    (N'N03', N'N22', 3);

--sample data for costumes (106 costumes, 7 categories, all sizes)
--GA001-GA040 original, GA041-GA079 new collections, GA080-GA106 men's costumes
--the available quantity is the total quantity at the start
INSERT INTO Costumes (CostumeId, CostumeName, Category, Era, Size, DailyHirePrice, TotalQuantity, AvailableQuantity) VALUES
     (N'GA001', N'Versailles Duchess Gown',                N'Royal',      N'Baroque',             N'M',   1200.00, 3, 3),
     (N'GA002', N'Imperial Court Tailcoat',                N'Historical', N'Regency',             N'L',    950.00, 2, 2),
     (N'GA003', N'Venetian Midnight Ensemble',             N'Masquerade', N'Venetian',            N'M',    800.00, 4, 4),
     (N'GA004', N'Renaissance Queen Gown',                 N'Royal',      N'Renaissance',         N'S',   1450.00, 2, 2),
     (N'GA005', N'Victorian Nobleman''s Suit',             N'Historical', N'Victorian',           N'XL',  1100.00, 3, 3),
     (N'GA006', N'Golden Masquerade Gown',                 N'Masquerade', N'Venetian',            N'L',   1300.00, 2, 2),
     (N'GA007', N'Maharaja Court Robe',                    N'Royal',      N'Mughal',              N'L',   1250.00, 2, 2),
     (N'GA008', N'Edwardian Opera Cape',                   N'Historical', N'Edwardian',           N'M',    700.00, 5, 5),
     (N'GA009', N'Tudor King''s Doublet',                  N'Royal',      N'Tudor',               N'XL',  1350.00, 1, 1),
     (N'GA010', N'Empress Josephine Gown',                 N'Royal',      N'Napoleonic',          N'XS',  1150.00, 2, 2),
     (N'GA011', N'Roaring Twenties Flapper Dress',         N'Historical', N'1920s',               N'S',    650.00, 4, 4),
     (N'GA012', N'Silver Moon Domino Cloak',               N'Masquerade', N'Venetian',            N'XXL',   600.00, 3, 3),
     (N'GA013', N'Byzantine Empress Robe',                 N'Royal',      N'Byzantine',           N'M',   1400.00, 2, 2),
     (N'GA014', N'Georgian Officer Uniform',               N'Historical', N'Georgian',            N'L',    900.00, 3, 3),
     (N'GA015', N'Phantom of the Opera Ensemble',          N'Masquerade', N'Victorian',           N'M',   1000.00, 1, 1),
     (N'GA016', N'Tsarina Winter Gown',                    N'Royal',      N'Imperial Russian',    N'L',   1500.00, 2, 2),
     (N'GA017', N'Medieval Knight Tabard',                 N'Historical', N'Medieval',            N'XL',   750.00, 4, 4),
     (N'GA018', N'Crimson Carnival Gown',                  N'Masquerade', N'Venetian',            N'S',   1100.00, 2, 2),
     (N'GA019', N'Pharaoh Ceremonial Robe',                N'Royal',      N'Ancient Egyptian',    N'XXL',  1300.00, 2, 2),
     (N'GA020', N'Regency Ballroom Gown',                  N'Historical', N'Regency',             N'XS',   850.00, 3, 3),
     (N'GA021', N'Harlequin Jester Costume',               N'Masquerade', N'Commedia dell''arte', N'M',    550.00, 4, 4),
     (N'GA022', N'Sun King Coronation Robe',               N'Royal',      N'Baroque',             N'L',   1600.00, 1, 1),
     (N'GA023', N'Viking Chieftain Outfit',                N'Historical', N'Viking',              N'XXL',   800.00, 2, 2),
     (N'GA024', N'Black Swan Masquerade Gown',             N'Masquerade', N'Baroque',             N'XS',  1250.00, 2, 2),
     (N'GA025', N'Ottoman Sultan Kaftan',                  N'Royal',      N'Ottoman',             N'XL',  1350.00, 2, 2),
     (N'GA026', N'Roman Senator Toga',                     N'Historical', N'Ancient Roman',       N'M',    600.00, 5, 5),
     (N'GA027', N'Peacock Feather Ensemble',               N'Masquerade', N'Venetian',            N'L',   1150.00, 2, 2),
     (N'GA028', N'Heian Court Kimono',                     N'Royal',      N'Heian',               N'S',   1450.00, 1, 1),
     (N'GA029', N'Elizabethan Lady''s Gown',               N'Historical', N'Elizabethan',         N'M',   1050.00, 3, 3),
     (N'GA030', N'Emerald Plague Doctor Cloak',            N'Masquerade', N'Venetian',            N'XL',   700.00, 1, 1),
     (N'GA031', N'Habsburg Archduke Uniform',              N'Royal',      N'Habsburg',            N'M',   1250.00, 2, 2),
     (N'GA032', N'Wild West Saloon Dress',                 N'Historical', N'Victorian',           N'L',    650.00, 3, 3),
     (N'GA033', N'Ivory Lace Venetian Gown',               N'Masquerade', N'Venetian',            N'XXL',  1200.00, 2, 2),
     (N'GA034', N'Celtic Queen Robe',                      N'Royal',      N'Iron Age',            N'XS',  1100.00, 2, 2),
     (N'GA035', N'Rock and Roll Swing Dress',              N'Historical', N'1950s',               N'S',    550.00, 4, 4),
     (N'GA036', N'Midnight Raven Ensemble',                N'Masquerade', N'Gothic',              N'M',    900.00, 2, 2),
     (N'GA037', N'Mughal Empress Lehenga',                 N'Royal',      N'Mughal',              N'XXL',  1550.00, 2, 2),
     (N'GA038', N'Musketeer Captain Outfit',               N'Historical', N'Baroque',             N'XL',   800.00, 3, 3),
     (N'GA039', N'Rose Gold Carnival Suit',                N'Masquerade', N'Rococo',              N'L',   1050.00, 2, 2),
     (N'GA040', N'Rococo Marquise Gown',                   N'Royal',      N'Rococo',              N'S',   1400.00, 1, 1),
     (N'GA041', N'Beaded Pearl Flapper Dress',             N'Decades',    N'1920s',               N'S',   1100.00, 3, 3),
     (N'GA042', N'Burgundy Satin Bias-Cut Gown',           N'Decades',    N'1930s',               N'M',   1050.00, 2, 2),
     (N'GA043', N'Navy Swing Tea Dress',                   N'Decades',    N'1940s',               N'M',    850.00, 3, 3),
     (N'GA044', N'Black Rose Print Full-Skirt Dress',      N'Decades',    N'1950s',               N'S',    900.00, 3, 3),
     (N'GA045', N'Monochrome Mod Shift Dress',             N'Decades',    N'1960s',               N'XS',   700.00, 3, 3),
     (N'GA046', N'Paisley Boho Maxi Dress',                N'Decades',    N'1970s',               N'L',    800.00, 2, 2),
     (N'GA047', N'Purple Sequin Power-Shoulder Gown',      N'Decades',    N'1980s',               N'M',    950.00, 2, 2),
     (N'GA048', N'Emerald Satin Slip Dress',               N'Decades',    N'1990s',               N'S',    750.00, 3, 3),
     (N'GA049', N'Pink Butterfly Sequin Gown',             N'Decades',    N'2000s',               N'XL',   900.00, 2, 2),
     (N'GA050', N'Black Tiered Tulle Bow Gown',            N'Decades',    N'2010s',               N'XXL',   850.00, 2, 2),
     (N'GA051', N'Vampire Crimson Velvet Queen Gown',      N'After Dark', N'Gothic',              N'L',   1250.00, 2, 2),
     (N'GA052', N'Midnight Black Lace Corset Gown',        N'After Dark', N'Gothic',              N'S',   1050.00, 3, 3),
     (N'GA053', N'Dark Sorcerer Hooded Robe',              N'After Dark', N'Fantasy',             N'XL',   900.00, 3, 3),
     (N'GA054', N'Crimson Gothic Countess Gown',           N'After Dark', N'Gothic',              N'M',   1300.00, 1, 1),
     (N'GA055', N'Black Feathered Crow Queen Gown',        N'After Dark', N'Fantasy',             N'XS',  1350.00, 1, 1),
     (N'GA056', N'Plum Tiered Masquerade Gown',            N'After Dark', N'Victorian',           N'M',   1100.00, 2, 2),
     (N'GA057', N'Onyx Lace Witch Gown',                   N'After Dark', N'Halloween',           N'L',    850.00, 4, 4),
     (N'GA058', N'Burgundy Velvet Night Gown',             N'After Dark', N'Victorian',           N'XXL',  1000.00, 2, 2),
     (N'GA059', N'Fallen Angel Winged Gown',               N'After Dark', N'Fantasy',             N'S',   1450.00, 1, 1),
     (N'GA060', N'Black Lace Widow Gown',                  N'After Dark', N'Victorian',           N'M',    950.00, 2, 2),
     (N'GA061', N'Emerald Fur Split Gown',                 N'Festive',    N'Winter',              N'M',   1150.00, 2, 2),
     (N'GA062', N'Tartan Holiday Gown',                    N'Festive',    N'Winter',              N'L',    900.00, 3, 3),
     (N'GA063', N'Pine Green Velvet Bow Gown',             N'Festive',    N'Winter',              N'S',   1050.00, 2, 2),
     (N'GA064', N'Burgundy Fur Open-Front Gown',           N'Festive',    N'Winter',              N'XL',  1200.00, 2, 2),
     (N'GA065', N'Champagne Gold Brocade Gown',            N'Festive',    N'Winter',              N'XS',  1100.00, 2, 2),
     (N'GA066', N'Forest Green Gold Bow Gown',             N'Festive',    N'Winter',              N'M',   1000.00, 3, 3),
     (N'GA067', N'Scarlet Velvet Baroque Gown',            N'Festive',    N'Winter',              N'L',   1300.00, 1, 1),
     (N'GA068', N'Emerald Pleated Gold Gown',              N'Festive',    N'Winter',              N'XXL',  1150.00, 2, 2),
     (N'GA069', N'Fur Hooded Winter Green Gown',           N'Festive',    N'Winter',              N'S',   1250.00, 2, 2),
     (N'GA070', N'Blush Pink Ruffle Gown',                 N'Party',      N'Modern',              N'XS',   750.00, 3, 3),
     (N'GA071', N'Burgundy Feather High-Low Gown',         N'Party',      N'Modern',              N'M',    900.00, 2, 2),
     (N'GA072', N'Forest Green Celestial Star Gown',       N'Party',      N'Modern',              N'S',    850.00, 2, 2),
     (N'GA073', N'Harlequin Diamond Gown',                 N'Party',      N'Modern',              N'L',    800.00, 2, 2),
     (N'GA074', N'Iridescent Opal Bow Dress',              N'Party',      N'Modern',              N'M',    950.00, 2, 2),
     (N'GA075', N'Navy Starry Night Tulle Dress',          N'Party',      N'Modern',              N'XL',   850.00, 3, 3),
     (N'GA076', N'Red Polka Dot Party Dress',              N'Party',      N'Modern',              N'S',    700.00, 4, 4),
     (N'GA077', N'Lilac Blossom Tulle Gown',               N'Party',      N'Modern',              N'XXL',   800.00, 2, 2),
     (N'GA078', N'Gold Lame Bow Dress',                    N'Party',      N'Modern',              N'M',    900.00, 2, 2),
     (N'GA079', N'Black Polka Dot Velvet Bow Dress',       N'Party',      N'Modern',              N'L',    750.00, 3, 3),
     (N'GA080', N'White and Gold Prince''s Dress Uniform', N'Royal',      N'Imperial',            N'L',   1350.00, 2, 2),
     (N'GA081', N'Black and Gold Baroque Frock Coat',      N'Royal',      N'Baroque',             N'XL',  1300.00, 2, 2),
     (N'GA082', N'Navy Velvet Caped Prince Ensemble',      N'Royal',      N'Baroque',             N'M',   1400.00, 1, 1),
     (N'GA083', N'Crimson Velvet King''s Robe',            N'Royal',      N'Renaissance',         N'XXL',  1550.00, 1, 1),
     (N'GA084', N'Navy Gold-Embroidered Sash Coat',        N'Royal',      N'Napoleonic',          N'L',   1250.00, 2, 2),
     (N'GA085', N'Scarlet Royal Guard Uniform',            N'Royal',      N'Napoleonic',          N'M',   1100.00, 3, 3),
     (N'GA086', N'Emerald Georgian Frock Coat',            N'Historical', N'Georgian',            N'M',    950.00, 2, 2),
     (N'GA087', N'Pinstripe Gangster Overcoat Suit',       N'Decades',    N'1920s',               N'L',    950.00, 3, 3),
     (N'GA088', N'Black Leather Rocker Look',              N'Decades',    N'1950s',               N'M',    800.00, 3, 3),
     (N'GA089', N'Check Blazer and Bow Tie Suit',          N'Decades',    N'1960s',               N'M',    750.00, 3, 3),
     (N'GA090', N'Rust Velvet Flared Suit',                N'Decades',    N'1970s',               N'L',    850.00, 2, 2),
     (N'GA091', N'Black Turtleneck Suit',                  N'Decades',    N'1990s',               N'XL',   800.00, 2, 2),
     (N'GA092', N'Burgundy Caped Vampire Coat',            N'After Dark', N'Gothic',              N'L',   1200.00, 2, 2),
     (N'GA093', N'Dracula High-Collar Cloak',              N'After Dark', N'Gothic',              N'XL',  1150.00, 2, 2),
     (N'GA094', N'Black Feathered Raven Lord Coat',        N'After Dark', N'Fantasy',             N'M',   1300.00, 1, 1),
     (N'GA095', N'Black Velvet Gold-Embroidered Cape',     N'After Dark', N'Gothic',              N'XXL',  1250.00, 1, 1),
     (N'GA096', N'Tartan Three-Piece Holiday Suit',        N'Festive',    N'Winter',              N'L',    900.00, 3, 3),
     (N'GA097', N'Reindeer Jumper and Scarf Set',          N'Festive',    N'Winter',              N'M',    500.00, 5, 5),
     (N'GA098', N'Green Velvet Dickensian Tailcoat',       N'Festive',    N'Winter',              N'XL',  1050.00, 2, 2),
     (N'GA099', N'Midnight Blue Velvet Tuxedo',            N'Party',      N'Modern',              N'L',    950.00, 3, 3),
     (N'GA100', N'Gold Sequin Dinner Jacket',              N'Party',      N'Modern',              N'M',    900.00, 2, 2),
     (N'GA101', N'Ivory Dinner Jacket with Red Rose',      N'Party',      N'Modern',              N'XL',   850.00, 3, 3),
     (N'GA102', N'Silver Star Embroidered Tuxedo',         N'Party',      N'Modern',              N'M',   1000.00, 2, 2),
     (N'GA103', N'Silver-Braided Gothic Officer Coat',     N'After Dark', N'Gothic',              N'L',   1150.00, 2, 2),
     (N'GA104', N'Black Velvet Vampire Lord Coat',         N'After Dark', N'Gothic',              N'XL',  1250.00, 2, 2),
     (N'GA105', N'Emerald Velvet Dinner Jacket',           N'Party',      N'Modern',              N'L',    900.00, 2, 2),
     (N'GA106', N'Burgundy Damask Velvet Tuxedo',          N'Party',      N'Modern',              N'XL',   950.00, 2, 2);

-- Put each costume on a rack: first half of each category on rack A, the rest on rack B
UPDATE Costumes SET StorageLocation = N'N07' WHERE Category = N'Royal';
UPDATE Costumes SET StorageLocation = N'N08' WHERE Category = N'Royal' AND CostumeId > N'GA020';
UPDATE Costumes SET StorageLocation = N'N09' WHERE Category = N'Historical';
UPDATE Costumes SET StorageLocation = N'N10' WHERE Category = N'Historical' AND CostumeId > N'GA020';
UPDATE Costumes SET StorageLocation = N'N11' WHERE Category = N'Masquerade';
UPDATE Costumes SET StorageLocation = N'N12' WHERE Category = N'Masquerade' AND CostumeId > N'GA020';
UPDATE Costumes SET StorageLocation = N'N17' WHERE Category = N'Decades';
UPDATE Costumes SET StorageLocation = N'N18' WHERE Category = N'Decades' AND CostumeId > N'GA045';
UPDATE Costumes SET StorageLocation = N'N19' WHERE Category = N'After Dark';
UPDATE Costumes SET StorageLocation = N'N20' WHERE Category = N'After Dark' AND CostumeId > N'GA055';
UPDATE Costumes SET StorageLocation = N'N21' WHERE Category = N'Festive';
UPDATE Costumes SET StorageLocation = N'N22' WHERE Category = N'Festive' AND CostumeId > N'GA064';
UPDATE Costumes SET StorageLocation = N'N23' WHERE Category = N'Party';
UPDATE Costumes SET StorageLocation = N'N24' WHERE Category = N'Party' AND CostumeId > N'GA074';                                                                                                                         
                                                                                                                         
                                                                                                                         

	--sample customers( 10 customers)
INSERT INTO Customers (CustomerId, FullName, Email, Phone) VALUES
	(N'C001', N'John Doe', N'john.doe@email.com', N'51236574'),
	(N'C002', N'Jane Smith', N'jane.smith@email.com', N'51236575'),
	(N'C003', N'Robert Johnson', N'robert.johnson@email.com', N'51236576'),
	(N'C004', N'Emily Davis', N'emily.davis@email.com', N'51236577'),
	(N'C005', N'Michael Wilson', N'michael.wilson@email.com', N'51236578'),
	(N'C006', N'Sarah Brown', N'sarah.brown@email.com', N'51236579'),
	(N'C007', N'David Miller', N'david.miller@email.com', N'51236580'),
	(N'C008', N'Lisa Taylor', N'lisa.taylor@email.com', N'51236581'),
	(N'C009', N'James Anderson', N'james.anderson@email.com', N'51236582'),
	(N'C010', N'Jennifer Thomas', N'jennifer.thomas@email.com', N'51236583')

-- Sample logins: admin / Admin123!  and  john / Customer123! (customer C001)
INSERT INTO Users (UserId, UserName, PasswordHash, PasswordSalt, UserRole, CustomerId) VALUES
(N'U001', N'admin', N'l/27WJmxfpxD5I9MhGh7B4xGCUbHsxZIL718+O/Q2Ig=', N'iiMtPlVQRUjSmv1tcFJQsg==', N'Admin', NULL),
(N'U002', N'john', N'YTHr8l3aR+JTTdahnaLt3L+1eoxoT5NAOuSi6B/gSUk=', N'UZk6jNJZ4Q6e/kcerzqjIQ==', N'Customer', N'C001');

	-- sample rentals (15 rentals); 6 returned, 3 overdue, 6 active
	--Days: DueDate - StartDate
	--TotalCost: days* DailyHirePrice
	--offsetdays are days from today (so -5 means 5 days ago)
	
DECLARE @Today DATE = CAST(GETDATE() AS DATE);

INSERT INTO Rentals (RentalId, CostumeId, CustomerId, StartDate, DueDate, ReturnDate, TotalCost) VALUES
    -- Returned
    (N'R001', N'GA004', N'C006', DATEADD(DAY, -40, @Today), DATEADD(DAY, -35, @Today), DATEADD(DAY, -36, @Today), 7250.00),
    (N'R002', N'GA007', N'C004', DATEADD(DAY, -30, @Today), DATEADD(DAY, -26, @Today), DATEADD(DAY, -26, @Today), 5000.00),
    (N'R003', N'GA001', N'C008', DATEADD(DAY, -25, @Today), DATEADD(DAY, -21, @Today), DATEADD(DAY, -21, @Today), 4800.00),
    (N'R004', N'GA011', N'C002', DATEADD(DAY, -20, @Today), DATEADD(DAY, -17, @Today), DATEADD(DAY, -18, @Today), 1950.00),
    (N'R005', N'GA026', N'C010', DATEADD(DAY, -15, @Today), DATEADD(DAY, -13, @Today), DATEADD(DAY, -13, @Today), 1200.00),
    (N'R006', N'GA020', N'C001', DATEADD(DAY, -12, @Today), DATEADD(DAY, -9, @Today), DATEADD(DAY, -10, @Today), 2550.00),
    -- Overdue (not returned, due date has passed)
    (N'R007', N'GA001', N'C003', DATEADD(DAY, -14, @Today), DATEADD(DAY, -6, @Today), NULL, 9600.00),
    (N'R008', N'GA002', N'C009', DATEADD(DAY, -10, @Today), DATEADD(DAY, -4, @Today), NULL, 5700.00),
    (N'R009', N'GA015', N'C005', DATEADD(DAY, -8, @Today), DATEADD(DAY, -2, @Today), NULL, 6000.00),
    -- Active (not returned, not due yet)
    (N'R010', N'GA006', N'C007', DATEADD(DAY, -3, @Today), DATEADD(DAY, 4, @Today), NULL, 9100.00),
    (N'R011', N'GA009', N'C001', DATEADD(DAY, -2, @Today), DATEADD(DAY, 5, @Today), NULL, 9450.00),
    (N'R012', N'GA022', N'C002', DATEADD(DAY, -1, @Today), DATEADD(DAY, 3, @Today), NULL, 6400.00),
    (N'R013', N'GA030', N'C004', @Today,DATEADD(DAY,2, @Today), NULL, 1400.00),
    (N'R014', N'GA003', N'C006', DATEADD(DAY, -1, @Today), DATEADD(DAY,6, @Today), NULL, 5600.00),
    (N'R015', N'GA036', N'C010', @Today,DATEADD(DAY, 7, @Today), NULL, 6300.00);

-- updating costume quantity to update available quantity
UPDATE Costumes
SET AvailableQuantity = AvailableQuantity - 1
WHERE CostumeId IN (N'GA001', N'GA002', N'GA015', N'GA006', N'GA009', N'GA022', N'GA030', N'GA003', N'GA036');

--to check if everything is working
SELECT COUNT(*) AS Costumes FROM Costumes;
SELECT COUNT(*) AS Customers FROM Customers;
SELECT COUNT(*) AS Rentals FROM Rentals;
SELECT COUNT(*) AS Users FROM Users;
SELECT CostumeId, CostumeName FROM Costumes WHERE AvailableQuantity = 0;
SELECT RentalId, CustomerId, DueDate FROM Rentals WHERE ReturnDate IS NULL AND DueDate < @Today;





	


