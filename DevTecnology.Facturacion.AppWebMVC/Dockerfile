#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["DevTecnology.Facturacion.AppWebMVC/DevTecnology.Facturacion.AppWebMVC.csproj", "DevTecnology.Facturacion.AppWebMVC/"]
COPY ["DevTecnology.Facturacion.BL.DTOs/DevTecnology.Facturacion.BL.DTOs.csproj", "DevTecnology.Facturacion.BL.DTOs/"]
COPY ["DevTecnology.Facturacion.EN/DevTecnology.Facturacion.EN.csproj", "DevTecnology.Facturacion.EN/"]
COPY ["DevTecnology.Facturacion.BL.Interfaces/DevTecnology.Facturacion.BL.Interfaces.csproj", "DevTecnology.Facturacion.BL.Interfaces/"]
COPY ["DevTecnology.Facturacion.IoC/DevTecnology.Facturacion.IoC.csproj", "DevTecnology.Facturacion.IoC/"]
COPY ["DevTecnology.Facturacion.DAL/DevTecnology.Facturacion.DAL.csproj", "DevTecnology.Facturacion.DAL/"]
COPY ["DevTecnology.Facturacion.FESV/DevTecnology.Facturacion.FESV.csproj", "DevTecnology.Facturacion.FESV/"]
RUN dotnet restore "./DevTecnology.Facturacion.AppWebMVC/DevTecnology.Facturacion.AppWebMVC.csproj"
COPY . .
WORKDIR "/src/DevTecnology.Facturacion.AppWebMVC"
RUN dotnet build "./DevTecnology.Facturacion.AppWebMVC.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./DevTecnology.Facturacion.AppWebMVC.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DevTecnology.Facturacion.AppWebMVC.dll"]