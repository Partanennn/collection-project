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

Postgres for local development. Commands:
Start docker:
`docker compose up -d`

## Migration

`dotnet ef migrations add {Name} --project src/Collection.Api --output-dir Data/Migrations`

Update Database:
`dotnet ef database update --project src/Collection.Api`
