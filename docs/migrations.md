

dotnet ef migrations add InitialCreate \
--project infrastructure/infrastructure.csproj \
--startup-project api/api.csproj \
--output-dir src/Persistence/Migrations



dotnet ef database update \
--project infrastructure/infrastructure.csproj \
--startup-project api/api.csproj