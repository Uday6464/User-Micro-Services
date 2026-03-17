# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["User-Micro-Services_Api/User-Micro-Services_Api.csproj", "User-Micro-Services_Api/"]
COPY ["User-Micro-Services_Application/User-Micro-Services_Application.csproj", "User-Micro-Services_Application/"]
COPY ["User-Micro-Services_Domain/User-Micro-Services_Domain.csproj", "User-Micro-Services_Domain/"]
COPY ["User-Micro-Services_Infrastracture/User-Micro-Services_Infrastracture.csproj", "User-Micro-Services_Infrastracture/"]
RUN dotnet restore "./User-Micro-Services_Api/User-Micro-Services_Api.csproj"
COPY . .
WORKDIR "/src/User-Micro-Services_Api"
RUN dotnet build "./User-Micro-Services_Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./User-Micro-Services_Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "User-Micro-Services_Api.dll"]