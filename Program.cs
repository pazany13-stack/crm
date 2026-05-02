using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Web;

namespace WarehouseCrm
{
    internal static class Program
    {
        private static readonly object SyncRoot = new object();
        private static readonly CultureInfo InvariantCulture = CultureInfo.InvariantCulture;
        private static readonly CultureInfo RuCulture = CultureInfo.GetCultureInfo("ru-RU");
        private const string SessionCookieName = "warehouse_crm_session";
        private const string RoleAdmin = "admin";
        private const string RoleFounder = "founder";
        private const string RoleInstaller = "installer";
        private const string LogoRoutePath = "/assets/coverproff-logo.jpeg";
        private static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(12);
        private static readonly Dictionary<string, SessionInfo> Sessions = new Dictionary<string, SessionInfo>(StringComparer.Ordinal);

        private static string BootstrapDataFilePath;
        private static string CompanyLogoFilePath;
        private static AppData Data;

        private sealed class SessionInfo
        {
            public string Username;
            public string DisplayName;
            public string Role;
            public string DisplayRole;
            public DateTime CreatedUtc;
        }

        private static void Main()
        {
            RegisterCodePages();

            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            CompanyLogoFilePath = ResolveCompanyLogoFilePath(baseDirectory);
            BootstrapDataFilePath = ResolveBootstrapDataFilePath(baseDirectory);
            DataStore.Configure(GetConnectionString(), BootstrapDataFilePath, GetStorageMode());

            lock (SyncRoot)
            {
                Data = DataStore.Load();
            }

            int port = GetConfiguredPort();
            string baseUrl = BuildBaseUrl(port);
            TcpListener listener = new TcpListener(IPAddress.Any, port);
            listener.Start();

            TryOpenBrowser(baseUrl + "/");
            Console.WriteLine("Warehouse CRM started at " + baseUrl + "/");

            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();
                ThreadPool.QueueUserWorkItem(delegate
                {
                    HandleClient(client);
                });
            }
        }

        private static void HandleClient(TcpClient client)
        {
            using (client)
            {
                try
                {
                    client.ReceiveTimeout = 15000;
                    client.SendTimeout = 15000;

                    SimpleRequest request = ReadRequest(client);
                    if (request == null)
                    {
                        return;
                    }

                    SimpleResponse response = new SimpleResponse(client);
                    RouteRequest(request, response);
                }
                catch (Exception ex)
                {
                    try
                    {
                        SimpleResponse response = new SimpleResponse(client);
                        response.WriteHtml(500,
                            "<!doctype html><html lang='ru'><meta charset='utf-8'><title>Ошибка</title><body style='font-family:Segoe UI,Tahoma,sans-serif;padding:24px'><h1>Ошибка приложения</h1><pre>"
                            + HttpUtility.HtmlEncode(ex.ToString())
                            + "</pre></body></html>");
                    }
                    catch
                    {
                    }
                }
            }
        }

        private static void RouteRequest(SimpleRequest request, SimpleResponse response)
        {
            if (request.Method == "GET" && request.Path == "/login")
            {
                RenderLogin(request, response);
                return;
            }

            if (request.Method == "POST" && request.Path == "/login")
            {
                Login(request, response);
                return;
            }

            if (request.Method == "POST" && request.Path == "/logout")
            {
                Logout(request, response);
                return;
            }

            if (request.Method == "GET" && request.Path == "/favicon.ico")
            {
                response.WriteBytes(204, "image/x-icon", new byte[0], null);
                return;
            }

            if (request.Method == "GET" && request.Path == "/healthz")
            {
                response.WriteText(200, "text/plain; charset=utf-8", "ok");
                return;
            }

            if (request.Method == "GET" && request.Path == LogoRoutePath)
            {
                WriteCompanyLogo(response);
                return;
            }

            SessionInfo user;
            if (!RequireAuthenticatedUser(request, response, out user))
            {
                return;
            }

            if (request.Method == "GET" && request.Path == "/")
            {
                RenderHome(request, response, user);
                return;
            }

            if (request.Method == "GET" && request.Path == "/journal")
            {
                RenderJournal(request, response, user);
                return;
            }

            if (request.Method == "GET" && request.Path == "/cash-summary")
            {
                RenderCashSummaryPage(request, response, user);
                return;
            }

            if (request.Method == "GET" && request.Path == "/materials")
            {
                RenderMaterialsPage(request, response, user);
                return;
            }

            if (request.Method == "GET" && request.Path == "/analytics")
            {
                RenderAnalyticsPage(request, response, user);
                return;
            }

            if (request.Method == "GET" && request.Path == "/accounts")
            {
                RenderAccountsPage(request, response, user);
                return;
            }

            if (request.Method == "GET" && request.Path == "/export")
            {
                ExportJson(response, user);
                return;
            }

            if (request.Method == "GET" && request.Path == "/export-postgres")
            {
                ExportPostgres(response, user);
                return;
            }

            if (request.Method == "POST" && request.Path == "/settings")
            {
                SaveSettings(request, response, user);
                return;
            }

            if (request.Method == "POST" && request.Path == "/save-user")
            {
                SaveUser(request, response, user);
                return;
            }

            if (request.Method == "POST" && request.Path == "/delete-user")
            {
                DeleteUser(request, response, user);
                return;
            }

            if (request.Method == "POST" && request.Path == "/cash-agents")
            {
                SaveAgentCash(request, response, user);
                return;
            }

            if (request.Method == "POST" && request.Path == "/delete-cash-agent")
            {
                DeleteAgentCash(request, response, user);
                return;
            }

            if (request.Method == "POST" && request.Path == "/save-client")
            {
                SaveClient(request, response, user);
                return;
            }

            if (request.Method == "POST" && request.Path == "/delete-client")
            {
                DeleteClient(request, response, user);
                return;
            }

            if (request.Method == "POST" && request.Path == "/save-batch")
            {
                SaveBatch(request, response, user);
                return;
            }

            if (request.Method == "POST" && request.Path == "/transfer-polyol")
            {
                SavePolyolTransfer(request, response, user);
                return;
            }

            if (request.Method == "POST" && request.Path == "/delete-polyol-transfer")
            {
                DeletePolyolTransfer(request, response, user);
                return;
            }

            if (request.Method == "POST" && request.Path == "/save-stock-adjustment")
            {
                SaveStockAdjustment(request, response, user);
                return;
            }

            if (request.Method == "POST" && request.Path == "/delete-stock-adjustment")
            {
                DeleteStockAdjustment(request, response, user);
                return;
            }

            if (request.Method == "POST" && request.Path == "/delete-batch")
            {
                DeleteBatch(request, response, user);
                return;
            }

            if (request.Method == "POST" && request.Path == "/import")
            {
                ImportJson(request, response, user);
                return;
            }

            response.WriteText(404, "text/plain; charset=utf-8", "404 page not found");
        }

        private static void RenderLogin(SimpleRequest request, SimpleResponse response)
        {
            SessionInfo user;
            if (TryGetAuthenticatedUser(request, out user))
            {
                response.Redirect("/");
                return;
            }

            string error = Value(request.Query["error"]);
            string next = Value(request.Query["next"]);
            StringBuilder html = new StringBuilder(4096);
            html.AppendLine("<!doctype html>");
            html.AppendLine("<html lang='ru'><head><meta charset='utf-8'><meta name='viewport' content='width=device-width, initial-scale=1'>");
            html.AppendLine("<title>Вход в Warehouse CRM</title>");
            html.AppendLine("<style>:root{font-family:'Segoe UI',Tahoma,sans-serif;color-scheme:light;--bg:#edf3ee;--card:#ffffff;--ink:#18231d;--muted:#66756b;--brand:#14532d;--line:#d4ddd6;--danger:#b91c1c;--shadow:0 24px 60px rgba(24,35,29,.12)}*{box-sizing:border-box}body{margin:0;min-height:100vh;background:radial-gradient(circle at top,#f9fcf8 0,#edf3ee 58%,#e2ebe4 100%);color:var(--ink)}.login-shell{min-height:100vh;display:grid;grid-template-rows:auto 1fr}.login-hero{background:#000;color:#fff;padding:18px 24px;box-shadow:0 18px 45px rgba(0,0,0,.22);position:sticky;top:0;z-index:1000}.login-brand{display:flex;align-items:flex-start;justify-content:flex-start}.login-logo{display:block;width:min(440px,52vw);max-height:176px;height:auto;object-fit:contain}.login-main{display:grid;place-items:center;padding:24px}.card{width:min(440px,100%);background:var(--card);border:1px solid rgba(21,40,30,.07);border-radius:24px;padding:28px;box-shadow:var(--shadow)}h1{margin:0 0 10px;font-size:30px}p{margin:0 0 18px;color:var(--muted);line-height:1.5}form{display:grid;gap:14px}label{display:grid;gap:6px;font-size:14px;font-weight:700}input{width:100%;padding:12px 13px;border:1px solid var(--line);border-radius:14px;font-size:14px}button{border:0;border-radius:14px;background:var(--brand);color:#fff;padding:12px 16px;font-size:14px;font-weight:700;cursor:pointer}.note{margin-top:14px;padding:12px 14px;border-radius:14px;background:#f6f9f6;color:var(--muted);font-size:13px;line-height:1.45}.error{margin-bottom:14px;padding:12px 14px;border-radius:14px;background:#fff1f1;border:1px solid #efc0c0;color:var(--danger);font-weight:700}@media(max-width:760px){.login-hero{padding:16px}.login-logo{width:min(260px,72vw);max-height:108px}.login-main{padding:16px}.card{padding:22px}}</style>");
            html.AppendLine("</head><body><div class='login-shell'><header class='login-hero'><div class='login-brand'><img class='login-logo' src='" + LogoRoutePath + "' alt='Cover Proff'></div></header><div class='login-main'><main class='card'>");
            html.AppendLine("<h1>Вход в CRM</h1>");
            html.AppendLine("<p>Авторизация нужна для доступа к приложению и базе данных. Администратор управляет всем, учредитель видит все данные в режиме просмотра, а монтажник меняет расход материалов и расходы объекта в существующих карточках клиентов.</p>");
            if (!string.IsNullOrWhiteSpace(error))
            {
                html.AppendLine("<div class='error'>" + HttpUtility.HtmlEncode(error) + "</div>");
            }
            html.AppendLine("<form method='post' action='/login'>");
            html.AppendLine("<input type='hidden' name='next' value='" + HttpUtility.HtmlAttributeEncode(next) + "'>");
            html.AppendLine("<label>Логин<input name='username' autocomplete='username' required></label>");
            html.AppendLine("<label>Пароль<input type='password' name='password' autocomplete='current-password' required></label>");
            html.AppendLine("<button type='submit'>Войти</button>");
            html.AppendLine("</form>");
            html.AppendLine("<div class='note'>Базовые доступы уже созданы: <strong>admin</strong> — администратор, <strong>sp</strong> — монтажник. Дополнительные учетные записи с ролями администратора, учредителя и монтажника создает администратор внутри CRM.</div>");
            html.AppendLine("</main></div></div></body></html>");
            response.WriteHtml(200, html.ToString());
        }

        private static void Login(SimpleRequest request, SimpleResponse response)
        {
            NameValueCollection form = request.ReadForm();
            string username = Value(form["username"]);
            string password = Value(form["password"]);
            string next = SanitizeNextPath(Value(form["next"]));

            UserAccount account;
            lock (SyncRoot)
            {
                account = CloneUserAccount(FindUserAccount(username));
            }

            if (account == null || !string.Equals(account.password, password, StringComparison.Ordinal))
            {
                response.Redirect("/login?error=" + Url("Неверный логин или пароль.") + "&next=" + Url(next));
                return;
            }

            string sessionToken = Guid.NewGuid().ToString("N");
            lock (Sessions)
            {
                CleanupExpiredSessions(DateTime.UtcNow);
                Sessions[sessionToken] = new SessionInfo
                {
                    Username = account.username,
                    DisplayName = DataLabels.UserDisplayName(account),
                    Role = NormalizeAccountRole(account.role),
                    DisplayRole = DataLabels.UserRole(account.role),
                    CreatedUtc = DateTime.UtcNow
                };
            }

            Dictionary<string, string> headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            headers["Set-Cookie"] = BuildSessionCookie(sessionToken, false);
            response.Redirect(next, headers);
        }

        private static void Logout(SimpleRequest request, SimpleResponse response)
        {
            string sessionToken = request.GetCookie(SessionCookieName);
            if (!string.IsNullOrWhiteSpace(sessionToken))
            {
                lock (Sessions)
                {
                    Sessions.Remove(sessionToken);
                }
            }

            Dictionary<string, string> headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            headers["Set-Cookie"] = BuildSessionCookie(string.Empty, true);
            response.Redirect("/login?error=" + Url("Сеанс завершён."), headers);
        }

        private static void RenderHome(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            lock (SyncRoot)
            {
                string html = HomeRenderer.RenderHomePage(
                    Data,
                    Value(request.Query["q"]),
                    Value(request.Query["source"]),
                    Value(request.Query["status"]),
                    NormalizeOptionalDateOrEmpty(request.Query["date_from"]),
                    NormalizeOptionalDateOrEmpty(request.Query["date_to"]),
                    Value(request.Query["edit"]),
                    Value(request.Query["batch_edit"]),
                    Value(request.Query["cash_edit"]),
                    Value(request.Query["flash"]),
                    Value(request.Query["error"]),
                    Value(user.DisplayName),
                    Value(user.DisplayRole),
                    Value(user.Role),
                    CanViewAll(user),
                    CanEditAll(user));
                response.WriteHtml(200, html);
            }
        }

