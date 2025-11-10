FROM mcr.microsoft.com/dotnet/sdk:8.0 AS testrunner
WORKDIR /src

COPY PropostaService/*.csproj ./PropostaService/
COPY Tests/PropostaService.Tests/*.csproj ./Tests/PropostaService.Tests/
RUN dotnet restore ./Tests/PropostaService.Tests/PropostaService.Tests.csproj

COPY . .
WORKDIR /src/Tests/PropostaService.Tests
ENTRYPOINT ["dotnet", "test", "--logger:trx"]
