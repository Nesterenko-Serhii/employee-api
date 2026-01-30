FROM mcr.microsoft.com/dotnet/framework/sdk:4.8 AS build
WORKDIR C:\src
COPY . .
RUN nuget restore InterviewConsole.sln
RUN msbuild EmployeeService\EmployeeService.csproj /p:Configuration=Release /p:DeployOnBuild=true /p:PublishProfile=Folder

FROM mcr.microsoft.com/dotnet/framework/aspnet:4.8
WORKDIR C:\inetpub\wwwroot
COPY --from=build C:\src\EmployeeService\bin\Release\Publish .
