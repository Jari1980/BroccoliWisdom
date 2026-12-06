# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/Broccoli.Functions/Broccoli.Functions.csproj", "src/Broccoli.Functions/"]
RUN dotnet restore "src/Broccoli.Functions/Broccoli.Functions.csproj"

COPY . .
WORKDIR /src/src/Broccoli.Functions

RUN dotnet publish "Broccoli.Functions.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/azure-functions/dotnet-isolated:4-dotnet-isolated10.0
WORKDIR /home/site/wwwroot

COPY --from=build /app/publish .

ENV AzureWebJobsScriptRoot=/home/site/wwwroot \
    AzureFunctionsJobHost__Logging__Console__IsEnabled=true

EXPOSE 80