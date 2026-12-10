$ErrorActionPreference='Stop'
$addon='HKCU:/Software/Microsoft/Visio/Addins/LocalMermaid.VisioAddin'
$class='HKCU:/Software/Classes/CLSID/{62B3C4DB-8582-4213-A43B-EC557F34B3DF}'
$prog='HKCU:/Software/Classes/LocalMermaid.VisioAddin'
foreach($key in @($addon,$class,$prog)) { if(Test-Path -LiteralPath $key){Remove-Item -LiteralPath $key -Recurse -Force} }
Write-Output '已移除 Mermaid 插件注册。下次启动 Visio 生效；图纸和源代码不受影响。'
