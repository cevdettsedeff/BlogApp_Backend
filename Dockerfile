# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY BlogApp.sln ./
COPY Blog.Api/Blog.Api.csproj Blog.Api/
COPY Blog.Application/Blog.Application.csproj Blog.Application/
COPY Blog.Domain/Blog.Domain.csproj Blog.Domain/
COPY Blog.Infrastructure/Blog.Infrastructure.csproj Blog.Infrastructure/
RUN dotnet restore Blog.Api/Blog.Api.csproj

COPY . .
RUN dotnet publish Blog.Api/Blog.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish ./
EXPOSE 8080

ENTRYPOINT ["dotnet", "Blog.Api.dll"]
