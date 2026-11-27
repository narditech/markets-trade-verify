FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY Directory.Build.props global.json MarketsTradeVerify.sln ./
COPY src/NardiTech.TradeVerify.Domain/ src/NardiTech.TradeVerify.Domain/
COPY src/NardiTech.TradeVerify.Application/ src/NardiTech.TradeVerify.Application/
COPY src/NardiTech.TradeVerify.Infrastructure/ src/NardiTech.TradeVerify.Infrastructure/
COPY src/NardiTech.TradeVerify.Api/ src/NardiTech.TradeVerify.Api/
RUN dotnet restore src/NardiTech.TradeVerify.Api/NardiTech.TradeVerify.Api.csproj
RUN dotnet publish src/NardiTech.TradeVerify.Api/NardiTech.TradeVerify.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "NardiTech.TradeVerify.Api.dll"]
