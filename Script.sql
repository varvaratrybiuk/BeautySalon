create database BeautySalon
Use BeautySalon

CREATE TABLE [Customers]
(
 [id_cus]   int IDENTITY(1,1) NOT NULL primary key,
 [Cname]    nvarchar(25) NOT NULL check (Cname LIKE '[А-ЕІЇЖ-ЩЬЄЮ-Я"]%'),
 [lastname] nvarchar(50) NOT NULL check (lastname LIKE '[А-ЕІЇЖ-ЩЬЄЮ-Я"]%'),
 [phone]    nvarchar(50) NOT NULL CHECK (phone LIKE '(0[0-9][0-9])-[0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'),
 [birthday] date NOT NULL ,
);

CREATE TABLE [Orders]
(
 [id_ord]   int IDENTITY(1,1) NOT NULL primary key,
 [id_cus]   int NOT NULL foreign key ([id_cus]) references [Customers]([id_cus]) on delete cascade ,
 [date]     datetime NOT NULL ,
 [discount] int NOT NULL ,
);

CREATE TABLE [SalonWorkers]
(
 [id_work]   int  IDENTITY(1,1) NOT NULL primary key ,
 [wname]     nvarchar(25) NOT NULL check (wname LIKE '[А-ЕІЇЖ-ЩЬЄЮ-Я"]%'),
 [wlastname] nvarchar(50) NOT NULL check (wlastname LIKE '[А-ЕІЇЖ-ЩЬЄЮ-Я"]%'),
 [wphone]    nvarchar(50) NOT NULL CHECK (wphone LIKE '(0[0-9][0-9])-[0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'),
 [position]  nvarchar(150) NOT NULL ,
 [birthday]  date NOT NULL ,
);

CREATE TABLE [Services]
(
 [id_serv]  int IDENTITY(1,1) NOT NULL  primary key,
 [nameserv] nvarchar(100) NOT NULL ,
 [price]    money NOT NULL ,
 [duration] time(7) NOT NULL ,
);

CREATE TABLE [Work]
(
 [id_serv] int NOT NULL foreign key ([id_serv]) references [Services]([id_serv]) on delete cascade ,
 [id_ord]  int NOT NULL foreign key ([id_ord]) references [Orders]([id_ord]) on delete cascade ,
 [id_work] int NOT NULL foreign key ([id_work]) references [SalonWorkers]([id_work]) on delete cascade,
);
CREATE TABLE [Salon_Location]
(
 [id_salon]     int IDENTITY(1,1)  NOT NULL  primary key,
 [city]         nvarchar(150) NOT NULL check (City like 'м. [А-я]%'),
 [street_name]  nvarchar(50) NOT NULL ,
 [phone_number] nvarchar(50) NOT NULL CHECK ([phone_number] LIKE '(0[0-9][0-9])-[0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'),
 [email]        nvarchar(50) NOT NULL ,
 [rating]       float NOT NULL ,
);
ALTER TABLE [SalonWorkers]
ADD id_salon int,
FOREIGN KEY (id_salon) REFERENCES [Salon_Location]([id_salon]) ON DELETE CASCADE;
Alter table [dbo].[SalonWorkers] Drop Column id_salon
Alter TABLE [dbo].[Orders] ADD FOREIGN KEY (id_cus) REFERENCES [Customers]([id_cus]) ON DELETE CASCADE;
----------GetAvaeragePriceByCity
CREATE PROCEDURE [dbo].[GetAveragePriceByCity]
    @id_salon INT
AS
    SELECT CONCAT(Salon_Locations.city, ', ', Salon_Locations.street_name ) AS FullName, AVG(Services.price) AS AveragePrice
    FROM Works
	INNER JOIN Services ON Services.id_serv = Works.id_serv
	INNER JOIN SalonWorkers ON SalonWorkers.id_work = Works.id_work
	INNER JOIN Salon_Locations ON Salon_Locations.id_salon = SalonWorkers.id_salon
    WHERE Salon_Locations.id_salon = @id_salon
    GROUP BY Salon_Locations.city, Salon_Locations.street_name
----------GetAvaeragePriceByCustomer
CREATE PROCEDURE [dbo].[GetAveragePriceByCustomer]
    @id_сus INT