        private static void RenderJournal(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            if (!EnsureCanViewAll(response, user))
            {
                return;
            }

            lock (SyncRoot)
            {
                string html = HomeRenderer.RenderJournalPage(
                    Data,
                    NormalizeOptionalDateOrEmpty(request.Query["date_from"]),
                    NormalizeOptionalDateOrEmpty(request.Query["date_to"]),
                    Value(user.DisplayName),
                    Value(user.DisplayRole));
                response.WriteHtml(200, html);
                Data.settings.journalAttentionSeenAt = DateTime.UtcNow.ToString("o", InvariantCulture);
                Persist();
            }
        }

        private static void RenderCashSummaryPage(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            if (!EnsureCanViewAll(response, user))
            {
                return;
            }

            lock (SyncRoot)
            {
                string html = HomeRenderer.RenderCashSummaryPage(
                    Data,
                    Value(request.Query["cash_edit"]),
                    Value(request.Query["flash"]),
                    Value(request.Query["error"]),
                    NormalizeOptionalDateOrEmpty(request.Query["date_from"]),
                    NormalizeOptionalDateOrEmpty(request.Query["date_to"]),
                    Value(user.DisplayName),
                    Value(user.DisplayRole),
                    CanEditAll(user));
                response.WriteHtml(200, html);
            }
        }

        private static void RenderMaterialsPage(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            if (!EnsureCanViewAll(response, user))
            {
                return;
            }

            lock (SyncRoot)
            {
                string html = HomeRenderer.RenderMaterialsPage(
                    Data,
                    Value(request.Query["batch_edit"]),
                    Value(request.Query["flash"]),
                    Value(request.Query["error"]),
                    Value(user.DisplayName),
                    Value(user.DisplayRole),
                    CanEditAll(user));
                response.WriteHtml(200, html);
            }
        }

        private static void RenderAnalyticsPage(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            if (!EnsureCanViewAll(response, user))
            {
                return;
            }

            lock (SyncRoot)
            {
                string html = HomeRenderer.RenderAnalyticsPage(
                    Data,
                    Value(request.Query["q"]),
                    Value(request.Query["source"]),
                    Value(request.Query["status"]),
                    NormalizeOptionalDateOrEmpty(request.Query["date_from"]),
                    NormalizeOptionalDateOrEmpty(request.Query["date_to"]),
                    NormalizeOptionalDateOrEmpty(request.Query["chart_date_from"]),
                    NormalizeOptionalDateOrEmpty(request.Query["chart_date_to"]),
                    Value(user.DisplayName),
                    Value(user.DisplayRole));
                response.WriteHtml(200, html);
            }
        }

        private static void RenderAccountsPage(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            if (!EnsureCanViewAll(response, user))
            {
                return;
            }

            lock (SyncRoot)
            {
                string html = HomeRenderer.RenderAccountsPage(
                    Data,
                    Value(request.Query["flash"]),
                    Value(request.Query["error"]),
                    Value(user.Username),
                    Value(user.DisplayName),
                    Value(user.DisplayRole),
                    CanEditAll(user));
                response.WriteHtml(200, html);
            }
        }

        private static void ExportJson(SimpleResponse response, SessionInfo user)
        {
            if (!EnsureCanViewAll(response, user))
            {
                return;
            }

            lock (SyncRoot)
            {
                Dictionary<string, string> headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                headers["Content-Disposition"] = "attachment; filename=client_crm_data.json";
                response.WriteText(200, "application/json; charset=utf-8", DataStore.Serialize(Data), headers);
            }
        }

        private static void ExportPostgres(SimpleResponse response, SessionInfo user)
        {
            if (!EnsureCanViewAll(response, user))
            {
                return;
            }

            lock (SyncRoot)
            {
                Dictionary<string, string> headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                headers["Content-Disposition"] = "attachment; filename=warehouse_crm_postgres_export.sql";
                response.WriteText(200, "application/sql; charset=utf-8", BuildPostgresExportScript(Data), headers);
            }
        }

        private static void SaveSettings(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            if (!EnsureAdmin(response, user))
            {
                return;
            }

            response.Redirect("/materials?error=" + Url("Глобальные цены ручного режима отключены."));
        }

        private static void SaveUser(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            if (!EnsureAdmin(response, user))
            {
                return;
            }

            NameValueCollection form = request.ReadForm();
            string username = Value(form["username"]);
            string displayName = Value(form["displayName"]);
            string password = Value(form["password"]);
            string rawRole = Value(form["role"]);
            string role = NormalizeAccountRole(rawRole);

            if (string.IsNullOrWhiteSpace(username))
            {
                response.Redirect("/accounts?error=" + Url("Укажите логин для новой учетной записи.") + "#user-accounts");
                return;
            }

            if (username.Length < 3 || username.Length > 32 || username.Any(char.IsWhiteSpace))
            {
                response.Redirect("/accounts?error=" + Url("Логин должен содержать от 3 до 32 символов без пробелов.") + "#user-accounts");
                return;
            }

            if (string.IsNullOrWhiteSpace(displayName))
            {
                response.Redirect("/accounts?error=" + Url("Укажите имя пользователя для новой учетной записи.") + "#user-accounts");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                response.Redirect("/accounts?error=" + Url("Укажите пароль для новой учетной записи.") + "#user-accounts");
                return;
            }

            if (!IsSupportedAccountRole(rawRole))
            {
                response.Redirect("/accounts?error=" + Url("Выберите корректную роль учетной записи.") + "#user-accounts");
                return;
            }

            lock (SyncRoot)
            {
                if (FindUserAccount(username) != null)
                {
                    response.Redirect("/accounts?error=" + Url("Учетная запись с таким логином уже существует.") + "#user-accounts");
                    return;
                }

                string now = DateTime.UtcNow.ToString("o", InvariantCulture);
                UserAccount account = new UserAccount
                {
                    username = username,
                    displayName = displayName,
                    password = password,
                    role = role,
                    createdAt = now,
                    updatedAt = now
                };

                if (Data.userAccounts == null)
                {
                    Data.userAccounts = new List<UserAccount>();
                }

                Data.userAccounts.Add(account);
                AddAuditEntry(
                    user,
                    "Создание учетной записи",
                    "user",
                    account.username,
                    DataLabels.UserDisplayName(account),
                    BuildUserAccountAuditChanges(null, account));
                Persist();
            }

            response.Redirect("/accounts?flash=" + Url("Учетная запись создана.") + "#user-accounts");
        }

        private static void DeleteUser(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            if (!EnsureAdmin(response, user))
            {
                return;
            }

            NameValueCollection form = request.ReadForm();
            string username = Value(form["username"]);

            if (string.IsNullOrWhiteSpace(username))
            {
                response.Redirect("/accounts?error=" + Url("Не удалось определить учетную запись для удаления.") + "#user-accounts");
                return;
            }

            if (IsBuiltInAccount(username))
            {
                response.Redirect("/accounts?error=" + Url("Системные учетные записи admin и sp удалять нельзя.") + "#user-accounts");
                return;
            }

            if (string.Equals(username, Value(user.Username), StringComparison.OrdinalIgnoreCase))
            {
                response.Redirect("/accounts?error=" + Url("Нельзя удалить учетную запись, под которой вы сейчас вошли.") + "#user-accounts");
                return;
            }

            lock (SyncRoot)
            {
                UserAccount account = FindUserAccount(username);
                if (account == null)
                {
                    response.Redirect("/accounts?error=" + Url("Учетная запись не найдена.") + "#user-accounts");
                    return;
                }

                AddAuditEntry(
                    user,
                    "Удаление учетной записи",
                    "user",
                    account.username,
                    DataLabels.UserDisplayName(account),
                    BuildDeletedUserAccountAudit(account));
                Data.userAccounts.Remove(account);
                Persist();
            }

            RemoveSessionsForUsername(username);
            response.Redirect("/accounts?flash=" + Url("Учетная запись удалена.") + "#user-accounts");
        }

        private static void SaveAgentCash(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            if (!EnsureAdmin(response, user))
            {
                return;
            }

            NameValueCollection form = request.ReadForm();
            string entryId = Value(form["id"]);
            string agentName = Value(form["agentName"]);
            string issueDate;
            decimal amount;
            string comment = Value(form["comment"]);
            string validationError;

            if (!IsSupportedAgentName(agentName))
            {
                response.Redirect("/cash-summary?error=" + Url("Выберите категорию расхода.") + "&cash_edit=" + Url(entryId) + "#cash-stats");
                return;
            }

            if (!TryReadDateField(form["issueDate"], "Дата расхода", true, out issueDate, out validationError))
            {
                response.Redirect("/cash-summary?error=" + Url(validationError) + "&cash_edit=" + Url(entryId) + "#cash-stats");
                return;
            }

            if (!TryReadPositiveDecimalField(form["amount"], "Сумма расхода", out amount, out validationError))
            {
                response.Redirect("/cash-summary?error=" + Url(validationError) + "&cash_edit=" + Url(entryId) + "#cash-stats");
                return;
            }

            lock (SyncRoot)
            {
                AgentCashEntry entry = Data.agentCashEntries.FirstOrDefault(delegate(AgentCashEntry item)
                {
                    return item != null && string.Equals(item.id, entryId, StringComparison.OrdinalIgnoreCase);
                });

                bool isNew = entry == null;
                AgentCashEntry original = isNew ? null : CloneAgentCashEntry(entry);
                if (isNew)
                {
                    entry = new AgentCashEntry();
                    entry.id = Guid.NewGuid().ToString();
                    entry.createdAt = DateTime.UtcNow.ToString("o", InvariantCulture);
                }

                entry.agentName = agentName;
                entry.issueDate = issueDate;
                entry.amount = amount;
                entry.comment = comment;
                entry.updatedAt = DateTime.UtcNow.ToString("o", InvariantCulture);

                if (isNew)
                {
                    Data.agentCashEntries.Add(entry);
                }

                AddAuditEntry(
                    user,
                    isNew ? "Создание расхода из кассы" : "Изменение расхода из кассы",
                    "cash",
                    entry.id,
                    entry.agentName,
                    BuildAgentCashAuditChanges(original, entry));
                Persist();
            }

            response.Redirect("/cash-summary?flash=" + Url("Выдача наличных агенту сохранена.") + "#cash-stats");
        }

        private static void DeleteAgentCash(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            if (!EnsureAdmin(response, user))
            {
                return;
            }

            NameValueCollection form = request.ReadForm();
            string entryId = Value(form["id"]);

            lock (SyncRoot)
            {
                AgentCashEntry entry = Data.agentCashEntries.FirstOrDefault(delegate(AgentCashEntry item)
                {
                    return item != null && string.Equals(item.id, entryId, StringComparison.OrdinalIgnoreCase);
                });

                if (entry == null)
                {
                    response.Redirect("/cash-summary?error=" + Url("Запись выдачи наличных не найдена.") + "#cash-stats");
                    return;
                }

                AddAuditEntry(
                    user,
                    "Удаление расхода из кассы",
                    "cash",
                    entry.id,
                    entry.agentName,
                    new[]
                    {
                        "Дата: " + Value(entry.issueDate),
                        "Сумма: " + FormatMoneyValue(entry.amount),
                        "Комментарий: " + FormatTextValue(entry.comment)
                    });
                Data.agentCashEntries.Remove(entry);
                Persist();
            }

            response.Redirect("/cash-summary?flash=" + Url("Запись выдачи наличных удалена.") + "#cash-stats");
        }

