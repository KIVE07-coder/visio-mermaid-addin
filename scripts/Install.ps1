$ErrorActionPreference='Stop'
$bundle=Split-Path $PSScriptRoot
$root=Join-Path $bundle 'outputs/plugin'
if(Get-Process VISIO -ErrorAction SilentlyContinue){throw '请先保存文档并关闭所有 Visio 窗口，然后重新安装。'}
New-Item -ItemType Directory -Force -Path (Join-Path $bundle 'work/tmp') | Out-Null
if(-not(Test-Path -LiteralPath (Join-Path $root 'LocalMermaid.dll'))){throw '未找到运行包，请先构建，或下载完整的 Release ZIP。'}
$dll=Join-Path $root 'LocalMermaid.dll'
$asm=[Reflection.AssemblyName]::GetAssemblyName($dll).FullName
$clsid='{62B3C4DB-8582-4213-A43B-EC557F34B3DF}'
$prog='LocalMermaid.VisioAddin'
$cls="HKCU:/Software/Classes/CLSID/$clsid"
New-Item -Force -Path "$cls/InprocServer32","HKCU:/Software/Classes/$prog/CLSID","$cls/ProgId" | Out-Null
Set-Item "$cls/InprocServer32" -Value 'mscoree.dll'
New-ItemProperty "$cls/InprocServer32" -Name ThreadingModel -Value Both -Force | Out-Null
New-ItemProperty "$cls/InprocServer32" -Name Class -Value MermaidAddin -Force | Out-Null
New-ItemProperty "$cls/InprocServer32" -Name Assembly -Value $asm -Force | Out-Null
New-ItemProperty "$cls/InprocServer32" -Name RuntimeVersion -Value 'v4.0.30319' -Force | Out-Null
New-ItemProperty "$cls/InprocServer32" -Name CodeBase -Value ([Uri]::UnescapeDataString(([Uri]$dll).AbsoluteUri)) -Force | Out-Null
New-Item -Force -Path "$cls/Implemented Categories/{62C8FE65-4EBB-45E7-B440-6E39B2CDBF29}" | Out-Null
Set-Item "HKCU:/Software/Classes/$prog/CLSID" -Value $clsid
Set-Item "$cls/ProgId" -Value $prog
$key="HKCU:/Software/Microsoft/Visio/Addins/$prog"
New-Item -Force $key | Out-Null
New-ItemProperty $key -Name FriendlyName -Value 'Mermaid 本地生图（免费）' -Force | Out-Null
New-ItemProperty $key -Name Description -Value '本地 Mermaid 流程图生成可编辑 Visio 形状' -Force | Out-Null
New-ItemProperty $key -Name LoadBehavior -PropertyType DWord -Value 3 -Force | Out-Null
Write-Output 'Registered for current user.'
