FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Core/KakuCms.Application/KakuCms.Application.csproj", "src/Core/KakuCms.Application/"]
COPY ["src/Core/KakuCms.Domain/KakuCms.Domain.csproj", "src/Core/KakuCms.Domain/"]
COPY ["src/Infrastructure/KakuCms.Infrastructure/KakuCms.Infrastructure.csproj", "src/Infrastructure/KakuCms.Infrastructure/"]
COPY ["src/Infrastructure/KakuCms.Persistence/KakuCms.Persistence.csproj", "src/Infrastructure/KakuCms.Persistence/"]
COPY ["src/Presentation/KakuCms.WebApi/KakuCms.WebApi.csproj", "src/Presentation/KakuCms.WebApi/"]
RUN dotnet restore "src/Presentation/KakuCms.WebApi/KakuCms.WebApi.csproj"
COPY . .
WORKDIR "/src/src/Presentation/KakuCms.WebApi"
RUN dotnet build "KakuCms.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "KakuCms.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
RUN mkdir -p wwwroot/uploads && \
    mkdir -p logs && \
    chmod -R 755 wwwroot && \
    chmod -R 755 logs
ENTRYPOINT ["dotnet", "KakuCms.WebApi.dll"]

