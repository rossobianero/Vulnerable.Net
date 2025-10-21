FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app
COPY . .
RUN dotnet publish -c Release -o /app/publish
CMD ["dotnet","/app/publish/Vulnerable.Net.dll"]
