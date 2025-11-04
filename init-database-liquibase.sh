#!/bin/bash
echo "Using Liquibase version: $(liquibase --version)"

cd /workspaces/TestPerformance/database

echo "Waiting for SQL Server to be ready..."
until /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "Vmware##" -Q "SELECT 1" &> /dev/null; do
    echo "SQL Server is unavailable - sleeping"
    sleep 5
done
echo "SQL Server is ready!"

# Create database if it doesn't exist
echo "Creating database if it doesn't exist..."
/opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "Vmware##" -Q "
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'PerformanceTestDB')
BEGIN
    CREATE DATABASE PerformanceTestDB;
    PRINT 'Database PerformanceTestDB created successfully.';
END
ELSE
    PRINT 'Database PerformanceTestDB already exists.';
"

liquibase update
