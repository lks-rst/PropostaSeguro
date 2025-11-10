# Etapa 1 - Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY PropostaService/*.csproj ./PropostaService/
RUN dotnet restore ./PropostaService/PropostaService.csproj

COPY PropostaService/. ./PropostaService/
WORKDIR /src/PropostaService
RUN dotnet publish -c Release -o /app/publish

# Etapa 2 - Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "PropostaService.dll"]
