FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["backend/Collection.Api/Collection.Api.csproj", "backend/Collection.Api/"]
RUN dotnet restore "backend/Collection.Api/Collection.Api.csproj"

COPY backend/Collection.Api/ backend/Collection.Api/
RUN dotnet publish "backend/Collection.Api/Collection.Api.csproj" \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

USER $APP_UID
ENTRYPOINT ["dotnet", "Collection.Api.dll"]