AS
    SELECT CONCAT(Customers.Cname, ' ', Customers.lastname) AS FullName, AVG(Services.price) AS AveragePrice
    FROM Works
       INNER JOIN Orders ON Orders.id_ord = Works.id_ord
	INNER JOIN Services ON Services.id_serv = Works.id_serv
	INNER JOIN Customers ON Customers.id_cus = Orders.id_cus
    WHERE Customers.id_cus = @id_сus
    GROUP BY Customers.Cname, Customers.lastname
----------GetAvaeragePriceByWorker
CREATE PROCEDURE [dbo].[GetAveragePriceByWorker]
    @id_work INT
AS
    SELECT CONCAT(SalonWorkers.wname, ' ', SalonWorkers.wlastname) AS FullName, AVG(Services.price) AS AveragePrice
    FROM Works
        INNER JOIN Services ON Services.id_serv = Works.id_serv
        INNER JOIN SalonWorkers ON SalonWorkers.id_work = Works.id_work
    WHERE Works.id_work = @id_work
    GROUP BY SalonWorkers.wname, SalonWorkers.wlastname
---------InitializateUser
CREATE PROC [dbo].[InitializateUser]
@cusorwork INT, @uid INT AS
IF @cusorwork = 1
	BEGIN
		SELECT 
			id_cus, 
			Cname,  
			lastname, 
			 birthday
		FROM [dbo].[Customers] 
		WHERE id_cus = @uid;
	END
ELSE
	BEGIN
		SELECT 
			[id_work], 
			[wname], 
			[wlastname],
			birthday
		FROM [dbo].[SalonWorkers] 
		WHERE id_work = @uid;
	END
-------MakeanOrder
create PROC [dbo].[MakeanOrder] 
@id_cus int, @date datetime, @discount int, @id_service int, @id_worker int,
@message nvarchar(150) output
AS
	INSERT INTO Orders VALUES (@id_cus, @date, @discount)
	DECLARE @id_order INT
	SET @id_order  = SCOPE_IDENTITY()
	IF @@ROWCOUNT > 0
	BEGIN
		INSERT INTO Works VALUES (@id_service, @id_order, @id_worker)
		SET @message = 'Замовлення успішно створено, для перегляду перейдіть на відповідну сторінку. Знижка: ' +
		CONVERT(NVARCHAR(10), (SELECT discount FROM Orders WHERE Orders.id_ord = @id_order));
	END
-------MyWork
Create PROC [dbo].[MyWork] 
@worker_id INT, @date date AS
	SELECT  Services.nameserv, Concat(Customers.Cname, ' ', Customers.lastname) AS Customer, Services.price, Orders.date FROM Works
	INNER JOIN Orders ON Orders.id_ord = Works.id_ord
	INNER JOIN Services ON Services.id_serv = Works.id_serv
	INNER JOIN Customers ON Customers.id_cus = Orders.id_cus
	WHERE id_work = @worker_id and CAST(Orders.date AS DATE) = @date
-------SeeAllWork
CREATE PROC [dbo].[SeelAllWork] 
@id_work int AS
	SELECT  Services.nameserv, Concat(Customers.Cname, ' ', Customers.lastname) AS Customer, Services.price, Orders.date FROM Works
	INNER JOIN Orders ON Orders.id_ord = Works.id_ord
	INNER JOIN Services ON Services.id_serv = Works.id_serv
	INNER JOIN Customers ON Customers.id_cus = Orders.id_cus
	WHERE id_work = @id_work
-------SeeMyAllOrders
create PROC [dbo].[SeeMyAllOrders] 
@id_cus INT
AS
	SELECT Orders.id_ord, Services.nameserv, Concat(SalonWorkers.wname, ' ', SalonWorkers.wlastname) AS Worker, Orders.date
FROM  Works
	INNER JOIN Orders ON Orders.id_ord = Works.id_ord
	INNER JOIN Services ON Services.id_serv = Works.id_serv
	INNER JOIN SalonWorkers ON SalonWorkers.id_work = Works.id_work
WHERE Orders.id_cus = @id_cus 
-------SeeMyOrders
create PROC [dbo].[SeeMyOrders] 
@id_cus INT ,@orderdate date 
AS
	SELECT Orders.id_ord, Services.nameserv, Concat(SalonWorkers.wname, ' ', SalonWorkers.wlastname) AS Worker, Orders.date
