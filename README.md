# Warehouse CRM

Приложение переведено на `PostgreSQL` и подготовлено для запуска в Docker через связку `app + postgres + nginx`.

## Что изменилось

- Хранилище перенесено из локального `client_crm_data.json` в таблицу `warehouse_crm_state` с полем `jsonb`.
- Сборка переведена на SDK-проект `.NET 8`.
- HTTP-сервер слушает `IPAddress.Any` и может работать за `nginx`.
- Добавлен healthcheck `GET /healthz`.
- Для совместимости с исходным кодом добавлены локальные реализации `System.Web.HttpUtility` и `System.Web.Script.Serialization.JavaScriptSerializer`.

## Быстрый старт

```bash
docker compose up --build
```

После старта приложение будет доступно через nginx по адресу [http://localhost](http://localhost).

## Локальный запуск для теста

Если хотите гонять приложение прямо на Windows-хосте без nginx, есть готовый скрипт:

```powershell
./run-local.ps1
```

Он запускает приложение локально на `http://127.0.0.1:5000` и использует PostgreSQL по умолчанию на `127.0.0.1:5432`.

Если PostgreSQL удобнее поднять в Docker, можно запустить только базу и оставить приложение локальным:

```powershell
./run-local.ps1 -StartDockerPostgres
```

Полезные варианты:

- `./run-local.ps1 -NoBrowser` - не открывать браузер автоматически.
- `./run-local.ps1 -Port 5055` - сменить локальный порт.
- `./run-local.ps1 -Configuration Release` - запустить Release-сборку.
- `./run-local.ps1 -ConnectionString "Host=127.0.0.1;Port=5432;Database=warehouse_crm;Username=postgres;Password=secret"` - использовать свою локальную БД.

Для Visual Studio / Rider добавлен профиль запуска `WarehouseCrm Local` в `Properties/launchSettings.json`.

## Сборка Windows EXE

Для локальной Windows-сборки в обычный `exe` добавлен скрипт:

```powershell
./build-exe.ps1
```

Готовые файлы складываются в папку `dist-win`:

- `warehouse_crm.exe`
- `Npgsql.dll`
- `System.Threading.Tasks.Extensions.dll`
- `start.cmd`
- `client_crm_data.json` при наличии bootstrap-файла

По умолчанию `start.cmd` запускает приложение в режиме `json` и хранит базу локально в `client_crm_data.json` рядом с `exe`. PostgreSQL для такого запуска не нужен.

## Переменные окружения

- `WAREHOUSE_CRM_CONNECTION_STRING` - строка подключения к PostgreSQL.
- `WAREHOUSE_CRM_PORT` - внутренний порт приложения. По умолчанию `8080`.
- `WAREHOUSE_CRM_PUBLIC_URL` - базовый URL для локального автооткрытия браузера.
- `WAREHOUSE_CRM_NO_BROWSER=1` - отключает автооткрытие браузера.
- `WAREHOUSE_CRM_BOOTSTRAP_FILE` - путь к JSON-файлу для первичного импорта, если база пока пустая.

## Первичное заполнение базы

Если рядом с приложением есть `client_crm_data.json`, он будет использован только один раз при первом старте, когда таблица `warehouse_crm_state` ещё пуста. Дальше источником истины становится PostgreSQL.

## Важное ограничение

Приложение по-прежнему держит рабочее состояние в памяти процесса и сбрасывает его в PostgreSQL после изменений, поэтому запускать его лучше в одном экземпляре.
