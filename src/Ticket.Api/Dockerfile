
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY src/Ticket.Shared/Ticket.Shared.csproj src/Ticket.Shared/
COPY src/Ticket.Api/Ticket.Api.csproj src/Ticket.Api/

RUN dotnet restore src/Ticket.Api/Ticket.Api.csproj

COPY src/ src/

RUN dotnet publish src/Ticket.Api/Ticket.Api.csproj \
    -c Release -o /out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0

RUN apt-get update && \
    apt-get install -y --no-install-recommends libgssapi-krb5-2 && \
    rm -rf /var/lib/apt/lists/*

WORKDIR /app

COPY --from=build /out .

ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "Ticket.Api.dll"]
