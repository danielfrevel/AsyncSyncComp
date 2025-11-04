# Copilot Instructions - ASP.NET Performance Test Project

## Project Overview
This is an **ASP.NET Core Performance Testing Project** designed to compare synchronous vs asynchronous database operations under load. The project is set up in a **dev container environment** with SQL Server and includes comprehensive testing infrastructure with **Liquibase** for database schema management.


### Core Application
- **Framework**: ASP.NET Core 8.0 Web API
- **Database**: SQL Server
- **ORM**: Entity Framework Core 9.0.10 operations
- **Schema Management**: Liquibase 4.25.1 with XML changesets
- **Architecture**: Clean separation with Data, Models, and Controllers

### Dev Container Configuration

#### Container Services
- **app**: Main ASP.NET Core application (port 5000)
- **sqlserver**: SQL Server 2022 container (port 1433)
- **Networks**: Custom bridge network for service communication

#### Pre-installed Tools
- .NET 8.0 SDK
- Python 3.12 (for analysis scripts)
- k6 (for load testing)
- SQL Server command-line tools
- Docker and Docker Compose
- **Liquibase 4.25.1** (for database schema management)
- **SQL Server JDBC Driver** (for Liquibase connectivity)

### Performance Testing Goals
The project aims to demonstrate:
1. **Throughput differences** between sync/async under load
2. **Thread pool behavior** and resource utilization
3. **Latency patterns** and response time distributions
4. **Error rates** under stress conditions
5. **Connection pool** exhaustion scenarios

### Environment Details
- **OS**: Debian GNU/Linux 12 (bookworm) in container
- **Shell**: bash
- **Database**: SQL Server with pre-configured SA account
- **Ports**: 5000 (ASP.NET), 1433 (SQL Server)
- **Working Directory**: `/workspaces/TestPerformance`
- **Liquibase Directory**: `/workspaces/TestPerformance/database`

