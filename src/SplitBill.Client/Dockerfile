# ===== 第一階段：編譯 =====
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/SplitBill.Shared/SplitBill.Shared.csproj src/SplitBill.Shared/
COPY src/SplitBill.Client/SplitBill.Client.csproj src/SplitBill.Client/
RUN dotnet restore src/SplitBill.Client/SplitBill.Client.csproj

COPY src/SplitBill.Shared/ src/SplitBill.Shared/
COPY src/SplitBill.Client/ src/SplitBill.Client/
RUN dotnet publish src/SplitBill.Client/SplitBill.Client.csproj -c Release -o /app/publish --no-restore

# ===== 第二階段：用 nginx 提供靜態網頁 =====
FROM nginx:alpine
COPY src/SplitBill.Client/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html
EXPOSE 80