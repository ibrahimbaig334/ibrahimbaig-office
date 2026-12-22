param([switch]$Test,[switch]$GenerateTemplates,[switch]$Installer)
$ErrorActionPreference="Stop"
Set-Location -LiteralPath $PSScriptRoot
New-Item -Path .build,Suite -ItemType Directory -Force | Out-Null
$engineUrl='https://github.com/ONLYOFFICE/DesktopEditors/releases/download/v10.0.0/DesktopEditors_x64.zip'
$engineHash='54979d04f1cdca56deb0c62e0356355a45f392cdb54f04f6b7e436b1f44c3605'
function Get-VerifiedDownload([string]$Url,[string]$Destination,[string]$Hash){
    if((Test-Path -LiteralPath $Destination) -and (Get-FileHash -LiteralPath $Destination).Hash -eq $Hash){return}
    $partial="$Destination.partial"
    curl.exe -fsSL --retry 3 $Url -o $partial
    if($LASTEXITCODE -ne 0){throw "Cannot download $Url"}
    if((Get-FileHash -LiteralPath $partial).Hash -ne $Hash){throw "Unexpected SHA-256 for $Url"}
    Move-Item -LiteralPath $partial -Destination $Destination -Force
}
if (-not (Test-Path 'Suite\Engine\DesktopEditors.exe')){
    Get-VerifiedDownload $engineUrl '.build\editors.zip' $engineHash
    New-Item -Path Suite\Engine -ItemType Directory -Force | Out-Null
    tar.exe -xf .build\editors.zip -C Suite\Engine
    if($LASTEXITCODE){throw 'Extraction failed.'}
}
$fontDirectory='Suite\Engine\fonts\Nastaliq'
New-Item -Path $fontDirectory -ItemType Directory -Force | Out-Null
Copy-Item -Path 'src\fonts\*' -Destination $fontDirectory -Force
if($GenerateTemplates -or -not (Test-Path 'Suite\Templates\Monthly budget.xlsx')){
    npm.cmd ci --no-audit --no-fund --ignore-scripts
    if($LASTEXITCODE){throw 'Cannot install build dependencies.'}
    node src\templates.cjs
    if($LASTEXITCODE){throw 'Template generation failed.'}
}
$net="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
$refs=@('System.dll','System.Core.dll','System.Xml.dll','System.Xml.Linq.dll','System.IO.Compression.dll','System.IO.Compression.FileSystem.dll','System.Xaml.dll','WPF\WindowsBase.dll','WPF\PresentationFramework.dll','WPF\PresentationCore.dll') | ForEach-Object {"/reference:$net\$_"}
$common=@('/nologo','/optimize+','/platform:x64','/codepage:65001','src\Home.cs','src\Files.cs','src\Visual.cs','src\Fonts.cs')
$common+='src\FontCheck.cs'
& "$net\csc.exe" @refs /nologo /target:exe /out:.build\Icons.exe /codepage:65001 src\Icons.cs src\Visual.cs
if($LASTEXITCODE){throw 'Cannot compile the icon generator.'}
& .\.build\Icons.exe
if($LASTEXITCODE){throw 'Icon generation failed.'}
$apps=@('Ibrahim Baig Office','Write','Sheets','Slides')
for($i=0;$i -lt $apps.Length;$i++){
    $name=$apps[$i]
    $define=$name.Replace(" ","").ToUpperInvariant()
    & "$net\csc.exe" @refs /target:winexe "/out:Suite\$name.exe" "/define:$define" "/win32icon:.build\Icon$i.ico" @common src\Program.cs
    if($LASTEXITCODE){throw "Cannot build $name. Close any running copies and retry."}
}
if ($Test) {
    & "$net\csc.exe" @refs /target:exe /out:Suite\OfficeTests.exe @common src\Tests.cs
    if($LASTEXITCODE){throw 'Cannot compile tests.'}
    try {
        & .\Suite\OfficeTests.exe
        if($LASTEXITCODE){throw 'Tests failed.'}
    } finally {Remove-Item -LiteralPath .\Suite\OfficeTests.exe -Force}
}
if ($Installer) {
    $innoUrl='https://github.com/jrsoftware/issrc/releases/download/is-7_1_1/innosetup-7.1.1-x64.exe'
    $innoHash='8a5a6711c3766a6e5fb74f280ba0e3551e719ce94538d901fdbd1f8f9920b3f0'
    Get-VerifiedDownload $innoUrl '.build\inno.exe' $innoHash
    $folder=Join-Path $PSScriptRoot '.build\inno'
    $options='/PORTABLE=1 /CURRENTUSER /VERYSILENT /SUPPRESSMSGBOXES /NORESTART /NOICONS /DIR="'+$folder+'"'
    $process=Start-Process -FilePath '.build\inno.exe' -ArgumentList $options -WindowStyle Hidden -Wait -PassThru
    if($process.ExitCode -ne 0){throw "Could not prepare the portable Inno Setup compiler ($($process.ExitCode))."}
    & "$folder\ISCC.exe" --quiet "--define=EngineUrl=$engineUrl" "--define=EngineHash=$engineHash" installer\office.iss
    if($LASTEXITCODE){throw 'Installer compilation failed.'}
    $setup=Get-Item -LiteralPath 'dist\Ibrahim-Baig-Office-Setup-x64.exe'
    $digest=(Get-FileHash -LiteralPath $setup.FullName).Hash.ToLowerInvariant()
    "$digest  $($setup.Name)" | Set-Content -LiteralPath "$($setup.FullName).sha256" -Encoding ASCII
    Write-Output "Installer ready at $($setup.FullName)"
}
