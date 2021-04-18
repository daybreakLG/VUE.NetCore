#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

# FROM mcr.microsoft.com/dotnet/core/aspnet:3.1-buster-slim AS base
FROM dotnetcore-with-libgdiplus:v3.1
ENV TZ Asia/Shanghai
WORKDIR /app

COPY . /app
# EXPOSE 80
EXPOSE 7771
#
#FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
#WORKDIR /src
#COPY ["VOL.WebApi/VOL.WebApi.csproj", "VOL.WebApi/"]
#COPY ["VOL.System/VOL.System.csproj", "VOL.System/"]
#COPY ["VOL.Core/VOL.Core.csproj", "VOL.Core/"]
#COPY ["VOL.Entity/VOL.Entity.csproj", "VOL.Entity/"]
#COPY ["VOL.School/VOL.School.csproj", "VOL.School/"]
#COPY ["VOL.Order/VOL.Order.csproj", "VOL.Order/"]
#COPY ["VOL.AppManager/VOL.AppManager.csproj", "VOL.AppManager/"]
#COPY ["VOL.Builder/VOL.Builder.csproj", "VOL.Builder/"]
#RUN dotnet restore "VOL.WebApi/VOL.WebApi.csproj"
# COPY . .
#WORKDIR "/src/VOL.WebApi"
#RUN dotnet build "VOL.WebApi.csproj" -c Release -o /app/build
#
#FROM build AS publish
#RUN dotnet publish "VOL.WebApi.csproj" -c Release -o /app/publish
#
#FROM base AS final
#WORKDIR /app
#COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "VOL.WebApi.dll"]

# docker run -it --rm -p 9991:9991  netcore_vol:latest
# docker build -t netcore_vol .
# docker build -t ccr.ccs.tencentyun.com/volcore/vol:v1 .
# docker run -i -p 8080:80 ccr.ccs.tencentyun.com/volcore/vol:v1        //-i 运行一个镜像退出时创建的容器还在运行 使用：docker stop 容器ID 停止容器 docker rm 容器ID 删除容器
# docker run -it --rm -p 8080:80 ccr.ccs.tencentyun.com/volcore/vol:v1  //-it --rm运行一个镜像当退出时自动删除运行时创建的容器
# docker run -t --rm -p 8080:80 ccr.ccs.tencentyun.com/volcore/vol:v1  //退出时不删除容器，但使用：docker stop 容器ID 停止容器后，容器自动删除

# docker build -t netcore .
# docker run -i -p 8080:80 netcore        //-i 运行一个镜像退出时创建的容器还在运行 使用：docker stop 容器ID 停止容器 docker rm 容器ID 删除容器
# docker run -it --rm -p 8080:80 netcore  //-it --rm运行一个镜像当退出时自动删除运行时创建的容器
# docker run -t --rm -p 8080:80 netcore  //退出时不删除容器，但使用：docker stop 容器ID 停止容器后，容器自动删除


#docker run -it  --name=netcorevol  -p  9991:9991 -v /home/docker/netcore/publish:/app/  netcore_vol:latest

# 有效使用
# docker build -t netcore_vol .
# docker run -i -p 9991:9991 netcore




#  bible_vol 项目有效使用
# docker build -t bible_vol .

# docker run -it  --name=bible_vol  -p  7771:7771 -v /home/docker/netcore/bible/publish:/app/  bible_vol:latest

