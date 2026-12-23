# Mermaid kaynaklarını (*.mmd) Edge (headless) ile PNG'ye çevirir. Mermaid kütüphanesi jsDelivr'den yüklenir.
param([string]$Klasor = $PSScriptRoot)
$edge = "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe"
$profil = Join-Path $env:TEMP "edge-diyagram-profil"
foreach ($mmd in Get-ChildItem $Klasor -Filter *.mmd) {
    $kaynak = [System.Net.WebUtility]::HtmlEncode([IO.File]::ReadAllText($mmd.FullName))
    $html = @"
<!DOCTYPE html><html><head><meta charset="utf-8"><title>bekle</title>
<style>body{margin:0;background:#fff} #d{display:inline-block;padding:16px}</style></head>
<body><div id="d"><pre class="mermaid">$kaynak</pre></div>
<script type="module">
import mermaid from 'https://cdn.jsdelivr.net/npm/mermaid@11/dist/mermaid.esm.min.mjs';
mermaid.initialize({ startOnLoad: false, theme: 'neutral', fontFamily: 'Segoe UI, Arial', securityLevel: 'loose' });
await mermaid.run();
const svg = document.querySelector('#d svg'); const vb = svg.viewBox.baseVal;
svg.style.maxWidth = 'none'; svg.setAttribute('width', vb.width); svg.setAttribute('height', vb.height);
const r = document.getElementById('d').getBoundingClientRect();
document.title = Math.ceil(r.width) + 'x' + Math.ceil(r.height);
</script></body></html>
"@
    $sayfa = [IO.Path]::ChangeExtension($mmd.FullName, ".html")
    [IO.File]::WriteAllText($sayfa, $html, [Text.UTF8Encoding]::new($false))
    $url = "file:///" + $sayfa.Replace('\', '/')
    $dom = & $edge --headless=new --disable-gpu --user-data-dir="$profil" --virtual-time-budget=20000 --window-size=2400,3000 --dump-dom $url 2>$null | Out-String
    if ($dom -notmatch '<title>(\d+)x(\d+)</title>') { Write-Warning "$($mmd.Name): çizilemedi"; continue }
    $g = [int]$Matches[1] + 24; $y = [int]$Matches[2] + 24
    $png = [IO.Path]::ChangeExtension($mmd.FullName, ".png")
    & $edge --headless=new --disable-gpu --user-data-dir="$profil" --virtual-time-budget=20000 --hide-scrollbars --force-device-scale-factor=2 --window-size="$g,$y" --screenshot="$png" $url 2>$null | Out-Null
    Remove-Item $sayfa
    "{0}: {1}x{2}" -f $mmd.Name, $g, $y
}