        private static void SaveClient(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            NameValueCollection form = request.ReadForm();
            string clientId = Value(form["id"]);
            bool isAdmin = IsAdmin(user);
            bool isInstaller = IsInstaller(user);

            if (!isAdmin && !isInstaller)
            {
                response.Redirect("/?error=" + Url("Учредитель может только просматривать карточки клиентов.") + (string.IsNullOrWhiteSpace(clientId) ? "#client-form" : "&edit=" + Url(clientId) + "#client-form"));
                return;
            }

            lock (SyncRoot)
            {
                ClientRecord client = Data.clients.FirstOrDefault(delegate(ClientRecord item)
                {
                    return item != null && string.Equals(item.id, clientId, StringComparison.OrdinalIgnoreCase);
                });

                bool isNew = client == null;
                ClientRecord original = isNew ? null : CloneClientRecord(client);
                if (!isAdmin && isNew)
                {
                    response.Redirect("/?error=" + Url("Монтажник может менять только расход материалов и расходы объекта в существующих карточках.") + "#client-form");
                    return;
                }

                if (isNew)
                {
                    client = new ClientRecord();
                    client.id = Guid.NewGuid().ToString();
                    client.createdAt = DateTime.UtcNow.ToString("o", InvariantCulture);
                }

                string fullName = Value(form["fullName"]);
                string phone = Value(form["phone"]);
                string requestDate;
                string status = Value(form["status"]);
                string adSource = Value(form["adSource"]);
                string polyolGroup = Value(form["polyolGroup"]);
                string validationError;

                if (isAdmin && string.IsNullOrWhiteSpace(fullName))
                {
                    response.Redirect("/?error=" + Url("Укажите имя клиента.") + "&edit=" + Url(client.id) + "#client-form");
                    return;
                }

                if (isAdmin && string.IsNullOrWhiteSpace(phone))
                {
                    response.Redirect("/?error=" + Url("Укажите телефон клиента.") + "&edit=" + Url(client.id) + "#client-form");
                    return;
                }

                if (!TryReadDateField(form["requestDate"], "Дата обращения", true, out requestDate, out validationError))
                {
                    response.Redirect("/?error=" + Url(validationError) + "&edit=" + Url(client.id) + "#client-form");
                    return;
                }

                if (string.IsNullOrWhiteSpace(status))
                {
                    status = "Новый";
                }

                if (string.IsNullOrWhiteSpace(polyolGroup))
                {
                    polyolGroup = "10";
                }

                decimal legacyIsocyanateKg;
                decimal legacyIsocyanatePmKg;
                decimal legacyPolyolKg;
                decimal dealAmount = 0m;
                decimal receivedFromClient = 0m;
                decimal agentCommission = 0m;
                decimal fzpWorker1 = 0m;
                decimal fzpWorker2 = 0m;
                decimal gsmExpense;
                decimal suppliesExpense;
                decimal hotelExpense;
                decimal perDiemExpense;

                if (!TryReadNonNegativeDecimalField(form["isocyanateKg"], "Изоционат, кг", out legacyIsocyanateKg, out validationError)
                    || !TryReadNonNegativeDecimalField(form["isocyanatePmKg"], "Изоционат ПМ, кг", out legacyIsocyanatePmKg, out validationError)
                    || !TryReadNonNegativeDecimalField(form["polyolKg"], "Полиол, кг", out legacyPolyolKg, out validationError)
                    || !TryReadNonNegativeDecimalField(form["gsmExpense"], "Расходы ГСМ", out gsmExpense, out validationError)
                    || !TryReadNonNegativeDecimalField(form["suppliesExpense"], "Пленка, скотч и т.д.", out suppliesExpense, out validationError)
                    || !TryReadNonNegativeDecimalField(form["hotelExpense"], "Гостиница", out hotelExpense, out validationError)
                    || !TryReadNonNegativeDecimalField(form["perDiemExpense"], "Суточные", out perDiemExpense, out validationError))
                {
                    response.Redirect("/?error=" + Url(validationError) + "&edit=" + Url(client.id) + "#client-form");
                    return;
                }

                if (isAdmin
                    && (!TryReadNonNegativeDecimalField(form["dealAmount"], "Сумма сделки", out dealAmount, out validationError)
                        || !TryReadNonNegativeDecimalField(form["receivedFromClient"], "Получено от клиента", out receivedFromClient, out validationError)
                        || !TryReadNonNegativeDecimalField(form["agentCommission"], "Комиссия агента", out agentCommission, out validationError)
                        || !TryReadNonNegativeDecimalField(form["fzpWorker1"], "ФЗП работника 1", out fzpWorker1, out validationError)
                        || !TryReadNonNegativeDecimalField(form["fzpWorker2"], "ФЗП работника 2", out fzpWorker2, out validationError)))
                {
                    response.Redirect("/?error=" + Url(validationError) + "&edit=" + Url(client.id) + "#client-form");
                    return;
                }

                List<MaterialUsageEntry> isocyanateUsages;
                List<MaterialUsageEntry> isocyanatePmUsages;
                List<MaterialUsageEntry> polyolUsages;
                if (!TryParseMaterialUsages(
                        form,
                        "isocyanateUsage",
                        "Изоционат",
                        Value(form["isocyanateBatchId"]),
                        legacyIsocyanateKg,
                        string.Empty,
                        out isocyanateUsages,
                        out validationError)
                    || !TryParseMaterialUsages(
                        form,
                        "polyolUsage",
                        "Полиол",
                        Value(form["polyolBatchId"]),
                        legacyPolyolKg,
                        polyolGroup,
                        out polyolUsages,
                        out validationError)
                    || !TryParseMaterialUsages(
                        form,
                        "isocyanatePmUsage",
                        "Изоционат ПМ",
                        Value(form["isocyanatePmBatchId"]),
                        legacyIsocyanatePmKg,
                        string.Empty,
                        out isocyanatePmUsages,
                        out validationError))
                {
                    response.Redirect("/?error=" + Url(validationError) + "&edit=" + Url(client.id) + "#client-form");
                    return;
                }

                decimal isocyanateKg = isocyanateUsages.Sum(delegate(MaterialUsageEntry entry) { return entry.quantityKg; });
                decimal isocyanatePmKg = isocyanatePmUsages.Sum(delegate(MaterialUsageEntry entry) { return entry.quantityKg; });
                decimal polyolKg = polyolUsages.Sum(delegate(MaterialUsageEntry entry) { return entry.quantityKg; });

                validationError = ValidateMaterialUsages("Изоционат", "isocyanate", isocyanateUsages, client.id);
                if (!string.IsNullOrWhiteSpace(validationError))
                {
                    response.Redirect("/?error=" + Url(validationError) + "&edit=" + Url(client.id) + "#client-form");
                    return;
                }

                validationError = ValidateMaterialUsages("Изоционат ПМ", "isocyanate_pm", isocyanatePmUsages, client.id);
                if (!string.IsNullOrWhiteSpace(validationError))
                {
                    response.Redirect("/?error=" + Url(validationError) + "&edit=" + Url(client.id) + "#client-form");
                    return;
                }

                validationError = ValidateMaterialUsages("Полиол", "polyol", polyolUsages, client.id);
                if (!string.IsNullOrWhiteSpace(validationError))
                {
                    response.Redirect("/?error=" + Url(validationError) + "&edit=" + Url(client.id) + "#client-form");
                    return;
                }

                polyolGroup = ResolveClientPolyolGroup(polyolUsages, polyolGroup);

                if (isAdmin)
                {
                    client.fullName = fullName;
                    client.phone = phone;
                    client.email = Value(form["email"]);
                    client.adSource = adSource;
                    client.requestDate = requestDate;
                    client.dealAmount = dealAmount;
                    client.status = status;
                    client.comment = Value(form["comment"]);
                    client.receivedFromClient = receivedFromClient;
                    client.agentCommission = agentCommission;
                    client.fzpWorker1 = fzpWorker1;
                    client.fzpWorker2 = fzpWorker2;
                }
                client.gsmExpense = gsmExpense;
                client.suppliesExpense = suppliesExpense;
                client.hotelExpense = hotelExpense;
                client.perDiemExpense = perDiemExpense;
                client.isocyanateKg = isocyanateKg;
                client.isocyanatePmKg = isocyanatePmKg;
                client.polyolKg = polyolKg;
                client.fillingKg = 0m;
                client.polyolGroup = polyolGroup;
                client.isocyanateUsages = CloneMaterialUsages(isocyanateUsages);
                client.isocyanatePmUsages = CloneMaterialUsages(isocyanatePmUsages);
                client.polyolUsages = CloneMaterialUsages(polyolUsages);
                client.isocyanateBatchId = isocyanateUsages.Count == 1 ? Value(isocyanateUsages[0].batchId) : string.Empty;
                client.isocyanatePmBatchId = isocyanatePmUsages.Count == 1 ? Value(isocyanatePmUsages[0].batchId) : string.Empty;
                client.polyolBatchId = polyolUsages.Count == 1 ? Value(polyolUsages[0].batchId) : string.Empty;
                client.fillingBatchId = string.Empty;
                client.updatedAt = DateTime.UtcNow.ToString("o", InvariantCulture);

                if (isNew)
                {
                    Data.clients.Add(client);
                }

                AddAuditEntry(
                    user,
                    isNew ? "Создание клиента" : "Изменение клиента",
                    "client",
                    client.id,
                    ResolveClientTitle(client),
                    BuildClientAuditChanges(original, client));
                Persist();
                response.Redirect("/?flash=" + Url(isAdmin ? "Карточка клиента сохранена." : "Расход материалов и расходы объекта обновлены."));
            }
        }

        private static void DeleteClient(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            if (!EnsureAdmin(response, user))
            {
                return;
            }

            NameValueCollection form = request.ReadForm();
            string clientId = Value(form["id"]);

            lock (SyncRoot)
            {
                ClientRecord client = Data.clients.FirstOrDefault(delegate(ClientRecord item)
                {
                    return item != null && string.Equals(item.id, clientId, StringComparison.OrdinalIgnoreCase);
                });

                if (client == null)
                {
                    response.Redirect("/?error=" + Url("Клиент не найден."));
                    return;
                }

                AddAuditEntry(
                    user,
                    "Удаление клиента",
                    "client",
                    client.id,
                    ResolveClientTitle(client),
                    new[]
                    {
                        "Телефон: " + FormatTextValue(client.phone),
                        "Дата обращения: " + FormatTextValue(client.requestDate)
                    });
                Data.clients.Remove(client);
                Persist();
                response.Redirect("/?flash=" + Url("Клиент удален. Расход по партиям снят автоматически."));
            }
        }

        private static void SaveBatch(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            if (!EnsureAdmin(response, user))
            {
                return;
            }

            NameValueCollection form = request.ReadForm();
            string batchId = Value(form["id"]);

            lock (SyncRoot)
            {
                MaterialBatch batch = Data.batches.FirstOrDefault(delegate(MaterialBatch item)
                {
                    return item != null && string.Equals(item.id, batchId, StringComparison.OrdinalIgnoreCase);
                });

                bool isNew = batch == null;
                MaterialBatch original = isNew ? null : CloneMaterialBatch(batch);
                if (isNew)
                {
                    batch = new MaterialBatch();
                    batch.id = Guid.NewGuid().ToString();
                    batch.createdAt = DateTime.UtcNow.ToString("o", InvariantCulture);
                }

                string materialType = Value(form["materialType"]);
                string batchName = Value(form["batchName"]);
                string receiptDate;
                decimal quantityKg;
                decimal costPerKg;
                decimal cashExpense;
                string polyolGroup = Value(form["polyolGroup"]);
                string validationError;

                if (materialType != "isocyanate" && materialType != "isocyanate_pm" && materialType != "polyol")
                {
                    response.Redirect("/materials?error=" + Url("Выберите корректный тип материала.") + "&batch_edit=" + Url(batch.id) + "#batch-form");
                    return;
                }

                if (string.IsNullOrWhiteSpace(batchName))
                {
                    response.Redirect("/materials?error=" + Url("Укажите название или номер партии.") + "&batch_edit=" + Url(batch.id) + "#batch-form");
                    return;
                }

                if (!TryReadDateField(form["receiptDate"], "Дата прихода", true, out receiptDate, out validationError)
                    || !TryReadPositiveDecimalField(form["quantityKg"], "Количество партии", out quantityKg, out validationError)
                    || !TryReadNonNegativeDecimalField(form["costPerKg"], "Цена партии", out costPerKg, out validationError)
                    || !TryReadNonNegativeDecimalField(form["cashExpense"], "Оплачено из кассы", out cashExpense, out validationError))
                {
                    response.Redirect("/materials?error=" + Url(validationError) + "&batch_edit=" + Url(batch.id) + "#batch-form");
                    return;
                }

                if (materialType == "polyol" && !IsSupportedPolyolGroupValue(polyolGroup))
                {
                    response.Redirect("/materials?error=" + Url("Выберите корректную группу полиола.") + "&batch_edit=" + Url(batch.id) + "#batch-form");
                    return;
                }

                bool isTransferBatch = !isNew && Calculations.IsBatchReferencedByPolyolTransfer(Data, batch.id);
                if (isTransferBatch)
                {
                    if (!string.Equals(batch.materialType, materialType, StringComparison.OrdinalIgnoreCase))
                    {
                        response.Redirect("/materials?error=" + Url("Партия участвует в переносе полиола, поэтому менять тип материала нельзя.") + "&batch_edit=" + Url(batch.id) + "#batch-form");
                        return;
                    }

                    string currentGroup = Value(batch.polyolGroup);
                    string nextGroup = materialType == "polyol" ? Value(polyolGroup) : string.Empty;
                    if (!string.Equals(currentGroup, nextGroup, StringComparison.OrdinalIgnoreCase))
                    {
                        response.Redirect("/materials?error=" + Url("Партия участвует в переносе полиола, поэтому менять группу полиола нельзя.") + "&batch_edit=" + Url(batch.id) + "#batch-form");
                        return;
                    }
                }

                decimal usedKg = 0m;
                decimal incomingKg = 0m;
                decimal adjustmentKg = 0m;
                if (!isNew)
                {
                    Dictionary<string, BatchBalance> balances = Calculations.BuildBatchBalances(Data, null);
                    if (balances.ContainsKey(batch.id))
                    {
                        usedKg = balances[batch.id].usedKg;
                        incomingKg = balances[batch.id].incomingKg;
                        adjustmentKg = balances[batch.id].adjustmentKg;
                    }
                }

                decimal requiredBaseKg = Math.Max(0m, usedKg - incomingKg - adjustmentKg);
                if (quantityKg < requiredBaseKg)
                {
                    response.Redirect("/materials?error=" + Url("Нельзя уменьшить приход партии ниже доступного минимума: " + requiredBaseKg.ToString("0.##", InvariantCulture) + " кг.") + "&batch_edit=" + Url(batch.id) + "#batch-form");
                    return;
                }

                batch.materialType = materialType;
                batch.batchName = batchName;
                batch.supplier = Value(form["supplier"]);
                batch.receiptDate = receiptDate;
                batch.polyolGroup = materialType == "polyol" ? (string.IsNullOrWhiteSpace(polyolGroup) ? "10" : polyolGroup) : string.Empty;
                batch.quantityKg = quantityKg;
                batch.costPerKg = costPerKg;
                batch.cashExpense = cashExpense;
                batch.comment = Value(form["comment"]);
                batch.updatedAt = DateTime.UtcNow.ToString("o", InvariantCulture);

                if (isNew)
                {
                    Data.batches.Add(batch);
                }

                AddAuditEntry(
                    user,
                    isNew ? "Создание партии" : "Изменение партии",
                    "batch",
                    batch.id,
                    ResolveBatchTitle(batch),
                    BuildBatchAuditChanges(original, batch));
                Persist();
                response.Redirect("/materials?flash=" + Url("Партия сохранена и доступна в карточках клиентов.") + "#batch-form");
            }
        }

