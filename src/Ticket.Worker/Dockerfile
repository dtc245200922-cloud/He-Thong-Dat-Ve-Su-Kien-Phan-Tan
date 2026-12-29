
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY src/Ticket.Shared/Ticket.Shared.csproj src/Ticket.Shared/
COPY src/Ticket.Worker/Ticket.Worker.csproj src/Ticket.Worker/

RUN dotnet restore src/Ticket.Worker/Ticket.Worker.csproj

COPY src/ src/

RUN dotnet publish src/Ticket.Worker/Ticket.Worker.csproj \
    -c Release -o /out --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0

RUN apt-get update && \
    apt-get install -y --no-install-recommends libgssapi-krb5-2 && \
    rm -rf /var/lib/apt/lists/*

WORKDIR /app

COPY --from=build /out .

ENTRYPOINT ["dotnet", "Ticket.Worker.dll"]
