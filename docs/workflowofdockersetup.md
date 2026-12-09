Church Management System – Database Setup Workflow
Let's document what we've accomplished from scratch, in the order we did it. This will serve as your reference whenever you start another ASP.NET Core project that uses PostgreSQL, Docker and Entity Framework Core.

Our goal was to get a .NET 10 Web API connected to a PostgreSQL database running inside Docker.
1. Create the project structure
We created a solution with three main projects:

church-management-system/
│
├── api/
│   ├── api.csproj
│   ├── Program.cs
│   └── src/
│       ├── Features/
│       └── startup.cs
│
├── domain/
│   ├── domain.csproj
│   └── src/
│
├── infrastructure/
│   ├── infrastructure.csproj
│   └── src/
│       └── persistence/
│           └── ApplicationDbContext.cs
│
├── docs/
├── docker-compose.yml
├── .env
├── .gitignore
└── church-management-system.slnx



Why three projects?
Project	Responsibility
API	HTTP requests, controllers, endpoints and application startup
Domain	Business entities and business rules
Infrastructure	Database access, EF Core and external services

Our project references are:
API
 ├── Domain
 └── Infrastructure
       └── Domain


The Domain project doesn't depend on the other two.
2. Install the necessary NuGet packages
We installed packages for PostgreSQL and Entity Framework Core.

In Infrastructure:
dotnet add infrastructure/infrastructure.csproj package Microsoft.EntityFrameworkCore --version 10.0.15

dotnet add infrastructure/infrastructure.csproj package Npgsql.EntityFrameworkCore.PostgreSQL --version 10.0.0


In API:
dotnet add api/api.csproj package Microsoft.EntityFrameworkCore.Design --version 10.0.15


We also have OpenAPI and Scalar for API documentation.

What these packages do:
Package	Purpose
Microsoft.EntityFrameworkCore	ORM for working with databases using C#
Npgsql.EntityFrameworkCore.PostgreSQL	Allows EF Core to communicate with PostgreSQL
Microsoft.EntityFrameworkCore.Design	Provides design-time support for migrations
Scalar.AspNetCore	API documentation interface
Microsoft.AspNetCore.OpenApi	Generates OpenAPI documentation

3. Set up PostgreSQL with Docker
Instead of installing PostgreSQL directly on Windows, we decided to run it inside a Docker container.

We created a .env file in the root directory:
POSTGRES_PASSWORD=your_strong_password


We added .env to .gitignore so our database password wouldn't be committed to GitHub.

Then we created docker-compose.yml:

services:
  postgres:
    image: postgres:17
    container_name: church-management-postgres
    restart: unless-stopped

    environment:
      POSTGRES_DB: ChurchManagementDb
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: ${POSTGRES_PASSWORD}

    ports:
      - "5432:5432"

    volumes:
      - church_management_data:/var/lib/postgresql/data

    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U postgres -d ChurchManagementDb"]
      interval: 10s
      timeout: 5s
      retries: 5

volumes:
  church_management_data:



Understanding the Docker configuration
Configuration	Meaning
image: postgres:17	Uses PostgreSQL version 17
container_name	Gives the container a recognizable name
POSTGRES_DB	Creates our database
POSTGRES_USER	Creates the database user
POSTGRES_PASSWORD	Sets the database password
5432:5432	Exposes PostgreSQL on port 5432
volumes	Preserves database files when the container is stopped or recreated
healthcheck	Checks whether PostgreSQL is ready

Why did we use a Docker volume?

Without persistent storage, removing a container could result in losing its database files. The named volume keeps our database data outside the container's disposable filesystem.
4. Start the PostgreSQL container
From the project root, we ran:
docker compose up -d


Meaning:
- docker compose: Uses our Docker Compose configuration.
- up: Creates and starts the services.
- -d: Runs them in the background.
We checked the container:
docker compose ps


Our successful output was:
NAME                         IMAGE         STATUS
church-management-postgres   postgres:17   Up (healthy)


This confirmed PostgreSQL was running and healthy.
Other useful Docker commands
# Start containers
docker compose up -d

# Check container status
docker compose ps

# Stop containers without deleting database data
docker compose stop

# Start existing stopped containers
docker compose start

# View PostgreSQL logs
docker compose logs postgres

# Stop and remove containers and networks
docker compose down


Avoid docker compose down -v unless you intentionally want to delete the associated named volume and its database data.
5. Access PostgreSQL directly
We used:
docker exec -it church-management-postgres psql -U postgres -d ChurchManagementDb


This opens PostgreSQL's interactive command-line terminal.

Useful commands inside PostgreSQL:
-- List databases
\l

-- List tables
\dt

-- Check current database
SELECT current_database();

-- Exit PostgreSQL
\q


