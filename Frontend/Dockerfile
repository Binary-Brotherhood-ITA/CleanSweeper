FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Core/Core.csproj Core/
COPY Frontend/Frontend.csproj Frontend/
RUN dotnet restore Frontend/Frontend.csproj

COPY Core/ Core/
COPY Frontend/ Frontend/
RUN dotnet publish Frontend/Frontend.csproj -c Release --no-restore -o /app/publish

FROM nginx:stable-alpine
RUN apk add --no-cache ca-certificates

ENV PORT=10000
EXPOSE 10000

COPY Frontend/nginx.conf.template /etc/nginx/templates/default.conf.template
COPY --from=build /app/publish/wwwroot/ /usr/share/nginx/html/
