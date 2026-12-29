FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/Ticket.Client/Ticket.Client.csproj src/Ticket.Client/
RUN dotnet restore src/Ticket.Client/Ticket.Client.csproj
COPY src/Ticket.Client/ src/Ticket.Client/
RUN dotnet publish src/Ticket.Client/Ticket.Client.csproj -c Release -o /out --no-restore
FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "Ticket.Client.dll"]
