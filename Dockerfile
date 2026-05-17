FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["SchoolLibrary.Web.csproj", "./"]
RUN dotnet restore "SchoolLibrary.Web.csproj"
COPY . ./
RUN dotnet build "SchoolLibrary.Web.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SchoolLibrary.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SchoolLibrary.Web.dll"]