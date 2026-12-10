param([string]$NodeExe = '', [string]$NpmCmd = '')
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$bundle=Join-Path $root 'dist/VisioMermaid-v1.0.0-win-x64'
$plugin=Join-Path $bundle 'outputs/plugin'
if(-not $NodeExe){$NodeExe=(Get-Command node.exe -ErrorAction Stop).Source}
if(-not $NpmCmd){$NpmCmd=(Get-Command npm.cmd -ErrorAction Stop).Source}
$compiler=Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
if(-not(Test-Path -LiteralPath $compiler)){throw '.NET Framework 4.x x64 compiler is required.'}
New-Item -ItemType Directory -Force -Path "$plugin/assets","$plugin/runtime","$bundle/scripts","$bundle/work/tmp" | Out-Null
$env:TEMP=Join-Path $bundle 'work/tmp';$env:TMP=$env:TEMP
$env:npm_config_cache=Join-Path $bundle 'work/npm-cache'
Copy-Item -LiteralPath $NodeExe -Destination "$plugin/runtime/node.exe" -Force
Copy-Item -Path "$root/assets/*" -Destination "$plugin/assets" -Force
Copy-Item -LiteralPath "$root/src/render.cjs" -Destination $plugin -Force
Copy-Item -LiteralPath "$root/runtime-package.json" -Destination "$plugin/runtime/package.json" -Force
Push-Location "$plugin/runtime"
try { & $NpmCmd install --omit=dev --ignore-scripts --no-audit --no-fund; if($LASTEXITCODE){throw 'npm install failed'} } finally {Pop-Location}
$target=Join-Path $plugin 'LocalMermaid.dll'
$source=Join-Path $root 'src/MermaidAddin.cs'
& $compiler /nologo /target:library /platform:x64 /optimize+ "/out:$target" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Web.Extensions.dll /reference:Microsoft.CSharp.dll $source
if($LASTEXITCODE){throw 'C# compilation failed'}
Copy-Item -LiteralPath "$root/scripts/Install.ps1","$root/scripts/Uninstall.ps1" -Destination "$bundle/scripts" -Force
Copy-Item -LiteralPath "$root/README.md","$root/LICENSE","$root/THIRD-PARTY-NOTICES.md" -Destination $bundle -Force
Copy-Item -LiteralPath "$root/examples" -Destination $bundle -Recurse -Force
Write-Output "Built: $bundle"
Write-Output 'Before redistributing node.exe, include the LICENSE from the matching official Node.js distribution.'
