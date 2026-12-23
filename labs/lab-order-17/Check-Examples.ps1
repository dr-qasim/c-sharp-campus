$ErrorActionPreference = 'Stop'
$env:DOTNET_NOLOGO = '1'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
[Console]::OutputEncoding = [System.Text.UTF8Encoding]::new($false)
$expected = @{}
$expected['start'] = @'
№17 | EQ-001 | Создана
'@
$expected['solutions/step1'] = @'
№17 | EQ-001 | Создана
№18 | EQ-006 | Создана
'@
$expected['solutions/step2'] = @'
Мастер видит    №17 | EQ-001 | В работе
Бригада видит   №17 | EQ-001 | В работе
Один объект? True
'@
$expected['solutions/step3'] = @'
Старт без бригады? False
№17 | EQ-001 | Created
Назначение без имени? False
Назначение бригады? True
Старт после назначения? True
Повторный старт? False
№17 | EQ-001 | InProgress
'@
$expected['solutions/step4'] = @'
Закрыть сразу? False
Сдать пустой отчёт? False
№17 | EQ-001 | InProgress
Сдать отчёт? True
№17 | EQ-001 | Completed
Мастер принял работу? True
Закрыть повторно? False
№17 | EQ-001 | Closed
Отчёт бригады — Заменили ремень
'@
$expected['solutions/step5'] = @'
№17 | EQ-001 | InProgress
Авария. Причина — оборвался ремень
№18 | EQ-006 | Created
Плановое ТО. Вид — TO-1
'@
$expected['solutions/step6'] = @'
08:10
№17 | EQ-001 | InProgress | Авария. Причина — оборвался ремень
№18 | EQ-006 | Assigned | Плановое ТО. Вид — TO-1
09:15
№17 | EQ-001 | Closed | Авария. Причина — оборвался ремень
№18 | EQ-006 | Assigned | Плановое ТО. Вид — TO-1
'@

foreach ($folder in ($expected.Keys | Sort-Object)) {
    $project = Join-Path (Join-Path $PSScriptRoot $folder) 'Order17.csproj'
    dotnet build $project --nologo -warnaserror
    if ($LASTEXITCODE -ne 0) { throw "Ошибка сборки $folder" }
    $result = dotnet run --project $project --no-build
    if ($LASTEXITCODE -ne 0) { throw "Ошибка запуска $folder" }
    $actual = ($result -join "`n").TrimEnd()
    $want = $expected[$folder].Replace("`r", "").TrimEnd()
    if ($actual -cne $want) {
        Write-Output $actual
        throw "Вывод отличается от образца в $folder"
    }
    Write-Output "OK $folder"
}
