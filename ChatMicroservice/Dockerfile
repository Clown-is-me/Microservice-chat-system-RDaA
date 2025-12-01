# Базовый образ для запуска приложения
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Образ SDK для сборки приложения
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ChatMicroservice.csproj", "./"]
RUN dotnet restore "ChatMicroservice.csproj"
COPY . .
WORKDIR "/src"
RUN dotnet publish "ChatMicroservice.csproj" -c Release -o /app/publish

# Копируем собранное приложение в финальный образ
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ChatMicroservice.dll"]
