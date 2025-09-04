# Base runtime
FROM mcr.microsoft.com/dotnet/sdk:9.0 
WORKDIR /app
COPY ["DockerApp/DockerApp.csproj", "DockerApp/"]
RUN dotnet restore "./DockerApp/DockerApp.csproj"
COPY . .
WORKDIR "/app/DockerApp"
ENTRYPOINT ["dotnet", "watch", "run", "--urls=http://+:8080"]
