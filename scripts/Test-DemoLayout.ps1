param(
    [string]$DemoAssembly = 'samples/SemiEquip.UI.WinForms.Demo/bin/Debug/net48/SemiEquip.UI.WinForms.Demo.exe',
    [string]$ScreenshotDirectory
)

# Run with Windows PowerShell -STA, after building the demo. No VS automation.
$ErrorActionPreference = 'Stop'
if ([Threading.Thread]::CurrentThread.ApartmentState -ne 'STA') { throw 'Use powershell.exe -STA.' }
Add-Type -AssemblyName System.Windows.Forms
$demo = [Reflection.Assembly]::LoadFrom((Resolve-Path $DemoAssembly))
$flags = [Reflection.BindingFlags]'Instance,NonPublic,DeclaredOnly'
$pages = @($demo.GetTypes() | Where-Object { $_.Name -like '*DemoPage' })
if ($pages.Count -ne 7) { throw "Expected 7 demo pages; found $($pages.Count)." }
if ($ScreenshotDirectory) {
    $null = New-Item -ItemType Directory -Path $ScreenshotDirectory -Force
    $ScreenshotDirectory = (Resolve-Path $ScreenshotDirectory).Path
}
foreach ($type in $pages) {
    $page = [Activator]::CreateInstance($type, $true)
    try {
        $page.CreateControl()
        $page.PerformLayout()
        $controls = @($type.GetFields($flags) |
            Where-Object { [System.Windows.Forms.Control].IsAssignableFrom($_.FieldType) } |
            ForEach-Object { $_.GetValue($page) })
        $examples = @($controls | Where-Object { $_.GetType().Assembly -ne [System.Windows.Forms.Control].Assembly })
        if ($examples.Count -eq 0) { throw "$($type.Name): missing example controls." }
        foreach ($control in $controls) {
            if ($control -is [System.Windows.Forms.Panel]) { throw "$($type.Name): unexpected panel $($control.Name)." }
            if ($control.Dock -ne [System.Windows.Forms.DockStyle]::None) { throw "$($control.Name): docked." }
        }
        foreach ($example in $examples) {
            if ($example.Parent -ne $page) { throw "$($example.Name): example is not directly on the page." }
            if ($example.AutoSize -or $example.Anchor -ne ([System.Windows.Forms.AnchorStyles]'Top,Left')) {
                throw "$($example.Name): automatic sizing is enabled."
            }
            $original = $example.Size
            $pageSize = $page.Size
            $siblings = @{}
            foreach ($other in $examples) { $siblings[$other.Name] = $other.Size }
            $requested = New-Object Drawing.Size ($original.Width + 37), ($original.Height + 29)
            $example.Size = $requested
            $page.Size = New-Object Drawing.Size ($page.Width + 80), ($page.Height + 60)
            $page.PerformLayout()
            if ($example.Size -ne $requested) { throw "$($example.Name): layout overrode requested size." }
            foreach ($other in $examples) {
                if ($other -ne $example -and $other.Size -ne $siblings[$other.Name]) {
                    throw "$($example.Name): resizing changed sibling $($other.Name)."
                }
            }
            $example.Size = $original
            $page.Size = $pageSize
        }
        if ($ScreenshotDirectory) {
            foreach ($control in $controls) { $null = $control.Handle }
            $bitmap = New-Object Drawing.Bitmap $page.Width, $page.Height
            try {
                $page.DrawToBitmap($bitmap, (New-Object Drawing.Rectangle 0, 0, $page.Width, $page.Height))
                $bitmap.Save((Join-Path $ScreenshotDirectory ($type.Name + '.png')))
            }
            finally { $bitmap.Dispose() }
        }
        Write-Output "[Independent sizing] $($type.Name): $($examples.Count) examples passed"
    }
    finally { $page.Dispose() }
}
