FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Campus_Market/Campus_Market.csproj", "Campus_Market/"]
RUN dotnet restore "Campus_Market/Campus_Market.csproj"
COPY . .
WORKDIR /src/Campus_Market
RUN dotnet publish "Campus_Market.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
RUN mkdir -p /app/wwwroot/images/anunturi && chown -R $APP_UID:$APP_UID /app
USER $APP_UID
ENTRYPOINT ["dotnet", "Campus_Market.dll"]
