FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY . .
RUN dotnet restore RutFitnessClub.csproj
RUN dotnet publish RutFitnessClub.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5209

EXPOSE 5209

ENTRYPOINT ["dotnet", "RutFitnessClub.dll"]