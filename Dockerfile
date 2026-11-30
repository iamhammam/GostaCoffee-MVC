FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["GostaCoffee.Web.csproj", "./"]
RUN dotnet restore "GostaCoffee.Web.csproj"
COPY . .
RUN dotnet publish "GostaCoffee.Web.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "GostaCoffee.Web.dll"]