# Etapa 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

COPY *.sln ./
COPY ContratacaoService/*.csproj ./ContratacaoService/
RUN dotnet restore ./ContratacaoService/ContratacaoService.csproj

COPY . .
WORKDIR /app/ContratacaoService
RUN dotnet publish -c Release -o out

# Etapa 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/ContratacaoService/out .

EXPOSE 8081

ENTRYPOINT ["dotnet", "ContratacaoService.dll"]
