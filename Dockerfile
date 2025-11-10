FROM mcr.microsoft.com/dotnet/sdk:8.0 AS test
WORKDIR /app

COPY *.sln ./
COPY PropostaService/ ./PropostaService/
COPY ContratacaoService/ ./ContratacaoService/
COPY Tests/ ./Tests/

RUN dotnet restore

WORKDIR /app
RUN dotnet test --logger "trx;LogFileName=test_results.trx"
