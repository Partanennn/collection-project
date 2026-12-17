# Collection Project

Creating Book and Movie collection .NET project that connects to postgreSQL.

.NET API project for learning and testing .NET and AI usage in projects. Probably will still be mostly hand write code so I actually learn the things.

Might add frontend here also at somepoint and learn some new framework or just use Claude to generate it completely, probably the latter.

## Structure

### src/Collection.Api

Has all code.

### Data

Data related things, DBContext, Migrations etc.

### Domain

Core things; Entity classes, enums

### Features

Controllers, Services, DTOs under same featuer they are related to.

### Infrastructure

Error handling, CORS etc.

## docker-compose.yml

The API and PostgreSQL run on an isolated Docker network. Containers use the
service name `db` for discovery.

Development host ports are defined in `docker-compose.override.yml`, which
Docker Compose automatically applies:
- API: `localhost:${API_PORT:-8080}`
- PostgreSQL: `localhost:${DB_PORT:-5432}`

The base `docker-compose.yml` does not publish ports. To run without development
overrides:
`docker compose -f docker-compose.yml up --build -d`

Copy the environment template and set strong values:
`cp .env.example .env`

Start the API and database:
`docker compose up --build -d`

Open the API at `http://localhost:8080` (or the value of `API_PORT`). The API
automatically applies EF Core migrations at startup.

Stop the containers:
`docker compose down`

## Migration

`dotnet ef migrations add {Name} --project src/Collection.Api --output-dir Data/Migrations`

## Update Database
`dotnet ef database update --project src/Collection.Api`
