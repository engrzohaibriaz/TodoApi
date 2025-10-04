# Use the official .NET SDK image for build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

#COPY .. (First dot means Source machine(host) current directory, Second dot means destination machine(container) current directory)
COPY . .
RUN dotnet restore
RUN dotnet publish -c Release -o /app

# Use the runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "TodoApi.dll"]
EXPOSE 8080