Remember:
- \q exits PostgreSQL.
- Ctrl + C cancels an unfinished SQL command.
- /q is incorrect.
6. Configure User Secrets
We didn't put our database password inside appsettings.json.

Instead, we initialized User Secrets:
dotnet user-secrets init --project api/api.csproj


Then we saved our connection string:
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=ChurchManagementDb;Username=postgres;Password=YOUR_PASSWORD" --project api/api.csproj


Replace YOUR_PASSWORD with your actual local PostgreSQL password.

To check that the secret exists without displaying the password:
dotnet user-secrets list --project api/api.csproj | sed 's/=.*/=<hidden>/'


Our output confirmed:
ConnectionStrings:DefaultConnection = <hidden>


Why User Secrets?

They allow us to store local development secrets outside the project source code, instead of committing passwords to GitHub.

For production, we'll use Render's environment variables or secret configuration.
7. Create ApplicationDbContext
Inside:

infrastructure/src/persistence/ApplicationDbContext.cs

We created:

using Microsoft.EntityFrameworkCore;

namespace infrastructure.src.Persistence;

public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
}



What does this class do?
ApplicationDbContext is the main EF Core class responsible for communicating with our database.

It allows us to:
- Define database tables through DbSet properties.
- Configure entity relationships.
- Configure database constraints.
- Query and save records.
- Run database migrations.
We haven't added any entities yet, so the class is currently empty.
8. Register PostgreSQL in Startup
Inside api/src/startup.cs, we registered the database context.

The relevant code:
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));


Understanding this code
Code	Meaning
AddDbContext	Registers the database context in dependency injection
ApplicationDbContext	Our database context
UseNpgsql	Configures EF Core to use PostgreSQL
GetConnectionString	Retrieves the named connection string from configuration
DefaultConnection	The name of the connection string we saved in User Secrets

We also registered our API documentation and controllers:
builder.Services.AddOpenApi();
builder.Services.AddControllers();


9. Test the database connection
We created a temporary test endpoint in:

api/src/Features/testcontroller.cs

It used:
await context.Database.CanConnectAsync();


This method asks EF Core to attempt a connection to the configured database.

We started the API:
dotnet run --project api/api.csproj


Then visited:
http://localhost:YOUR_PORT/api/test/database


We received:
{
  "message": "Successfully connected to PostgreSQL!",
  "database": "ChurchManagementDb"
}


Milestone completed
This was the most important confirmation: our API successfully connected to PostgreSQL through Entity Framework Core.

10. The complete workflow at a glance
Here is the sequence to remember when setting up a similar project from scratch.
Development setup checklist
1. Create the solution and projects
   
   API, Domain and Infrastructure.
2. Install NuGet packages
   
   EF Core, Npgsql and EF Core Design.
3. Configure Docker Compose
   
   PostgreSQL image, environment variables, ports and volume.
4. Create the .env file
   
   Store the local database password securely.
5. Start PostgreSQL
   
   docker compose up -d
6. Verify PostgreSQL
   
   docker compose ps
7. Configure User Secrets
   
   Store the DefaultConnection string.
8. Create ApplicationDbContext
   
   Establish the EF Core database context.
9. Register DbContext in Startup
   
   Configure UseNpgsql().
10. Test the database connection
    
    Use CanConnectAsync().
11. Create entities and relationships
    
    Church, User, Role and UserChurch.
12. Create migrations and database tables
    
    Use EF Core migration commands.

11. Important: What we have NOT done yet
Our database connection works, but we haven't built the actual database structure.
Feature	Progress
Docker PostgreSQL	Completed
Persistent local volume	Configured
User Secrets	Configured
EF Core DbContext	Created
API database connection	Tested
Church entity	Not started
User entity	Not started
Role entity	Not started
UserChurch entity	Not started
EF Core migrations	Not started
Database tables	Not started
Authentication and JWT	Not started
Multi-tenant authorization	Not started
Blazor frontend	Not started
Render deployment	Not started

12. Commands worth remembering
These are the main commands you'll reuse throughout this project.
Task	Command
Start PostgreSQL	docker compose up -d
Check PostgreSQL	docker compose ps
View PostgreSQL logs	docker compose logs postgres
Enter PostgreSQL	docker exec -it church-management-postgres psql -U postgres -d ChurchManagementDb
Run API	dotnet run --project api/api.csproj
Build solution	dotnet build
List User Secrets	dotnet user-secrets list --project api/api.csproj


My recommendation: Save this workflow inside your project's docs folder as database-setup-workflow.md. It will be a useful reference when you set up another .NET API.

Our next practical lesson is Domain Entity Design: Church.cs, User.cs, Role.cs and UserChurch.cs, followed by their EF Core relationships and first migration.