FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["CVOptimizerAI/CVOptimizerAI.csproj", "CVOptimizerAI/"]
COPY ["src/CVOptimizerAI.Application/CVOptimizerAI.Application.csproj", "src/CVOptimizerAI.Application/"]
COPY ["src/CVOptimizerAI.Domain/CVOptimizerAI.Domain.csproj", "src/CVOptimizerAI.Domain/"]
COPY ["src/CVOptimizerAI.Infrastructure/CVOptimizerAI.Infrastructure.csproj", "src/CVOptimizerAI.Infrastructure/"]

RUN dotnet restore "CVOptimizerAI/CVOptimizerAI.csproj"

COPY CVOptimizerAI/ CVOptimizerAI/
COPY src/ src/

RUN dotnet publish "CVOptimizerAI/CVOptimizerAI.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CVOptimizerAI.dll"]
