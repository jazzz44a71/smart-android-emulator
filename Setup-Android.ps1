$ErrorActionPreference='Stop'
$Sdk=Join-Path $env:LOCALAPPDATA 'Android\Sdk'
$env:ANDROID_HOME=$Sdk
$env:ANDROID_SDK_ROOT=$Sdk
$Manager=Join-Path $Sdk 'cmdline-tools\latest\bin\sdkmanager.bat'
if (!(Test-Path $Manager)) { throw 'Install official Android SDK command-line tools in Android\Sdk\cmdline-tools\latest first. Java 17 is required.' }
& $Manager --sdk_root=$Sdk --licenses
if ($LASTEXITCODE -ne 0) { throw 'SDK license acceptance failed' }
& $Manager --sdk_root=$Sdk 'platform-tools' 'emulator' 'system-images;android-30;google_apis;x86_64'
if ($LASTEXITCODE -ne 0) { throw 'Runtime installation failed' }
$Avd=Join-Path $Sdk 'cmdline-tools\latest\bin\avdmanager.bat'
'no' | & $Avd create avd -n SmartAndroid11 -k 'system-images;android-30;google_apis;x86_64'
if ($LASTEXITCODE -ne 0) { throw 'AVD creation failed' }
& (Join-Path $Sdk 'emulator\emulator.exe') -accel-check