        private static void SavePolyolTransfer(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            if (!EnsureAdmin(response, user))
            {
                return;
            }

            NameValueCollection form = request.ReadForm();
            string sourceBatchId = Value(form["sourceBatchId"]);
            string targetBatchId = Value(form["targetBatchId"]);
            string targetPolyolGroup = Value(form["targetPolyolGroup"]);
            string targetBatchName = Value(form["targetBatchName"]);
            string comment = Value(form["comment"]);
            string transferDate;
            decimal quantityKg;
            string validationError;

            if (!TryReadDateField(form["transferDate"], "Дата переноса", true, out transferDate, out validationError)
                || !TryReadPositiveDecimalField(form["quantityKg"], "Количество переноса", out quantityKg, out validationError))
            {
                response.Redirect("/materials?error=" + Url(validationError) + "#polyol-transfer");
                return;
            }

            if (!IsSupportedPolyolGroupValue(targetPolyolGroup))
            {
                response.Redirect("/materials?error=" + Url("Выберите корректную целевую группу полиола.") + "#polyol-transfer");
                return;
            }

            lock (SyncRoot)
            {
                MaterialBatch sourceBatch = Calculations.FindBatch(Data, sourceBatchId);
                MaterialBatch existingTargetBatch = Calculations.FindBatch(Data, targetBatchId);
                if (sourceBatch == null)
                {
                    response.Redirect("/materials?error=" + Url("Исходная партия полиола не найдена.") + "#polyol-transfer");
                    return;
                }

                if (!string.Equals(sourceBatch.materialType, "polyol", StringComparison.OrdinalIgnoreCase))
                {
                    response.Redirect("/materials?error=" + Url("Для переноса между группами можно выбрать только партию полиола.") + "#polyol-transfer");
                    return;
                }

                if (!string.IsNullOrWhiteSpace(targetBatchId))
                {
                    if (existingTargetBatch == null)
                    {
                        response.Redirect("/materials?error=" + Url("Выбранная целевая партия не найдена.") + "#polyol-transfer");
                        return;
                    }

                    if (!string.Equals(existingTargetBatch.materialType, "polyol", StringComparison.OrdinalIgnoreCase))
                    {
                        response.Redirect("/materials?error=" + Url("Целевая партия должна быть полиолом.") + "#polyol-transfer");
                        return;
                    }

                    if (string.Equals(sourceBatch.id, existingTargetBatch.id, StringComparison.OrdinalIgnoreCase))
                    {
                        response.Redirect("/materials?error=" + Url("Исходная и целевая партия должны отличаться.") + "#polyol-transfer");
                        return;
                    }
                }
                else if (!IsSupportedPolyolGroupValue(targetPolyolGroup))
                {
                    response.Redirect("/materials?error=" + Url("Выберите корректную целевую группу полиола.") + "#polyol-transfer");
                    return;
                }

                decimal availableKg = Calculations.GetBatchAvailableKg(Data, sourceBatch.id, null);
                if (quantityKg > availableKg)
                {
                    response.Redirect("/materials?error=" + Url("В исходной партии доступно только " + availableKg.ToString("0.##", InvariantCulture) + " кг.") + "#polyol-transfer");
                    return;
                }

                string now = DateTime.UtcNow.ToString("o", InvariantCulture);
                bool useExistingTargetBatch = existingTargetBatch != null;
                MaterialBatch targetBatch;
                if (useExistingTargetBatch)
                {
                    targetBatch = existingTargetBatch;
                }
                else
                {
                    string normalizedBatchName = string.IsNullOrWhiteSpace(targetBatchName)
                        ? BuildPolyolTransferBatchName(sourceBatch, targetPolyolGroup, transferDate)
                        : targetBatchName;
                    targetBatch = new MaterialBatch
                    {
                        id = Guid.NewGuid().ToString(),
                        materialType = "polyol",
                        batchName = normalizedBatchName,
                        supplier = sourceBatch.supplier,
                        receiptDate = transferDate,
                        polyolGroup = targetPolyolGroup,
                        quantityKg = quantityKg,
                        costPerKg = sourceBatch.costPerKg,
                        cashExpense = 0m,
                        comment = BuildPolyolTransferBatchComment(sourceBatch, comment),
                        createdAt = now,
                        updatedAt = now
                    };
                    Data.batches.Add(targetBatch);
                }

                PolyolTransferEntry transfer = new PolyolTransferEntry
                {
                    id = Guid.NewGuid().ToString(),
                    sourceBatchId = sourceBatch.id,
                    targetBatchId = targetBatch.id,
                    targetExistingBatch = useExistingTargetBatch,
                    sourcePolyolGroup = sourceBatch.polyolGroup,
                    targetPolyolGroup = targetBatch.polyolGroup,
                    transferDate = transferDate,
                    quantityKg = quantityKg,
                    comment = comment,
                    createdAt = now,
                    updatedAt = now
                };

                Data.polyolTransfers.Add(transfer);
                AddAuditEntry(
                    user,
                    "Перенос полиола между группами",
                    "polyol_transfer",
                    transfer.id,
                    BuildPolyolTransferTitle(sourceBatch, targetBatch),
                    BuildPolyolTransferAuditChanges(transfer, sourceBatch, targetBatch));
                Persist();
            }

            response.Redirect("/materials?flash=" + Url(!string.IsNullOrWhiteSpace(targetBatchId)
                ? "Полиол перенесен в выбранную существующую партию."
                : "Полиол перенесен в новую группу и добавлен как отдельная партия.") + "#polyol-transfer");
        }

        private static void DeletePolyolTransfer(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            if (!EnsureAdmin(response, user))
            {
                return;
            }

            NameValueCollection form = request.ReadForm();
            string transferId = Value(form["id"]);
            bool targetExistingBatch = false;

            lock (SyncRoot)
            {
                PolyolTransferEntry transfer = Calculations.FindPolyolTransfer(Data, transferId);
                if (transfer == null)
                {
                    response.Redirect("/materials?error=" + Url("Перенос полиола не найден.") + "#polyol-transfer");
                    return;
                }

                targetExistingBatch = transfer.targetExistingBatch;
                MaterialBatch targetBatch = Calculations.FindBatch(Data, transfer.targetBatchId);
                MaterialBatch sourceBatch = Calculations.FindBatch(Data, transfer.sourceBatchId);
                if (targetBatch != null)
                {
                    Dictionary<string, BatchBalance> balances = Calculations.BuildBatchBalances(Data, null);
                    BatchBalance balance;
                    if (transfer.targetExistingBatch)
                    {
                        if (balances.TryGetValue(targetBatch.id, out balance) && balance.remainingKg < transfer.quantityKg)
                        {
                            response.Redirect("/materials?error=" + Url("Нельзя удалить перенос: в целевой партии уже используется количество, зависящее от этого переноса.") + "#polyol-transfer");
                            return;
                        }
                    }
                    else if (balances.TryGetValue(targetBatch.id, out balance) && balance.usedKg > 0m)
                    {
                        response.Redirect("/materials?error=" + Url("Нельзя удалить перенос: целевая партия уже использована в клиентах или в следующих переносах.") + "#polyol-transfer");
                        return;
                    }
                }

                AddAuditEntry(
                    user,
                    "Удаление переноса полиола",
                    "polyol_transfer",
                    transfer.id,
                    BuildPolyolTransferTitle(sourceBatch, targetBatch),
                    BuildPolyolTransferAuditChanges(transfer, sourceBatch, targetBatch));
                Data.polyolTransfers.Remove(transfer);
                if (!transfer.targetExistingBatch && targetBatch != null)
                {
                    Data.batches.Remove(targetBatch);
                }
                Persist();
            }

            response.Redirect("/materials?flash=" + Url(targetExistingBatch
                ? "Перенос полиола удален."
                : "Перенос полиола удален, а созданная целевая партия убрана со склада.") + "#polyol-transfer");
        }

        private static void SaveStockAdjustment(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            if (!EnsureAdmin(response, user))
            {
                return;
            }

            NameValueCollection form = request.ReadForm();
            string adjustmentType = Value(form["adjustmentType"]);
            string batchId = Value(form["batchId"]);
            string operationDate;
            string validationError;

            if (!TryReadDateField(form["operationDate"], "Дата операции", true, out operationDate, out validationError))
            {
                response.Redirect("/materials?error=" + Url(validationError) + "#stock-inventory");
                return;
            }

            if (adjustmentType != "writeoff" && adjustmentType != "inventory")
            {
                response.Redirect("/materials?error=" + Url("Выберите корректный тип складской операции.") + "#stock-inventory");
                return;
            }

            lock (SyncRoot)
            {
                MaterialBatch batch = Calculations.FindBatch(Data, batchId);
                if (batch == null)
                {
                    response.Redirect("/materials?error=" + Url("Выберите существующую партию для инвентаризации.") + "#stock-inventory");
                    return;
                }

                Dictionary<string, BatchBalance> balances = Calculations.BuildBatchBalances(Data, null);
                BatchBalance balance = balances.ContainsKey(batch.id)
                    ? balances[batch.id]
                    : new BatchBalance
                    {
                        totalKg = batch.quantityKg,
                        remainingKg = batch.quantityKg
                    };

                decimal previousRemainingKg = balance.remainingKg;
                decimal quantityKg;
                decimal deltaKg;
                decimal resultingRemainingKg;

                if (string.Equals(adjustmentType, "inventory", StringComparison.OrdinalIgnoreCase))
                {
                    decimal actualRemainingKg;
                    if (!TryReadNonNegativeDecimalField(form["actualRemainingKg"], "Фактический остаток", out actualRemainingKg, out validationError))
                    {
                        response.Redirect("/materials?error=" + Url(validationError) + "#stock-inventory");
                        return;
                    }

                    deltaKg = actualRemainingKg - previousRemainingKg;
                    if (deltaKg == 0m)
                    {
                        response.Redirect("/materials?error=" + Url("Инвентаризация не изменила остаток партии. Укажите фактический остаток, отличный от текущего.") + "#stock-inventory");
                        return;
                    }

                    quantityKg = actualRemainingKg;
                    resultingRemainingKg = actualRemainingKg;
                }
                else
                {
                    decimal writeoffKg;
                    if (!TryReadPositiveDecimalField(form["writeoffKg"], "Списание отходов, кг", out writeoffKg, out validationError))
                    {
                        response.Redirect("/materials?error=" + Url(validationError) + "#stock-inventory");
                        return;
                    }

                    if (writeoffKg > previousRemainingKg)
                    {
                        response.Redirect("/materials?error=" + Url("В партии доступно только " + previousRemainingKg.ToString("0.##", InvariantCulture) + " кг. Списать больше нельзя.") + "#stock-inventory");
                        return;
                    }

                    quantityKg = writeoffKg;
                    deltaKg = -writeoffKg;
                    resultingRemainingKg = previousRemainingKg - writeoffKg;
                }

                string now = DateTime.UtcNow.ToString("o", InvariantCulture);
                StockAdjustmentEntry entry = new StockAdjustmentEntry
                {
                    id = Guid.NewGuid().ToString(),
                    batchId = batch.id,
                    adjustmentType = adjustmentType,
                    operationDate = operationDate,
                    quantityKg = quantityKg,
                    deltaKg = deltaKg,
                    previousRemainingKg = previousRemainingKg,
                    resultingRemainingKg = resultingRemainingKg,
                    comment = Value(form["comment"]),
                    createdAt = now,
                    updatedAt = now
                };

                Data.stockAdjustments.Add(entry);
                AddAuditEntry(
                    user,
                    string.Equals(adjustmentType, "inventory", StringComparison.OrdinalIgnoreCase) ? "Инвентаризация склада" : "Списание отходов со склада",
                    "stock_adjustment",
                    entry.id,
                    BuildStockAdjustmentTitle(entry, batch),
                    BuildStockAdjustmentAuditChanges(entry, batch));
                Persist();
            }

            response.Redirect("/materials?flash=" + Url(adjustmentType == "inventory"
                ? "Инвентаризация проведена, остаток партии обновлен."
                : "Списание отходов проведено, остаток партии уменьшен.") + "#stock-inventory");
        }

        private static void DeleteStockAdjustment(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            if (!EnsureAdmin(response, user))
            {
                return;
            }

            NameValueCollection form = request.ReadForm();
            string adjustmentId = Value(form["id"]);

            lock (SyncRoot)
            {
                StockAdjustmentEntry entry = Calculations.FindStockAdjustment(Data, adjustmentId);
                if (entry == null)
                {
                    response.Redirect("/materials?error=" + Url("Запись инвентаризации не найдена.") + "#stock-inventory");
                    return;
                }

                MaterialBatch batch = Calculations.FindBatch(Data, entry.batchId);
                if (batch != null)
                {
                    Dictionary<string, BatchBalance> balances = Calculations.BuildBatchBalances(Data, null);
                    BatchBalance balance = balances.ContainsKey(batch.id)
                        ? balances[batch.id]
                        : new BatchBalance
                        {
                            totalKg = batch.quantityKg,
                            remainingKg = batch.quantityKg
                        };
                    decimal remainingAfterDelete = balance.remainingKg - entry.deltaKg;
                    if (remainingAfterDelete < 0m)
                    {
                        response.Redirect("/materials?error=" + Url("Нельзя удалить запись: после отката корректировки остаток партии станет отрицательным.") + "#stock-inventory");
                        return;
                    }
                }

                AddAuditEntry(
                    user,
                    "Удаление складской корректировки",
                    "stock_adjustment",
                    entry.id,
                    BuildStockAdjustmentTitle(entry, batch),
                    BuildStockAdjustmentAuditChanges(entry, batch));
                Data.stockAdjustments.Remove(entry);
                Persist();
            }

            response.Redirect("/materials?flash=" + Url("Запись инвентаризации удалена.") + "#stock-inventory");
        }

