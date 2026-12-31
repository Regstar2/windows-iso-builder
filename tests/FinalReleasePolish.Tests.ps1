Describe 'v1.0.0 final release polish' {
    BeforeAll {
        $script:repoRoot = Split-Path -Parent $PSScriptRoot
    }

    It 'keeps catalog rows on theme-owned backgrounds' {
        $xaml = Get-Content (Join-Path $script:repoRoot 'src\WindowsISOBuilder.Gui\Views\CatalogView.xaml') -Raw

        $xaml | Should -Match 'AlternationCount="2"'
        $xaml | Should -Match '<Setter Property="Background" Value="\{DynamicResource WibCardBrush\}"/>'
        $xaml | Should -Match '<Trigger Property="AlternationIndex" Value="1">'
        $xaml | Should -Match 'WibSubtleBrush'
    }

    It 'publishes the GUI as one self-contained file and rejects root DLL clutter' {
        $build = Get-Content (Join-Path $script:repoRoot 'tools\Build-Gui.ps1') -Raw
        $package = Get-Content (Join-Path $script:repoRoot 'tools\New-ReleasePackage.ps1') -Raw

        $build | Should -Match 'PublishSingleFile=true'
        $build | Should -Match 'IncludeNativeLibrariesForSelfExtract=true'
        $build | Should -Match "Filter '\*\.dll'"
        $package | Should -Match 'Release package root must not contain DLL files'
        $package | Should -Match 'singleFile=\$true'
    }

    It 'tracks the current README screenshots in both languages' {
        foreach ($readmePath in @('README.md', 'README_EN.md')) {
            $suffix = if ($readmePath -eq 'README.md') { 'current' } else { 'en' }
            $readme = Get-Content (Join-Path $script:repoRoot $readmePath) -Raw
            foreach ($screen in @('build-dark', 'catalog-dark', 'help-light')) {
                $path = "docs/assets/screenshots/$screen-$suffix.jpg"
                Test-Path (Join-Path $script:repoRoot $path) -PathType Leaf | Should -BeTrue
                $readme | Should -Match ('!\[[^\]]+\]\(' + [regex]::Escape($path) + '\)')
            }
        }
    }
}
