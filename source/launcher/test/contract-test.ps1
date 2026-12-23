# Contract test for Play Nacho Launcher launcher v3.
# Runs the real launcher in an isolated temporary package with a test-double
# ComSpec, so pressing PLAY only records the command line and environment.
# Verifies: legacy profile variables and args, user.env handling, forced-off
# frame generation, additive LARP_NACHO_THEME, ini updates, first-run data
# folders/settings, classic controls cleanup and the desktop shortcut target.
param(
    [string]$LauncherExe = ''
)
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$sourceRoot = Split-Path -Parent $here
if (-not $LauncherExe) { $LauncherExe = Join-Path $sourceRoot 'dist\Play Nacho Launcher.exe' }
if (-not (Test-Path -LiteralPath $LauncherExe)) { throw "launcher not found: $LauncherExe" }
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $csc)) { throw "csc.exe not found: $csc" }

Add-Type @"
using System;
using System.Runtime.InteropServices;
public static class NachoTestWin32
{
    [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
}
"@

# Use the long LocalAppData path: $env:TEMP can be an 8.3 short path, while
# CreateProcess and shortcuts report the long path for the same folder.
$longTemp = Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'Temp'
$base = Join-Path $longTemp ('nacho-v3-contract-' + [Guid]::NewGuid().ToString('N').Substring(0, 8))
$pkg = Join-Path $base 'pkg'
$game = Join-Path $pkg 'game'
$shim = Join-Path $base 'LaunchShim.exe'
$launcher = Join-Path $pkg 'Play Nacho Launcher.exe'
$desktopLnk = Join-Path ([Environment]::GetFolderPath('DesktopDirectory')) 'Play Nacho Launcher.lnk'
$hadShortcut = Test-Path -LiteralPath $desktopLnk
$failed = @()
function Check([bool]$ok, [string]$what) {
    if ($ok) { Write-Host "PASS  $what" }
    else { Write-Host "FAIL  $what"; $script:failed += $what }
}

try {
    New-Item -ItemType Directory -Force -Path $pkg, $game, (Join-Path $pkg 'bin\fsr'), (Join-Path $pkg 'bin\D3D12') | Out-Null
    Copy-Item -LiteralPath $LauncherExe -Destination $launcher
    & $csc /nologo /target:exe ('/out:' + $shim) (Join-Path $here 'LaunchShim.cs')
    if ($LASTEXITCODE -ne 0) { throw 'shim compile failed' }

    [IO.File]::WriteAllText((Join-Path $pkg 'bin\larp.exe'), 'test double')
    [IO.File]::WriteAllText((Join-Path $pkg 'bin\fsr\amd_fidelityfx_loader_dx12.dll'), 'test double')
    [IO.File]::WriteAllText((Join-Path $pkg 'bin\D3D12\D3D12Core.dll'), 'test double')
    [IO.File]::WriteAllBytes((Join-Path $game 'game_scarlett_master.exe'), (New-Object byte[] 1200000))
    [IO.File]::WriteAllText((Join-Path $game 'MicrosoftGame.config'), '<Game><TitleId>7952987A</TitleId></Game>')

    $iniLines = @(
        'ui_language = en',
        ('game_dir = ' + $game),
        'console = series-s',
        'frame_generation = on',
        'frame_generator = legacy',
        'upscaler = fsr balanced'
    ) -join "`r`n"
    [IO.File]::WriteAllText((Join-Path $pkg 'launcher.ini'), $iniLines + "`r`n")
    [IO.File]::WriteAllText((Join-Path $pkg 'nacho-theme.ini'), "theme = sol`r`n")
    $userEnv = @(
        '# test overrides',
        'LARP_UNLOCK_ALL=1',
        'LARP_FRAME_GENERATION=on',
        'LARP_NACHO_THEME=comal',
        'LARP_TEST_OVERRIDE = hello world',
        'NOT_LARP=1',
        'LARP_BAD-KEY=2'
    ) -join "`r`n"
    [IO.File]::WriteAllText((Join-Path $pkg 'user.env'), $userEnv + "`r`n")
    $controls = @(
        'profile = custom',
        'sensitivity = 1.5',
        'move_forward = W',
        'unknown_key = x'
    ) -join "`r`n"
    [IO.File]::WriteAllText((Join-Path $pkg 'controls.ini'), $controls + "`r`n")

    $psi = New-Object System.Diagnostics.ProcessStartInfo
    $psi.FileName = $launcher
    $psi.WorkingDirectory = $pkg
    $psi.UseShellExecute = $false
    $psi.EnvironmentVariables['ComSpec'] = $shim
    $psi.EnvironmentVariables['LARP_INHERITED'] = 'should_not_pass'
    $p = [System.Diagnostics.Process]::Start($psi)
    $deadline = [DateTime]::UtcNow.AddSeconds(8)
    while (-not $p.HasExited -and $p.MainWindowHandle -eq [IntPtr]::Zero -and [DateTime]::UtcNow -lt $deadline) {
        Start-Sleep -Milliseconds 100
        $p.Refresh()
    }
    Check ($p.MainWindowHandle -ne [IntPtr]::Zero) 'launcher window shown'
    if (-not $p.HasExited) {
        [void][NachoTestWin32]::SetForegroundWindow($p.MainWindowHandle)
        Start-Sleep -Milliseconds 250
        # WM_KEYDOWN / WM_KEYUP for Enter; OnKeyDown -> OnPlay.
        [void][NachoTestWin32]::PostMessage($p.MainWindowHandle, 0x0100, [IntPtr]0x0D, [IntPtr]0x001C0001)
        Start-Sleep -Milliseconds 60
        [void][NachoTestWin32]::PostMessage($p.MainWindowHandle, 0x0101, [IntPtr]0x0D, [IntPtr]0xC01C0001)
    }
    if (-not $p.WaitForExit(6000)) { $p.Kill(); throw 'launcher did not exit after PLAY activation' }
    Check ($p.ExitCode -eq 0) 'launcher exited cleanly'

    $capturePath = Join-Path $pkg 'launch-capture.txt'
    # The launcher closes as soon as PLAY starts the command shell; the test
    # double writes its capture just after that, so allow it a moment to land.
    $captureDeadline = [DateTime]::UtcNow.AddSeconds(5)
    while (-not (Test-Path -LiteralPath $capturePath) -and [DateTime]::UtcNow -lt $captureDeadline) {
        Start-Sleep -Milliseconds 100
    }
    Check (Test-Path -LiteralPath $capturePath) 'PLAY started ComSpec test double'
    if (Test-Path -LiteralPath $capturePath) {
        $capture = Get-Content -LiteralPath $capturePath
        $cmdline = ($capture | Where-Object { $_ -like 'CMDLINE=*' } | Select-Object -First 1).Substring(8)
        $cwd = ($capture | Where-Object { $_ -like 'CWD=*' } | Select-Object -First 1).Substring(4)
        $envMap = @{}
        foreach ($line in $capture | Where-Object { $_ -like 'ENV LARP_*' }) {
            $eq = $line.IndexOf('=', 4)
            $envMap[$line.Substring(4, $eq - 4)] = $line.Substring($eq + 1)
        }
        $expectedGame = Join-Path $game 'game_scarlett_master.exe'
        $expectedTail = '/d /s /c ""bin\larp.exe" run "' + $expectedGame + '" --execute --console series-s --stream-budget 2500 -- -skipToIIS >logs\play-out.log 2>logs\play.log"'
        Check ($cmdline.EndsWith($expectedTail)) "command line tail matches legacy contract"
        Check ($cwd -eq $pkg) 'working directory is package root'
        Check ($envMap['LARP_GAME_DIR'] -eq $game) 'LARP_GAME_DIR'
        Check ($envMap['LARP_SKIP_INTRO'] -eq '0') 'LARP_SKIP_INTRO=0'
        Check ($envMap['LARP_DATA_DIR'] -eq (Join-Path $pkg 'data')) 'LARP_DATA_DIR'
        Check ($envMap['LARP_CACHE_DIR'] -eq (Join-Path $pkg 'cache')) 'LARP_CACHE_DIR'
        Check ($envMap['LARP_FSR_PATH'] -eq (Join-Path $pkg 'bin\fsr')) 'LARP_FSR_PATH'
        Check ($envMap['LARP_FSR_VERSION'] -eq '3') 'LARP_FSR_VERSION=3'
        Check ($envMap['LARP_MNK'] -eq '0') 'LARP_MNK=0'
        Check ($envMap['LARP_CONTROLS_INI'] -eq (Join-Path $pkg 'controls.ini')) 'LARP_CONTROLS_INI'
        Check ($envMap['LARP_PIPELINE_HOLD'] -eq 'all') 'LARP_PIPELINE_HOLD=all'
        Check ($envMap['LARP_PIPELINE_BACKGROUND_THREADS'] -eq '2') 'LARP_PIPELINE_BACKGROUND_THREADS=2'
        $wantWorkers = if ([Environment]::ProcessorCount -ge 5 -and [Environment]::ProcessorCount -le 8) { '4' } else { $null }
        Check ($envMap['LARP_DSTORAGE_WORKERS'] -eq $wantWorkers) 'LARP_DSTORAGE_WORKERS rule (5-8 CPUs -> 4)'
        Check ($envMap['LARP_MESH_REUSE_ARGS'] -eq '1') 'LARP_MESH_REUSE_ARGS=1'
        Check ($envMap['LARP_MESH_SKIP_BINDS'] -eq '1') 'LARP_MESH_SKIP_BINDS=1'
        Check ($envMap['LARP_MESH_DEFER_PIPELINE'] -eq '1') 'LARP_MESH_DEFER_PIPELINE=1'
        Check ($envMap['LARP_RECORDS_CORNER_WEIGHTS'] -eq '1') 'LARP_RECORDS_CORNER_WEIGHTS=1'
        Check ($envMap['LARP_AMBIENT_DAYLIGHT'] -eq '1') 'LARP_AMBIENT_DAYLIGHT=1'
        Check ($envMap['LARP_AMBIENT_ROOMS'] -eq '1') 'LARP_AMBIENT_ROOMS=1'
        Check ($envMap['LARP_SUBRENDER_WORKERS'] -eq '5') 'LARP_SUBRENDER_WORKERS=5'
        Check ($envMap['LARP_FRAME_GENERATION'] -eq 'off') 'frame generation forced off over user.env'
        Check ($envMap['LARP_TEXTURE_DETAIL'] -eq 'full') 'LARP_TEXTURE_DETAIL=full (v3.2)'
        Check ($envMap['LARP_DRAW_SCALE'] -eq '50%') 'LARP_DRAW_SCALE=50% (v3.2)'
        Check ($envMap['LARP_TRAFFIC_DENSITY'] -eq '65%') 'LARP_TRAFFIC_DENSITY=65% (v3.2)'
        Check ($envMap['LARP_CROWD_DENSITY'] -eq '65%') 'LARP_CROWD_DENSITY=65% (v3.2)'
        Check ($envMap['LARP_NACHO_THEME'] -eq 'sol') 'LARP_NACHO_THEME from nacho-theme.ini (not user.env)'
        Check ($envMap['LARP_UNLOCK_ALL'] -eq '1') 'user.env LARP_UNLOCK_ALL passed'
        Check ($envMap['LARP_TEST_OVERRIDE'] -eq 'hello world') 'user.env value trimming'
        Check (-not $envMap.ContainsKey('LARP_INHERITED')) 'inherited LARP_* not leaked'
        Check (-not $envMap.ContainsKey('LARP_BAD-KEY')) 'invalid user.env key rejected'
        $expectedKeys = @('LARP_AMBIENT_DAYLIGHT','LARP_AMBIENT_ROOMS','LARP_CACHE_DIR','LARP_CONTROLS_INI','LARP_DATA_DIR','LARP_FRAME_GENERATION','LARP_FSR_PATH','LARP_FSR_VERSION','LARP_GAME_DIR','LARP_MESH_DEFER_PIPELINE','LARP_MESH_REUSE_ARGS','LARP_MESH_SKIP_BINDS','LARP_MNK','LARP_NACHO_THEME','LARP_PIPELINE_BACKGROUND_THREADS','LARP_PIPELINE_HOLD','LARP_RECORDS_CORNER_WEIGHTS','LARP_SKIP_INTRO','LARP_SUBRENDER_WORKERS','LARP_TEST_OVERRIDE','LARP_TEXTURE_DETAIL','LARP_TRAFFIC_DENSITY','LARP_UNLOCK_ALL','LARP_DRAW_SCALE','LARP_CROWD_DENSITY')
        if ($wantWorkers) { $expectedKeys += 'LARP_DSTORAGE_WORKERS' }
        $actualKeys = @($envMap.Keys | Sort-Object)
        $expectedSorted = @($expectedKeys | Sort-Object)
        Check (($actualKeys -join ',') -eq ($expectedSorted -join ',')) ("exact LARP_* key set (" + $actualKeys.Count + " keys)")
    }

    $ini = Get-Content -LiteralPath (Join-Path $pkg 'launcher.ini') -Raw
    Check ($ini -match '(?m)^game_dir = ' + [regex]::Escape($game) + '\r?$') 'launcher.ini keeps game_dir'
    Check ($ini -match '(?m)^frame_generation = off\r?$') 'launcher.ini frame_generation forced off'
    Check ($ini -notmatch '(?m)^frame_generator\s*=') 'launcher.ini legacy frame_generator removed'
    Check ($ini -match '(?m)^ui_language = en\r?$') 'launcher.ini ui_language preserved'
    Check ($ini -match '(?m)^upscaler = fsr balanced\r?$') 'launcher.ini other saved choices preserved'
    Check ((Get-Content -LiteralPath (Join-Path $pkg 'nacho-theme.ini') -Raw).Trim() -eq 'theme = sol') 'nacho-theme.ini unchanged by launch'

    foreach ($d in 'data', 'cache', 'logs') { Check (Test-Path -LiteralPath (Join-Path $pkg $d) -PathType Container) "$d folder created" }
    $data = Join-Path $pkg 'data\7952987A'
    $settingsPath = Join-Path $data 'settings.ini'
    Check (Test-Path -LiteralPath $settingsPath) 'title settings.ini created'
    if (Test-Path -LiteralPath $settingsPath) {
        $settings = Get-Content -LiteralPath $settingsPath -Raw
        Check ($settings -match '(?m)^frame_generation = off\r?$') 'settings.ini frame_generation forced off'
        Check ($settings -match '(?m)^upscaler = fsr\r?$') 'settings.ini default upscaler'
        Check ($settings -match '(?m)^upscaler_mode = balanced\r?$') 'settings.ini default upscaler_mode'
        Check ($settings -match '(?m)^texture_detail = full\r?$') 'settings.ini default texture_detail'
        Check ($settings -match '(?m)^lod_scale = 0\.25\r?$') 'settings.ini default lod_scale 0.25 (half of 0.5)'
        Check ($settings -match '(?m)^tex_lod_scale_global = 0\.5\r?$') 'settings.ini default tex_lod_scale_global 0.5'
        Check ($settings -notmatch '(?m)^frame_generator\s*=') 'settings.ini legacy key removed'
    }
    $menuStylePath = Join-Path $data 'menu_style.ini'
    Check (Test-Path -LiteralPath $menuStylePath) 'menu_style.ini created'
    if (Test-Path -LiteralPath $menuStylePath) {
        $menu = Get-Content -LiteralPath $menuStylePath -Raw
        Check ($menu -match '(?m)^prompts = auto\r?$' -and $menu -match '(?m)^controls = auto\r?$' -and $menu -match '(?m)^perf_overlay = 0\r?$') 'menu_style.ini defaults'
    }
    $controlsPath = Join-Path $pkg 'controls.ini'
    $controlsNow = Get-Content -LiteralPath $controlsPath -Raw
    Check ($controlsNow -match '(?m)^profile = classic\r?$') 'controls.ini profile set to classic'
    Check ($controlsNow -match '(?m)^sensitivity = 1\.5\r?$') 'controls.ini known option kept'
    Check ($controlsNow -notmatch 'move_forward' -and $controlsNow -notmatch 'unknown_key') 'controls.ini non-classic bindings removed'
    $backup = Join-Path $pkg 'controls.before-classic.ini'
    Check (Test-Path -LiteralPath $backup) 'controls.before-classic.ini backup written'
    if (Test-Path -LiteralPath $backup) {
        $bk = Get-Content -LiteralPath $backup -Raw
        Check ($bk -match 'move_forward = W' -and $bk -match 'profile = custom') 'controls backup preserves pre-classic contents'
    }
    if (-not $hadShortcut) {
        Check (Test-Path -LiteralPath $desktopLnk) 'desktop shortcut created on first PLAY'
        if (Test-Path -LiteralPath $desktopLnk) {
            $shell = New-Object -ComObject WScript.Shell
            $sc = $shell.CreateShortcut($desktopLnk)
            $targetNow = [string]$sc.TargetPath
            if ($targetNow -ne $launcher) { Write-Host "      shortcut target=[$targetNow] expected=[$launcher]" }
            Check ([string]::Equals($targetNow, $launcher, [StringComparison]::OrdinalIgnoreCase)) 'shortcut targets the launcher exe'
        }
    } else {
        Write-Host 'SKIP  desktop shortcut test (shortcut already existed)'
    }
}
finally {
    if (-not $hadShortcut -and (Test-Path -LiteralPath $desktopLnk)) {
        try {
            $shell2 = New-Object -ComObject WScript.Shell
            $sc2 = $shell2.CreateShortcut($desktopLnk)
            $leftoverTarget = [string]$sc2.TargetPath
            if ([string]::Equals($leftoverTarget, $launcher, [StringComparison]::OrdinalIgnoreCase) -or $leftoverTarget -like ('*' + (Split-Path -Leaf $base) + '*')) {
                Remove-Item -LiteralPath $desktopLnk -Force
            }
        } catch { }
    }
    try { if (Test-Path -LiteralPath $base) { Remove-Item -LiteralPath $base -Recurse -Force } } catch { }
}
if ($failed.Count -gt 0) {
    Write-Host ("CONTRACT TEST FAILED: " + $failed.Count + " check(s)")
    exit 1
}
Write-Host 'CONTRACT TEST PASSED'
exit 0