FROM  Works
	INNER JOIN Orders ON Orders.id_ord = Works.id_ord
	INNER JOIN Services ON Services.id_serv = Works.id_serv
	INNER JOIN SalonWorkers ON SalonWorkers.id_work = Works.id_work
WHERE Orders.id_cus = @id_cus AND CAST(Orders.date AS DATE) = @orderdate
-------ServStat
CREATE PROC [dbo].[ServStat] 
@id_cus INT, @name nvarchar(100), @sum DECIMAL output AS
	SELECT @sum = Sum(Services.price)
    FROM Works
    INNER JOIN Orders ON Orders.id_ord = Works.id_ord
    INNER JOIN Services ON Services.id_serv = Works.id_serv
    WHERE Orders.id_cus = @id_cus  and Services.nameserv = @name;

    SELECT Services.nameserv, Services.price
    FROM Works
    INNER JOIN Orders ON Orders.id_ord = Works.id_ord
    INNER JOIN Services ON Services.id_serv = Works.id_serv
    WHERE Orders.id_cus = @id_cus and Services.nameserv = @name;
-------Stat
CREATE PROC [dbo].[Stat] 
@id_cus INT, @sum DECIMAL output AS
	SELECT @sum = Sum(Services.price)
    FROM Works
    INNER JOIN Orders ON Orders.id_ord = Works.id_ord
    INNER JOIN Services ON Services.id_serv = Works.id_serv
    WHERE Orders.id_cus = @id_cus;

    SELECT Services.nameserv, Services.price
    FROM Works
    INNER JOIN Orders ON Orders.id_ord = Works.id_ord
    INNER JOIN Services ON Services.id_serv = Works.id_serv
    WHERE Orders.id_cus = @id_cus
	ORDER BY Services.price ASC
-------Update_Price
create PROC [dbo].[Update_Price] 
@proc FLOAT AS
UPDATE Services SET price = (price * @proc)
-------WorkStat
CREATE PROC [dbo].[WorkStat]
@id_work INT, @sum DECIMAL output AS
	SELECT @sum = Sum(Services.price)
    FROM Works
    INNER JOIN Orders ON Orders.id_ord = Works.id_ord
	INNER JOIN Customers ON Customers.id_cus = Orders.id_cus 
    INNER JOIN Services ON Services.id_serv = Works.id_serv
		WHERE Works.id_work = @id_work;

    SELECT Services.nameserv, Customers.lastname ,Services.price
    FROM Works
    INNER JOIN Orders ON Orders.id_ord = Works.id_ord
	INNER JOIN Customers ON Customers.id_cus = Orders.id_cus 
    INNER JOIN Services ON Services.id_serv = Works.id_serv
		WHERE Works.id_work = @id_work
		ORDER BY Services.price ASC
-------WorkStatService
CREATE PROC [dbo].[WorkStatService] 
@id_work INT, @name nvarchar(100), @sum DECIMAL output AS
	SELECT @sum = Sum(Services.price)
    FROM Works
    INNER JOIN Orders ON Orders.id_ord = Works.id_ord
	INNER JOIN Customers ON Customers.id_cus = Orders.id_cus 
    INNER JOIN Services ON Services.id_serv = Works.id_serv
		WHERE Works.id_work = @id_work and Services.nameserv = @name;

    SELECT Services.nameserv, Customers.lastname ,Services.price
    FROM Works
    INNER JOIN Orders ON Orders.id_ord = Works.id_ord
	INNER JOIN Customers ON Customers.id_cus = Orders.id_cus 
    INNER JOIN Services ON Services.id_serv = Works.id_serv
		WHERE Works.id_work = @id_work and Services.nameserv = @name;
----Discount 
CREATE TRIGGER [dbo].[Discount] ON [dbo].[Orders] FOR INSERT AS
BEGIN
    IF @@ROWCOUNT = 1
    BEGIN
        UPDATE Orders
        SET discount = 5
        FROM Orders
        INNER JOIN inserted ON Orders.id_ord = inserted.id_ord
		INNER JOIN Customers ON inserted.id_cus = Customers.id_cus
        WHERE Day(inserted.date) = DAY(Customers.birthday) AND MONTH(inserted.date) = MONTH(Customers.birthday)
    END
END;