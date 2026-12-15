# ===== 第一階段：編譯 =====
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# 先只複製 csproj 並還原套件，程式碼改動時這一層可以重複使用快取
COPY src/SplitBill.Shared/SplitBill.Shared.csproj src/SplitBill.Shared/
COPY src/SplitBill.Api/SplitBill.Api.csproj src/SplitBill.Api/
RUN dotnet restore src/SplitBill.Api/SplitBill.Api.csproj

# 再複製程式碼並發佈
COPY src/SplitBill.Shared/ src/SplitBill.Shared/
COPY src/SplitBill.Api/ src/SplitBill.Api/
RUN dotnet publish src/SplitBill.Api/SplitBill.Api.csproj -c Release -o /app/publish --no-restore

# ===== 第二階段：執行 =====
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "SplitBill.Api.dll"]