#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["Src/Contoso.Clients.WebApi/Contoso.Clients.WebApi.csproj", "Src/Contoso.Clients.WebApi/"]
COPY ["Src/Contoso.Clients.Application/Contoso.Clients.Application.csproj", "Src/Contoso.Clients.Application/"]
COPY ["Src/Contoso.Clients.Persistence/Contoso.Clients.Persistence.csproj", "Src/Contoso.Clients.Persistence/"]
COPY ["Src/Contoso.Clients.Domain/Contoso.Clients.Domain.csproj", "Src/Contoso.Clients.Domain/"]
COPY ["Src/Contoso.Clients.Infrastructure/Contoso.Clients.Infrastructure.csproj", "Src/Contoso.Clients.Infrastructure/"]
RUN dotnet restore "Src/Contoso.Clients.WebApi/Contoso.Clients.WebApi.csproj"
COPY . .
WORKDIR "/src/Src/Contoso.Clients.WebApi"
RUN dotnet build "Contoso.Clients.WebApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Contoso.Clients.WebApi.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Contoso.Clients.WebApi.dll"]
