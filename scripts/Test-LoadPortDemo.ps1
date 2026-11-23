param(
    [string]$DemoAssembly = 'samples/SemiEquip.UI.WinForms.Demo/bin/Debug/net48/SemiEquip.UI.WinForms.Demo.exe',
    [string]$ScreenshotDirectory
)
$ErrorActionPreference = 'Stop'
if ([Threading.Thread]::CurrentThread.ApartmentState -ne 'STA') { throw 'Use powershell.exe -STA.' }
Add-Type -AssemblyName System.Windows.Forms
$demo = [Reflection.Assembly]::LoadFrom((Resolve-Path $DemoAssembly))
$flags = [Reflection.BindingFlags]'Instance,NonPublic'
$page = [Activator]::CreateInstance($demo.GetType('SemiEquip.UI.WinForms.Demo.DemoPages.LoadPortDemoPage'), $true)
function Field($name) { $page.GetType().GetField($name, $flags).GetValue($page) }
function Assert($condition, $message) { if (-not $condition) { throw $message } }
try {
    $preview = Field '_preview'
    (Field '_foupTextBox').Text = 'LP2'
    Assert ($preview.FoupText -eq 'LP2') 'Name edit event failed.'
    (Field '_showFoupTextCheckBox').Checked = $false
    (Field '_showStateTextCheckBox').Checked = $false
    Assert (-not $preview.ShowFoupText -and -not $preview.ShowStateText) 'Visibility events failed.'
    $size = $preview.Size
    (Field '_rotationAngleInput').Value = 90
    Assert ($preview.RotationAngle -eq 90 -and $preview.Size -eq $size) 'Rotation event or size preservation failed.'
    $loaded = Field 'loadedButton'
    $loaded.GetType().GetMethod('OnClick', $flags).Invoke($loaded, @([EventArgs]::Empty)) | Out-Null
    Assert ($preview.State.ToString() -eq 'Loaded' -and -not $preview.ShowStateText) 'Loaded state must preserve hidden status.'
    (Field '_contentPaddingInput').Value = 0
    Assert ($preview.ContentPadding -eq 0) 'Padding event failed.'
    Assert ((Field 'emptyPort').ContentPadding -eq 2) 'Padding changed another instance.'
    (Field '_contentPaddingInput').Value = 2
    Assert ((Field 'emptyPort').FoupText -eq 'LP1') 'Name edit changed another instance.'
    Assert ((Field 'placedPort').RotationAngle -eq 0) 'Rotation changed another instance.'
    (Field '_showFoupTextCheckBox').Checked = $true
    (Field '_showStateTextCheckBox').Checked = $true
    Assert ($preview.ShowFoupText -and $preview.ShowStateText) 'Visibility restore failed.'
    if ($ScreenshotDirectory) {
        $null = New-Item -ItemType Directory -Path $ScreenshotDirectory -Force
        $ScreenshotDirectory = (Resolve-Path $ScreenshotDirectory).Path
        $preview.Size = New-Object Drawing.Size 400, 400
        foreach ($angle in @(0, 45, 90, 180, 270)) {
            (Field '_rotationAngleInput').Value = $angle
            $bitmap = New-Object Drawing.Bitmap $preview.Width, $preview.Height
            try {
                $preview.DrawToBitmap($bitmap, (New-Object Drawing.Rectangle 0, 0, $bitmap.Width, $bitmap.Height))
                $bitmap.Save((Join-Path $ScreenshotDirectory ("LoadPort-$angle.png")))
            }
            finally { $bitmap.Dispose() }
        }
    }
    Write-Output '[LoadPort demo] Name, visibility, loaded state, padding, rotation and instance independence passed.'
}
finally { $page.Dispose() }