        private static void DeleteBatch(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            if (!EnsureAdmin(response, user))
            {
                return;
            }

            NameValueCollection form = request.ReadForm();
            string batchId = Value(form["id"]);
            string deletePassword = Value(form["batchDeletePassword"]);

            lock (SyncRoot)
            {
                UserAccount account = FindUserAccount(user != null ? user.Username : string.Empty);
                if (account == null)
                {
                    response.Redirect("/materials?error=" + Url("Текущая учетная запись не найдена. Войдите заново.") + "#batches-table");
                    return;
                }

                if (string.IsNullOrWhiteSpace(deletePassword))
                {
                    response.Redirect("/materials?error=" + Url("Введите пароль текущей учетной записи для удаления партии.") + "#batches-table");
                    return;
                }

                if (!string.Equals(account.password, deletePassword, StringComparison.Ordinal))
                {
                    response.Redirect("/materials?error=" + Url("Пароль подтверждения указан неверно.") + "#batches-table");
                    return;
                }

                MaterialBatch batch = Data.batches.FirstOrDefault(delegate(MaterialBatch item)
                {
                    return item != null && string.Equals(item.id, batchId, StringComparison.OrdinalIgnoreCase);
                });

                if (batch == null)
                {
                    response.Redirect("/materials?error=" + Url("Партия не найдена.") + "#batches-table");
                    return;
                }

                Dictionary<string, BatchBalance> balances = Calculations.BuildBatchBalances(Data, null);
                if (balances.ContainsKey(batch.id) && balances[batch.id].usedKg > 0m)
                {
                    response.Redirect("/materials?error=" + Url("Партия уже использована в клиентских карточках и не может быть удалена.") + "#batches-table");
                    return;
                }

                if (Calculations.IsBatchReferencedByPolyolTransfer(Data, batch.id))
                {
                    response.Redirect("/materials?error=" + Url("Партия участвует в переносе полиола. Сначала удалите соответствующий перенос.") + "#polyol-transfer");
                    return;
                }

                if (Calculations.IsBatchReferencedByStockAdjustment(Data, batch.id))
                {
                    response.Redirect("/materials?error=" + Url("По партии уже есть списание отходов или инвентаризация. Сначала удалите соответствующие записи.") + "#stock-inventory");
                    return;
                }

                AddAuditEntry(
                    user,
                    "Удаление партии",
                    "batch",
                    batch.id,
                    ResolveBatchTitle(batch),
                    new[]
                    {
                        "Количество: " + FormatNumberValue(batch.quantityKg) + " кг",
                        "Цена: " + FormatMoneyValue(batch.costPerKg)
                    });
                Data.batches.Remove(batch);
                Persist();
                response.Redirect("/materials?flash=" + Url("Партия удалена.") + "#batches-table");
            }
        }

        private static void ImportJson(SimpleRequest request, SimpleResponse response, SessionInfo user)
        {
            if (!EnsureAdmin(response, user))
            {
                return;
            }

            string json = request.ReadImportedJson();
            if (string.IsNullOrWhiteSpace(json))
            {
                response.Redirect("/?error=" + Url("Файл импорта пустой или не распознан."));
                return;
            }

            lock (SyncRoot)
            {
                try
                {
                    Data = DataStore.Deserialize(json);
                    AddAuditEntry(
                        user,
                        "Импорт базы",
                        "import",
                        "client_crm_data.json",
                        "Импорт JSON",
                        new[]
                        {
                            "Клиентов: " + Data.clients.Count.ToString(RuCulture),
                            "Партий: " + Data.batches.Count.ToString(RuCulture)
                        });
                    Persist();
                    response.Redirect("/?flash=" + Url("JSON импортирован. База обновлена."));
                }
                catch (Exception ex)
                {
                    response.Redirect("/?error=" + Url("Не удалось импортировать JSON: " + ex.Message));
                }
            }
        }

        private static bool RequireAuthenticatedUser(SimpleRequest request, SimpleResponse response, out SessionInfo user)
        {
            if (TryGetAuthenticatedUser(request, out user))
            {
                return true;
            }

            string next = "/login?next=" + Url(SanitizeNextPath(request.RawUrl));
            string sessionToken = request.GetCookie(SessionCookieName);
            if (string.IsNullOrWhiteSpace(sessionToken))
            {
                response.Redirect(next);
                return false;
            }

            Dictionary<string, string> headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            headers["Set-Cookie"] = BuildSessionCookie(string.Empty, true);
            response.Redirect(next, headers);
            return false;
        }

        private static bool TryGetAuthenticatedUser(SimpleRequest request, out SessionInfo user)
        {
            user = null;
            string sessionToken = request.GetCookie(SessionCookieName);
            if (string.IsNullOrWhiteSpace(sessionToken))
            {
                return false;
            }

            SessionInfo storedSession;
            lock (Sessions)
            {
                CleanupExpiredSessions(DateTime.UtcNow);
                if (!Sessions.TryGetValue(sessionToken, out storedSession) || storedSession == null)
                {
                    return false;
                }

                if (DateTime.UtcNow - storedSession.CreatedUtc > SessionLifetime)
                {
                    Sessions.Remove(sessionToken);
                    return false;
                }
            }

            UserAccount account;
            lock (SyncRoot)
            {
                account = CloneUserAccount(FindUserAccount(storedSession.Username));
            }

            if (account == null)
            {
                lock (Sessions)
                {
                    Sessions.Remove(sessionToken);
                }

                return false;
            }

            string normalizedRole = NormalizeAccountRole(account.role);
            string displayRole = DataLabels.UserRole(account.role);
            string displayName = DataLabels.UserDisplayName(account);
            user = new SessionInfo
            {
                Username = account.username,
                DisplayName = displayName,
                Role = normalizedRole,
                DisplayRole = displayRole,
                CreatedUtc = storedSession.CreatedUtc
            };

            if (!string.Equals(storedSession.Role, normalizedRole, StringComparison.OrdinalIgnoreCase)
                || !string.Equals(storedSession.DisplayRole, displayRole, StringComparison.Ordinal)
                || !string.Equals(storedSession.DisplayName, displayName, StringComparison.Ordinal))
            {
                lock (Sessions)
                {
                    SessionInfo sessionToUpdate;
                    if (Sessions.TryGetValue(sessionToken, out sessionToUpdate) && sessionToUpdate != null)
                    {
                        sessionToUpdate.Username = account.username;
                        sessionToUpdate.DisplayName = displayName;
                        sessionToUpdate.Role = normalizedRole;
                        sessionToUpdate.DisplayRole = displayRole;
                    }
                }
            }

            return true;
        }

        private static bool EnsureAdmin(SimpleResponse response, SessionInfo user)
        {
            if (IsAdmin(user))
            {
                return true;
            }

            response.Redirect("/?error=" + Url("Доступ разрешён только администратору."));
            return false;
        }

        private static bool EnsureCanViewAll(SimpleResponse response, SessionInfo user)
        {
            if (CanViewAll(user))
            {
                return true;
            }

            response.Redirect("/?error=" + Url("Доступ разрешён только администратору или учредителю."));
            return false;
        }

