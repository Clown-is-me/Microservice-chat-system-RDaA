# Базовый образ для запуска приложения
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Образ SDK для сборки приложения
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["MessageMicroservice.csproj", "./"]
RUN dotnet restore "MessageMicroservice.csproj"
COPY . .
WORKDIR "/src"
RUN dotnet publish "MessageMicroservice.csproj" -c Release -o /app/publish

# Копируем собранное приложение в финальный образ
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MessageMicroservice.dll"]
