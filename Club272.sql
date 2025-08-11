Use master
go

If exists (Select * from sys.databases where name = 'Club272')
Drop Database Club272
GO

Create Database Club272
go

Use Club272

Create Table Members
(
	Member_ID int Primary Key  identity(1,1)NOT NULL,
	Member_Name varchar(100),
	Club_Name varchar(100),
	Member_Age int,
	Membership_Fee decimal(8,2)
)

