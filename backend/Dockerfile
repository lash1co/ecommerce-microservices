FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

ARG PROJECT
WORKDIR /src

COPY global.json NuGet.config ./
COPY backend ./backend

RUN dotnet restore "$PROJECT"
RUN dotnet publish "$PROJECT" --configuration Release --output /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

RUN apt-get update \
    && apt-get install --yes --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_EnableDiagnostics=0

EXPOSE 8080
ENTRYPOINT ["dotnet"]
