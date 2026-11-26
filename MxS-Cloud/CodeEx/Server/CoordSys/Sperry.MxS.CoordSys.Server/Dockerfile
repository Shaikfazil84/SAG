# ltsc2022 so this builds on MS-hosted windows-latest agents and runs on the AKS win22 node pool.
FROM mcr.microsoft.com/dotnet/framework/sdk:4.8-windowsservercore-ltsc2022 AS build

USER ContainerAdministrator


WORKDIR /app
ARG BUILDNUM
COPY . .
RUN nuget.exe restore .\Server\CoordSys\Sperry.MxS.CoordSys.Server.sln -Verbosity normal

# Run via SHELL rather than `powershell -Command`: the default cmd shell consumes the pipe
# below itself, so Set-Content never reaches PowerShell.
SHELL ["powershell", "-NoProfile", "-Command", "$ErrorActionPreference='Stop';"]
RUN Get-ChildItem -Path . -Filter AssemblyInfo.cs -Recurse | ForEach-Object { (Get-Content $_.FullName) -replace '1.0.0.0', $env:BUILDNUM | Set-Content $_.FullName }
SHELL ["cmd", "/S", "/C"]

# copy everything else and build app
COPY ["Server/CoordSys/Sperry.MxS.CoordSys.Server/Sperry.MxS.CoordSys.Server.csproj", "Sperry.MxS.CoordSys.Server/"]
COPY ["Server/CoordSys/Sperry.MxS.CoordSys.Common/Sperry.MxS.CoordSys.Common.csproj", "Sperry.MxS.CoordSys.Common/"]
COPY ["Server/CoordSys/Sperry.MxS.CoordSys.Service/Sperry.MxS.CoordSys.Service.csproj", "Sperry.MxS.CoordSys.Service/"]
COPY ["Server/CoordSys/Sperry.MxS.CoordSys.ThirdPartyWrapper/Sperry.MxS.CoordSys.ThirdPartyWrapper.csproj", "Sperry.MxS.CoordSys.ThirdPartyWrapper/"]
COPY ["Server/CoordSys/CoordSys/CoordSys.vbproj", "CoordSys/"]

#RUN dotnet restore "Sperry.MxS.CoordSys.Server/Sperry.MxS.CoordSys.Server.csproj"

WORKDIR /app/Server/CoordSys/Sperry.MxS.CoordSys.Server
# RUN msbuild /p:Configuration=Release
#RUN dotnet build "Sperry.MxS.CoordSys.Server.csproj" -c Release -a x86 -o /app/build
RUN MSBuild.exe .\Sperry.MxS.CoordSys.Server.csproj /t:build /p:Configuration=Release /p:OutputPath=/app/build /p:Platform=x86
FROM build AS publish
RUN MSBuild.exe .\Sperry.MxS.CoordSys.Server.csproj /t:publish /p:Configuration=Release /p:OutputPath=/app/publish /p:Platform=x86
#RUN dotnet publish "Sperry.MxS.CoordSys.Server.csproj" -c Release -a x86 -o /app/publish

FROM mcr.microsoft.com/dotnet/framework/runtime:4.8-windowsservercore-ltsc2022 AS runtime
WORKDIR /app

ADD ./Server/CoordSys/vc_redist.x86.exe /vc_redist.x86.exe
RUN C:\vc_redist.x86.exe /quiet /install

COPY ./Server/CoordSys/msvbvm60.dll C:/Windows/SysWOW64/msvbvm60.dll
COPY ./Server/CoordSys/BFieldWrapper.dll C:/Windows/SysWOW64/BFieldWrapper.dll
COPY ./Server/CoordSys/DQ3MagCalcs.dll C:/Windows/SysWOW64/DQ3MagCalcs.dll
COPY ./Server/CoordSys/MagCalc.dll C:/Windows/SysWOW64/MagCalc.dll
COPY ./Server/CoordSys/Interop.BFieldWrapper.dll C:/Windows/SysWOW64/Interop.BFieldWrapper.dll
COPY ./Server/CoordSys/Interop.DQ3MAGCALCS.dll C:/Windows/SysWOW64/Interop.DQ3MAGCALCS.dll
COPY ./Server/CoordSys/Interop.MagCalc.dll C:/Windows/SysWOW64/Interop.MagCalc.dll
COPY ./Server/CoordSys/BFieldStep1.reg C:/BFieldStep1.reg
COPY ./Server/CoordSys/Key.reg C:/Key.reg
COPY ./Server/CoordSys/E5850F67-EDCD-4D9E-806D-105772BF46D1.reg C:/E5850F67-EDCD-4D9E-806D-105772BF46D1.reg
COPY ./Server/CoordSys/C37C8484-C0DF-4E2A-BB9D-B9624A288EA1.reg C:/C37C8484-C0DF-4E2A-BB9D-B9624A288EA1.reg

RUN reg import C:/BFieldStep1.reg
RUN reg import C:/Key.reg
RUN reg import C:/E5850F67-EDCD-4D9E-806D-105772BF46D1.reg
RUN reg import C:/C37C8484-C0DF-4E2A-BB9D-B9624A288EA1.reg


RUN regsvr32 /s C:/Windows/SysWOW64/msvbvm60.dll
RUN regsvr32 /s C:/Windows/SysWOW64/BFieldWrapper.dll
RUN regsvr32 /s C:/Windows/SysWOW64/DQ3MagCalcs.dll
RUN regsvr32 /s C:/Windows/SysWOW64/MagCalc.dll

# `regsvr32 /s` exits 0 even when self-registration fails, so prove the COM server actually
# activates. BFieldWrapper is VB6-compiled, so instantiating it also proves msvbvm60 loaded.
# Must be the 32-bit PowerShell: these servers are registered under SysWOW64/WOW6432Node.
RUN C:\Windows\SysWOW64\WindowsPowerShell\v1.0\powershell.exe -NoProfile -Command "$ErrorActionPreference='Stop'; [void](New-Object -ComObject BFieldWrapper.clsMagDec); Write-Host 'COM activation OK: BFieldWrapper.clsMagDec'"

COPY --from=publish /app/publish .
ENTRYPOINT ["Sperry.MxS.CoordSys.Server.exe"]