        private static bool IsAdmin(SessionInfo user)
        {
            return user != null && string.Equals(user.Role, RoleAdmin, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsFounder(SessionInfo user)
        {
            return user != null && string.Equals(user.Role, RoleFounder, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsInstaller(SessionInfo user)
        {
            return user != null && string.Equals(user.Role, RoleInstaller, StringComparison.OrdinalIgnoreCase);
        }

        private static bool CanViewAll(SessionInfo user)
        {
            return IsAdmin(user) || IsFounder(user);
        }

        private static bool CanEditAll(SessionInfo user)
        {
            return IsAdmin(user);
        }

        private static void CleanupExpiredSessions(DateTime utcNow)
        {
            List<string> expiredTokens = Sessions
                .Where(delegate(KeyValuePair<string, SessionInfo> pair)
                {
                    return pair.Value == null || utcNow - pair.Value.CreatedUtc > SessionLifetime;
                })
                .Select(delegate(KeyValuePair<string, SessionInfo> pair) { return pair.Key; })
                .ToList();

            foreach (string expiredToken in expiredTokens)
            {
                Sessions.Remove(expiredToken);
            }
        }

        private static string BuildSessionCookie(string token, bool expired)
        {
            if (expired)
            {
                return SessionCookieName + "=; Path=/; HttpOnly; SameSite=Lax; Expires=Thu, 01 Jan 1970 00:00:00 GMT";
            }

            return SessionCookieName + "=" + token + "; Path=/; HttpOnly; SameSite=Lax";
        }

        private static string SanitizeNextPath(string next)
        {
            string value = Value(next);
            if (string.IsNullOrWhiteSpace(value) || !value.StartsWith("/", StringComparison.Ordinal) || value.StartsWith("//", StringComparison.Ordinal))
            {
                return "/";
            }

            return value;
        }

        private static string ValidateBatchSelection(string label, string expectedMaterialType, string expectedPolyolGroup, string batchId, decimal quantityKg, string clientId)
        {
            if (quantityKg <= 0m)
            {
                return string.Empty;
            }

            if (string.IsNullOrWhiteSpace(batchId))
            {
                return label + ": выберите партию.";
            }

            MaterialBatch batch = Calculations.FindBatch(Data, batchId);
            if (batch == null)
            {
                return label + ": выбранная партия не найдена.";
            }

            if (!string.Equals(batch.materialType, expectedMaterialType, StringComparison.OrdinalIgnoreCase))
            {
                return label + ": партия относится к другому типу материала.";
            }

            if (string.Equals(expectedMaterialType, "polyol", StringComparison.OrdinalIgnoreCase)
                && !string.IsNullOrWhiteSpace(expectedPolyolGroup)
                && !string.Equals(Value(batch.polyolGroup), expectedPolyolGroup, StringComparison.OrdinalIgnoreCase))
            {
                return label + ": выберите партию из группы полиола " + expectedPolyolGroup + ".";
            }

            decimal available = Calculations.GetBatchAvailableKg(Data, batchId, clientId);
            if (quantityKg > available)
            {
                return label + ": на выбранной партии доступно только " + available.ToString("0.##", InvariantCulture) + " кг.";
            }

            return string.Empty;
        }

        private static string ValidateMaterialUsages(string label, string expectedMaterialType, List<MaterialUsageEntry> usages, string clientId)
        {
            Dictionary<string, decimal> totalsByBatch = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            foreach (MaterialUsageEntry usage in usages.Where(delegate(MaterialUsageEntry entry)
            {
                return entry != null && entry.quantityKg > 0m;
            }))
            {
                if (string.IsNullOrWhiteSpace(usage.batchId))
                {
                    return label + ": выберите партию в каждой заполненной строке.";
                }

                MaterialBatch batch = Calculations.FindBatch(Data, usage.batchId);
                if (batch == null)
                {
                    return label + ": выбранная партия не найдена.";
                }

                if (!string.Equals(batch.materialType, expectedMaterialType, StringComparison.OrdinalIgnoreCase))
                {
                    return label + ": партия относится к другому типу материала.";
                }

                if (!totalsByBatch.ContainsKey(usage.batchId))
                {
                    totalsByBatch[usage.batchId] = 0m;
                }

                totalsByBatch[usage.batchId] += usage.quantityKg;
            }

            foreach (KeyValuePair<string, decimal> pair in totalsByBatch)
            {
                decimal available = Calculations.GetBatchAvailableKg(Data, pair.Key, clientId);
                if (pair.Value > available)
                {
                    return label + ": на выбранной партии доступно только " + available.ToString("0.##", InvariantCulture) + " кг.";
                }
            }

            return string.Empty;
        }

        private static void Persist()
        {
            DataStore.Save(Data);
        }

        private static UserAccount FindUserAccount(string username)
        {
            if (Data == null || Data.userAccounts == null || string.IsNullOrWhiteSpace(username))
            {
                return null;
            }

            return Data.userAccounts.FirstOrDefault(delegate(UserAccount item)
            {
                return item != null && string.Equals(item.username, username, StringComparison.OrdinalIgnoreCase);
            });
        }

        private static UserAccount CloneUserAccount(UserAccount source)
        {
            if (source == null)
            {
                return null;
            }

            return new UserAccount
            {
                username = source.username,
                displayName = source.displayName,
                password = source.password,
                role = source.role,
                createdAt = source.createdAt,
                updatedAt = source.updatedAt
            };
        }

        private static bool IsSupportedAccountRole(string role)
        {
            return string.Equals(role, RoleAdmin, StringComparison.OrdinalIgnoreCase)
                || string.Equals(role, RoleFounder, StringComparison.OrdinalIgnoreCase)
                || string.Equals(role, RoleInstaller, StringComparison.OrdinalIgnoreCase);
        }

        private static string NormalizeAccountRole(string role)
        {
            string value = Value(role);
            if (string.Equals(value, RoleAdmin, StringComparison.OrdinalIgnoreCase))
            {
                return RoleAdmin;
            }

            if (string.Equals(value, RoleFounder, StringComparison.OrdinalIgnoreCase))
            {
                return RoleFounder;
            }

            return RoleInstaller;
        }

        private static bool IsBuiltInAccount(string username)
        {
            return string.Equals(username, "admin", StringComparison.OrdinalIgnoreCase)
                || string.Equals(username, "sp", StringComparison.OrdinalIgnoreCase);
        }

        private static void RemoveSessionsForUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return;
            }

            lock (Sessions)
            {
                List<string> tokens = Sessions
                    .Where(delegate(KeyValuePair<string, SessionInfo> pair)
                    {
                        return pair.Value != null && string.Equals(pair.Value.Username, username, StringComparison.OrdinalIgnoreCase);
                    })
                    .Select(delegate(KeyValuePair<string, SessionInfo> pair)
                    {
                        return pair.Key;
                    })
                    .ToList();

                foreach (string token in tokens)
                {
                    Sessions.Remove(token);
                }
            }
        }

        private static string FormatSessionUserName(SessionInfo user)
        {
            if (user == null)
            {
                return string.Empty;
            }

            string username = Value(user.Username);
            string displayName = Value(user.DisplayName);
            if (string.IsNullOrWhiteSpace(displayName))
            {
                return username;
            }

            return displayName;
        }

        private static void AddAuditEntry(SessionInfo user, string action, string targetType, string targetId, string targetName, IEnumerable<string> changes)
        {
            if (Data == null)
            {
                return;
            }

            if (Data.auditEntries == null)
            {
                Data.auditEntries = new List<AuditEntry>();
            }

            AuditEntry entry = new AuditEntry();
            entry.id = Guid.NewGuid().ToString();
            entry.username = FormatSessionUserName(user);
            entry.userRole = Value(user != null ? user.DisplayRole : string.Empty);
            entry.action = Value(action);
            entry.targetType = Value(targetType);
            entry.targetId = Value(targetId);
            entry.targetName = Value(targetName);
            entry.details = BuildAuditDetails(changes);
            entry.createdAt = DateTime.UtcNow.ToString("o", InvariantCulture);
            Data.auditEntries.Add(entry);

            const int maxEntries = 2000;
            if (Data.auditEntries.Count > maxEntries)
            {
                int overflow = Data.auditEntries.Count - maxEntries;
                Data.auditEntries.RemoveRange(0, overflow);
            }
        }

        private static string BuildAuditDetails(IEnumerable<string> changes)
        {
            if (changes == null)
            {
                return "Без изменений";
            }

            List<string> items = changes.Where(delegate(string item)
            {
                return !string.IsNullOrWhiteSpace(item);
            }).ToList();

            return items.Count == 0
                ? "Без изменений"
                : string.Join("; ", items.ToArray());
        }

        private static ClientRecord CloneClientRecord(ClientRecord source)
        {
            if (source == null)
            {
                return null;
            }

            return new ClientRecord
            {
                id = source.id,
                fullName = source.fullName,
                phone = source.phone,
                email = source.email,
                adSource = source.adSource,
                requestDate = source.requestDate,
                dealAmount = source.dealAmount,
                status = source.status,
                comment = source.comment,
                isocyanateKg = source.isocyanateKg,
                isocyanatePmKg = source.isocyanatePmKg,
                polyolKg = source.polyolKg,
                fillingKg = source.fillingKg,
                polyolGroup = source.polyolGroup,
                receivedFromClient = source.receivedFromClient,
                gsmExpense = source.gsmExpense,
                suppliesExpense = source.suppliesExpense,
                hotelExpense = source.hotelExpense,
                perDiemExpense = source.perDiemExpense,
                agentCommission = source.agentCommission,
                fzpWorker1 = source.fzpWorker1,
                fzpWorker2 = source.fzpWorker2,
                createdAt = source.createdAt,
                updatedAt = source.updatedAt,
                isocyanateBatchId = source.isocyanateBatchId,
                isocyanatePmBatchId = source.isocyanatePmBatchId,
                polyolBatchId = source.polyolBatchId,
                fillingBatchId = source.fillingBatchId,
                isocyanateUsages = CloneMaterialUsages(source.isocyanateUsages),
                isocyanatePmUsages = CloneMaterialUsages(source.isocyanatePmUsages),
                polyolUsages = CloneMaterialUsages(source.polyolUsages)
            };
        }

        private static MaterialBatch CloneMaterialBatch(MaterialBatch source)
        {
            if (source == null)
            {
                return null;
            }

            return new MaterialBatch
            {
                id = source.id,
                materialType = source.materialType,
                batchName = source.batchName,
                supplier = source.supplier,
                receiptDate = source.receiptDate,
                polyolGroup = source.polyolGroup,
                quantityKg = source.quantityKg,
                costPerKg = source.costPerKg,
                cashExpense = source.cashExpense,
                comment = source.comment,
                createdAt = source.createdAt,
                updatedAt = source.updatedAt
            };
        }

        private static AgentCashEntry CloneAgentCashEntry(AgentCashEntry source)
        {
            if (source == null)
            {
                return null;
            }

            return new AgentCashEntry
            {
                id = source.id,
                agentName = source.agentName,
                issueDate = source.issueDate,
                amount = source.amount,
                comment = source.comment,
                createdAt = source.createdAt,
                updatedAt = source.updatedAt
            };
        }

        private static StockAdjustmentEntry CloneStockAdjustmentEntry(StockAdjustmentEntry source)
        {
            if (source == null)
            {
                return null;
            }

            return new StockAdjustmentEntry
            {
                id = source.id,
                batchId = source.batchId,
                adjustmentType = source.adjustmentType,
                operationDate = source.operationDate,
                quantityKg = source.quantityKg,
                deltaKg = source.deltaKg,
                previousRemainingKg = source.previousRemainingKg,
                resultingRemainingKg = source.resultingRemainingKg,
                comment = source.comment,
                createdAt = source.createdAt,
                updatedAt = source.updatedAt
            };
        }

        private static List<string> BuildUserAccountAuditChanges(UserAccount before, UserAccount after)
        {
            List<string> changes = new List<string>();
            if (after == null)
            {
                return changes;
            }

            AppendTextChange(changes, "Логин", before != null ? before.username : null, after.username);
            AppendTextChange(changes, "Имя пользователя", before != null ? before.displayName : null, after.displayName);
            AppendTextChange(changes, "Роль", before != null ? DataLabels.UserRole(before.role) : null, DataLabels.UserRole(after.role));
            changes.Add(before == null ? "Пароль: задан" : "Пароль: обновлен");
            return changes;
        }

        private static List<string> BuildDeletedUserAccountAudit(UserAccount account)
        {
            List<string> changes = new List<string>();
            if (account == null)
            {
                return changes;
            }

            changes.Add("Логин: " + FormatTextValue(account.username));
            changes.Add("Имя пользователя: " + FormatTextValue(account.displayName));
            changes.Add("Роль: " + FormatTextValue(DataLabels.UserRole(account.role)));
            return changes;
        }

        private static List<string> BuildClientAuditChanges(ClientRecord before, ClientRecord after)
        {
            List<string> changes = new List<string>();
            if (after == null)
            {
                return changes;
            }

            AppendTextChange(changes, "Имя", before != null ? before.fullName : null, after.fullName);
            AppendTextChange(changes, "Телефон", before != null ? before.phone : null, after.phone);
            AppendTextChange(changes, "Email", before != null ? before.email : null, after.email);
            AppendTextChange(changes, "Источник", before != null ? before.adSource : null, after.adSource);
            AppendTextChange(changes, "Дата обращения", before != null ? before.requestDate : null, after.requestDate);
            AppendMoneyChange(changes, "Сумма сделки", before != null ? before.dealAmount : 0m, after.dealAmount);
            AppendTextChange(changes, "Статус", before != null ? before.status : null, after.status);
            AppendTextChange(changes, "Комментарий", before != null ? before.comment : null, after.comment);
            AppendNumberChange(changes, "Изоционат", before != null ? before.isocyanateKg : 0m, after.isocyanateKg, "кг");
            AppendNumberChange(changes, "Изоционат ПМ", before != null ? before.isocyanatePmKg : 0m, after.isocyanatePmKg, "кг");
            AppendNumberChange(changes, "Полиол", before != null ? before.polyolKg : 0m, after.polyolKg, "кг");
            AppendNumberChange(changes, "Полиол / Заливка", before != null ? before.fillingKg : 0m, after.fillingKg, "кг");
            AppendTextChange(changes, "Группа полиола", before != null ? before.polyolGroup : null, after.polyolGroup);
            AppendTextChange(
                changes,
                "Изоционат по партиям",
                DescribeUsageEntries(before != null ? before.isocyanateUsages : null, before != null ? before.isocyanateBatchId : null, before != null ? before.isocyanateKg : 0m, before != null ? before.polyolGroup : "10"),
                DescribeUsageEntries(after != null ? after.isocyanateUsages : null, after != null ? after.isocyanateBatchId : null, after != null ? after.isocyanateKg : 0m, after != null ? after.polyolGroup : "10"));
            AppendTextChange(
                changes,
                "Изоционат ПМ по партиям",
                DescribeUsageEntries(before != null ? before.isocyanatePmUsages : null, before != null ? before.isocyanatePmBatchId : null, before != null ? before.isocyanatePmKg : 0m, before != null ? before.polyolGroup : "10"),
                DescribeUsageEntries(after != null ? after.isocyanatePmUsages : null, after != null ? after.isocyanatePmBatchId : null, after != null ? after.isocyanatePmKg : 0m, after != null ? after.polyolGroup : "10"));
            AppendTextChange(
                changes,
                "Полиол по партиям",
                DescribeUsageEntries(before != null ? before.polyolUsages : null, before != null ? before.polyolBatchId : null, before != null ? before.polyolKg : 0m, before != null ? before.polyolGroup : "10"),
                DescribeUsageEntries(after != null ? after.polyolUsages : null, after != null ? after.polyolBatchId : null, after != null ? after.polyolKg : 0m, after != null ? after.polyolGroup : "10"));
            AppendBatchChange(changes, "Партия полиола / Заливка", before != null ? before.fillingBatchId : null, after.fillingBatchId);
            AppendMoneyChange(changes, "Получено от клиента", before != null ? before.receivedFromClient : 0m, after.receivedFromClient);
            AppendMoneyChange(changes, "ГСМ", before != null ? before.gsmExpense : 0m, after.gsmExpense);
            AppendMoneyChange(changes, "Пленка, скотч и т.д.", before != null ? before.suppliesExpense : 0m, after.suppliesExpense);
            AppendMoneyChange(changes, "Гостиница", before != null ? before.hotelExpense : 0m, after.hotelExpense);
            AppendMoneyChange(changes, "Суточные", before != null ? before.perDiemExpense : 0m, after.perDiemExpense);
            AppendMoneyChange(changes, "Комиссия агента", before != null ? before.agentCommission : 0m, after.agentCommission);
            AppendMoneyChange(changes, "ФЗП работника 1", before != null ? before.fzpWorker1 : 0m, after.fzpWorker1);
            AppendMoneyChange(changes, "ФЗП работника 2", before != null ? before.fzpWorker2 : 0m, after.fzpWorker2);
            return changes;
        }

        private static List<string> BuildBatchAuditChanges(MaterialBatch before, MaterialBatch after)
        {
            List<string> changes = new List<string>();
            if (after == null)
            {
                return changes;
            }

            AppendTextChange(changes, "Материал", before != null ? DataLabels.MaterialType(before.materialType) : null, DataLabels.MaterialType(after.materialType));
            AppendTextChange(changes, "Партия", before != null ? before.batchName : null, after.batchName);
            AppendTextChange(changes, "Поставщик", before != null ? before.supplier : null, after.supplier);
            AppendTextChange(changes, "Дата прихода", before != null ? before.receiptDate : null, after.receiptDate);
            AppendTextChange(changes, "Группа полиола", before != null ? before.polyolGroup : null, after.polyolGroup);
            AppendNumberChange(changes, "Количество", before != null ? before.quantityKg : 0m, after.quantityKg, "кг");
            AppendMoneyChange(changes, "Цена", before != null ? before.costPerKg : 0m, after.costPerKg);
            AppendMoneyChange(changes, "Оплачено из кассы", before != null ? before.cashExpense : 0m, after.cashExpense);
            AppendTextChange(changes, "Комментарий", before != null ? before.comment : null, after.comment);
            return changes;
        }

        private static List<string> BuildAgentCashAuditChanges(AgentCashEntry before, AgentCashEntry after)
        {
            List<string> changes = new List<string>();
            if (after == null)
            {
                return changes;
            }

            AppendTextChange(changes, "Категория", before != null ? before.agentName : null, after.agentName);
            AppendTextChange(changes, "Дата", before != null ? before.issueDate : null, after.issueDate);
            AppendMoneyChange(changes, "Сумма", before != null ? before.amount : 0m, after.amount);
            AppendTextChange(changes, "Комментарий", before != null ? before.comment : null, after.comment);
            return changes;
        }

        private static List<string> BuildPolyolTransferAuditChanges(PolyolTransferEntry transfer, MaterialBatch sourceBatch, MaterialBatch targetBatch)
        {
            List<string> changes = new List<string>();
            if (transfer == null)
            {
                return changes;
            }

            changes.Add("Источник: " + ResolveBatchTitle(sourceBatch));
            changes.Add("Назначение: " + ResolveBatchTitle(targetBatch));
            changes.Add("Дата: " + FormatTextValue(transfer.transferDate));
            changes.Add("Количество: " + FormatNumberValue(transfer.quantityKg) + " кг");
            if (!string.IsNullOrWhiteSpace(transfer.comment))
            {
                changes.Add("Комментарий: " + FormatTextValue(transfer.comment));
            }

            return changes;
        }

        private static List<string> BuildStockAdjustmentAuditChanges(StockAdjustmentEntry entry, MaterialBatch batch)
        {
            List<string> changes = new List<string>();
            if (entry == null)
            {
                return changes;
            }

            changes.Add("Операция: " + DataLabels.StockAdjustmentType(entry.adjustmentType));
            changes.Add("Партия: " + (batch != null ? ResolveBatchTitle(batch) : "Партия не найдена"));
            if (batch != null)
            {
                changes.Add("Материал: " + DataLabels.MaterialType(batch.materialType));
            }

            changes.Add("Дата: " + FormatTextValue(entry.operationDate));
            changes.Add(string.Equals(entry.adjustmentType, "inventory", StringComparison.OrdinalIgnoreCase)
                ? "Фактический остаток: " + FormatNumberValue(entry.quantityKg) + " кг"
                : "Списание отходов: " + FormatNumberValue(entry.quantityKg) + " кг");
            changes.Add("Было: " + FormatNumberValue(entry.previousRemainingKg) + " кг");
            changes.Add("Корректировка: " + (entry.deltaKg > 0m ? "+" : string.Empty) + FormatNumberValue(entry.deltaKg) + " кг");
            changes.Add("Стало: " + FormatNumberValue(entry.resultingRemainingKg) + " кг");
            if (!string.IsNullOrWhiteSpace(entry.comment))
            {
                changes.Add("Комментарий: " + FormatTextValue(entry.comment));
            }

            return changes;
        }

        private static void AppendTextChange(List<string> changes, string label, string before, string after)
        {
            string oldValue = Value(before);
            string newValue = Value(after);
            if (string.Equals(oldValue, newValue, StringComparison.Ordinal))
            {
                return;
            }

            changes.Add(label + ": " + FormatTextValue(oldValue) + " -> " + FormatTextValue(newValue));
        }

        private static void AppendMoneyChange(List<string> changes, string label, decimal before, decimal after)
        {
            if (before == after)
            {
                return;
            }

            changes.Add(label + ": " + FormatMoneyValue(before) + " -> " + FormatMoneyValue(after));
        }

        private static void AppendNumberChange(List<string> changes, string label, decimal before, decimal after, string unit)
        {
            if (before == after)
            {
                return;
            }

            changes.Add(label + ": " + FormatNumberValue(before) + " " + unit + " -> " + FormatNumberValue(after) + " " + unit);
        }

        private static void AppendBatchChange(List<string> changes, string label, string beforeBatchId, string afterBatchId)
        {
            string oldValue = ResolveBatchReference(beforeBatchId);
            string newValue = ResolveBatchReference(afterBatchId);
            if (string.Equals(oldValue, newValue, StringComparison.Ordinal))
            {
                return;
            }

            changes.Add(label + ": " + oldValue + " -> " + newValue);
        }

        private static bool TryParseMaterialUsages(
            NameValueCollection form,
            string prefix,
            string label,
            string legacyBatchId,
            decimal legacyQuantityKg,
            string fallbackPolyolGroup,
            out List<MaterialUsageEntry> items,
            out string error)
        {
            items = new List<MaterialUsageEntry>();
            error = string.Empty;
            int count;
            string rawCount = Value(form[prefix + "Count"]);
            if (string.IsNullOrWhiteSpace(rawCount))
            {
                count = 0;
            }
            else if (!Int32.TryParse(rawCount, NumberStyles.Integer, InvariantCulture, out count) || count < 0 || count > 200)
            {
                error = label + ": поврежден список партий.";
                return false;
            }

            int index;
            for (index = 0; index < count; index++)
            {
                string batchId = Value(form[prefix + "BatchId_" + index.ToString(InvariantCulture)]);
                decimal quantityKg;
                if (!TryReadNonNegativeDecimalField(
                        form[prefix + "Kg_" + index.ToString(InvariantCulture)],
                        label + " - количество в строке " + (index + 1).ToString(InvariantCulture),
                        out quantityKg,
                        out error))
                {
                    return false;
                }

                if (quantityKg <= 0m)
                {
                    continue;
                }

                items.Add(new MaterialUsageEntry
                {
                    batchId = batchId,
                    quantityKg = quantityKg,
                    polyolGroup = fallbackPolyolGroup
                });
            }

            if (items.Count == 0 && (legacyQuantityKg > 0m || !string.IsNullOrWhiteSpace(legacyBatchId)))
            {
                items.Add(new MaterialUsageEntry
                {
                    batchId = legacyBatchId,
                    quantityKg = legacyQuantityKg > 0m ? legacyQuantityKg : 0m,
                    polyolGroup = fallbackPolyolGroup
                });
            }

            return true;
        }

        private static List<MaterialUsageEntry> CloneMaterialUsages(List<MaterialUsageEntry> source)
        {
            List<MaterialUsageEntry> items = new List<MaterialUsageEntry>();
            if (source == null)
            {
                return items;
            }

            foreach (MaterialUsageEntry entry in source.Where(delegate(MaterialUsageEntry item)
            {
                return item != null && item.quantityKg > 0m;
            }))
            {
                items.Add(new MaterialUsageEntry
                {
                    batchId = Value(entry.batchId),
                    quantityKg = entry.quantityKg,
                    polyolGroup = Value(entry.polyolGroup)
                });
            }

            return items;
        }

        private static string ResolveClientPolyolGroup(List<MaterialUsageEntry> usages, string fallbackGroup)
        {
            List<string> groups = usages
                .Where(delegate(MaterialUsageEntry entry)
                {
                    return entry != null && entry.quantityKg > 0m;
                })
                .Select(delegate(MaterialUsageEntry entry)
                {
                    MaterialBatch batch = Calculations.FindBatch(Data, entry.batchId);
                    if (batch != null && !string.IsNullOrWhiteSpace(batch.polyolGroup))
                    {
                        return batch.polyolGroup;
                    }

                    return !string.IsNullOrWhiteSpace(entry.polyolGroup) ? entry.polyolGroup : fallbackGroup;
                })
                .Where(delegate(string group)
                {
                    return !string.IsNullOrWhiteSpace(group);
                })
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (groups.Count == 1)
            {
                return groups[0];
            }

            if (!string.IsNullOrWhiteSpace(fallbackGroup) && fallbackGroup != "Смешанные")
            {
                return fallbackGroup;
            }

            return groups.Count > 0 ? groups[0] : "10";
        }

        private static string DescribeUsageEntries(List<MaterialUsageEntry> usages, string legacyBatchId, decimal legacyQuantityKg, string fallbackPolyolGroup)
        {
            List<MaterialUsageEntry> effective = CloneMaterialUsages(usages);
            if (effective.Count == 0 && legacyQuantityKg > 0m)
            {
                effective.Add(new MaterialUsageEntry
                {
                    batchId = legacyBatchId,
                    quantityKg = legacyQuantityKg,
                    polyolGroup = fallbackPolyolGroup
                });
            }

            if (effective.Count == 0)
            {
                return "не указано";
            }

            return string.Join(", ", effective.Select(delegate(MaterialUsageEntry entry)
            {
                string batchName = string.IsNullOrWhiteSpace(entry.batchId)
                    ? "партия не выбрана"
                    : ResolveBatchReference(entry.batchId);
                return batchName + " — " + FormatNumberValue(entry.quantityKg) + " кг";
            }).ToArray());
        }

        private static string ResolveBatchReference(string batchId)
        {
            if (string.IsNullOrWhiteSpace(batchId))
            {
                return "не выбрана";
            }

            MaterialBatch batch = Calculations.FindBatch(Data, batchId);
            return batch == null ? "не найдена" : DataLabels.BatchDisplay(batch);
        }

        private static string ResolveClientTitle(ClientRecord client)
        {
            if (client == null)
            {
                return string.Empty;
            }

            if (!string.IsNullOrWhiteSpace(client.fullName))
            {
                return client.fullName;
            }

            if (!string.IsNullOrWhiteSpace(client.phone))
            {
                return client.phone;
            }

            return client.id ?? string.Empty;
        }

        private static string ResolveBatchTitle(MaterialBatch batch)
        {
            return batch == null ? string.Empty : DataLabels.BatchDisplay(batch);
        }

        private static string BuildPolyolTransferTitle(MaterialBatch sourceBatch, MaterialBatch targetBatch)
        {
            string sourceTitle = string.IsNullOrWhiteSpace(ResolveBatchTitle(sourceBatch)) ? "Исходная партия" : ResolveBatchTitle(sourceBatch);
            string targetTitle = string.IsNullOrWhiteSpace(ResolveBatchTitle(targetBatch)) ? "Целевая партия" : ResolveBatchTitle(targetBatch);
            return sourceTitle + " -> " + targetTitle;
        }

        private static string BuildStockAdjustmentTitle(StockAdjustmentEntry entry, MaterialBatch batch)
        {
            string batchTitle = batch != null ? ResolveBatchTitle(batch) : "Партия не найдена";
            return DataLabels.StockAdjustmentType(entry != null ? entry.adjustmentType : string.Empty) + ": " + batchTitle;
        }

        private static string BuildPolyolTransferBatchName(MaterialBatch sourceBatch, string targetPolyolGroup, string transferDate)
        {
            string sourceName = sourceBatch != null && !string.IsNullOrWhiteSpace(sourceBatch.batchName)
                ? sourceBatch.batchName
                : "без названия";
            return "Микс " + sourceName + " -> группа " + Value(targetPolyolGroup) + " / " + Value(transferDate);
        }

        private static string BuildPolyolTransferBatchComment(MaterialBatch sourceBatch, string comment)
        {
            string prefix = "Создано переносом из " + ResolveBatchTitle(sourceBatch) + ".";
            return string.IsNullOrWhiteSpace(comment) ? prefix : prefix + " " + comment;
        }

        private static string FormatTextValue(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "пусто" : value.Trim();
        }

        private static string FormatMoneyValue(decimal value)
        {
            return value.ToString("#,0.##", RuCulture) + " руб";
        }

        private static string FormatNumberValue(decimal value)
        {
            return value.ToString("#,0.##", RuCulture);
        }

        private static bool IsSupportedAgentName(string agentName)
        {
            return string.Equals(agentName, "Александр", StringComparison.OrdinalIgnoreCase)
                || string.Equals(agentName, "Илья", StringComparison.OrdinalIgnoreCase)
                || string.Equals(agentName, "Ремонт оборудования", StringComparison.OrdinalIgnoreCase)
                || string.Equals(agentName, "Реклама", StringComparison.OrdinalIgnoreCase);
        }

        private static string GetConnectionString()
        {
            string configured = Value(Environment.GetEnvironmentVariable("WAREHOUSE_CRM_CONNECTION_STRING"));
            return configured;
        }

        private static string GetStorageMode()
        {
            return Value(Environment.GetEnvironmentVariable("WAREHOUSE_CRM_STORAGE_MODE"));
        }

        private static string ResolveBootstrapDataFilePath(string baseDirectory)
        {
            string configured = Value(Environment.GetEnvironmentVariable("WAREHOUSE_CRM_BOOTSTRAP_FILE"));
            if (string.IsNullOrWhiteSpace(configured))
            {
                string baseDirectoryPath = Path.Combine(baseDirectory, "client_crm_data.json");
                if (File.Exists(baseDirectoryPath))
                {
                    return baseDirectoryPath;
                }

                return Path.Combine(Environment.CurrentDirectory, "client_crm_data.json");
            }

            if (Path.IsPathRooted(configured))
            {
                return configured;
            }

            string currentDirectoryPath = Path.Combine(Environment.CurrentDirectory, configured);
            if (File.Exists(currentDirectoryPath))
            {
                return currentDirectoryPath;
            }

            return Path.Combine(baseDirectory, configured);
        }

        private static string ResolveCompanyLogoFilePath(string baseDirectory)
        {
            string[] candidates = new[]
            {
                Path.Combine(baseDirectory, "assets", "coverproff-logo.jpeg"),
                Path.Combine(baseDirectory, "coverproff-logo.jpeg"),
                Path.Combine(baseDirectory, "..", "assets", "coverproff-logo.jpeg"),
                Path.Combine(baseDirectory, "..", "..", "assets", "coverproff-logo.jpeg"),
                Path.Combine(baseDirectory, "..", "..", "..", "assets", "coverproff-logo.jpeg"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "assets", "coverproff-logo.jpeg")
            };

            foreach (string candidate in candidates)
            {
                string fullPath = Path.GetFullPath(candidate);
                if (File.Exists(fullPath))
                {
                    return fullPath;
                }
            }

            return Path.GetFullPath(candidates[0]);
        }

        private static void WriteCompanyLogo(SimpleResponse response)
        {
            if (!string.IsNullOrWhiteSpace(CompanyLogoFilePath) && File.Exists(CompanyLogoFilePath))
            {
                Dictionary<string, string> headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                headers["Cache-Control"] = "public, max-age=86400";
                response.WriteBytes(200, "image/jpeg", File.ReadAllBytes(CompanyLogoFilePath), headers);
                return;
            }

            response.WriteText(404, "text/plain; charset=utf-8", "Logo not found.");
        }

        private static int GetConfiguredPort()
        {
            string configured = Value(Environment.GetEnvironmentVariable("WAREHOUSE_CRM_PORT"));
            if (string.IsNullOrWhiteSpace(configured))
            {
                configured = Value(Environment.GetEnvironmentVariable("PORT"));
            }

            int port;
            if (Int32.TryParse(configured, NumberStyles.Integer, InvariantCulture, out port) && port > 0)
            {
                return port;
            }

            return FindAvailablePort(5000, 5010);
        }

        private static string BuildBaseUrl(int port)
        {
            string configured = Value(Environment.GetEnvironmentVariable("WAREHOUSE_CRM_PUBLIC_URL"));
            if (!string.IsNullOrWhiteSpace(configured))
            {
                return configured.TrimEnd('/');
            }

            return "http://127.0.0.1:" + port.ToString(InvariantCulture);
        }

        private static string BuildPostgresExportScript(AppData data)
        {
            string json = DataStore.Serialize(data);
            string base64Json = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
            StringBuilder script = new StringBuilder(json.Length + 1024);
            script.AppendLine("-- Warehouse CRM PostgreSQL export");
            script.AppendLine("-- Generated at " + DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", InvariantCulture) + " UTC");
            script.AppendLine("begin;");
            script.AppendLine();
            script.AppendLine("create table if not exists warehouse_crm_state");
            script.AppendLine("(");
            script.AppendLine("    id integer primary key,");
            script.AppendLine("    payload jsonb not null,");
            script.AppendLine("    updated_at timestamp with time zone not null default now()");
            script.AppendLine(");");
            script.AppendLine();
            script.AppendLine("insert into warehouse_crm_state (id, payload, updated_at)");
            script.AppendLine("values");
            script.AppendLine("(");
            script.AppendLine("    1,");
            script.AppendLine("    convert_from(decode('" + base64Json + "', 'base64'), 'UTF8')::jsonb,");
            script.AppendLine("    now()");
            script.AppendLine(")");
            script.AppendLine("on conflict (id) do update");
            script.AppendLine("set payload = excluded.payload,");
            script.AppendLine("    updated_at = now();");
            script.AppendLine();
            script.AppendLine("commit;");
            return script.ToString();
        }

        private static void RegisterCodePages()
        {
            try
            {
                Type providerType = Type.GetType("System.Text.CodePagesEncodingProvider, System.Text.Encoding.CodePages", false);
                if (providerType == null)
                {
                    return;
                }

                object instance = providerType.GetProperty("Instance").GetValue(null, null);
                Type encodingProviderType = providerType.BaseType;
                if (instance == null || encodingProviderType == null)
                {
                    return;
                }

                typeof(Encoding)
                    .GetMethod("RegisterProvider", new[] { encodingProviderType })
                    .Invoke(null, new[] { instance });
            }
            catch
            {
            }
        }

        private static int FindAvailablePort(int fromPort, int toPort)
        {
            int port;
            for (port = fromPort; port <= toPort; port++)
            {
                TcpListener listener = null;
                try
                {
                    listener = new TcpListener(IPAddress.Any, port);
                    listener.Start();
                    listener.Stop();
                    return port;
                }
                catch
                {
                }
                finally
                {
                    if (listener != null)
                    {
                        try
                        {
                            listener.Stop();
                        }
                        catch
                        {
                        }
                    }
                }
            }

            throw new InvalidOperationException("Не удалось найти свободный порт в диапазоне 5000-5010.");
        }

        private static SimpleRequest ReadRequest(TcpClient client)
        {
            NetworkStream stream = client.GetStream();
            MemoryStream buffer = new MemoryStream();
            byte[] chunk = new byte[8192];
            int headerEnd = -1;

            while (headerEnd < 0)
            {
                int read = stream.Read(chunk, 0, chunk.Length);
                if (read <= 0)
                {
                    return null;
                }

                buffer.Write(chunk, 0, read);
                headerEnd = FindHeaderEnd(buffer.GetBuffer(), (int)buffer.Length);
                if (buffer.Length > 1024 * 1024 && headerEnd < 0)
                {
                    throw new InvalidOperationException("Слишком длинные HTTP-заголовки.");
                }
            }

            byte[] raw = buffer.ToArray();
            string headerText = Encoding.ASCII.GetString(raw, 0, headerEnd);
            string[] headerLines = headerText.Split(new[] { "\r\n" }, StringSplitOptions.None);
            if (headerLines.Length == 0)
            {
                throw new InvalidOperationException("Пустой HTTP-запрос.");
            }

            string[] requestLine = headerLines[0].Split(' ');
            if (requestLine.Length < 2)
            {
                throw new InvalidOperationException("Некорректная стартовая строка HTTP.");
            }

            string method = requestLine[0].Trim().ToUpperInvariant();
            string rawUrl = requestLine[1].Trim();
            string path = rawUrl;
            string queryPart = string.Empty;
            int questionMark = rawUrl.IndexOf('?');
            if (questionMark >= 0)
            {
                path = rawUrl.Substring(0, questionMark);
                queryPart = rawUrl.Substring(questionMark + 1);
            }

            Dictionary<string, string> headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            int index;
            for (index = 1; index < headerLines.Length; index++)
            {
                string line = headerLines[index];
                int colonIndex = line.IndexOf(':');
                if (colonIndex <= 0)
                {
                    continue;
                }

                string key = line.Substring(0, colonIndex).Trim();
                string value = line.Substring(colonIndex + 1).Trim();
                headers[key] = value;
            }

            int contentLength = 0;
            if (headers.ContainsKey("Content-Length"))
            {
                int.TryParse(headers["Content-Length"], NumberStyles.Integer, InvariantCulture, out contentLength);
            }

            int bodyStart = headerEnd + 4;
            int bodyLength = raw.Length - bodyStart;
            MemoryStream bodyBuffer = new MemoryStream();
            if (bodyLength > 0)
            {
                bodyBuffer.Write(raw, bodyStart, bodyLength);
            }

            while (bodyBuffer.Length < contentLength)
            {
                int read = stream.Read(chunk, 0, chunk.Length);
                if (read <= 0)
                {
                    break;
                }

                bodyBuffer.Write(chunk, 0, read);
            }

            byte[] bodyBytes = bodyBuffer.ToArray();
            if (bodyBytes.Length > contentLength)
            {
                Array.Resize(ref bodyBytes, contentLength);
            }

            SimpleRequest request = new SimpleRequest();
            request.Method = method;
            request.RawUrl = rawUrl;
            request.Path = path;
            request.Query = HttpUtility.ParseQueryString(queryPart);
            request.Headers = headers;
            request.BodyBytes = bodyBytes;
            return request;
        }

        private static int FindHeaderEnd(byte[] buffer, int length)
        {
            int index;
            for (index = 0; index <= length - 4; index++)
            {
                if (buffer[index] == 13 && buffer[index + 1] == 10 && buffer[index + 2] == 13 && buffer[index + 3] == 10)
                {
                    return index;
                }
            }

            return -1;
        }

        private static void TryOpenBrowser(string url)
        {
            string noBrowser = Value(Environment.GetEnvironmentVariable("WAREHOUSE_CRM_NO_BROWSER"));
            if (string.Equals(noBrowser, "1", StringComparison.OrdinalIgnoreCase)
                || string.Equals(noBrowser, "true", StringComparison.OrdinalIgnoreCase)
                || string.Equals(Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER"), "true", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch
            {
            }
        }

        private static bool TryParseDecimalValue(string input, out decimal result)
        {
            string value = Value(input).Replace(",", ".");
            result = 0m;
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            if (decimal.TryParse(value, NumberStyles.Any, InvariantCulture, out result))
            {
                return true;
            }

            if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("ru-RU"), out result))
            {
                return true;
            }

            return false;
        }

        private static bool TryReadNonNegativeDecimalField(string input, string label, out decimal value, out string error)
        {
            return TryReadDecimalField(input, label, false, out value, out error);
        }

        private static bool TryReadPositiveDecimalField(string input, string label, out decimal value, out string error)
        {
            if (!TryReadDecimalField(input, label, false, out value, out error))
            {
                return false;
            }

            if (value <= 0m)
            {
                error = label + " должно быть больше нуля.";
                return false;
            }

            return true;
        }

        private static bool TryReadDecimalField(string input, string label, bool allowNegative, out decimal value, out string error)
        {
            value = 0m;
            error = string.Empty;
            string raw = Value(input);
            if (string.IsNullOrWhiteSpace(raw))
            {
                return true;
            }

            if (!TryParseDecimalValue(raw, out value))
            {
                error = label + ": укажите корректное число.";
                return false;
            }

            if (!allowNegative && value < 0m)
            {
                error = label + " не может быть отрицательным.";
                return false;
            }

            return true;
        }

        private static bool TryReadDateField(string input, string label, bool useTodayIfEmpty, out string normalized, out string error)
        {
            normalized = string.Empty;
            error = string.Empty;
            string raw = Value(input);
            if (string.IsNullOrWhiteSpace(raw))
            {
                normalized = useTodayIfEmpty ? TodayIsoDate() : string.Empty;
                return true;
            }

            DateTime parsed;
            if (!DateTime.TryParseExact(raw, "yyyy-MM-dd", InvariantCulture, DateTimeStyles.None, out parsed))
            {
                error = label + ": укажите корректную дату.";
                return false;
            }

            normalized = parsed.ToString("yyyy-MM-dd", InvariantCulture);
            return true;
        }

        private static string NormalizeOptionalDateOrEmpty(string input)
        {
            string normalized;
            string error;
            if (TryReadDateField(input, string.Empty, false, out normalized, out error))
            {
                return normalized;
            }

            return string.Empty;
        }

        private static string TodayIsoDate()
        {
            return DateTime.Today.ToString("yyyy-MM-dd", InvariantCulture);
        }

        private static bool IsSupportedPolyolGroupValue(string value)
        {
            string group = Value(value);
            return group == "10" || group == "20" || group == "30" || group == "40" || group == "Заливка" || group == "ПМ";
        }

        private static string Value(string input)
        {
            return input == null ? string.Empty : input.Trim();
        }

        private static string Url(string value)
        {
            return HttpUtility.UrlEncode(Value(value));
        }
    }

    internal sealed class SimpleRequest
    {
        public string Method;
        public string Path;
        public string RawUrl;
        public NameValueCollection Query;
        public Dictionary<string, string> Headers;
        public byte[] BodyBytes;

        public string ContentType
        {
            get
            {
                return Headers != null && Headers.ContainsKey("Content-Type") ? Headers["Content-Type"] : string.Empty;
            }
        }

        public Encoding GetEncoding()
        {
            string contentType = ContentType;
            if (!string.IsNullOrWhiteSpace(contentType))
            {
                int charsetIndex = contentType.IndexOf("charset=", StringComparison.OrdinalIgnoreCase);
                if (charsetIndex >= 0)
                {
                    string charset = contentType.Substring(charsetIndex + "charset=".Length).Trim().Trim('"');
                    try
                    {
                        return Encoding.GetEncoding(charset);
                    }
                    catch
                    {
                    }
                }
            }

            return Encoding.UTF8;
        }

        public string ReadBodyText()
        {
            return GetEncoding().GetString(BodyBytes ?? new byte[0]);
        }

        public string GetCookie(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || Headers == null || !Headers.ContainsKey("Cookie"))
            {
                return string.Empty;
            }

            string[] parts = Headers["Cookie"].Split(';');
            foreach (string part in parts)
            {
                string[] pair = part.Split(new[] { '=' }, 2);
                if (pair.Length == 2 && string.Equals(pair[0].Trim(), name, StringComparison.Ordinal))
                {
                    return pair[1].Trim();
                }
            }

            return string.Empty;
        }

        public NameValueCollection ReadForm()
        {
            return HttpUtility.ParseQueryString(ReadBodyText());
        }

        public string ReadImportedJson()
        {
            string contentType = ContentType ?? string.Empty;
            if (contentType.StartsWith("application/json", StringComparison.OrdinalIgnoreCase))
            {
                return ReadBodyText();
            }

            int boundaryIndex = contentType.IndexOf("boundary=", StringComparison.OrdinalIgnoreCase);
            if (boundaryIndex < 0)
            {
                return string.Empty;
            }

            string boundary = "--" + contentType.Substring(boundaryIndex + "boundary=".Length).Trim().Trim('"');
            string body = ReadBodyText();
            int start = body.IndexOf("\r\n\r\n", StringComparison.Ordinal);
            if (start < 0)
            {
                return string.Empty;
            }

            start += 4;
            int end = body.LastIndexOf("\r\n" + boundary, StringComparison.Ordinal);
            if (end < 0 || end < start)
            {
                return string.Empty;
            }

            return body.Substring(start, end - start);
        }
    }

    internal sealed class SimpleResponse
    {
        private readonly TcpClient _client;
        private bool _completed;

        public SimpleResponse(TcpClient client)
        {
            _client = client;
        }

        public void Redirect(string location)
        {
            Redirect(location, null);
        }

        public void Redirect(string location, Dictionary<string, string> extraHeaders)
        {
            Dictionary<string, string> headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            headers["Location"] = location;

            if (extraHeaders != null)
            {
                foreach (KeyValuePair<string, string> pair in extraHeaders)
                {
                    headers[pair.Key] = pair.Value;
                }
            }

            WriteBytes(302, "text/plain; charset=utf-8", Encoding.UTF8.GetBytes("Redirecting"), headers);
        }

        public void WriteHtml(int statusCode, string html)
        {
            WriteText(statusCode, "text/html; charset=utf-8", html, null);
        }

        public void WriteText(int statusCode, string contentType, string text)
        {
            WriteText(statusCode, contentType, text, null);
        }

        public void WriteText(int statusCode, string contentType, string text, Dictionary<string, string> extraHeaders)
        {
            WriteBytes(statusCode, contentType, Encoding.UTF8.GetBytes(text ?? string.Empty), extraHeaders);
        }

        public void WriteBytes(int statusCode, string contentType, byte[] body, Dictionary<string, string> extraHeaders)
        {
            if (_completed)
            {
                return;
            }

            byte[] payload = body ?? new byte[0];
            StringBuilder header = new StringBuilder();
            header.Append("HTTP/1.1 ").Append(statusCode.ToString(CultureInfo.InvariantCulture)).Append(" ").Append(StatusDescription(statusCode)).Append("\r\n");
            header.Append("Content-Type: ").Append(contentType).Append("\r\n");
            header.Append("Content-Length: ").Append(payload.Length.ToString(CultureInfo.InvariantCulture)).Append("\r\n");
            header.Append("Connection: close\r\n");

            if (extraHeaders != null)
            {
                foreach (KeyValuePair<string, string> pair in extraHeaders)
                {
                    header.Append(pair.Key).Append(": ").Append(pair.Value).Append("\r\n");
                }
            }

            header.Append("\r\n");

            NetworkStream stream = _client.GetStream();
            byte[] headerBytes = Encoding.ASCII.GetBytes(header.ToString());
            stream.Write(headerBytes, 0, headerBytes.Length);
            if (payload.Length > 0)
            {
                stream.Write(payload, 0, payload.Length);
            }

            stream.Flush();
            _completed = true;
        }

        private static string StatusDescription(int statusCode)
        {
            switch (statusCode)
            {
                case 200:
                    return "OK";
                case 204:
                    return "No Content";
                case 302:
                    return "Found";
                case 400:
                    return "Bad Request";
                case 404:
                    return "Not Found";
                case 500:
                    return "Internal Server Error";
                default:
                    return "OK";
            }
        }
    }
}
