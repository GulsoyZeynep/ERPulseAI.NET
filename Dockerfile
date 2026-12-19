FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["ERPulseAI.WebApi.csproj", "./"]
RUN dotnet restore "./ERPulseAI.WebApi.csproj"

COPY . .
RUN dotnet publish "./ERPulseAI.WebApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ERPulseAI.WebApi.dll"]