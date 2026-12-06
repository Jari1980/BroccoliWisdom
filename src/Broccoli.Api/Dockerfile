# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/Broccoli.Api/Broccoli.Api.csproj", "src/Broccoli.Api/"]
RUN dotnet restore "src/Broccoli.Api/Broccoli.Api.csproj"

COPY . .
WORKDIR /src/src/Broccoli.Api

RUN dotnet publish "Broccoli.Api.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Broccoli.Api.dll"]