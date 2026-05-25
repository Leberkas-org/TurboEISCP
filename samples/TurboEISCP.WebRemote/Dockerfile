FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/TurboEISCP.Generator/TurboEISCP.Generator.csproj src/TurboEISCP.Generator/
COPY src/TurboEISCP/TurboEISCP.csproj src/TurboEISCP/
COPY samples/TurboEISCP.WebRemote/TurboEISCP.WebRemote.csproj samples/TurboEISCP.WebRemote/
RUN dotnet restore samples/TurboEISCP.WebRemote/TurboEISCP.WebRemote.csproj

COPY src/ src/
COPY samples/TurboEISCP.WebRemote/ samples/TurboEISCP.WebRemote/
RUN dotnet publish samples/TurboEISCP.WebRemote/TurboEISCP.WebRemote.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://0.0.0.0:5289
EXPOSE 5289
ENTRYPOINT ["dotnet", "TurboEISCP.WebRemote.dll"]
