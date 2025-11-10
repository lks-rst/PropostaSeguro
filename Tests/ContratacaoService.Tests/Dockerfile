FROM mcr.microsoft.com/dotnet/sdk:8.0 AS testrunner
WORKDIR /src

COPY ContratacaoService/*.csproj ./ContratacaoService/
COPY Tests/ContratacaoService.Tests/*.csproj ./Tests/ContratacaoService.Tests/
RUN dotnet restore ./Tests/ContratacaoService.Tests/ContratacaoService.Tests.csproj

COPY . .
WORKDIR /src/Tests/ContratacaoService.Tests
ENTRYPOINT ["dotnet", "test", "--logger:trx"]
