-- Run this in SQL Server Management Studio before running Update-Database.
-- This script creates the database only if it does not already exist.

IF DB_ID(N'ElevateWorkforceJobPortalDb') IS NULL
BEGIN
    CREATE DATABASE ElevateWorkforceJobPortalDb;
END
GO

SELECT name AS DatabaseName
FROM sys.databases
WHERE name = N'ElevateWorkforceJobPortalDb';
GO
