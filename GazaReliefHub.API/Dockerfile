# المرحلة 1 - البناء
using Hangfire.Server;
using System.Text;

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# نسخ ملفات المشروع
COPY ["GazaReliefHub.API/GazaReliefHub.API.csproj", "GazaReliefHub.API/"]
COPY ["GazaReliefHub.Application/GazaReliefHub.Application.csproj", "GazaReliefHub.Application/"]
COPY ["GazaReliefHub.Domain/GazaReliefHub.Domain.csproj", "GazaReliefHub.Domain/"]
COPY ["GazaReliefHub.Infrastructure/GazaReliefHub.Infrastructure.csproj", "GazaReliefHub.Infrastructure/"]

# استعادة المكتبات
RUN dotnet restore "GazaReliefHub.API/GazaReliefHub.API.csproj"

# نسخ كل الكود
COPY . .

# بناء المشروع
WORKDIR "/src/GazaReliefHub.API"
RUN dotnet build "GazaReliefHub.API.csproj" -c Release -o /app/build

# المرحلة 2 - النشر
FROM build AS publish
RUN dotnet publish "GazaReliefHub.API.csproj" -c Release -o /app/publish

# المرحلة 3 - الصورة النهائية
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# إنشاء مجلد الـ Logs
RUN mkdir -p /app/Logs
RUN mkdir -p /app/wwwroot/uploads/profiles
RUN mkdir -p /app/wwwroot/uploads/cvs

COPY --from=publish /app/publish .

# المنفذ
EXPOSE 8080
EXPOSE 8081

ENTRYPOINT ["dotnet", "GazaReliefHub.API.dll"]# المرحلة 1 - البناء
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# نسخ ملفات المشروع
COPY ["GazaReliefHub.API/GazaReliefHub.API.csproj", "GazaReliefHub.API/"]
COPY ["GazaReliefHub.Application/GazaReliefHub.Application.csproj", "GazaReliefHub.Application/"]
COPY ["GazaReliefHub.Domain/GazaReliefHub.Domain.csproj", "GazaReliefHub.Domain/"]
COPY ["GazaReliefHub.Infrastructure/GazaReliefHub.Infrastructure.csproj", "GazaReliefHub.Infrastructure/"]

# استعادة المكتبات
RUN dotnet restore "GazaReliefHub.API/GazaReliefHub.API.csproj"

# نسخ كل الكود
COPY . .

# بناء المشروع
WORKDIR "/src/GazaReliefHub.API"
RUN dotnet build "GazaReliefHub.API.csproj" -c Release -o /app/build

# المرحلة 2 - النشر
FROM build AS publish
RUN dotnet publish "GazaReliefHub.API.csproj" -c Release -o /app/publish

# المرحلة 3 - الصورة النهائية
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# إنشاء مجلد الـ Logs
RUN mkdir -p /app/Logs
RUN mkdir -p /app/wwwroot/uploads/profiles
RUN mkdir -p /app/wwwroot/uploads/cvs

COPY --from=publish /app/publish .

# المنفذ
EXPOSE 8080
EXPOSE 8081

ENTRYPOINT ["dotnet", "GazaReliefHub.API.dll"]