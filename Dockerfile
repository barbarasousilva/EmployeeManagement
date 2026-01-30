FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

COPY EmployeeManagement.sln .
COPY EmployeeManagement.API/EmployeeManagement.API.csproj ./EmployeeManagement.API/
COPY EmployeeManagement.Application/EmployeeManagement.Application.csproj ./EmployeeManagement.Application/
COPY EmployeeManagement.Domain/EmployeeManagement.Domain.csproj ./EmployeeManagement.Domain/
COPY EmployeeManagement.Infrastructure/EmployeeManagement.Infrastructure.csproj ./EmployeeManagement.Infrastructure/

RUN dotnet restore "EmployeeManagement.API/EmployeeManagement.API.csproj"

COPY EmployeeManagement.API/ ./EmployeeManagement.API/
COPY EmployeeManagement.Application/ ./EmployeeManagement.Application/
COPY EmployeeManagement.Domain/ ./EmployeeManagement.Domain/
COPY EmployeeManagement.Infrastructure/ ./EmployeeManagement.Infrastructure/

RUN dotnet publish EmployeeManagement.API/EmployeeManagement.API.csproj -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /out .

EXPOSE 80

ENTRYPOINT ["dotnet", "EmployeeManagement.API.dll"]