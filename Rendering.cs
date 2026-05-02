using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;

namespace WarehouseCrm
{
    internal static class HomeRenderer
    {
        private static readonly CultureInfo RuCulture = CultureInfo.GetCultureInfo("ru-RU");
        private static readonly string[] DefaultSources = new[] { "Авито", "Сарафанное радио" };
        private static readonly string[] DefaultStatuses = new[] { "Новый", "В работе", "Клиент", "Отказ" };
        private const string HeroLogoPath = "/assets/coverproff-logo.jpeg";

        public static string RenderHomePage(
            AppData data,
            string query,
            string source,
            string status,
            string dateFrom,
            string dateTo,
            string editClientId,
            string editBatchId,
            string editCashEntryId,
            string flash,
            string error,
            string currentUsername,
            string currentRole,
            string currentRoleKey,
            bool canManageAll,
            bool canEditAll)
        {
            ClientRecord editingClient = data.clients.FirstOrDefault(delegate(ClientRecord item)
            {
                return item != null && string.Equals(item.id, editClientId, StringComparison.OrdinalIgnoreCase);
            });

            List<ClientRecord> filteredClients = FilterClients(data.clients, query, source, status, dateFrom, dateTo);
            Dictionary<string, BatchBalance> balancesForEditClient = Calculations.BuildBatchBalances(data, editingClient != null ? editingClient.id : null);
            StringBuilder html = new StringBuilder(128000);
            List<MaterialUsageEntry> editingIsocyanateUsages = Calculations.GetIsocyanateUsages(editingClient);
            List<MaterialUsageEntry> editingIsocyanatePmUsages = Calculations.GetIsocyanatePmUsages(editingClient);
            List<MaterialUsageEntry> editingPolyolUsages = Calculations.GetPolyolUsages(data, editingClient);
            AuditAttentionSummary auditAttention = canManageAll ? BuildAuditAttentionSummary(data) : null;

            html.AppendLine("<!doctype html>");
            html.AppendLine("<html lang='ru'>");
            html.AppendLine("<head>");
            html.AppendLine("<meta charset='utf-8'>");
            html.AppendLine("<title>CRM со складом и партиями</title>");
            html.AppendLine("<meta name='viewport' content='width=device-width, initial-scale=1'>");
            html.AppendLine("<style>");
            html.AppendLine(":root{color-scheme:light;font-family:'Segoe UI',Tahoma,sans-serif;--bg:#eef3ef;--card:#ffffff;--ink:#18231d;--muted:#5c6b61;--line:#d5ddd7;--brand:#14532d;--brand-2:#2f855a;--accent:#b45309;--danger:#b91c1c;--soft:#f5f7f4;--shadow:0 18px 45px rgba(24,35,29,.08)}*{box-sizing:border-box}body{margin:0;background:radial-gradient(circle at top left,#f7faf7 0,#eef3ef 55%,#e5ece6 100%);color:var(--ink)}a{text-decoration:none}main{max-width:1560px;margin:0 auto;padding:24px 18px 42px}.hero{background:linear-gradient(135deg,#163c2a,#1d4f35 60%,#2f855a 100%);color:#fff;padding:30px 24px;display:flex;justify-content:space-between;gap:18px;align-items:flex-end;flex-wrap:wrap;box-shadow:var(--shadow)}.hero h1{margin:0 0 8px;font-size:34px;line-height:1.08}.hero p{margin:0;max-width:760px;color:rgba(255,255,255,.82)}.hero-actions{display:flex;gap:10px;flex-wrap:wrap}.button,button{border:0;border-radius:12px;background:var(--brand);color:#fff;padding:11px 16px;font-size:14px;font-weight:700;cursor:pointer;display:inline-flex;align-items:center;justify-content:center;transition:.15s ease}.button:hover,button:hover{transform:translateY(-1px);background:#0f4425}.button.secondary,.secondary{background:#edf4ee!important;color:var(--ink)!important}.button.warn,.warn{background:#f59e0b!important;color:#1f2937!important}.button.danger,.danger{background:var(--danger)!important}.section{background:var(--card);border:1px solid rgba(21,40,30,.06);border-radius:22px;padding:22px;margin-top:18px;box-shadow:var(--shadow)}.section-title{display:flex;justify-content:space-between;gap:12px;align-items:flex-end;flex-wrap:wrap;margin-bottom:14px}.section-title h2{margin:0;font-size:24px}.small{color:var(--muted);font-size:13px;line-height:1.45}.hint{padding:12px 14px;border-radius:14px;background:#f9faf6;border:1px solid #e6ebdf;color:#46544a}.flash{padding:14px 16px;border-radius:16px;margin-top:16px;font-weight:700}.flash.ok{background:#e8f7eb;color:#14532d;border:1px solid #b7e0c2}.flash.error{background:#fff0f0;color:#991b1b;border:1px solid #f0c3c3}.stats{display:grid;grid-template-columns:repeat(6,minmax(160px,1fr));gap:12px}.stat{background:linear-gradient(180deg,#fff,#f7faf7);border:1px solid var(--line);border-radius:18px;padding:15px}.stat strong{display:block;font-size:24px;margin-top:8px}.stat .small{display:block;margin-top:7px}.form-grid{display:grid;grid-template-columns:repeat(4,minmax(180px,1fr));gap:14px}.filters{display:grid;grid-template-columns:minmax(220px,1.2fr) 210px 170px 165px 165px auto auto;gap:12px;align-items:end}.prices{display:grid;grid-template-columns:repeat(7,minmax(145px,1fr));gap:12px;align-items:end}.warehouse-top{display:grid;grid-template-columns:1.1fr .9fr;gap:18px}.stock-cards{display:grid;grid-template-columns:repeat(4,minmax(150px,1fr));gap:12px}.batch-grid{display:grid;grid-template-columns:repeat(4,minmax(160px,1fr));gap:14px}.usage-editor{grid-column:1/-1;display:grid;gap:10px}.usage-head{display:flex;justify-content:space-between;gap:12px;align-items:center;flex-wrap:wrap}.usage-list{display:grid;gap:10px}.usage-row{display:grid;grid-template-columns:minmax(250px,1fr) 170px auto;gap:10px;align-items:end;padding:12px;border:1px solid var(--line);border-radius:16px;background:#f8fbf8}.usage-row button{align-self:stretch}.usage-meta{grid-column:1/-1;color:var(--muted);font-size:12px;line-height:1.45}.usage-total{color:var(--muted);font-size:13px;font-weight:700}.group-title{grid-column:1/-1;padding-top:8px;border-top:1px solid var(--line);font-size:13px;font-weight:800;letter-spacing:.04em;text-transform:uppercase;color:#395345}.table-wrap{overflow:auto;border-radius:18px;border:1px solid var(--line)}table{width:100%;border-collapse:collapse;min-width:1120px;background:#fff}th,td{padding:12px;border-bottom:1px solid #e6ece7;vertical-align:top;text-align:left;font-size:14px}th{background:#f8fbf8;color:#526257;text-transform:uppercase;font-size:12px;letter-spacing:.04em}.badge{display:inline-block;border-radius:999px;background:#edf4ee;color:#1f5134;padding:5px 9px;font-size:12px;font-weight:700}.money,.num{white-space:nowrap;font-weight:700}.muted-block{color:var(--muted);font-size:12px;line-height:1.45;margin-top:5px}.negative{color:#991b1b}.positive{color:#14532d}.actions{display:flex;gap:8px;flex-wrap:wrap}.actions form{margin:0}label{display:grid;gap:6px;font-size:14px;font-weight:700;color:#223128}input,select,textarea{width:100%;padding:11px 12px;border-radius:12px;border:1px solid #cfd8d2;background:#fff;color:#111827;font-size:14px}input[readonly]{background:#f6f8f5}textarea{resize:vertical;min-height:84px}.pill-note{display:inline-flex;align-items:center;gap:8px;background:#fef3c7;color:#7c2d12;border-radius:999px;padding:7px 12px;font-size:12px;font-weight:800}.inline-form{display:inline}.summary-grid{display:grid;grid-template-columns:repeat(3,minmax(220px,1fr));gap:16px}.summary-card{border:1px solid var(--line);border-radius:18px;padding:16px;background:linear-gradient(180deg,#fff,#fafcf9)}.summary-card h3{margin:0 0 12px;font-size:18px}.summary-list{display:grid;gap:10px}.summary-line{display:flex;justify-content:space-between;gap:12px;border-bottom:1px dashed #d8dfd8;padding-bottom:8px}.summary-line:last-child{border-bottom:0;padding-bottom:0}.pm-material{font-weight:900}@media(max-width:1250px){.stats{grid-template-columns:repeat(3,1fr)}.warehouse-top{grid-template-columns:1fr}.summary-grid{grid-template-columns:1fr}.prices,.filters,.form-grid,.batch-grid,.stock-cards{grid-template-columns:1fr 1fr}.usage-row{grid-template-columns:1fr 1fr auto}}@media(max-width:760px){main{padding:18px 12px 34px}.hero{padding:24px 18px}.hero h1{font-size:29px}.stats,.prices,.filters,.form-grid,.batch-grid,.stock-cards,.usage-row{grid-template-columns:1fr}table{min-width:960px}}");
            html.AppendLine(".hero-meta{display:grid;gap:8px;justify-items:end}.hero-meta-actions{display:flex;gap:10px;align-items:center;justify-content:flex-end;flex-wrap:wrap}.user-badge{display:inline-flex;gap:8px;align-items:center;padding:8px 12px;border-radius:999px;background:rgba(255,255,255,.14);font-size:13px;font-weight:700}.admin-only-note{padding:12px 14px;border-radius:14px;background:#fff7ed;border:1px solid #fed7aa;color:#9a3412}.readonly-card{display:grid;gap:10px}.readonly-card h3{margin:0}.role-installer .admin-only{display:none!important}.role-installer .admin-only-inline{display:none!important}.role-founder .edit-only{display:none!important}.journal-button{position:relative}.journal-badge{display:inline-flex;align-items:center;justify-content:center;min-width:20px;height:20px;padding:0 6px;margin-left:8px;border-radius:999px;background:#b91c1c;color:#fff;font-size:11px;font-weight:800;line-height:1}");
            AppendHeroBrandStyles(html);
            html.AppendLine("</style>");
            html.AppendLine("<script>");
            html.AppendLine("var batchCatalog=" + BuildBatchCatalogJson(data, balancesForEditClient) + ";");
            html.AppendLine("function asNum(v){var n=Number(v||0);return isNaN(n)?0:n;}");
            html.AppendLine("function formatNum(v){return asNum(v).toLocaleString('ru-RU');}");
            html.AppendLine("function materialPrice(batchId,fallback){if(batchId&&batchCatalog[batchId]){return asNum(batchCatalog[batchId].costPerKg);}return asNum(fallback);}");
            html.AppendLine("function getUsageRows(kind){return Array.prototype.slice.call(document.querySelectorAll('#'+kind+'-usage-list .usage-row'));}");
            html.AppendLine("function getUsageKg(kind){return getUsageRows(kind).reduce(function(sum,row){var qty=row.querySelector('input[data-usage-kg]');return sum+asNum(qty&&qty.value);},0);}");
            html.AppendLine("function getUsageCost(kind){return getUsageRows(kind).reduce(function(sum,row){var qty=row.querySelector('input[data-usage-kg]');var select=row.querySelector('select[data-usage-batch]');var batchId=select?select.value:'';var amount=asNum(qty&&qty.value);if(!(batchId&&batchCatalog[batchId])){return sum;}return sum+amount*asNum(batchCatalog[batchId].costPerKg);},0);}");
            html.AppendLine("function updateUsageMeta(row){if(!row){return;}var kind=row.getAttribute('data-kind');var meta=row.querySelector('[data-usage-meta]');var select=row.querySelector('select[data-usage-batch]');if(!meta||!select){return;}var batchId=select.value;if(batchId&&batchCatalog[batchId]){var batch=batchCatalog[batchId];var text='Партия: '+batch.batchName+', остаток '+formatNum(batch.remainingKg)+' кг, цена '+formatNum(batch.costPerKg)+' руб';if(kind==='polyol'&&batch.polyolGroup){text+=', группа '+batch.polyolGroup;}meta.textContent=text;return;}meta.textContent='Выберите партию.';}");
            html.AppendLine("function updateUsageTotals(){['isocyanate','isocyanatePm','polyol'].forEach(function(kind){getUsageRows(kind).forEach(updateUsageMeta);var total=document.getElementById(kind+'-usage-total');if(total){total.textContent=formatNum(getUsageKg(kind))+' кг';}});}");
            html.AppendLine("function buildUsageRowHtml(kind,index){var selectHtml=kind==='polyol'?\"" + Js(RenderBatchOptions(data, "polyol", string.Empty, balancesForEditClient)) + "\":(kind==='isocyanatePm'?\"" + Js(RenderBatchOptions(data, "isocyanate_pm", string.Empty, balancesForEditClient)) + "\":\"" + Js(RenderBatchOptions(data, "isocyanate", string.Empty, balancesForEditClient)) + "\");return \"<div class='usage-row' data-kind='\"+kind+\"' data-index='\"+index+\"'><label>Партия<select data-usage-batch='1' name='\"+kind+\"UsageBatchId_\"+index+\"'>\"+selectHtml+\"</select></label><label>Количество, кг<input type='number' step='0.01' min='0' data-usage-kg='1' name='\"+kind+\"UsageKg_\"+index+\"'></label><button type='button' class='secondary' onclick='removeUsageRow(this)'>Убрать</button><div class='usage-meta' data-usage-meta='1'></div></div>\";}");
            html.AppendLine("function addUsageRow(kind){var container=document.getElementById(kind+'-usage-list');var countField=document.querySelector('[name='+kind+'UsageCount]');if(!container||!countField){return;}var index=asNum(countField.value);container.insertAdjacentHTML('beforeend',buildUsageRowHtml(kind,index));countField.value=String(index+1);updateUsageTotals();calcPreview();}");
            html.AppendLine("function removeUsageRow(button){var row=button;while(row&&(!row.className||row.className.indexOf('usage-row')<0)){row=row.parentNode;}if(row&&row.parentNode){row.parentNode.removeChild(row);}updateUsageTotals();calcPreview();}");
            html.AppendLine("function toggleBatchPolyolGroup(){var type=document.querySelector('[name=materialType]');var wrap=document.getElementById('batch-polyol-group');if(!type||!wrap){return;}wrap.style.display=type.value==='polyol'?'grid':'none';}");
            html.AppendLine("function calcPreview(){updateUsageTotals();var isoCost=getUsageCost('isocyanate');var isoPmCost=getUsageCost('isocyanatePm');var polyCost=getUsageCost('polyol');var materials=isoCost+isoPmCost+polyCost;var received=asNum(document.querySelector('[name=receivedFromClient]')&&document.querySelector('[name=receivedFromClient]').value);var gsm=asNum(document.querySelector('[name=gsmExpense]')&&document.querySelector('[name=gsmExpense]').value);var supplies=asNum(document.querySelector('[name=suppliesExpense]')&&document.querySelector('[name=suppliesExpense]').value);var hotel=asNum(document.querySelector('[name=hotelExpense]')&&document.querySelector('[name=hotelExpense]').value);var perDiem=asNum(document.querySelector('[name=perDiemExpense]')&&document.querySelector('[name=perDiemExpense]').value);var agent=asNum(document.querySelector('[name=agentCommission]')&&document.querySelector('[name=agentCommission]').value);var f1=asNum(document.querySelector('[name=fzpWorker1]')&&document.querySelector('[name=fzpWorker1]').value);var f2=asNum(document.querySelector('[name=fzpWorker2]')&&document.querySelector('[name=fzpWorker2]').value);var preview=document.getElementById('preview');if(preview){preview.value='Материалы: '+materials.toLocaleString('ru-RU')+' руб; результат объекта: '+(received-materials-gsm-supplies-hotel-perDiem-agent-f1-f2).toLocaleString('ru-RU')+' руб';}}");
            html.AppendLine("function installerFieldAllowed(name){return name==='id'||name==='gsmExpense'||name==='suppliesExpense'||name==='hotelExpense'||name==='perDiemExpense'||name==='isocyanateUsageCount'||name==='isocyanatePmUsageCount'||name==='polyolUsageCount'||name.indexOf('isocyanateUsageBatchId_')===0||name.indexOf('isocyanateUsageKg_')===0||name.indexOf('isocyanatePmUsageBatchId_')===0||name.indexOf('isocyanatePmUsageKg_')===0||name.indexOf('polyolUsageBatchId_')===0||name.indexOf('polyolUsageKg_')===0;}");
            html.AppendLine("function applyRoleRestrictions(){var role=document.body.getAttribute('data-role');if(role==='installer'){Array.prototype.forEach.call(document.querySelectorAll(\"form[action='/settings'],form[action='/save-batch'],form[action='/cash-agents'],form[action='/delete-batch'],form[action='/delete-client'],form[action='/delete-cash-agent'],form[action='/import'],a[href='/export'],a[href='/export-postgres'],a[href*='batch_edit='],a[href*='cash_edit=']\"),function(el){el.classList.add('admin-only-inline');if(el.tagName==='FORM'){el.style.display='none';}else{el.style.display='none';}});var installerForm=document.querySelector('#client-form form');if(!installerForm){return;}Array.prototype.forEach.call(installerForm.querySelectorAll('input,select,textarea'),function(el){var type=(el.getAttribute('type')||'').toLowerCase();var name=el.getAttribute('name')||'';if(type==='hidden'||installerFieldAllowed(name)){return;}el.setAttribute('readonly','readonly');el.setAttribute('disabled','disabled');});var installerPreview=document.getElementById('preview');if(installerPreview){installerPreview.removeAttribute('disabled');installerPreview.setAttribute('readonly','readonly');}var installerSubmit=installerForm.querySelector(\"button[type='submit']\");var installerIdInput=installerForm.querySelector(\"input[name='id']\");if(installerIdInput&&(!installerIdInput.value||installerIdInput.value==='')&&installerSubmit){installerSubmit.disabled=true;installerSubmit.textContent='Выберите клиента из списка';var installerNote=document.createElement('div');installerNote.className='admin-only-note';installerNote.textContent='Монтажник меняет расход материалов и расходы объекта только в уже созданных карточках клиентов.';installerForm.insertBefore(installerNote,installerForm.firstChild.nextSibling);}return;}if(role!=='founder'){return;}var founderForm=document.querySelector('#client-form form');if(!founderForm){return;}Array.prototype.forEach.call(founderForm.querySelectorAll('input,select,textarea,button'),function(el){var type=(el.getAttribute('type')||'').toLowerCase();if(type==='hidden'){return;}if(el.tagName==='BUTTON'){el.disabled=true;return;}el.setAttribute('readonly','readonly');el.setAttribute('disabled','disabled');});var founderPreview=document.getElementById('preview');if(founderPreview){founderPreview.removeAttribute('disabled');founderPreview.setAttribute('readonly','readonly');}var founderNote=document.getElementById('founder-readonly-note');if(founderNote){founderNote.style.display='block';}}");
            html.AppendLine("function decorateHeader(){var actions=document.querySelector('.hero-actions');if(!actions){return;}if(document.body.getAttribute('data-role')==='installer'){actions.innerHTML=\"<a class='button' href='#client-form'>Расход материалов</a>\";}}");
            html.AppendLine("document.addEventListener('change',function(){calcPreview();toggleBatchPolyolGroup();});document.addEventListener('input',calcPreview);document.addEventListener('DOMContentLoaded',function(){toggleBatchPolyolGroup();updateUsageTotals();calcPreview();decorateHeader();applyRoleRestrictions();});");
            html.AppendLine("function confirmDeleteClient(){return confirm('Удалить клиента? Расход по партиям будет снят автоматически.');}");
            html.AppendLine("function confirmDeleteBatch(){return confirm('Удалить партию? Если по ней уже есть расход, удаление будет отклонено.');}");
            html.AppendLine("function confirmDeleteCashEntry(){return confirm('Удалить запись выдачи наличных агенту?');}");
            html.AppendLine("function confirmDeleteUser(){return confirm('Удалить учетную запись? Активные сессии этого пользователя будут завершены.');}");
            html.AppendLine("</script>");
            html.AppendLine("</head>");
            html.AppendLine("<body class='role-" + A(string.IsNullOrWhiteSpace(currentRoleKey) ? "installer" : currentRoleKey) + "' data-role='" + A(string.IsNullOrWhiteSpace(currentRoleKey) ? "installer" : currentRoleKey) + "'>");
            html.AppendLine("<header class='hero'>");
            html.AppendLine(RenderHeroMain(
                canManageAll
                    ? (canEditAll ? "CRM с учетом клиентов и объектов" : "CRM с учетом клиентов и объектов")
                    : "CRM клиентов",
                canManageAll
                    ? (canEditAll
                        ? "Главная страница администратора теперь сосредоточена на клиентских карточках и оперативной работе. Касса, материалы и аналитика вынесены в отдельные разделы."
                        : "Учредитель видит все данные по клиентам, кассе, материалам и аналитике, но работает на этой странице только в режиме просмотра.")
                    : "На экране оставлены только инструменты для работы с клиентскими карточками и таблицей клиентов."));
            html.AppendLine("<div class='hero-actions'>" + (canManageAll ? (canEditAll ? "<a class='button' href='#client-form'>+ Клиент</a>" : string.Empty) + "<a class='button secondary' href='/export'>Экспорт JSON</a><a class='button secondary' href='/export-postgres'>Экспорт PostgreSQL</a>" : "<a class='button' href='#client-form'>+ Клиент</a>") + "</div>");
            html.AppendLine("<div class='hero-meta'><div class='user-badge'><span>" + H(currentUsername) + "</span><span>&bull;</span><span>" + H(currentRole) + "</span></div><div class='hero-meta-actions'>" + (canManageAll ? "<a class='button secondary' href='/materials'>Материалы</a><a class='button secondary' href='/analytics'>Аналитика</a><a class='button secondary' href='/cash-summary'>Касса</a><a class='button secondary' href='/accounts'>Учетные записи</a>" + RenderJournalNavButton(auditAttention) : string.Empty) + "<form method='post' action='/logout' class='inline-form'><button class='secondary' type='submit'>Выйти</button></form></div></div>");
            html.AppendLine("</header>");
            html.AppendLine("<main>");

            if (!string.IsNullOrWhiteSpace(flash))
            {
                html.AppendLine("<div class='flash ok'>" + H(flash) + "</div>");
            }

            if (!string.IsNullOrWhiteSpace(error))
            {
                html.AppendLine("<div class='flash error'>" + H(error) + "</div>");
            }

            html.AppendLine("<section class='section'>");
            html.AppendLine("<div class='section-title'><h2>Фильтр клиентов</h2><span class='small'>Поиск работает по имени, телефону, email и комментарию.</span></div>");
            html.AppendLine("<form class='filters' method='get' action='/'>");
            html.AppendLine("<label>Поиск<input name='q' value='" + A(query) + "' placeholder='Имя, телефон, email, комментарий'></label>");
            html.AppendLine("<label>Источник<select name='source'><option value=''>Все</option>" + RenderOptions(BuildOptionSet(data.clients.Select(delegate(ClientRecord item) { return item.adSource; }), DefaultSources), source) + "</select></label>");
            html.AppendLine("<label>Статус<select name='status'><option value=''>Все</option>" + RenderOptions(BuildOptionSet(data.clients.Select(delegate(ClientRecord item) { return item.status; }), DefaultStatuses), status) + "</select></label>");
            html.AppendLine("<label>Дата с<input type='date' name='date_from' value='" + A(dateFrom) + "'></label>");
            html.AppendLine("<label>Дата по<input type='date' name='date_to' value='" + A(dateTo) + "'></label>");
            html.AppendLine("<button type='submit'>Применить</button>");
            html.AppendLine("<a class='button secondary' href='/'>Сбросить</a>");
            html.AppendLine("</form>");
            html.AppendLine("</section>");

            html.AppendLine("<section class='section' id='client-form'>");
            html.AppendLine("<div class='section-title'><h2>" + (editingClient != null ? "Редактирование клиента" : "Карточка клиента") + "</h2><span class='small'>Карточка клиента и расход материалов по объекту.</span></div>");
            html.AppendLine("<form method='post' action='/save-client' class='form-grid'>");
            html.AppendLine("<input type='hidden' name='id' value='" + A(editingClient != null ? editingClient.id : string.Empty) + "'>");
            if (canManageAll && !canEditAll)
            {
                html.AppendLine("<div id='founder-readonly-note' class='admin-only-note' style='grid-column:1/-1'>Учредитель видит все данные по карточке клиента, но не может ничего изменять. Для просмотра другой карточки используйте кнопку <strong>Открыть</strong> в таблице ниже.</div>");
            }
            html.AppendLine("<div class='group-title'>Данные клиента</div>");
            html.AppendLine("<label>Имя клиента *<input required name='fullName' value='" + A(editingClient != null ? editingClient.fullName : string.Empty) + "'></label>");
            html.AppendLine("<label>Телефон *<input required name='phone' value='" + A(editingClient != null ? editingClient.phone : string.Empty) + "'></label>");
            html.AppendLine("<label>Email<input type='email' name='email' value='" + A(editingClient != null ? editingClient.email : string.Empty) + "'></label>");
            html.AppendLine("<label>Источник<select name='adSource'>" + RenderOptions(BuildOptionSet(data.clients.Select(delegate(ClientRecord item) { return item.adSource; }), DefaultSources), editingClient != null ? editingClient.adSource : DefaultSources[0]) + "</select></label>");
            html.AppendLine("<label>Дата обращения<input type='date' name='requestDate' value='" + A(editingClient != null && !string.IsNullOrWhiteSpace(editingClient.requestDate) ? editingClient.requestDate : DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)) + "'></label>");
            html.AppendLine(RenderNumberField("Сумма сделки, руб", "dealAmount", editingClient != null ? editingClient.dealAmount : 0m));
            html.AppendLine("<label>Статус<select name='status'>" + RenderOptions(BuildOptionSet(data.clients.Select(delegate(ClientRecord item) { return item.status; }), DefaultStatuses), editingClient != null ? editingClient.status : "Новый") + "</select></label>");
            html.AppendLine("<div class='group-title'>Расход материала и партии</div>");
            html.AppendLine(RenderMaterialUsageEditor(data, "isocyanate", "Изоционат", editingIsocyanateUsages, balancesForEditClient));
            html.AppendLine(RenderMaterialUsageEditor(data, "isocyanatePm", "Изоционат ПМ", editingIsocyanatePmUsages, balancesForEditClient));
            html.AppendLine(RenderMaterialUsageEditor(data, "polyol", "Полиол", editingPolyolUsages, balancesForEditClient));
            html.AppendLine("<div class='group-title'>" + (canManageAll ? "Касса объекта" : "Расходы объекта") + "</div>");
            if (canManageAll)
            {
                html.AppendLine(RenderNumberField("Получено от клиента, руб", "receivedFromClient", editingClient != null ? editingClient.receivedFromClient : 0m));
            }
            html.AppendLine(RenderNumberField("Расходы ГСМ, руб", "gsmExpense", editingClient != null ? editingClient.gsmExpense : 0m));
            html.AppendLine(RenderNumberField("Пленка, скотч и т.д., руб", "suppliesExpense", editingClient != null ? editingClient.suppliesExpense : 0m));
            html.AppendLine(RenderNumberField("Гостиница, руб", "hotelExpense", editingClient != null ? editingClient.hotelExpense : 0m));
            html.AppendLine(RenderNumberField("Суточные, руб", "perDiemExpense", editingClient != null ? editingClient.perDiemExpense : 0m));
            if (canManageAll)
            {
                html.AppendLine(RenderNumberField("Комиссия агента, руб", "agentCommission", editingClient != null ? editingClient.agentCommission : 0m));
                html.AppendLine(RenderNumberField("ФЗП работника 1, руб", "fzpWorker1", editingClient != null ? editingClient.fzpWorker1 : 0m));
                html.AppendLine(RenderNumberField("ФЗП работника 2, руб", "fzpWorker2", editingClient != null ? editingClient.fzpWorker2 : 0m));
                html.AppendLine("<label>Предварительный расчет<input id='preview' readonly></label>");
            }
            html.AppendLine("<label style='grid-column:1/-1'>Комментарий<textarea name='comment'>" + H(editingClient != null ? editingClient.comment : string.Empty) + "</textarea></label>");
            if (canEditAll || !canManageAll)
            {
                html.AppendLine("<div class='actions' style='grid-column:1/-1'><button type='submit'>" + (editingClient != null ? "Сохранить изменения" : "Сохранить клиента") + "</button><a class='button secondary' href='/#client-form'>Сбросить</a></div>");
            }
            else
            {
                html.AppendLine("<div class='actions' style='grid-column:1/-1'><a class='button secondary' href='/#client-form'>Сбросить выбор</a></div>");
            }
            html.AppendLine("</form>");
            html.AppendLine("</section>");

            html.AppendLine("<section class='section'>");
            html.AppendLine("<div class='section-title'><h2>Клиенты</h2><span class='small'>" + (canManageAll ? "Материалы считаются только по выбранным партиям." : "Основная рабочая таблица по клиентским карточкам.") + "</span></div>");
            if (canManageAll)
            {
                html.AppendLine("<div class='table-wrap'><table><thead><tr><th>Клиент</th><th>Телефон</th><th>Источник</th><th>Дата</th><th>Сделка</th><th>Получено</th><th>Материалы</th><th>ГСМ / расходники</th><th>Результат объекта</th><th>Статус</th><th>Комментарий</th><th>Действия</th></tr></thead><tbody>");
            }
            else
            {
                html.AppendLine("<div class='table-wrap'><table><thead><tr><th>Клиент</th><th>Телефон</th><th>Источник</th><th>Дата</th><th>Материалы</th><th>ГСМ / расходники</th><th>ФЗП</th><th>Статус</th><th>Комментарий</th><th>Действия</th></tr></thead><tbody>");
            }
            AppendClientRows(html, data, filteredClients, canManageAll, canEditAll);
            html.AppendLine("</tbody></table></div>");
            html.AppendLine("</section>");

            if (canManageAll)
            {
                html.AppendLine("<section class='section'>");
                html.AppendLine("<div class='section-title'><h2>Импорт / экспорт</h2><span class='small'>" + (canEditAll ? "Импорт заменяет текущую базу. Можно скачать резервную копию в JSON или SQL-скрипт для PostgreSQL." : "Учредитель может скачивать резервные копии базы, но не может импортировать и заменять данные.") + "</span></div>");
                if (canEditAll)
                {
                    html.AppendLine("<form class='form-grid' method='post' action='/import' enctype='multipart/form-data'>");
                    html.AppendLine("<label style='grid-column:1/4'>Файл JSON<input type='file' name='file' accept='application/json' required></label>");
                    html.AppendLine("<div class='actions' style='align-items:end'><button type='submit'>Импортировать</button><a class='button secondary' href='/export'>Скачать JSON</a><a class='button secondary' href='/export-postgres'>Скачать PostgreSQL</a></div>");
                    html.AppendLine("</form>");
                }
                else
                {
                    html.AppendLine("<div class='actions'><a class='button secondary' href='/export'>Скачать JSON</a><a class='button secondary' href='/export-postgres'>Скачать PostgreSQL</a></div>");
                }
                html.AppendLine("</section>");
            }

            html.AppendLine("</main>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");
            return html.ToString();
        }

        public static string RenderAccountsPage(
            AppData data,
            string flash,
            string error,
            string currentLogin,
            string currentUsername,
            string currentRole,
            bool canEditAll)
        {
            StringBuilder html = new StringBuilder(32000);
            html.AppendLine("<!doctype html>");
            html.AppendLine("<html lang='ru'>");
            html.AppendLine("<head>");
            html.AppendLine("<meta charset='utf-8'>");
            html.AppendLine("<title>Учетные записи</title>");
            html.AppendLine("<meta name='viewport' content='width=device-width, initial-scale=1'>");
            html.AppendLine("<style>");
            html.AppendLine(":root{color-scheme:light;font-family:'Segoe UI',Tahoma,sans-serif;--bg:#eef3ef;--card:#ffffff;--ink:#18231d;--muted:#5c6b61;--line:#d5ddd7;--brand:#14532d;--danger:#b91c1c;--shadow:0 18px 45px rgba(24,35,29,.08)}*{box-sizing:border-box}body{margin:0;background:radial-gradient(circle at top left,#f7faf7 0,#eef3ef 55%,#e5ece6 100%);color:var(--ink)}a{text-decoration:none}main{max-width:1560px;margin:0 auto;padding:24px 18px 42px}.hero{background:linear-gradient(135deg,#163c2a,#1d4f35 60%,#2f855a 100%);color:#fff;padding:30px 24px;display:flex;justify-content:space-between;gap:18px;align-items:flex-end;flex-wrap:wrap;box-shadow:var(--shadow)}.hero h1{margin:0 0 8px;font-size:34px;line-height:1.08}.hero p{margin:0;max-width:760px;color:rgba(255,255,255,.82)}.button,button{border:0;border-radius:12px;background:var(--brand);color:#fff;padding:11px 16px;font-size:14px;font-weight:700;cursor:pointer;display:inline-flex;align-items:center;justify-content:center}.button.secondary,.secondary{background:#edf4ee!important;color:var(--ink)!important}.button.danger,.danger{background:var(--danger)!important}.section{background:var(--card);border:1px solid rgba(21,40,30,.06);border-radius:22px;padding:22px;margin-top:18px;box-shadow:var(--shadow)}.section-title{display:flex;justify-content:space-between;gap:12px;align-items:flex-end;flex-wrap:wrap;margin-bottom:14px}.section-title h2{margin:0;font-size:24px}.small{color:var(--muted);font-size:13px;line-height:1.45}.flash{padding:14px 16px;border-radius:16px;margin-top:16px;font-weight:700}.flash.ok{background:#e8f7eb;color:#14532d;border:1px solid #b7e0c2}.flash.error{background:#fff0f0;color:#991b1b;border:1px solid #f0c3c3}.form-grid{display:grid;grid-template-columns:repeat(4,minmax(180px,1fr));gap:14px}.table-wrap{overflow:auto;border-radius:18px;border:1px solid var(--line)}table{width:100%;border-collapse:collapse;min-width:980px;background:#fff}th,td{padding:12px;border-bottom:1px solid #e6ece7;vertical-align:top;text-align:left;font-size:14px}th{background:#f8fbf8;color:#526257;text-transform:uppercase;font-size:12px;letter-spacing:.04em}.actions{display:flex;gap:8px;flex-wrap:wrap}.actions form{margin:0}.hint{padding:12px 14px;border-radius:14px;background:#f9faf6;border:1px solid #e6ebdf;color:#46544a}.hero-meta{display:grid;gap:8px;justify-items:end}.hero-meta-actions{display:flex;gap:10px;align-items:center;justify-content:flex-end;flex-wrap:wrap}.user-badge{display:inline-flex;gap:8px;align-items:center;padding:8px 12px;border-radius:999px;background:rgba(255,255,255,.14);font-size:13px;font-weight:700}.inline-form{display:inline}label{display:grid;gap:6px;font-size:14px;font-weight:700;color:#223128}input,select{width:100%;padding:11px 12px;border-radius:12px;border:1px solid #cfd8d2;background:#fff;color:#111827;font-size:14px}@media(max-width:1250px){.form-grid{grid-template-columns:1fr 1fr}}@media(max-width:760px){main{padding:18px 12px 34px}.hero{padding:24px 18px}.hero h1{font-size:29px}.form-grid{grid-template-columns:1fr}table{min-width:760px}}");
            AppendHeroBrandStyles(html);
            html.AppendLine("</style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            html.AppendLine("<header class='hero'>");
            html.AppendLine(RenderHeroMain("Учетные записи", canEditAll ? "Здесь администратор управляет логинами для ролей Администратор, Учредитель и Монтажник. Системные учетные записи admin и sp остаются в базе всегда." : "Учредитель видит все учетные записи и роли, но не может создавать, удалять или менять доступы пользователей."));
            html.AppendLine("<div class='hero-meta'><div class='user-badge'><span>" + H(currentUsername) + "</span><span>&bull;</span><span>" + H(currentRole) + "</span></div><div class='hero-meta-actions'><a class='button secondary' href='/'>Назад в CRM</a><a class='button secondary' href='/materials'>Материалы</a><a class='button secondary' href='/analytics'>Аналитика</a><a class='button secondary' href='/cash-summary'>Касса</a>" + RenderJournalNavButton(BuildAuditAttentionSummary(data)) + "<form method='post' action='/logout' class='inline-form'><button class='secondary' type='submit'>Выйти</button></form></div></div>");
            html.AppendLine("</header>");
            html.AppendLine("<main>");

            if (!string.IsNullOrWhiteSpace(flash))
            {
                html.AppendLine("<div class='flash ok'>" + H(flash) + "</div>");
            }

            if (!string.IsNullOrWhiteSpace(error))
            {
                html.AppendLine("<div class='flash error'>" + H(error) + "</div>");
            }

            html.AppendLine(RenderUserAccountsSection(data, currentLogin, canEditAll));
            html.AppendLine("</main>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");
            return html.ToString();
        }

        public static string RenderAnalyticsPage(
            AppData data,
            string query,
            string source,
            string status,
            string dateFrom,
            string dateTo,
            string chartDateFrom,
            string chartDateTo,
            string currentUsername,
            string currentRole)
        {
            List<ClientRecord> filteredClients = FilterClients(data.clients, query, source, status, dateFrom, dateTo);
            List<ClientRecord> chartClients = FilterClients(data.clients, query, source, status, string.Empty, string.Empty);
            List<StockRow> stockRows = Calculations.BuildStockRows(data);

            decimal totalReceived = filteredClients.Sum(delegate(ClientRecord client) { return client.receivedFromClient; });
            decimal totalDeals = filteredClients.Sum(delegate(ClientRecord client) { return client.dealAmount; });
            decimal totalMaterials = filteredClients.Sum(delegate(ClientRecord client)
            {
                return Calculations.CalculateClientCost(data, client).totalMaterialCost;
            });
            decimal totalProjectResult = filteredClients.Sum(delegate(ClientRecord client)
            {
                return Calculations.CalculateClientCost(data, client).cashBalance;
            });
            decimal totalMaterialCashExpense = Calculations.GetTotalBatchCashExpense(data);
            decimal totalAgentCashIssued = Calculations.GetTotalAgentCashIssued(data);
            decimal totalRepairExpense = Calculations.GetEquipmentRepairExpense(data);
            decimal totalAdvertisingExpense = Calculations.GetAdvertisingExpense(data);
            decimal totalCashJournal = Calculations.GetCashJournalTotal(data);
            decimal totalRealCashBalance = Calculations.CalculateRealCashBalance(data);
            decimal totalStockKg = stockRows.Sum(delegate(StockRow row) { return row.remainingKg; });

            StringBuilder html = new StringBuilder(64000);
            html.AppendLine("<!doctype html>");
            html.AppendLine("<html lang='ru'>");
            html.AppendLine("<head>");
            html.AppendLine("<meta charset='utf-8'>");
            html.AppendLine("<title>Аналитика</title>");
            html.AppendLine("<meta name='viewport' content='width=device-width, initial-scale=1'>");
            html.AppendLine("<style>");
            html.AppendLine(":root{color-scheme:light;font-family:'Segoe UI',Tahoma,sans-serif;--bg:#eef3ef;--card:#ffffff;--ink:#18231d;--muted:#5c6b61;--line:#d5ddd7;--brand:#14532d;--accent:#b45309;--danger:#b91c1c;--shadow:0 18px 45px rgba(24,35,29,.08)}*{box-sizing:border-box}body{margin:0;background:radial-gradient(circle at top left,#f7faf7 0,#eef3ef 55%,#e5ece6 100%);color:var(--ink)}a{text-decoration:none}main{max-width:1560px;margin:0 auto;padding:24px 18px 42px}.hero{background:linear-gradient(135deg,#163c2a,#1d4f35 60%,#2f855a 100%);color:#fff;padding:30px 24px;display:flex;justify-content:space-between;gap:18px;align-items:flex-end;flex-wrap:wrap;box-shadow:var(--shadow)}.hero h1{margin:0 0 8px;font-size:34px;line-height:1.08}.hero p{margin:0;max-width:760px;color:rgba(255,255,255,.82)}.button,button{border:0;border-radius:12px;background:var(--brand);color:#fff;padding:11px 16px;font-size:14px;font-weight:700;cursor:pointer;display:inline-flex;align-items:center;justify-content:center}.button.secondary,.secondary{background:#edf4ee!important;color:var(--ink)!important}.section{background:var(--card);border:1px solid rgba(21,40,30,.06);border-radius:22px;padding:22px;margin-top:18px;box-shadow:var(--shadow)}.section-title{display:flex;justify-content:space-between;gap:12px;align-items:flex-end;flex-wrap:wrap;margin-bottom:14px}.section-title h2{margin:0;font-size:24px}.small{color:var(--muted);font-size:13px;line-height:1.45}.stats{display:grid;grid-template-columns:repeat(6,minmax(160px,1fr));gap:12px}.stat{background:linear-gradient(180deg,#fff,#f7faf7);border:1px solid var(--line);border-radius:18px;padding:15px}.stat strong{display:block;font-size:24px;margin-top:8px}.stat .small{display:block;margin-top:7px}.filters{display:grid;grid-template-columns:minmax(220px,1.2fr) 210px 170px 165px 165px auto auto;gap:12px;align-items:end}.summary-grid{display:grid;grid-template-columns:repeat(2,minmax(300px,1fr));gap:16px}.summary-card{border:1px solid var(--line);border-radius:18px;padding:16px;background:linear-gradient(180deg,#fff,#fafcf9)}.summary-card h3{margin:0 0 12px;font-size:18px}.summary-list{display:grid;gap:10px}.summary-line{display:flex;justify-content:space-between;gap:12px;border-bottom:1px dashed #d8dfd8;padding-bottom:8px}.summary-line:last-child{border-bottom:0;padding-bottom:0}.money,.num{white-space:nowrap;font-weight:700}.chart-card{display:grid;gap:18px}.chart-header{display:flex;justify-content:space-between;gap:16px;align-items:flex-start;flex-wrap:wrap}.chart-header h3{margin:0 0 6px;font-size:22px}.chart-legend{display:flex;gap:10px;flex-wrap:wrap;align-items:flex-start}.legend-item{display:inline-flex;gap:8px;align-items:center;padding:8px 12px;border-radius:999px;border:1px solid var(--line);background:#f8fbf8;font-size:13px;font-weight:700}.swatch{width:12px;height:12px;border-radius:999px;display:inline-block;flex:0 0 auto}.swatch.received{background:var(--brand)}.swatch.profit{background:var(--accent)}.chart-wrap{overflow-x:auto}.chart-svg{display:block;width:100%;min-width:900px;height:auto}.grid-line{stroke:#dfe6e0;stroke-width:1}.axis-line{stroke:#9fb3a6;stroke-width:1.2}.line-received{fill:none;stroke:var(--brand);stroke-width:3;stroke-linecap:round;stroke-linejoin:round}.line-profit{fill:none;stroke:var(--accent);stroke-width:3;stroke-linecap:round;stroke-linejoin:round}.point-received{fill:var(--brand)}.point-profit{fill:var(--accent)}.axis-text{fill:#6a7b70;font-size:12px;font-family:'Segoe UI',Tahoma,sans-serif}.chart-empty{padding:24px;border:1px dashed var(--line);border-radius:18px;background:#f8fbf8}.hero-meta{display:grid;gap:8px;justify-items:end}.hero-meta-actions{display:flex;gap:10px;align-items:center;justify-content:flex-end;flex-wrap:wrap}.user-badge{display:inline-flex;gap:8px;align-items:center;padding:8px 12px;border-radius:999px;background:rgba(255,255,255,.14);font-size:13px;font-weight:700}.inline-form{display:inline}.pm-material{font-weight:900}label{display:grid;gap:6px;font-size:14px;font-weight:700;color:#223128}input,select{width:100%;padding:11px 12px;border-radius:12px;border:1px solid #cfd8d2;background:#fff;color:#111827;font-size:14px}@media(max-width:1250px){.stats{grid-template-columns:repeat(3,1fr)}.filters,.summary-grid{grid-template-columns:1fr 1fr}}@media(max-width:760px){main{padding:18px 12px 34px}.hero{padding:24px 18px}.hero h1{font-size:29px}.stats,.filters,.summary-grid{grid-template-columns:1fr}.chart-svg{min-width:760px}}");
            AppendHeroBrandStyles(html);
            html.AppendLine("</style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            html.AppendLine("<header class='hero'>");
            html.AppendLine(RenderHeroMain("Аналитика", "На этой странице собраны сводки по клиентам, объектам, кассе и остаткам. Фильтр ниже влияет на клиентские показатели и аналитические срезы по выборке."));
            html.AppendLine("<div class='hero-meta'><div class='user-badge'><span>" + H(currentUsername) + "</span><span>&bull;</span><span>" + H(currentRole) + "</span></div><div class='hero-meta-actions'><a class='button secondary' href='/'>Назад в CRM</a><a class='button secondary' href='/materials'>Материалы</a><a class='button secondary' href='/cash-summary'>Касса</a><a class='button secondary' href='/accounts'>Учетные записи</a><a class='button secondary' href='/journal'>Журнал</a><form method='post' action='/logout' class='inline-form'><button class='secondary' type='submit'>Выйти</button></form></div></div>");
            html.AppendLine("</header>");
            html.AppendLine("<main>");
            html.AppendLine("<section class='section'>");
            html.AppendLine("<div class='section-title'><h2>Фильтр аналитики</h2><span class='small'>Поиск работает по имени, телефону, email и комментарию. Касса и склад остаются глобальными, а клиентские показатели и сводки ниже считаются по текущей выборке.</span></div>");
            html.AppendLine("<form class='filters' method='get' action='/analytics'>");
            html.AppendLine("<label>Поиск<input name='q' value='" + A(query) + "' placeholder='Имя, телефон, email, комментарий'></label>");
            html.AppendLine("<label>Источник<select name='source'><option value=''>Все</option>" + RenderOptions(BuildOptionSet(data.clients.Select(delegate(ClientRecord item) { return item.adSource; }), DefaultSources), source) + "</select></label>");
            html.AppendLine("<label>Статус<select name='status'><option value=''>Все</option>" + RenderOptions(BuildOptionSet(data.clients.Select(delegate(ClientRecord item) { return item.status; }), DefaultStatuses), status) + "</select></label>");
            html.AppendLine("<label>Дата с<input type='date' name='date_from' value='" + A(dateFrom) + "'></label>");
            html.AppendLine("<label>Дата по<input type='date' name='date_to' value='" + A(dateTo) + "'></label>");
            html.AppendLine("<button type='submit'>Применить</button>");
            html.AppendLine("<a class='button secondary' href='/analytics'>Сбросить</a>");
            html.AppendLine("</form>");
            html.AppendLine("</section>");
            html.AppendLine("<section class='section'>");
            html.AppendLine("<div class='section-title'><h2>График за текущий месяц</h2><span class='small'>По умолчанию показывается текущий календарный месяц. Ниже можно выставить свой период, при этом стартовая дата для ручного выбора уже подготовлена с 01.06.2025.</span></div>");
            html.AppendLine("<form class='filters' method='get' action='/analytics' style='margin-bottom:14px'>");
            html.AppendLine("<input type='hidden' name='q' value='" + A(query) + "'>");
            html.AppendLine("<input type='hidden' name='source' value='" + A(source) + "'>");
            html.AppendLine("<input type='hidden' name='status' value='" + A(status) + "'>");
            html.AppendLine("<input type='hidden' name='date_from' value='" + A(dateFrom) + "'>");
            html.AppendLine("<input type='hidden' name='date_to' value='" + A(dateTo) + "'>");
            html.AppendLine("<label>Период с<input type='date' name='chart_date_from' value='" + A(!string.IsNullOrWhiteSpace(chartDateFrom) ? chartDateFrom : "2025-06-01") + "'></label>");
            html.AppendLine("<label>Период по<input type='date' name='chart_date_to' value='" + A(!string.IsNullOrWhiteSpace(chartDateTo) ? chartDateTo : DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)) + "'></label>");
            html.AppendLine("<button type='submit'>Показать период</button>");
            html.AppendLine("<a class='button secondary' href='/analytics" + BuildAnalyticsQueryString(query, source, status, dateFrom, dateTo) + "'>Текущий месяц</a>");
            html.AppendLine("</form>");
            html.AppendLine(RenderCurrentMonthChart(data, chartClients, chartDateFrom, chartDateTo));
            html.AppendLine("</section>");
            html.AppendLine("<section class='section'>");
            html.AppendLine("<div class='section-title'><h2>Сводная аналитика</h2><span class='small'>Клиентские показатели и результат объектов считаются по текущей выборке: " + filteredClients.Count.ToString(RuCulture) + " из " + data.clients.Count.ToString(RuCulture) + " клиентов.</span></div>");
            html.AppendLine("<div class='stats'>");
            html.AppendLine(RenderStat("Клиентов в выборке", filteredClients.Count.ToString(RuCulture), "Всего в базе: " + data.clients.Count.ToString(RuCulture)));
            html.AppendLine(RenderStat("Получено от клиентов", FormatMoney(totalReceived), "Сумма оплат по выборке"));
            html.AppendLine(RenderStat("Сумма сделок", FormatMoney(totalDeals), "Плановая выручка по выборке"));
            html.AppendLine(RenderStat("Материалы", FormatMoney(totalMaterials), "Себестоимость по партиям"));
            html.AppendLine(RenderStat("Результат объектов", FormatMoney(totalProjectResult), "После себестоимости, ГСМ, расходников, гостиницы, суточных, агента и ФЗП"));
            html.AppendLine(RenderStat("Закупка из кассы", FormatMoney(totalMaterialCashExpense), "Фактические выплаты поставщикам по всей базе"));
            html.AppendLine(RenderStat("Остаток кассы", FormatMoney(totalRealCashBalance), "Глобально: после закупки материалов, ГСМ, расходников, гостиницы, суточных, агента, выдачи наличных и ФЗП"));
            html.AppendLine(RenderStat("Наличные агентам", FormatMoney(totalAgentCashIssued), "Суммарно по Александру и Илье"));
            html.AppendLine(RenderStat("Ремонт оборудования", FormatMoney(totalRepairExpense), "Отдельный расход из кассы"));
            html.AppendLine(RenderStat("Реклама", FormatMoney(totalAdvertisingExpense), "Отдельный расход из кассы"));
            html.AppendLine(RenderStat("Расходы из кассы", FormatMoney(totalCashJournal), "Агенты, ремонт оборудования и реклама"));
            html.AppendLine(RenderStat("Остаток склада", FormatNumber(totalStockKg) + " кг", "Глобальный остаток по всем материалам"));
            html.AppendLine("</div>");
            html.AppendLine("</section>");
            html.AppendLine("<section class='section'>");
            html.AppendLine("<div class='section-title'><h2>Материальная аналитика</h2><span class='small'>Сводка по складу и стоимости текущих остатков.</span></div>");
            html.AppendLine("<div class='summary-grid'>");
            html.AppendLine(RenderStockSummary(data, stockRows));
            html.AppendLine(RenderPolyolSummary(data));
            html.AppendLine("</div>");
            html.AppendLine("</section>");
            html.AppendLine("<section class='section'>");
            html.AppendLine("<div class='section-title'><h2>Срезы по выборке</h2><span class='small'>Здесь собраны сводки по датам обращений и по группам полиола только для клиентов, попавших в текущий фильтр.</span></div>");
            html.AppendLine("<div class='summary-grid'>");
            html.AppendLine(RenderDateSummary(data, filteredClients));
            html.AppendLine(RenderPolyolSummary(data, filteredClients));
            html.AppendLine("</div>");
            html.AppendLine("</section>");
            html.AppendLine("</main>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");
            return html.ToString();
        }

        private static string RenderCurrentMonthChart(AppData data, IEnumerable<ClientRecord> clients, string chartDateFrom, string chartDateTo)
        {
            DateTime today = DateTime.Today;
            bool useCurrentMonth = string.IsNullOrWhiteSpace(chartDateFrom) && string.IsNullOrWhiteSpace(chartDateTo);
            DateTime periodStart = useCurrentMonth
                ? new DateTime(today.Year, today.Month, 1)
                : ParseChartDateOrDefault(chartDateFrom, new DateTime(2025, 6, 1));
            DateTime periodEnd = useCurrentMonth
                ? new DateTime(today.Year, today.Month, 1).AddMonths(1).AddDays(-1)
                : ParseChartDateOrDefault(chartDateTo, today);

            if (periodStart > periodEnd)
            {
                DateTime swap = periodStart;
                periodStart = periodEnd;
                periodEnd = swap;
            }

            int daysInPeriod = (int)(periodEnd - periodStart).TotalDays + 1;
            if (daysInPeriod <= 0)
            {
                daysInPeriod = 1;
            }

            decimal[] receivedValues = new decimal[daysInPeriod];
            decimal[] profitValues = new decimal[daysInPeriod];
            int dealsCount = 0;

            foreach (ClientRecord client in (clients ?? Enumerable.Empty<ClientRecord>()).Where(delegate(ClientRecord item) { return item != null; }))
            {
                DateTime requestDate;
                if (!TryParseClientDate(client.requestDate, out requestDate))
                {
                    continue;
                }

                if (requestDate.Date < periodStart || requestDate.Date > periodEnd)
                {
                    continue;
                }

                int dayIndex = (int)(requestDate.Date - periodStart).TotalDays;
                if (dayIndex < 0 || dayIndex >= daysInPeriod)
                {
                    continue;
                }

                receivedValues[dayIndex] += client.receivedFromClient;
                profitValues[dayIndex] += Calculations.CalculateClientCost(data, client).cashBalance;
                dealsCount++;
            }

            decimal totalReceived = 0m;
            decimal totalProfit = 0m;
            decimal maxValue = 0m;
            decimal minValue = 0m;
            int index;
            for (index = 0; index < daysInPeriod; index++)
            {
                totalReceived += receivedValues[index];
                totalProfit += profitValues[index];

                if (receivedValues[index] > maxValue)
                {
                    maxValue = receivedValues[index];
                }

                if (profitValues[index] > maxValue)
                {
                    maxValue = profitValues[index];
                }

                if (receivedValues[index] < minValue)
                {
                    minValue = receivedValues[index];
                }

                if (profitValues[index] < minValue)
                {
                    minValue = profitValues[index];
                }
            }

            if (maxValue <= minValue)
            {
                if (maxValue == 0m && minValue == 0m)
                {
                    maxValue = 1m;
                }
                else
                {
                    maxValue += 1m;
                    minValue -= 1m;
                }
            }

            const double width = 1040d;
            const double height = 340d;
            const double leftPadding = 88d;
            const double rightPadding = 20d;
            const double topPadding = 18d;
            const double bottomPadding = 42d;
            double usableWidth = width - leftPadding - rightPadding;
            double usableHeight = height - topPadding - bottomPadding;

            StringBuilder html = new StringBuilder();
            html.AppendLine("<div class='chart-card'>");
            html.AppendLine("<div class='chart-header'>");
            html.AppendLine("<div><h3>" + H(useCurrentMonth ? periodStart.ToString("MMMM yyyy", RuCulture) : "Выбранный период") + "</h3><div class='small'>Период: " + H(periodStart.ToString("dd.MM.yyyy", RuCulture) + " - " + periodEnd.ToString("dd.MM.yyyy", RuCulture)) + ".</div><div class='small'>Сделок в периоде: " + dealsCount.ToString(RuCulture) + "</div></div>");
            html.AppendLine("<div class='chart-legend'><span class='legend-item'><span class='swatch received'></span>Получено от клиентов: " + H(FormatMoney(totalReceived)) + "</span><span class='legend-item'><span class='swatch profit'></span>Чистая прибыль: " + H(FormatMoney(totalProfit)) + "</span></div>");
            html.AppendLine("</div>");

            if (dealsCount == 0)
            {
                html.AppendLine("<div class='chart-empty'><strong>" + H(useCurrentMonth ? "За текущий месяц данных пока нет." : "За выбранный период данных пока нет.") + "</strong><div class='small'>График заполнится автоматически, как только в этом периоде появятся клиентские карточки с датами обращений.</div></div>");
                html.AppendLine("</div>");
                return html.ToString();
            }

            double zeroY = GetChartY(0m, minValue, maxValue, topPadding, usableHeight);
            html.AppendLine("<div class='chart-wrap'>");
            html.AppendLine("<svg class='chart-svg' viewBox='0 0 " + width.ToString("0.##", CultureInfo.InvariantCulture) + " " + height.ToString("0.##", CultureInfo.InvariantCulture) + "' role='img' aria-label='График полученных денег и чистой прибыли по выбранному периоду'>");
            html.AppendLine(BuildChartGrid(minValue, maxValue, leftPadding, topPadding, usableWidth, usableHeight));
            html.AppendLine("<line class='axis-line' x1='" + leftPadding.ToString("0.##", CultureInfo.InvariantCulture) + "' y1='" + zeroY.ToString("0.##", CultureInfo.InvariantCulture) + "' x2='" + (leftPadding + usableWidth).ToString("0.##", CultureInfo.InvariantCulture) + "' y2='" + zeroY.ToString("0.##", CultureInfo.InvariantCulture) + "' />");
            html.AppendLine("<polyline class='line-received' points='" + BuildChartPolyline(receivedValues, minValue, maxValue, leftPadding, topPadding, usableWidth, usableHeight) + "' />");
            html.AppendLine("<polyline class='line-profit' points='" + BuildChartPolyline(profitValues, minValue, maxValue, leftPadding, topPadding, usableWidth, usableHeight) + "' />");
            html.AppendLine(BuildChartPoints(receivedValues, minValue, maxValue, leftPadding, topPadding, usableWidth, usableHeight, "point-received"));
            html.AppendLine(BuildChartPoints(profitValues, minValue, maxValue, leftPadding, topPadding, usableWidth, usableHeight, "point-profit"));
            html.AppendLine(BuildChartPeriodLabels(periodStart, daysInPeriod, leftPadding, topPadding + usableHeight + 22d, usableWidth));
            html.AppendLine("</svg>");
            html.AppendLine("</div>");
            html.AppendLine("</div>");
            return html.ToString();
        }

        public static string RenderJournalPage(AppData data, string historyDateFrom, string historyDateTo, string currentUsername, string currentRole)
        {
            AuditAttentionSummary auditAttention = BuildAuditAttentionSummary(data);
            List<AuditEntry> items = (data.auditEntries ?? new List<AuditEntry>())
                .Where(delegate(AuditEntry item) { return item != null; })
                .OrderByDescending(delegate(AuditEntry item) { return Safe(item.createdAt); })
                .ToList();
            DateTime todayLocal = DateTime.Today;
            DateTime? filterFrom = ParseJournalFilterDate(historyDateFrom);
            DateTime? filterTo = ParseJournalFilterDate(historyDateTo);

            if (filterFrom.HasValue && filterTo.HasValue && filterFrom.Value > filterTo.Value)
            {
                DateTime swap = filterFrom.Value;
                filterFrom = filterTo;
                filterTo = swap;
            }

            List<AuditEntry> todayItems = items
                .Where(delegate(AuditEntry item)
                {
                    DateTime? localDate = GetAuditLocalDate(item != null ? item.createdAt : string.Empty);
                    return localDate.HasValue && localDate.Value == todayLocal;
                })
                .ToList();

            List<AuditEntry> historyItems = items
                .Where(delegate(AuditEntry item)
                {
                    DateTime? localDate = GetAuditLocalDate(item != null ? item.createdAt : string.Empty);
                    if (!localDate.HasValue || localDate.Value == todayLocal)
                    {
                        return false;
                    }

                    if (filterFrom.HasValue && localDate.Value < filterFrom.Value)
                    {
                        return false;
                    }

                    if (filterTo.HasValue && localDate.Value > filterTo.Value)
                    {
                        return false;
                    }

                    return true;
                })
                .ToList();

            List<IGrouping<DateTime, AuditEntry>> historyGroups = historyItems
                .GroupBy(delegate(AuditEntry item)
                {
                    DateTime? localDate = GetAuditLocalDate(item != null ? item.createdAt : string.Empty);
                    return localDate ?? DateTime.MinValue;
                })
                .OrderByDescending(delegate(IGrouping<DateTime, AuditEntry> group) { return group.Key; })
                .ToList();

            StringBuilder html = new StringBuilder(64000);
            html.AppendLine("<!doctype html>");
            html.AppendLine("<html lang='ru'>");
            html.AppendLine("<head>");
            html.AppendLine("<meta charset='utf-8'>");
            html.AppendLine("<title>Журнал действий</title>");
            html.AppendLine("<meta name='viewport' content='width=device-width, initial-scale=1'>");
            html.AppendLine("<style>");
            html.AppendLine(":root{color-scheme:light;font-family:'Segoe UI',Tahoma,sans-serif;--bg:#eef3ef;--card:#ffffff;--ink:#18231d;--muted:#5c6b61;--line:#d5ddd7;--brand:#14532d;--danger:#b91c1c;--shadow:0 18px 45px rgba(24,35,29,.08)}*{box-sizing:border-box}body{margin:0;background:radial-gradient(circle at top left,#f7faf7 0,#eef3ef 55%,#e5ece6 100%);color:var(--ink)}a{text-decoration:none}main{max-width:1560px;margin:0 auto;padding:24px 18px 42px}.hero{background:linear-gradient(135deg,#163c2a,#1d4f35 60%,#2f855a 100%);color:#fff;padding:30px 24px;display:flex;justify-content:space-between;gap:18px;align-items:flex-end;flex-wrap:wrap;box-shadow:var(--shadow)}.hero h1{margin:0 0 8px;font-size:34px;line-height:1.08}.hero p{margin:0;max-width:760px;color:rgba(255,255,255,.82)}.button,button{border:0;border-radius:12px;background:var(--brand);color:#fff;padding:11px 16px;font-size:14px;font-weight:700;cursor:pointer;display:inline-flex;align-items:center;justify-content:center}.button.secondary,.secondary{background:#edf4ee!important;color:var(--ink)!important}.section{background:var(--card);border:1px solid rgba(21,40,30,.06);border-radius:22px;padding:22px;margin-top:18px;box-shadow:var(--shadow)}.section-title{display:flex;justify-content:space-between;gap:12px;align-items:flex-end;flex-wrap:wrap;margin-bottom:14px}.section-title h2{margin:0;font-size:24px}.small{color:var(--muted);font-size:13px;line-height:1.45}.table-wrap{overflow:auto;border-radius:18px;border:1px solid var(--line)}table{width:100%;border-collapse:collapse;min-width:1080px;background:#fff}th,td{padding:12px;border-bottom:1px solid #e6ece7;vertical-align:top;text-align:left;font-size:14px}th{background:#f8fbf8;color:#526257;text-transform:uppercase;font-size:12px;letter-spacing:.04em}.muted-block{color:var(--muted);font-size:12px;line-height:1.45;margin-top:5px}.audit-target{display:grid;gap:4px}.audit-target .audit-kind{font-weight:700}.audit-target .audit-name{font-weight:600}.audit-target .muted-block{margin-top:0;word-break:break-word}.audit-repeat td{background:#fff7ed}.audit-repeat td:first-child{box-shadow:inset 4px 0 0 #f59e0b}.audit-flag{display:inline-flex;align-items:center;margin-top:6px;padding:4px 8px;border-radius:999px;background:#fef3c7;color:#9a3412;font-size:11px;font-weight:800;line-height:1.1}.attention-note{display:flex;gap:10px;align-items:flex-start;padding:12px 14px;border-radius:16px;background:#fff7ed;border:1px solid #fed7aa;color:#9a3412;margin-bottom:14px}.signal-dot{display:inline-block;width:12px;height:12px;border-radius:999px;background:#dc2626;box-shadow:0 0 0 4px rgba(220,38,38,.12);margin-top:2px;flex:0 0 auto}.hero-meta{display:grid;gap:8px;justify-items:end}.hero-meta-actions{display:flex;gap:10px;align-items:center;justify-content:flex-end;flex-wrap:wrap}.user-badge{display:inline-flex;gap:8px;align-items:center;padding:8px 12px;border-radius:999px;background:rgba(255,255,255,.14);font-size:13px;font-weight:700}.inline-form{display:inline}.journal-filters{display:grid;grid-template-columns:180px 180px auto auto;gap:12px;align-items:end;margin-bottom:18px}.journal-stack{display:grid;gap:18px}.journal-group{border:1px solid var(--line);border-radius:18px;padding:16px;background:linear-gradient(180deg,#fff,#fafcf9)}.journal-group-header{display:flex;justify-content:space-between;gap:12px;align-items:flex-end;flex-wrap:wrap;margin-bottom:12px}.journal-group-header h3{margin:0;font-size:18px}.journal-empty{padding:18px;border:1px dashed var(--line);border-radius:18px;background:#fbfcfb}.journal-day-label{display:inline-flex;align-items:center;gap:8px;background:#edf4ee;border-radius:999px;padding:6px 10px;font-size:12px;font-weight:700;color:#234031}@media(max-width:760px){main{padding:18px 12px 34px}.hero{padding:24px 18px}.hero h1{font-size:29px}table{min-width:920px}.journal-filters{grid-template-columns:1fr}.journal-group{padding:14px}}");
            AppendHeroBrandStyles(html);
            html.AppendLine("</style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            html.AppendLine("<header class='hero'>");
            html.AppendLine(RenderHeroMain("Журнал действий", "Здесь видно, кто вносил изменения в CRM, какие данные менял и когда это произошло."));
            html.AppendLine("<div class='hero-meta'><div class='user-badge'><span>" + H(currentUsername) + "</span><span>&bull;</span><span>" + H(currentRole) + "</span></div><div class='hero-meta-actions'><a class='button secondary' href='/'>Назад в CRM</a><a class='button secondary' href='/analytics'>Аналитика</a><a class='button secondary' href='/cash-summary'>Касса</a><a class='button secondary' href='/materials'>Материалы</a><a class='button secondary' href='/accounts'>Учетные записи</a><form method='post' action='/logout' class='inline-form'><button class='secondary' type='submit'>Выйти</button></form></div></div>");
            html.AppendLine("</header>");
            html.AppendLine("<main>");
            html.AppendLine("<section class='section'>");
            html.AppendLine("<div class='section-title'><h2>История изменений</h2><span class='small'>Журнал доступен для просмотра администраторам и учредителям. Всего записей: " + items.Count.ToString(RuCulture) + ".</span></div>");
            if (auditAttention.RepeatedEntryCount > 0)
            {
                html.AppendLine("<div class='attention-note'><span class='signal-dot'></span><div><strong>Обнаружены повторные корректировки карточек клиентов.</strong><div class='small'>Подсвечены " + auditAttention.RepeatedEntryCount.ToString(RuCulture) + " записей по " + auditAttention.AffectedClientCount.ToString(RuCulture) + " карточкам клиентов. Подсветка считается по самой карточке клиента и работает одинаково для старых и новых пользователей, независимо от того, кто именно вносил правки.</div></div></div>");
            }
            html.AppendLine("<div class='section-title'><h2>Сегодня</h2><span class='small'>Этот блок всегда показывает только текущий день: " + todayLocal.ToString("dd.MM.yyyy", RuCulture) + ".</span></div>");
            if (todayItems.Count == 0)
            {
                html.AppendLine("<div class='journal-empty'><span class='small'>Сегодня действий в журнале пока нет.</span></div>");
            }
            else
            {
                AppendAuditTable(html, data, todayItems, auditAttention, "Сегодня действий в журнале пока нет.");
            }
            html.AppendLine("<div class='section-title' style='margin-top:18px'><h2>История по периоду</h2><span class='small'>Записи ниже сгруппированы по дням. Фильтр влияет только на историю ниже и не скрывает блок за сегодня.</span></div>");
            html.AppendLine("<form class='journal-filters' method='get' action='/journal'>");
            html.AppendLine("<label>Дата с<input type='date' name='date_from' value='" + A(filterFrom.HasValue ? filterFrom.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : string.Empty) + "'></label>");
            html.AppendLine("<label>Дата по<input type='date' name='date_to' value='" + A(filterTo.HasValue ? filterTo.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : string.Empty) + "'></label>");
            html.AppendLine("<button type='submit'>Показать период</button>");
            html.AppendLine("<a class='button secondary' href='/journal'>Сбросить</a>");
            html.AppendLine("</form>");
            if (historyGroups.Count == 0)
            {
                html.AppendLine("<div class='journal-empty'><span class='small'>В выбранном периоде нет записей кроме текущего дня.</span></div>");
            }
            else
            {
                html.AppendLine("<div class='journal-stack'>");
                foreach (IGrouping<DateTime, AuditEntry> group in historyGroups)
                {
                    List<AuditEntry> groupItems = group.ToList();
                    html.AppendLine("<div class='journal-group'>");
                    html.AppendLine("<div class='journal-group-header'><div><h3>" + H(FormatJournalGroupDate(group.Key)) + "</h3><div class='small'>Записей за день: " + groupItems.Count.ToString(RuCulture) + "</div></div><span class='journal-day-label'>Период</span></div>");
                    AppendAuditTable(html, data, groupItems, auditAttention, string.Empty);
                    html.AppendLine("</div>");
                }
                html.AppendLine("</div>");
            }
            html.AppendLine("</section>");
            html.AppendLine("</main>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");
            return html.ToString();
        }

        public static string RenderCashSummaryPage(
            AppData data,
            string editCashEntryId,
            string flash,
            string error,
            string dateFrom,
            string dateTo,
            string currentUsername,
            string currentRole,
            bool canEditAll)
        {
            AgentCashEntry editingCashEntry = data.agentCashEntries.FirstOrDefault(delegate(AgentCashEntry item)
            {
                return item != null && string.Equals(item.id, editCashEntryId, StringComparison.OrdinalIgnoreCase);
            });
            string effectiveDateFrom = !string.IsNullOrWhiteSpace(dateFrom)
                ? dateFrom
                : new DateTime(2025, 6, 1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string effectiveDateTo = !string.IsNullOrWhiteSpace(dateTo)
                ? dateTo
                : DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            StringBuilder html = new StringBuilder(96000);
            html.AppendLine("<!doctype html>");
            html.AppendLine("<html lang='ru'>");
            html.AppendLine("<head>");
            html.AppendLine("<meta charset='utf-8'>");
            html.AppendLine("<title>Сводная статистика</title>");
            html.AppendLine("<meta name='viewport' content='width=device-width, initial-scale=1'>");
            html.AppendLine("<style>");
            html.AppendLine(":root{color-scheme:light;font-family:'Segoe UI',Tahoma,sans-serif;--bg:#eef3ef;--card:#ffffff;--ink:#18231d;--muted:#5c6b61;--line:#d5ddd7;--brand:#14532d;--danger:#b91c1c;--shadow:0 18px 45px rgba(24,35,29,.08)}*{box-sizing:border-box}body{margin:0;background:radial-gradient(circle at top left,#f7faf7 0,#eef3ef 55%,#e5ece6 100%);color:var(--ink)}a{text-decoration:none}main{max-width:1560px;margin:0 auto;padding:24px 18px 42px}.hero{background:linear-gradient(135deg,#163c2a,#1d4f35 60%,#2f855a 100%);color:#fff;padding:30px 24px;display:flex;justify-content:space-between;gap:18px;align-items:flex-end;flex-wrap:wrap;box-shadow:var(--shadow)}.hero h1{margin:0 0 8px;font-size:34px;line-height:1.08}.hero p{margin:0;max-width:760px;color:rgba(255,255,255,.82)}.button,button{border:0;border-radius:12px;background:var(--brand);color:#fff;padding:11px 16px;font-size:14px;font-weight:700;cursor:pointer;display:inline-flex;align-items:center;justify-content:center}.button.secondary,.secondary{background:#edf4ee!important;color:var(--ink)!important}.button.danger,.danger{background:var(--danger)!important}.section{background:var(--card);border:1px solid rgba(21,40,30,.06);border-radius:22px;padding:22px;margin-top:18px;box-shadow:var(--shadow)}.section-title{display:flex;justify-content:space-between;gap:12px;align-items:flex-end;flex-wrap:wrap;margin-bottom:14px}.section-title h2{margin:0;font-size:24px}.small{color:var(--muted);font-size:13px;line-height:1.45}.summary-grid{display:grid;grid-template-columns:repeat(2,minmax(320px,1fr));gap:16px}.summary-card{border:1px solid var(--line);border-radius:18px;padding:16px;background:linear-gradient(180deg,#fff,#fafcf9)}.summary-card h3{margin:0 0 12px;font-size:18px}.summary-list{display:grid;gap:10px}.summary-line{display:flex;justify-content:space-between;gap:12px;border-bottom:1px dashed #d8dfd8;padding-bottom:8px}.summary-line:last-child{border-bottom:0;padding-bottom:0}.table-wrap{overflow:auto;border-radius:18px;border:1px solid var(--line)}table{width:100%;border-collapse:collapse;min-width:920px;background:#fff}th,td{padding:12px;border-bottom:1px solid #e6ece7;vertical-align:top;text-align:left;font-size:14px}th{background:#f8fbf8;color:#526257;text-transform:uppercase;font-size:12px;letter-spacing:.04em}.money{white-space:nowrap;font-weight:700}.negative{color:#991b1b}.positive{color:#14532d}.actions{display:flex;gap:8px;flex-wrap:wrap}.actions form{margin:0}.muted-block{color:var(--muted);font-size:12px;line-height:1.45;margin-top:5px}.filters{display:grid;grid-template-columns:repeat(2,minmax(170px,200px)) auto auto;gap:12px;align-items:end;margin:0 0 16px}label{display:grid;gap:6px;font-size:14px;font-weight:700;color:#223128}input,select,textarea{width:100%;padding:11px 12px;border-radius:12px;border:1px solid #cfd8d2;background:#fff;color:#111827;font-size:14px}textarea{resize:vertical;min-height:84px}.hero-meta{display:grid;gap:8px;justify-items:end}.hero-meta-actions{display:flex;gap:10px;align-items:center;justify-content:flex-end;flex-wrap:wrap}.user-badge{display:inline-flex;gap:8px;align-items:center;padding:8px 12px;border-radius:999px;background:rgba(255,255,255,.14);font-size:13px;font-weight:700}.inline-form{display:inline}.flash{padding:14px 16px;border-radius:16px;margin-top:16px;font-weight:700}.flash.ok{background:#e8f7eb;color:#14532d;border:1px solid #b7e0c2}.flash.error{background:#fff0f0;color:#991b1b;border:1px solid #f0c3c3}.cash-timeline-card{margin-top:16px}.cash-period-head{display:flex;justify-content:space-between;gap:16px;align-items:flex-end;flex-wrap:wrap;margin-bottom:16px}.cash-period-head h3{margin:0 0 6px;font-size:22px}.cash-kpis{display:grid;grid-template-columns:repeat(4,minmax(180px,1fr));gap:12px;margin-bottom:16px}.cash-kpi{padding:14px 16px;border:1px solid var(--line);border-radius:16px;background:#f8fbf8}.cash-kpi strong{display:block;font-size:24px;line-height:1.1;margin-top:6px}.cash-day-table{min-width:1320px}.cash-day-table td{vertical-align:top}.cash-day-breakdown{display:grid;gap:6px;min-width:260px}.cash-day-breakdown div{display:flex;justify-content:space-between;gap:16px}.cash-day-breakdown span:last-child{font-weight:700;white-space:nowrap}.cash-total-row td{background:#f8fbf8;font-weight:700}.cash-date-cell{display:grid;gap:4px}.cash-date-cell strong{font-size:15px}.cash-empty{padding:18px;border:1px dashed var(--line);border-radius:18px;background:#f8fbf8}@media(max-width:1250px){.summary-grid{grid-template-columns:1fr}.cash-kpis{grid-template-columns:repeat(2,1fr)}}@media(max-width:760px){main{padding:18px 12px 34px}.hero{padding:24px 18px}.hero h1{font-size:29px}table{min-width:860px}.cash-kpis,.filters{grid-template-columns:1fr}}");
            AppendHeroBrandStyles(html);
            html.AppendLine("</style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            html.AppendLine("<header class='hero'>");
            html.AppendLine(RenderHeroMain("Сводная статистика", canEditAll ? "Здесь собраны расходы из кассы, статистика по кассе и движение денег по датам." : "Учредитель видит все движения по кассе и историю расходов, но не может добавлять, удалять или редактировать кассовые записи."));
            html.AppendLine("<div class='hero-meta'><div class='user-badge'><span>" + H(currentUsername) + "</span><span>&bull;</span><span>" + H(currentRole) + "</span></div><div class='hero-meta-actions'><a class='button secondary' href='/'>Назад в CRM</a><a class='button secondary' href='/materials'>Материалы</a><a class='button secondary' href='/analytics'>Аналитика</a><a class='button secondary' href='/accounts'>Учетные записи</a><a class='button secondary' href='/journal'>Журнал</a><form method='post' action='/logout' class='inline-form'><button class='secondary' type='submit'>Выйти</button></form></div></div>");
            html.AppendLine("</header>");
            html.AppendLine("<main>");

            if (!string.IsNullOrWhiteSpace(flash))
            {
                html.AppendLine("<div class='flash ok'>" + H(flash) + "</div>");
            }

            if (!string.IsNullOrWhiteSpace(error))
            {
                html.AppendLine("<div class='flash error'>" + H(error) + "</div>");
            }

            if (!canEditAll)
            {
                html.AppendLine("<div class='hint'>Режим просмотра для учредителя: все показатели и журнал расходов видны, но любые изменения кассы отключены.</div>");
            }

            html.AppendLine("<section class='section' id='cash-stats'>");
            html.AppendLine("<div class='section-title'><h2>Кассовые инструменты</h2><span class='small'>Редактирование журнала расходов и сводка по деньгам.</span></div>");
            html.AppendLine("<form method='get' action='/cash-summary' class='filters'>");
            html.AppendLine("<label>Дата с<input type='date' name='date_from' value='" + A(effectiveDateFrom) + "'></label>");
            html.AppendLine("<label>Дата по<input type='date' name='date_to' value='" + A(effectiveDateTo) + "'></label>");
            html.AppendLine("<button type='submit'>Применить период</button>");
            html.AppendLine("<a class='button secondary' href='/cash-summary'>Сбросить</a>");
            html.AppendLine("</form>");
            html.AppendLine("<div class='summary-grid'>");
            html.AppendLine(RenderCashSummaryV2(data));
            if (canEditAll)
            {
                html.AppendLine(RenderAgentCashEditorV2(data, editingCashEntry, "/cash-summary#cash-stats"));
            }
            html.AppendLine("</div>");
            html.AppendLine(RenderCashTimelineV2(data, effectiveDateFrom, effectiveDateTo));
            html.AppendLine(RenderAgentCashJournalV2(data, "/cash-summary", canEditAll));
            html.AppendLine("</section>");
            html.AppendLine("</main>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");
            return html.ToString();
        }

        public static string RenderMaterialsPage(
            AppData data,
            string editBatchId,
            string flash,
            string error,
            string currentUsername,
            string currentRole,
            bool canEditAll)
        {
            MaterialBatch editingBatch = data.batches.FirstOrDefault(delegate(MaterialBatch item)
            {
                return item != null && string.Equals(item.id, editBatchId, StringComparison.OrdinalIgnoreCase);
            });
            Dictionary<string, BatchBalance> balances = Calculations.BuildBatchBalances(data, null);
            List<StockRow> stockRows = Calculations.BuildStockRows(data);
            int legacyClients = CountLegacyClients(data);

            StringBuilder html = new StringBuilder(96000);
            html.AppendLine("<!doctype html>");
            html.AppendLine("<html lang='ru'>");
            html.AppendLine("<head>");
            html.AppendLine("<meta charset='utf-8'>");
            html.AppendLine("<title>Материалы</title>");
            html.AppendLine("<meta name='viewport' content='width=device-width, initial-scale=1'>");
            html.AppendLine("<style>");
            html.AppendLine(":root{color-scheme:light;font-family:'Segoe UI',Tahoma,sans-serif;--bg:#eef3ef;--card:#ffffff;--ink:#18231d;--muted:#5c6b61;--line:#d5ddd7;--brand:#14532d;--danger:#b91c1c;--shadow:0 18px 45px rgba(24,35,29,.08)}*{box-sizing:border-box}body{margin:0;background:radial-gradient(circle at top left,#f7faf7 0,#eef3ef 55%,#e5ece6 100%);color:var(--ink)}a{text-decoration:none}main{max-width:1560px;margin:0 auto;padding:24px 18px 42px}.hero{background:linear-gradient(135deg,#163c2a,#1d4f35 60%,#2f855a 100%);color:#fff;padding:30px 24px;display:flex;justify-content:space-between;gap:18px;align-items:flex-end;flex-wrap:wrap;box-shadow:var(--shadow)}.hero h1{margin:0 0 8px;font-size:34px;line-height:1.08}.hero p{margin:0;max-width:760px;color:rgba(255,255,255,.82)}.button,button{border:0;border-radius:12px;background:var(--brand);color:#fff;padding:11px 16px;font-size:14px;font-weight:700;cursor:pointer;display:inline-flex;align-items:center;justify-content:center}.button.secondary,.secondary{background:#edf4ee!important;color:var(--ink)!important}.button.warn,.warn{background:#f59e0b!important;color:#1f2937!important}.button.danger,.danger{background:var(--danger)!important}.section{background:var(--card);border:1px solid rgba(21,40,30,.06);border-radius:22px;padding:22px;margin-top:18px;box-shadow:var(--shadow)}.section-title{display:flex;justify-content:space-between;gap:12px;align-items:flex-end;flex-wrap:wrap;margin-bottom:14px}.section-title h2{margin:0;font-size:24px}.small{color:var(--muted);font-size:13px;line-height:1.45}.hint{padding:12px 14px;border-radius:14px;background:#f9faf6;border:1px solid #e6ebdf;color:#46544a}.flash{padding:14px 16px;border-radius:16px;margin-top:16px;font-weight:700}.flash.ok{background:#e8f7eb;color:#14532d;border:1px solid #b7e0c2}.flash.error{background:#fff0f0;color:#991b1b;border:1px solid #f0c3c3}.prices{display:grid;grid-template-columns:repeat(7,minmax(145px,1fr));gap:12px;align-items:end}.warehouse-top{display:grid;grid-template-columns:minmax(0,1.1fr) minmax(380px,.9fr);gap:18px}.stock-cards{display:grid;grid-template-columns:repeat(4,minmax(210px,1fr));gap:12px;align-items:stretch}.stat{background:linear-gradient(180deg,#fff,#f7faf7);border:1px solid var(--line);border-radius:18px;padding:16px;min-height:162px}.stat strong{display:block;font-size:28px;line-height:1.1;margin-top:10px}.stat .small{display:block}.stock-card-meta{display:grid;gap:8px;margin-top:12px}.stock-card-meta div{display:flex;justify-content:space-between;gap:12px;align-items:baseline;padding-top:8px;border-top:1px dashed #d8dfd8}.stock-card-meta div:first-child{border-top:0;padding-top:0}.batch-grid{display:grid;grid-template-columns:repeat(4,minmax(160px,1fr));gap:14px}.inventory-field{display:grid;gap:6px}.group-title{grid-column:1/-1;padding-top:8px;border-top:1px solid var(--line);font-size:13px;font-weight:800;letter-spacing:.04em;text-transform:uppercase;color:#395345}.summary-grid{display:grid;grid-template-columns:repeat(2,minmax(300px,1fr));gap:16px}.summary-card{border:1px solid var(--line);border-radius:18px;padding:16px;background:linear-gradient(180deg,#fff,#fafcf9)}.summary-card h3{margin:0 0 12px;font-size:18px}.summary-list{display:grid;gap:10px}.summary-line{display:flex;justify-content:space-between;gap:12px;border-bottom:1px dashed #d8dfd8;padding-bottom:8px}.summary-line:last-child{border-bottom:0;padding-bottom:0}.table-wrap{overflow:auto;border-radius:18px;border:1px solid var(--line)}table{width:100%;border-collapse:collapse;min-width:1120px;background:#fff}th,td{padding:12px;border-bottom:1px solid #e6ece7;vertical-align:top;text-align:left;font-size:14px}th{background:#f8fbf8;color:#526257;text-transform:uppercase;font-size:12px;letter-spacing:.04em}.money,.num{white-space:nowrap;font-weight:700}.muted-block{color:var(--muted);font-size:12px;line-height:1.45;margin-top:5px}.negative{color:#991b1b}.positive{color:#14532d}.actions{display:flex;gap:8px;flex-wrap:wrap}.actions form{margin:0}.delete-batch-form{display:grid;gap:8px;min-width:220px}.delete-batch-form input{padding:9px 10px;font-size:13px}.delete-batch-form button{width:100%}label{display:grid;gap:6px;font-size:14px;font-weight:700;color:#223128}input,select,textarea{width:100%;padding:11px 12px;border-radius:12px;border:1px solid #cfd8d2;background:#fff;color:#111827;font-size:14px}textarea{resize:vertical;min-height:84px}.pill-note{display:inline-flex;align-items:center;gap:8px;background:#fef3c7;color:#7c2d12;border-radius:999px;padding:7px 12px;font-size:12px;font-weight:800}.hero-meta{display:grid;gap:8px;justify-items:end}.hero-meta-actions{display:flex;gap:10px;align-items:center;justify-content:flex-end;flex-wrap:wrap}.user-badge{display:inline-flex;gap:8px;align-items:center;padding:8px 12px;border-radius:999px;background:rgba(255,255,255,.14);font-size:13px;font-weight:700}.inline-form{display:inline}.pm-material{font-weight:900}@media(max-width:1250px){.prices,.batch-grid,.summary-grid{grid-template-columns:1fr 1fr}.stock-cards{grid-template-columns:1fr 1fr}.warehouse-top{grid-template-columns:1fr}}@media(max-width:760px){main{padding:18px 12px 34px}.hero{padding:24px 18px}.hero h1{font-size:29px}.prices,.batch-grid,.stock-cards,.summary-grid{grid-template-columns:1fr}table{min-width:960px}.delete-batch-form{min-width:180px}}");
            AppendHeroBrandStyles(html);
            html.AppendLine("</style>");
            html.AppendLine("<script>");
            html.AppendLine("function toggleBatchPolyolGroup(){var type=document.querySelector('[name=materialType]');var wrap=document.getElementById('batch-polyol-group');if(!type||!wrap){return;}wrap.style.display=type.value==='polyol'?'grid':'none';}");
            html.AppendLine("function toggleStockAdjustmentMode(){var select=document.querySelector('[name=adjustmentType]');var mode=select?select.value:'writeoff';var writeoff=document.getElementById('stock-writeoff-field');var inventory=document.getElementById('stock-inventory-field');if(writeoff){writeoff.style.display=mode==='inventory'?'none':'grid';}if(inventory){inventory.style.display=mode==='inventory'?'grid':'none';}}");
            html.AppendLine("function resetDeleteBatchPasswords(){Array.prototype.forEach.call(document.querySelectorAll('input[data-delete-batch-password]'),function(input){input.value='';});}");
            html.AppendLine("function confirmDeleteBatch(form){var passwordField=form?form.querySelector('input[data-delete-batch-password]'):null;if(!passwordField||!passwordField.value){alert('Введите пароль текущей учетной записи для удаления партии.');if(passwordField){passwordField.focus();}return false;}return confirm('Удалить партию? Если по ней уже есть расход, удаление будет отклонено.');}");
            html.AppendLine("function confirmDeletePolyolTransfer(){return confirm('Удалить перенос полиола? Для созданной партии она тоже будет удалена, а для существующей количество вернется обратно, если оно еще не израсходовано.');}");
            html.AppendLine("function confirmDeleteStockAdjustment(){return confirm('Удалить запись инвентаризации? Остаток партии будет пересчитан назад.');}");
            html.AppendLine("document.addEventListener('DOMContentLoaded',function(){toggleBatchPolyolGroup();toggleStockAdjustmentMode();resetDeleteBatchPasswords();});document.addEventListener('change',function(){toggleBatchPolyolGroup();toggleStockAdjustmentMode();});window.addEventListener('pageshow',resetDeleteBatchPasswords);");
            html.AppendLine("</script>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            html.AppendLine("<header class='hero'>");
            html.AppendLine(RenderHeroMain("Материалы", canEditAll ? "Здесь собраны оприходование партий, складские остатки, переносы полиола и список всех партий на складе." : "Учредитель видит складские остатки, партии, переносы и инвентаризацию, но не может менять складские данные."));
            html.AppendLine("<div class='hero-meta'><div class='user-badge'><span>" + H(currentUsername) + "</span><span>&bull;</span><span>" + H(currentRole) + "</span></div><div class='hero-meta-actions'><a class='button secondary' href='/'>Назад в CRM</a><a class='button secondary' href='/analytics'>Аналитика</a><a class='button secondary' href='/cash-summary'>Касса</a><a class='button secondary' href='/accounts'>Учетные записи</a><a class='button secondary' href='/journal'>Журнал</a><form method='post' action='/logout' class='inline-form'><button class='secondary' type='submit'>Выйти</button></form></div></div>");
            html.AppendLine("</header>");
            html.AppendLine("<main>");

            if (!string.IsNullOrWhiteSpace(flash))
            {
                html.AppendLine("<div class='flash ok'>" + H(flash) + "</div>");
            }

            if (!string.IsNullOrWhiteSpace(error))
            {
                html.AppendLine("<div class='flash error'>" + H(error) + "</div>");
            }

            if (!canEditAll)
            {
                html.AppendLine("<div class='hint'>Режим просмотра для учредителя: склад, партии, переносы и инвентаризация доступны только для чтения.</div>");
            }

            html.AppendLine("<section class='section'>");
            html.AppendLine("<div class='section-title'><h2>Склад и партии</h2><span class='small'>Оприходование ведется партиями, расход происходит автоматически при сохранении клиента, а закупка может сразу отражаться в кассе.</span></div>");
            if (canEditAll)
            {
                html.AppendLine("<div id='batch-form' style='margin-top:18px'>");
                html.AppendLine("<form method='post' action='/save-batch' class='batch-grid'>");
                html.AppendLine("<input type='hidden' name='id' value='" + A(editingBatch != null ? editingBatch.id : string.Empty) + "'>");
                html.AppendLine("<div class='group-title'>" + (editingBatch != null ? "Редактирование партии" : "Оприходование новой партии") + "</div>");
                html.AppendLine("<label>Материал<select name='materialType'>" + RenderMaterialTypeOptions(editingBatch != null ? editingBatch.materialType : "isocyanate") + "</select></label>");
                html.AppendLine("<label>Партия / номер<input name='batchName' required value='" + A(editingBatch != null ? editingBatch.batchName : string.Empty) + "' placeholder='Например, 27-04 / Химтраст'></label>");
                html.AppendLine("<label>Поставщик<input name='supplier' value='" + A(editingBatch != null ? editingBatch.supplier : string.Empty) + "' placeholder='Химтраст, Huntsman и т.п.'></label>");
                html.AppendLine("<label>Дата прихода<input type='date' name='receiptDate' value='" + A(editingBatch != null && !string.IsNullOrWhiteSpace(editingBatch.receiptDate) ? editingBatch.receiptDate : DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)) + "'></label>");
                html.AppendLine("<label id='batch-polyol-group'>Группа полиола<select name='polyolGroup'>" + RenderPolyolGroupOptions(editingBatch != null ? editingBatch.polyolGroup : "10") + "</select></label>");
                html.AppendLine(RenderNumberField("Количество, кг", "quantityKg", editingBatch != null ? editingBatch.quantityKg : 0m));
                html.AppendLine(RenderNumberField("Цена, руб/кг", "costPerKg", editingBatch != null ? editingBatch.costPerKg : 0m));
                html.AppendLine(RenderNumberField("Оплачено из кассы, руб", "cashExpense", editingBatch != null ? editingBatch.cashExpense : 0m));
                html.AppendLine("<label style='grid-column:1/-1'>Комментарий<textarea name='comment'>" + H(editingBatch != null ? editingBatch.comment : string.Empty) + "</textarea></label>");
                html.AppendLine("<div class='actions' style='grid-column:1/-1'><button type='submit'>" + (editingBatch != null ? "Сохранить партию" : "Оприходовать") + "</button><a class='button secondary' href='/materials#batch-form'>Сбросить</a></div>");
                html.AppendLine("</form>");
                html.AppendLine("</div>");
            }
            html.AppendLine("<div class='summary-grid' style='margin-top:18px'>");
            html.AppendLine(RenderStockTotalOverview(stockRows));
            html.AppendLine("</div>");
            html.AppendLine("<div class='stock-cards' style='margin-top:18px'>");
            html.AppendLine(RenderStockCard(stockRows, "isocyanate", ""));
            html.AppendLine(RenderStockCard(stockRows, "isocyanate_pm", ""));
            html.AppendLine(RenderStockCard(stockRows, "polyol", "10"));
            html.AppendLine(RenderStockCard(stockRows, "polyol", "20"));
            html.AppendLine(RenderStockCard(stockRows, "polyol", "30"));
            html.AppendLine(RenderStockCard(stockRows, "polyol", "40"));
            html.AppendLine(RenderStockCard(stockRows, "polyol", "Заливка"));
            html.AppendLine(RenderStockCard(stockRows, "polyol", "ПМ"));
            html.AppendLine("</div>");
            html.AppendLine("<div class='hint' style='margin-top:14px'>");
            html.AppendLine("<strong>Как это работает:</strong><br>1. Приходите материал как партию с количеством, ценой за кг и при необходимости суммой оплаты из кассы.<br>2. В карточке клиента можно распределить изоционат, <strong>Изоционат ПМ</strong> и полиол по нескольким партиям сразу, а заливку учитывать через группу полиола <strong>Заливка</strong>.<br>3. При необходимости полиол можно перенести из одной группы в другую: в существующую партию или в новую целевую партию.<br>4. Для отходов и расхождений по фактическому остатку используйте инвентаризацию склада ниже: она корректирует остаток без редактирования приходной партии.");
            html.AppendLine("</div>");
            if (legacyClients > 0)
            {
                html.AppendLine("<div class='hint' style='margin-top:12px'><span class='pill-note'>Внимание: " + legacyClients.ToString(RuCulture) + " клиент(ов) пока без партий</span><div class='small' style='margin-top:8px'>У этих записей расход материалов еще не привязан к партиям. Откройте карточку клиента и выберите партии для каждого материала, чтобы дальше работать только через склад.</div></div>");
            }
            html.AppendLine("</section>");

            html.AppendLine("<section class='section' id='polyol-transfer'>");
            html.AppendLine("<div class='section-title'><h2>Перенос полиола между группами</h2><span class='small'>Можно либо выбрать существующую целевую партию, либо оставить её пустой и создать новую партию в нужной группе.</span></div>");
            if (canEditAll)
            {
                html.AppendLine("<form method='post' action='/transfer-polyol' class='batch-grid'>");
                html.AppendLine("<div class='group-title'>Новый перенос</div>");
                html.AppendLine("<label>Исходная партия<select name='sourceBatchId'>" + RenderPolyolTransferSourceOptions(data, balances) + "</select></label>");
                html.AppendLine("<label>Целевая существующая партия<select name='targetBatchId'>" + RenderPolyolTransferTargetOptions(data, balances) + "</select></label>");
                html.AppendLine("<label>Целевая группа для новой партии<select name='targetPolyolGroup'>" + RenderPolyolGroupOptions("30") + "</select></label>");
                html.AppendLine(RenderNumberField("Количество, кг", "quantityKg", 0m));
                html.AppendLine("<label>Дата переноса<input type='date' name='transferDate' value='" + A(DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)) + "'></label>");
                html.AppendLine("<label>Название новой партии<input name='targetBatchName' placeholder='Нужно только если не выбрана существующая партия'></label>");
                html.AppendLine("<label>Комментарий / примечание<input name='comment' placeholder='Например, подготовка смеси под объект'></label>");
                html.AppendLine("<div class='actions' style='grid-column:1/-1'><button type='submit'>Перенести полиол</button><a class='button secondary' href='/materials#polyol-transfer'>Сбросить</a></div>");
                html.AppendLine("</form>");
            }
            html.AppendLine("<div class='table-wrap' style='margin-top:18px'><table><thead><tr><th>Дата</th><th>Из какой партии</th><th>В какую группу</th><th>Целевая партия</th><th>Количество</th><th>Комментарий</th><th>Действия</th></tr></thead><tbody>");
            AppendPolyolTransferRows(html, data, balances, canEditAll);
            html.AppendLine("</tbody></table></div>");
            html.AppendLine("</section>");

            html.AppendLine("<section class='section' id='stock-inventory'>");
            html.AppendLine("<div class='section-title'><h2>Инвентаризация склада</h2><span class='small'>Под этой таблицей фиксируются списание отходов и инвентаризация по фактическому остатку партии.</span></div>");
            if (canEditAll)
            {
                html.AppendLine("<form method='post' action='/save-stock-adjustment' class='batch-grid'>");
                html.AppendLine("<div class='group-title'>Складская корректировка</div>");
                html.AppendLine("<label>Операция<select name='adjustmentType'>" + RenderStockAdjustmentTypeOptions("writeoff") + "</select></label>");
                html.AppendLine("<label>Партия<select name='batchId'>" + RenderStockAdjustmentBatchOptions(data, balances) + "</select></label>");
                html.AppendLine("<label>Дата операции<input type='date' name='operationDate' value='" + A(DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)) + "'></label>");
                html.AppendLine("<label id='stock-writeoff-field' class='inventory-field'>Списать отходы, кг<input type='number' step='0.01' min='0' name='writeoffKg'></label>");
                html.AppendLine("<label id='stock-inventory-field' class='inventory-field'>Фактический остаток, кг<input type='number' step='0.01' min='0' name='actualRemainingKg'></label>");
                html.AppendLine("<label style='grid-column:1/-1'>Комментарий<textarea name='comment' placeholder='Например, отходы после заливки или результат пересчета склада'></textarea></label>");
                html.AppendLine("<div class='hint' style='grid-column:1/-1'><strong>Подсказка:</strong> списание отходов уменьшает остаток партии на указанное количество. Инвентаризация не списывает расход отдельно, а сразу приводит остаток партии к фактическому значению.</div>");
                html.AppendLine("<div class='actions' style='grid-column:1/-1'><button type='submit'>Сохранить корректировку</button><a class='button secondary' href='/materials#stock-inventory'>Сбросить</a></div>");
                html.AppendLine("</form>");
            }
            html.AppendLine("<div class='table-wrap' style='margin-top:18px'><table><thead><tr><th>Дата</th><th>Операция</th><th>Материал</th><th>Партия</th><th>Было</th><th>Введено</th><th>Корректировка</th><th>Стало</th><th>Комментарий</th><th>Действия</th></tr></thead><tbody>");
            AppendStockAdjustmentRows(html, data, balances, canEditAll);
            html.AppendLine("</tbody></table></div>");
            html.AppendLine("</section>");

            html.AppendLine("<section class='section' id='batches-table'>");
            html.AppendLine("<div class='section-title'><h2>Партии на складе</h2><span class='small'>Остаток считается автоматически: приход партии минус расход по клиентским карточкам, переносы из исходных партий полиола и складские корректировки по инвентаризации.</span></div>");
            html.AppendLine("<div class='table-wrap'><table><thead><tr><th>Материал</th><th>Партия</th><th>Поставщик</th><th>Дата прихода</th><th>Цена</th><th>Приход</th><th>Оплачено из кассы</th><th>Расход</th><th>Остаток</th><th>Комментарий</th><th>Действия</th></tr></thead><tbody>");
            AppendBatchRows(html, data, balances, "/materials", canEditAll);
            html.AppendLine("</tbody></table></div>");
            html.AppendLine("</section>");

            html.AppendLine("</main>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");
            return html.ToString();
        }

        private static List<ClientRecord> FilterClients(List<ClientRecord> clients, string query, string source, string status, string dateFrom, string dateTo)
        {
            IEnumerable<ClientRecord> result = clients.Where(delegate(ClientRecord item) { return item != null; });

            if (!string.IsNullOrWhiteSpace(query))
            {
                string needle = query.Trim().ToLowerInvariant();
                result = result.Where(delegate(ClientRecord item)
                {
                    return Safe(item.fullName).ToLowerInvariant().Contains(needle)
                        || Safe(item.phone).ToLowerInvariant().Contains(needle)
                        || Safe(item.email).ToLowerInvariant().Contains(needle)
                        || Safe(item.comment).ToLowerInvariant().Contains(needle);
                });
            }

            if (!string.IsNullOrWhiteSpace(source))
            {
                result = result.Where(delegate(ClientRecord item) { return string.Equals(item.adSource, source, StringComparison.OrdinalIgnoreCase); });
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                result = result.Where(delegate(ClientRecord item) { return string.Equals(item.status, status, StringComparison.OrdinalIgnoreCase); });
            }

            if (!string.IsNullOrWhiteSpace(dateFrom))
            {
                result = result.Where(delegate(ClientRecord item) { return string.CompareOrdinal(Safe(item.requestDate), dateFrom) >= 0; });
            }

            if (!string.IsNullOrWhiteSpace(dateTo))
            {
                result = result.Where(delegate(ClientRecord item) { return string.CompareOrdinal(Safe(item.requestDate), dateTo) <= 0; });
            }

            return result
                .OrderByDescending(delegate(ClientRecord item) { return Safe(item.requestDate); })
                .ThenByDescending(delegate(ClientRecord item) { return Safe(item.updatedAt); })
                .ToList();
        }

        private static void AppendBatchRows(StringBuilder html, AppData data, Dictionary<string, BatchBalance> balances, string basePath, bool canEditAll)
        {
            List<MaterialBatch> items = data.batches
                .Where(delegate(MaterialBatch batch) { return batch != null; })
                .OrderByDescending(delegate(MaterialBatch batch) { return Safe(batch.receiptDate); })
                .ThenBy(delegate(MaterialBatch batch) { return Safe(batch.batchName); })
                .ToList();

            if (items.Count == 0)
            {
                html.AppendLine("<tr><td colspan='11'><span class='small'>Партий пока нет. Добавьте первую приходную партию, и она станет доступна в клиентских карточках.</span></td></tr>");
                return;
            }

            foreach (MaterialBatch batch in items)
            {
                BatchBalance balance = balances.ContainsKey(batch.id) ? balances[batch.id] : new BatchBalance();
                bool referencedByTransfer = Calculations.IsBatchReferencedByPolyolTransfer(data, batch.id);
                bool referencedByAdjustment = Calculations.IsBatchReferencedByStockAdjustment(data, batch.id);
                PolyolTransferEntry relatedCreatedTransfer = (data.polyolTransfers ?? new List<PolyolTransferEntry>()).FirstOrDefault(delegate(PolyolTransferEntry transfer)
                {
                    return transfer != null
                        && !transfer.targetExistingBatch
                        && string.Equals(transfer.targetBatchId, batch.id, StringComparison.OrdinalIgnoreCase);
                });
                MaterialBatch sourceBatch = relatedCreatedTransfer != null ? Calculations.FindBatch(data, relatedCreatedTransfer.sourceBatchId) : null;
                string remainingClass = balance.remainingKg < 0m ? "negative" : "positive";
                bool deleteBlocked = balance.usedKg > 0m || referencedByTransfer || referencedByAdjustment;
                string deletePlaceholder = referencedByTransfer
                    ? "Сначала удалите перенос полиола"
                    : (referencedByAdjustment
                        ? "Сначала удалите инвентаризацию"
                        : (balance.usedKg > 0m ? "Партия уже использована" : "Пароль текущей учётной записи"));
                html.AppendLine("<tr>");
                html.AppendLine("<td><strong>" + RenderMaterialTitle(batch.materialType, string.Empty) + "</strong>" + (batch.materialType == "polyol" ? "<div class='muted-block'>Группа " + RenderPolyolGroupLabel(batch.polyolGroup) + "</div>" : string.Empty) + "</td>");
                html.AppendLine("<td><strong>" + H(batch.batchName) + "</strong>"
                    + (relatedCreatedTransfer != null ? "<div class='muted-block'>Создано переносом из " + H(sourceBatch != null ? DataLabels.BatchDisplay(sourceBatch) : "исходной партии") + "</div>" : string.Empty)
                    + (balance.incomingKg > 0m ? "<div class='muted-block'>Входящий перенос: +" + H(FormatNumber(balance.incomingKg)) + " кг</div>" : string.Empty)
                    + (balance.adjustmentKg != 0m ? "<div class='muted-block'>Инвентаризация: " + H((balance.adjustmentKg > 0m ? "+" : string.Empty) + FormatNumber(balance.adjustmentKg)) + " кг</div>" : string.Empty)
                    + "</td>");
                html.AppendLine("<td>" + Blank(batch.supplier) + "</td>");
                html.AppendLine("<td>" + H(batch.receiptDate) + "</td>");
                html.AppendLine("<td class='money'>" + FormatMoney(batch.costPerKg) + "</td>");
                html.AppendLine("<td class='num'>" + FormatNumber(balance.totalKg) + " кг"
                    + ((balance.incomingKg > 0m || balance.adjustmentKg != 0m) ? "<div class='muted-block'>База: " + H(FormatNumber(batch.quantityKg)) + " кг</div>" : string.Empty)
                    + (balance.incomingKg > 0m ? "<div class='muted-block'>Переносы: +" + H(FormatNumber(balance.incomingKg)) + " кг</div>" : string.Empty)
                    + (balance.adjustmentKg != 0m ? "<div class='muted-block'>Корректировки: " + H((balance.adjustmentKg > 0m ? "+" : string.Empty) + FormatNumber(balance.adjustmentKg)) + " кг</div>" : string.Empty)
                    + "</td>");
                html.AppendLine("<td class='money'>" + FormatMoney(batch.cashExpense) + "</td>");
                html.AppendLine("<td class='num'>" + FormatNumber(balance.usedKg) + " кг</td>");
                html.AppendLine("<td class='num " + remainingClass + "'>" + FormatNumber(balance.remainingKg) + " кг</td>");
                html.AppendLine("<td>" + Blank(batch.comment)
                    + (referencedByTransfer ? "<div class='muted-block'>Удаление недоступно: партия участвует в переносе полиола.</div>" : string.Empty)
                    + (referencedByAdjustment ? "<div class='muted-block'>Удаление недоступно: по партии есть складская инвентаризация или списание отходов.</div>" : string.Empty)
                    + "</td>");
                if (canEditAll)
                {
                    html.AppendLine("<td><div class='actions'><a class='button' href='" + A(basePath) + "?batch_edit=" + U(batch.id) + "#batch-form'>Изменить</a><form method='post' action='/delete-batch' class='delete-batch-form' autocomplete='off' onsubmit='return confirmDeleteBatch(this)'><input type='hidden' name='id' value='" + A(batch.id) + "'><input type='password' name='batchDeletePassword' data-delete-batch-password='1' autocomplete='new-password' autocapitalize='off' autocorrect='off' spellcheck='false' data-lpignore='true' data-1p-ignore='true' placeholder='" + A(deletePlaceholder) + "'" + (deleteBlocked ? " disabled" : string.Empty) + "><button class='danger'" + (deleteBlocked ? " disabled" : string.Empty) + ">Удалить</button></form></div></td>");
                }
                else
                {
                    html.AppendLine("<td><span class='small'>Только просмотр</span></td>");
                }
                html.AppendLine("</tr>");
            }
        }

        private static void AppendPolyolTransferRows(StringBuilder html, AppData data, Dictionary<string, BatchBalance> balances, bool canEditAll)
        {
            List<PolyolTransferEntry> items = (data.polyolTransfers ?? new List<PolyolTransferEntry>())
                .Where(delegate(PolyolTransferEntry transfer) { return transfer != null; })
                .OrderByDescending(delegate(PolyolTransferEntry transfer) { return Safe(transfer.transferDate); })
                .ThenByDescending(delegate(PolyolTransferEntry transfer) { return Safe(transfer.updatedAt); })
                .ToList();

            if (items.Count == 0)
            {
                html.AppendLine("<tr><td colspan='7'><span class='small'>Переносов полиола между группами пока нет.</span></td></tr>");
                return;
            }

            foreach (PolyolTransferEntry transfer in items)
            {
                MaterialBatch sourceBatch = Calculations.FindBatch(data, transfer.sourceBatchId);
                MaterialBatch targetBatch = Calculations.FindBatch(data, transfer.targetBatchId);
                BatchBalance targetBalance = targetBatch != null && balances.ContainsKey(targetBatch.id)
                    ? balances[targetBatch.id]
                    : new BatchBalance();
                bool canDelete = transfer.targetExistingBatch
                    ? targetBatch == null || targetBalance.remainingKg >= transfer.quantityKg
                    : targetBatch == null || targetBalance.usedKg <= 0m;

                html.AppendLine("<tr>");
                html.AppendLine("<td>" + H(transfer.transferDate) + "</td>");
                html.AppendLine("<td><strong>" + H(sourceBatch != null ? DataLabels.BatchDisplay(sourceBatch) : "Партия не найдена") + "</strong></td>");
                html.AppendLine("<td><strong>Группа " + RenderPolyolGroupLabel(transfer.targetPolyolGroup) + "</strong></td>");
                html.AppendLine("<td><strong>" + H(targetBatch != null ? DataLabels.BatchDisplay(targetBatch) : "Целевая партия удалена") + "</strong>"
                    + (transfer.targetExistingBatch ? "<div class='muted-block'>Перенос в существующую партию</div>" : "<div class='muted-block'>Созданная партия переноса</div>")
                    + (targetBatch != null ? "<div class='muted-block'>Остаток " + H(FormatNumber(targetBalance.remainingKg)) + " кг</div>" : string.Empty)
                    + "</td>");
                html.AppendLine("<td class='num'>" + H(FormatNumber(transfer.quantityKg) + " кг") + "</td>");
                html.AppendLine("<td>" + Blank(transfer.comment) + "</td>");
                html.AppendLine(canEditAll
                    ? "<td><div class='actions'><form method='post' action='/delete-polyol-transfer' onsubmit='return confirmDeletePolyolTransfer()'><input type='hidden' name='id' value='" + A(transfer.id) + "'><button class='danger'" + (canDelete ? string.Empty : " disabled") + ">Удалить</button></form></div></td>"
                    : "<td><span class='small'>Только просмотр</span></td>");
                html.AppendLine("</tr>");
            }
        }

        private static void AppendStockAdjustmentRows(StringBuilder html, AppData data, Dictionary<string, BatchBalance> balances, bool canEditAll)
        {
            List<StockAdjustmentEntry> items = (data.stockAdjustments ?? new List<StockAdjustmentEntry>())
                .Where(delegate(StockAdjustmentEntry entry) { return entry != null; })
                .OrderByDescending(delegate(StockAdjustmentEntry entry) { return Safe(entry.operationDate); })
                .ThenByDescending(delegate(StockAdjustmentEntry entry) { return Safe(entry.updatedAt); })
                .ToList();

            if (items.Count == 0)
            {
                html.AppendLine("<tr><td colspan='10'><span class='small'>Складских корректировок пока нет. Здесь будут видны списание отходов и результаты инвентаризации.</span></td></tr>");
                return;
            }

            foreach (StockAdjustmentEntry entry in items)
            {
                MaterialBatch batch = Calculations.FindBatch(data, entry.batchId);
                BatchBalance balance = batch != null && balances.ContainsKey(batch.id)
                    ? balances[batch.id]
                    : new BatchBalance();
                bool canDelete = batch == null || balance.remainingKg - entry.deltaKg >= 0m;
                string deltaClass = entry.deltaKg < 0m ? "negative" : "positive";
                string quantityLabel = string.Equals(entry.adjustmentType, "inventory", StringComparison.OrdinalIgnoreCase)
                    ? "Факт: " + FormatNumber(entry.quantityKg) + " кг"
                    : "Списано: " + FormatNumber(entry.quantityKg) + " кг";

                html.AppendLine("<tr>");
                html.AppendLine("<td>" + H(entry.operationDate) + "</td>");
                html.AppendLine("<td><strong>" + H(DataLabels.StockAdjustmentType(entry.adjustmentType)) + "</strong></td>");
                html.AppendLine("<td>" + (batch != null ? RenderMaterialTitle(batch.materialType, string.Empty) : H("Партия удалена")) + "</td>");
                html.AppendLine("<td><strong>" + H(batch != null ? DataLabels.BatchDisplay(batch) : "Партия не найдена") + "</strong></td>");
                html.AppendLine("<td class='num'>" + H(FormatNumber(entry.previousRemainingKg) + " кг") + "</td>");
                html.AppendLine("<td class='num'>" + H(quantityLabel) + "</td>");
                html.AppendLine("<td class='num " + deltaClass + "'>" + H((entry.deltaKg > 0m ? "+" : string.Empty) + FormatNumber(entry.deltaKg) + " кг") + "</td>");
                html.AppendLine("<td class='num'>" + H(FormatNumber(entry.resultingRemainingKg) + " кг") + "</td>");
                html.AppendLine("<td>" + Blank(entry.comment)
                    + (!canDelete ? "<div class='muted-block'>Удаление недоступно: после отката остаток партии станет отрицательным.</div>" : string.Empty)
                    + "</td>");
                html.AppendLine(canEditAll
                    ? "<td><div class='actions'><form method='post' action='/delete-stock-adjustment' onsubmit='return confirmDeleteStockAdjustment()'><input type='hidden' name='id' value='" + A(entry.id) + "'><button class='danger'" + (canDelete ? string.Empty : " disabled") + ">Удалить</button></form></div></td>"
                    : "<td><span class='small'>Только просмотр</span></td>");
                html.AppendLine("</tr>");
            }
        }

        private static void AppendClientRows(StringBuilder html, AppData data, List<ClientRecord> clients, bool canManageAll, bool canEditAll)
        {
            if (clients.Count == 0)
            {
                html.AppendLine("<tr><td colspan='" + (canManageAll ? "12" : "10") + "'><span class='small'>Клиенты по текущему фильтру не найдены.</span></td></tr>");
                return;
            }

            foreach (ClientRecord client in clients)
            {
                ClientCostSummary cost = Calculations.CalculateClientCost(data, client);
                decimal fzpTotal = client.fzpWorker1 + client.fzpWorker2;
                html.AppendLine("<tr>");
                html.AppendLine("<td><strong>" + H(client.fullName) + "</strong><div class='muted-block'>" + (!string.IsNullOrWhiteSpace(client.email) ? H(client.email) : "&mdash;") + "</div></td>");
                html.AppendLine("<td>" + H(client.phone) + "</td>");
                html.AppendLine("<td><span class='badge'>" + H(client.adSource) + "</span></td>");
                html.AppendLine("<td>" + H(client.requestDate) + "</td>");
                if (canManageAll)
                {
                    html.AppendLine("<td class='money'>" + FormatMoney(client.dealAmount) + "</td>");
                    html.AppendLine("<td class='money'>" + FormatMoney(client.receivedFromClient) + "</td>");
                }
                if (canManageAll)
                {
                    html.AppendLine("<td class='money'>" + FormatMoney(cost.totalMaterialCost) + RenderMaterialBreakdown(client, cost) + "</td>");
                }
                else
                {
                    html.AppendLine("<td class='num'>" + H(FormatNumber(client.isocyanateKg + client.isocyanatePmKg + client.polyolKg + client.fillingKg) + " кг") + RenderMaterialQuantityBreakdown(client) + "</td>");
                }
                html.AppendLine("<td class='money'>" + FormatMoney(client.gsmExpense + client.suppliesExpense) + RenderTransportExpenseBreakdown(client) + "</td>");
                if (canManageAll)
                {
                    html.AppendLine("<td class='money " + (cost.cashBalance < 0m ? "negative" : "positive") + "'>" + FormatMoney(cost.cashBalance) + "</td>");
                }
                else
                {
                    html.AppendLine("<td class='money'>" + FormatMoney(fzpTotal) + "<div class='muted-block'>ФЗП 1: " + FormatMoney(client.fzpWorker1) + "<br>ФЗП 2: " + FormatMoney(client.fzpWorker2) + "</div></td>");
                }
                html.AppendLine("<td>" + H(client.status) + "</td>");
                html.AppendLine("<td>" + Blank(client.comment) + "</td>");
                html.AppendLine("<td><div class='actions'><a class='button' href='/?edit=" + U(client.id) + "#client-form'>" + (canManageAll && !canEditAll ? "Открыть" : "Изменить") + "</a>" + (canEditAll && canManageAll ? "<form method='post' action='/delete-client' onsubmit='return confirmDeleteClient()'><input type='hidden' name='id' value='" + A(client.id) + "'><button class='danger'>Удалить</button></form>" : string.Empty) + "</div></td>");
                html.AppendLine("</tr>");
            }
        }

        private static string RenderDateSummary(AppData data, IEnumerable<ClientRecord> clients = null)
        {
            StringBuilder html = new StringBuilder();
            IEnumerable<ClientRecord> source = clients ?? data.clients;
            var groups = source
                .Where(delegate(ClientRecord client) { return client != null; })
                .GroupBy(delegate(ClientRecord client) { return Safe(client.requestDate); })
                .OrderByDescending(delegate(IGrouping<string, ClientRecord> group) { return group.Key; })
                .Take(8)
                .ToList();

            html.AppendLine("<div class='summary-card'><h3>Статистика по датам</h3><div class='summary-list'>");
            if (groups.Count == 0)
            {
                html.AppendLine("<div class='small'>Записей пока нет.</div>");
            }
            else
            {
                foreach (var group in groups)
                {
                    decimal materials = group.Sum(delegate(ClientRecord client) { return Calculations.CalculateClientCost(data, client).totalMaterialCost; });
                    decimal result = group.Sum(delegate(ClientRecord client) { return Calculations.CalculateClientCost(data, client).cashBalance; });
                    html.AppendLine("<div class='summary-line'><div><strong>" + H(group.Key) + "</strong><div class='small'>" + group.Count().ToString(RuCulture) + " обращений</div></div><div style='text-align:right'><div class='money'>" + FormatMoney(materials) + "</div><div class='small'>результат " + FormatMoney(result) + "</div></div></div>");
                }
            }
            html.AppendLine("</div></div>");
            return html.ToString();
        }

        private static string RenderCashSummaryV2(AppData data)
        {
            StringBuilder html = new StringBuilder();
            decimal totalReceived = Calculations.GetTotalReceivedFromClients(data);
            decimal totalMaterialCashExpense = Calculations.GetTotalBatchCashExpense(data);
            decimal totalAgentCashIssued = Calculations.GetTotalAgentCashIssued(data);
            decimal cashIssuedToAlexander = Calculations.GetAgentCashIssued(data, "Александр");
            decimal cashIssuedToIlya = Calculations.GetAgentCashIssued(data, "Илья");
            decimal repairEquipmentExpense = Calculations.GetEquipmentRepairExpense(data);
            decimal advertisingExpense = Calculations.GetAdvertisingExpense(data);
            decimal totalCashJournal = Calculations.GetCashJournalTotal(data);
            decimal totalGsm = data.clients.Where(delegate(ClientRecord client) { return client != null; }).Sum(delegate(ClientRecord client) { return client.gsmExpense; });
            decimal totalSupplies = data.clients.Where(delegate(ClientRecord client) { return client != null; }).Sum(delegate(ClientRecord client) { return client.suppliesExpense; });
            decimal totalHotel = data.clients.Where(delegate(ClientRecord client) { return client != null; }).Sum(delegate(ClientRecord client) { return client.hotelExpense; });
            decimal totalPerDiem = data.clients.Where(delegate(ClientRecord client) { return client != null; }).Sum(delegate(ClientRecord client) { return client.perDiemExpense; });
            decimal totalAgent = data.clients.Where(delegate(ClientRecord client) { return client != null; }).Sum(delegate(ClientRecord client) { return client.agentCommission; });
            decimal totalFzp = data.clients.Where(delegate(ClientRecord client) { return client != null; }).Sum(delegate(ClientRecord client) { return client.fzpWorker1 + client.fzpWorker2; });
            decimal totalCash = Calculations.CalculateRealCashBalance(data);

            html.AppendLine("<div class='summary-card'><h3>Статистика по кассе</h3><div class='summary-list'>");
            html.AppendLine("<div class='summary-line'><div><strong>Поступило от клиентов</strong><div class='small'>Все оплаты по карточкам</div></div><div class='money'>" + FormatMoney(totalReceived) + "</div></div>");
            html.AppendLine("<div class='summary-line'><div><strong>Закупка материалов</strong><div class='small'>Фактические выплаты поставщикам</div></div><div class='money'>" + FormatMoney(totalMaterialCashExpense) + "</div></div>");
            html.AppendLine("<div class='summary-line'><div><strong>ГСМ</strong><div class='small'>Суммарно по всем объектам</div></div><div class='money'>" + FormatMoney(totalGsm) + "</div></div>");
            html.AppendLine("<div class='summary-line'><div><strong>Пленка, скотч и т.д.</strong><div class='small'>Суммарно по всем объектам</div></div><div class='money'>" + FormatMoney(totalSupplies) + "</div></div>");
            html.AppendLine("<div class='summary-line'><div><strong>Гостиница</strong><div class='small'>Суммарно по всем объектам</div></div><div class='money'>" + FormatMoney(totalHotel) + "</div></div>");
            html.AppendLine("<div class='summary-line'><div><strong>Суточные</strong><div class='small'>Суммарно по всем объектам</div></div><div class='money'>" + FormatMoney(totalPerDiem) + "</div></div>");
            html.AppendLine("<div class='summary-line'><div><strong>Комиссия агента</strong><div class='small'>Суммарно по всем объектам</div></div><div class='money'>" + FormatMoney(totalAgent) + "</div></div>");
            html.AppendLine("<div class='summary-line'><div><strong>ФЗП</strong><div class='small'>Работники 1 и 2 вместе</div></div><div class='money'>" + FormatMoney(totalFzp) + "</div></div>");
            html.AppendLine("<div class='summary-line'><div><strong>Александр</strong><div class='small'>Выдано наличными по журналу</div></div><div class='money'>" + FormatMoney(cashIssuedToAlexander) + "</div></div>");
            html.AppendLine("<div class='summary-line'><div><strong>Илья</strong><div class='small'>Выдано наличными по журналу</div></div><div class='money'>" + FormatMoney(cashIssuedToIlya) + "</div></div>");
            html.AppendLine("<div class='summary-line'><div><strong>Наличные агентам</strong><div class='small'>Александр и Илья вместе</div></div><div class='money'>" + FormatMoney(totalAgentCashIssued) + "</div></div>");
            html.AppendLine("<div class='summary-line'><div><strong>Ремонт оборудования</strong><div class='small'>Отдельный расход из журнала</div></div><div class='money'>" + FormatMoney(repairEquipmentExpense) + "</div></div>");
            html.AppendLine("<div class='summary-line'><div><strong>Реклама</strong><div class='small'>Отдельный расход из журнала</div></div><div class='money'>" + FormatMoney(advertisingExpense) + "</div></div>");
            html.AppendLine("<div class='summary-line'><div><strong>Расходы из кассы</strong><div class='small'>Агенты, ремонт оборудования и реклама</div></div><div class='money'>" + FormatMoney(totalCashJournal) + "</div></div>");
            html.AppendLine("<div class='summary-line'><div><strong>Текущий остаток кассы</strong><div class='small'>Поступления минус закупка, ГСМ, расходники, гостиница, суточные, комиссии, выдача наличных и ФЗП</div></div><div class='money " + (totalCash < 0m ? "negative" : "positive") + "'>" + FormatMoney(totalCash) + "</div></div>");
            html.AppendLine("</div></div>");
            return html.ToString();
        }

        private static string RenderCashTimelineV2(AppData data, string dateFrom, string dateTo)
        {
            Dictionary<string, CashDayRow> rows = new Dictionary<string, CashDayRow>(StringComparer.OrdinalIgnoreCase);
            StringBuilder html = new StringBuilder();
            DateTime filterFrom = ParseCashDateOrDefault(dateFrom, new DateTime(2025, 6, 1));
            DateTime filterTo = ParseCashDateOrDefault(dateTo, DateTime.Today);
            if (filterFrom > filterTo)
            {
                DateTime swap = filterFrom;
                filterFrom = filterTo;
                filterTo = swap;
            }

            foreach (ClientRecord client in data.clients.Where(delegate(ClientRecord item) { return item != null; }))
            {
                string date = !string.IsNullOrWhiteSpace(client.requestDate) ? client.requestDate : "Без даты";
                CashDayRow row = GetCashDayRow(rows, date);
                row.received += client.receivedFromClient;
                row.gsm += client.gsmExpense;
                row.supplies += client.suppliesExpense;
                row.hotel += client.hotelExpense;
                row.perDiem += client.perDiemExpense;
                row.agent += client.agentCommission;
                row.fzp += client.fzpWorker1 + client.fzpWorker2;
            }

            foreach (MaterialBatch batch in data.batches.Where(delegate(MaterialBatch item) { return item != null; }))
            {
                string date = !string.IsNullOrWhiteSpace(batch.receiptDate) ? batch.receiptDate : "Без даты";
                CashDayRow row = GetCashDayRow(rows, date);
                row.materials += batch.cashExpense;
            }

            foreach (AgentCashEntry entry in data.agentCashEntries.Where(delegate(AgentCashEntry item) { return item != null; }))
            {
                string date = !string.IsNullOrWhiteSpace(entry.issueDate) ? entry.issueDate : "Без даты";
                CashDayRow row = GetCashDayRow(rows, date);
                if (string.Equals(entry.agentName, "Ремонт оборудования", StringComparison.OrdinalIgnoreCase))
                {
                    row.repairEquipment += entry.amount;
                }
                else if (string.Equals(entry.agentName, "Реклама", StringComparison.OrdinalIgnoreCase))
                {
                    row.advertising += entry.amount;
                }
                else
                {
                    row.agentCash += entry.amount;
                }
            }

            List<CashDayRow> orderedRows = rows.Values
                .Where(delegate(CashDayRow item)
                {
                    return item.hasKnownDate
                        && item.dateValue >= filterFrom
                        && item.dateValue <= filterTo
                        && HasCashMovement(item);
                })
                .OrderByDescending(delegate(CashDayRow item) { return item.dateSort; })
                .ThenByDescending(delegate(CashDayRow item) { return item.dateLabel; })
                .ToList();

            decimal totalIncome = orderedRows.Sum(delegate(CashDayRow row) { return row.received; });
            decimal totalExpenses = orderedRows.Sum(delegate(CashDayRow row) { return GetCashDayExpenses(row); });
            decimal totalNet = totalIncome - totalExpenses;
            string periodLabel = filterFrom.ToString("dd.MM.yyyy", RuCulture) + " - " + filterTo.ToString("dd.MM.yyyy", RuCulture);

            html.AppendLine("<div class='summary-card cash-timeline-card'>");
            html.AppendLine("<div class='cash-period-head'><div><h3>Полная статистика кассы по дням</h3><div class='small'>Период: " + H(periodLabel) + ".</div><div class='small'>В таблице показаны только дни выбранного периода, где были реальные доходы или расходы по кассе.</div></div><div class='small'>Дней в отчете: " + orderedRows.Count.ToString(RuCulture) + "</div></div>");

            if (orderedRows.Count == 0)
            {
                html.AppendLine("<div class='cash-empty small'>В выбранном периоде нет дней с движением по кассе.</div>");
            }
            else
            {
                html.AppendLine("<div class='cash-kpis'>");
                html.AppendLine("<div class='cash-kpi'><span class='small'>Доходы за период</span><strong class='positive'>" + FormatMoney(totalIncome) + "</strong></div>");
                html.AppendLine("<div class='cash-kpi'><span class='small'>Расходы за период</span><strong class='negative'>" + FormatMoney(totalExpenses) + "</strong></div>");
                html.AppendLine("<div class='cash-kpi'><span class='small'>Итог периода</span><strong class='" + (totalNet < 0m ? "negative" : "positive") + "'>" + FormatMoney(totalNet) + "</strong></div>");
                html.AppendLine("<div class='cash-kpi'><span class='small'>Средний итог дня</span><strong class='" + (totalNet < 0m ? "negative" : "positive") + "'>" + FormatMoney(orderedRows.Count > 0 ? totalNet / orderedRows.Count : 0m) + "</strong></div>");
                html.AppendLine("</div>");

                html.AppendLine("<div class='table-wrap'><table class='cash-day-table'><thead><tr><th>День</th><th>Доходы</th><th>Расходы</th><th>Итог дня</th><th>Детализация расходов</th></tr></thead><tbody>");
                foreach (CashDayRow row in orderedRows)
                {
                    decimal expenses = GetCashDayExpenses(row);
                    decimal net = row.received - expenses;
                    html.AppendLine("<tr>");
                    html.AppendLine("<td><div class='cash-date-cell'><strong>" + H(row.dateLabel) + "</strong><span class='small'>" + (row.hasKnownDate ? "Кассовый день" : "Дата не указана") + "</span></div></td>");
                    html.AppendLine("<td class='money positive'>" + FormatMoney(row.received) + "</td>");
                    html.AppendLine("<td class='money negative'>" + FormatMoney(expenses) + "</td>");
                    html.AppendLine("<td class='money " + (net < 0m ? "negative" : "positive") + "'>" + FormatMoney(net) + "</td>");
                    html.AppendLine("<td>" + RenderCashDayBreakdown(row) + "</td>");
                    html.AppendLine("</tr>");
                }

                html.AppendLine("<tr class='cash-total-row'><td>Итого за период</td><td class='money positive'>" + FormatMoney(totalIncome) + "</td><td class='money negative'>" + FormatMoney(totalExpenses) + "</td><td class='money " + (totalNet < 0m ? "negative" : "positive") + "'>" + FormatMoney(totalNet) + "</td><td>Суммарно по всем дням отчета</td></tr>");
                html.AppendLine("</tbody></table></div>");
            }

            html.AppendLine("</div>");
            return html.ToString();
        }

        private static string RenderAgentCashEditorV2(AppData data, AgentCashEntry editingCashEntry, string resetUrl)
        {
            StringBuilder html = new StringBuilder();
            decimal totalCashJournal = Calculations.GetCashJournalTotal(data);
            string issueDate = editingCashEntry != null && !string.IsNullOrWhiteSpace(editingCashEntry.issueDate)
                ? editingCashEntry.issueDate
                : DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            html.AppendLine("<div class='summary-card'><h3>" + (editingCashEntry != null ? "Редактирование расхода из кассы" : "Расходы из кассы") + "</h3>");
            html.AppendLine("<form method='post' action='/cash-agents' class='summary-list'>");
            html.AppendLine("<input type='hidden' name='id' value='" + A(editingCashEntry != null ? editingCashEntry.id : string.Empty) + "'>");
            html.AppendLine("<div class='small'>Каждая запись по агентам, ремонту оборудования и рекламе участвует в остатке кассы по своей дате.</div>");
            html.AppendLine("<label>Категория расхода<select name='agentName'>" + RenderAgentNameOptionsV2(editingCashEntry != null ? editingCashEntry.agentName : "Александр") + "</select></label>");
            html.AppendLine("<label>Дата расхода<input type='date' name='issueDate' value='" + A(issueDate) + "'></label>");
            html.AppendLine(RenderNumberField("Сумма расхода, руб", "amount", editingCashEntry != null ? editingCashEntry.amount : 0m));
            html.AppendLine("<label>Комментарий<textarea name='comment'>" + H(editingCashEntry != null ? editingCashEntry.comment : string.Empty) + "</textarea></label>");
            html.AppendLine("<div class='summary-line'><div><strong>Всего по журналу</strong><div class='small'>Агенты, ремонт оборудования и реклама</div></div><div class='money'>" + FormatMoney(totalCashJournal) + "</div></div>");
            html.AppendLine("<div class='actions'><button type='submit'>" + (editingCashEntry != null ? "Сохранить запись" : "Добавить расход") + "</button><a class='button secondary' href='" + A(resetUrl) + "'>Сбросить</a></div>");
            html.AppendLine("</form></div>");
            return html.ToString();
        }

        private static string RenderAgentCashJournalV2(AppData data, string basePath, bool canEditAll)
        {
            StringBuilder html = new StringBuilder();
            List<AgentCashEntry> items = data.agentCashEntries
                .Where(delegate(AgentCashEntry entry) { return entry != null; })
                .OrderByDescending(delegate(AgentCashEntry entry) { return Safe(entry.issueDate); })
                .ThenByDescending(delegate(AgentCashEntry entry) { return Safe(entry.updatedAt); })
                .ToList();

            html.AppendLine("<div class='section-title' style='margin-top:18px'><h2>Журнал расходов из кассы</h2><span class='small'>Агенты, ремонт оборудования и реклама фиксируются отдельными записями по датам.</span></div>");
            html.AppendLine("<div class='table-wrap'><table><thead><tr><th>Дата</th><th>Категория</th><th>Сумма</th><th>Комментарий</th><th>Действия</th></tr></thead><tbody>");

            if (items.Count == 0)
            {
                html.AppendLine("<tr><td colspan='5'><span class='small'>Записей по расходам из кассы пока нет.</span></td></tr>");
            }
            else
            {
                foreach (AgentCashEntry entry in items)
                {
                    html.AppendLine("<tr>");
                    html.AppendLine("<td>" + H(entry.issueDate) + "</td>");
                    html.AppendLine("<td><strong>" + H(entry.agentName) + "</strong></td>");
                    html.AppendLine("<td class='money'>" + FormatMoney(entry.amount) + "</td>");
                    html.AppendLine("<td>" + Blank(entry.comment) + "</td>");
                    html.AppendLine(canEditAll
                        ? "<td><div class='actions'><a class='button' href='" + A(basePath) + "?cash_edit=" + U(entry.id) + "#cash-stats'>Изменить</a><form method='post' action='/delete-cash-agent' onsubmit='return confirmDeleteCashEntry()'><input type='hidden' name='id' value='" + A(entry.id) + "'><button class='danger'>Удалить</button></form></div></td>"
                        : "<td><span class='small'>Только просмотр</span></td>");
                    html.AppendLine("</tr>");
                }
            }

            html.AppendLine("</tbody></table></div>");
            return html.ToString();
        }

        private static string RenderAgentNameOptionsV2(string selected)
        {
            StringBuilder html = new StringBuilder();
            html.Append("<option value='Александр'" + Selected(string.Equals(selected, "Александр", StringComparison.OrdinalIgnoreCase)) + ">Александр</option>");
            html.Append("<option value='Илья'" + Selected(string.Equals(selected, "Илья", StringComparison.OrdinalIgnoreCase)) + ">Илья</option>");
            html.Append("<option value='Ремонт оборудования'" + Selected(string.Equals(selected, "Ремонт оборудования", StringComparison.OrdinalIgnoreCase)) + ">Ремонт оборудования</option>");
            html.Append("<option value='Реклама'" + Selected(string.Equals(selected, "Реклама", StringComparison.OrdinalIgnoreCase)) + ">Реклама</option>");
            return html.ToString();
        }

        private static string RenderPolyolSummary(AppData data, IEnumerable<ClientRecord> clients = null)
        {
            StringBuilder html = new StringBuilder();
            IEnumerable<ClientRecord> source = clients ?? data.clients;
            var groups = source
                .Where(delegate(ClientRecord client) { return client != null; })
                .GroupBy(delegate(ClientRecord client) { return Calculations.GetEffectivePolyolGroup(data, client); })
                .OrderBy(delegate(IGrouping<string, ClientRecord> group) { return GetPolyolGroupSortKey(group.Key); })
                .ThenBy(delegate(IGrouping<string, ClientRecord> group) { return group.Key; })
                .ToList();

            html.AppendLine("<div class='summary-card'><h3>Статистика по группам полиола</h3><div class='summary-list'>");
            if (groups.Count == 0)
            {
                html.AppendLine("<div class='small'>Пока нет клиентов.</div>");
            }
            else
            {
                foreach (var group in groups)
                {
                    decimal polyKg = group.Sum(delegate(ClientRecord client) { return client.polyolKg; });
                    decimal isocyanateKg = group.Sum(delegate(ClientRecord client) { return client.isocyanateKg; });
                    decimal isocyanatePmKg = group.Sum(delegate(ClientRecord client) { return client.isocyanatePmKg; });
                    decimal polyCost = group.Sum(delegate(ClientRecord client) { return Calculations.CalculateClientCost(data, client).polyolCost; });
                    decimal isocyanateCost = group.Sum(delegate(ClientRecord client) { return Calculations.CalculateClientCost(data, client).isocyanateCost; });
                    decimal isocyanatePmCost = group.Sum(delegate(ClientRecord client) { return Calculations.CalculateClientCost(data, client).isocyanatePmCost; });
                    html.AppendLine("<div class='summary-line'><div><strong>Группа " + RenderPolyolGroupLabel(group.Key) + "</strong><div class='small'>" + group.Count().ToString(RuCulture) + " клиентов</div><div class='small'>Полиол: " + FormatNumber(polyKg) + " кг</div><div class='small'>Изоционат: " + FormatNumber(isocyanateKg) + " кг</div><div class='small'><span class='pm-material'>Изоционат ПМ</span>: " + FormatNumber(isocyanatePmKg) + " кг</div></div><div style='text-align:right'><div class='money'>Полиол: " + FormatMoney(polyCost) + "</div><div class='small'>Изоционат: " + FormatMoney(isocyanateCost) + "</div><div class='small'><span class='pm-material'>Изоционат ПМ</span>: " + FormatMoney(isocyanatePmCost) + "</div></div></div>");
                }
            }
            html.AppendLine("</div></div>");
            return html.ToString();
        }

        private static string RenderStockSummary(AppData data, List<StockRow> rows)
        {
            StringBuilder html = new StringBuilder();
            decimal totalValue = rows.Sum(delegate(StockRow row) { return row != null ? row.totalValue : 0m; });
            html.AppendLine("<div class='summary-card'><h3>Сводка по складу</h3><div class='summary-list'>");
            if (rows.Count == 0)
            {
                html.AppendLine("<div class='small'>Партии еще не приходовались.</div>");
            }
            else
            {
                foreach (StockRow row in rows)
                {
                    string title = RenderMaterialTitle(row.materialType, row.materialType == "polyol" ? " / " + RenderPolyolGroupLabel(row.polyolGroup) : string.Empty);
                    html.AppendLine("<div class='summary-line'><div><strong>" + title + "</strong><div class='small'>приход " + FormatNumber(row.totalKg) + " кг, расход " + FormatNumber(row.usedKg) + " кг" + (row.adjustmentKg != 0m ? ", корректировки " + (row.adjustmentKg > 0m ? "+" : string.Empty) + FormatNumber(row.adjustmentKg) + " кг" : string.Empty) + "</div></div><div style='text-align:right'><div class='money'>" + FormatNumber(row.remainingKg) + " кг</div><div class='small'>остаток на " + FormatMoney(row.totalValue) + "</div></div></div>");
                }
            }
            html.AppendLine("<div class='summary-line'><div><strong>Итог по складу</strong><div class='small'>Сумма остатка по всем материалам</div></div><div class='money'>" + FormatMoney(totalValue) + "</div></div>");
            html.AppendLine("</div></div>");
            return html.ToString();
        }

        private static string RenderStockTotalOverview(List<StockRow> rows)
        {
            decimal totalKg = rows.Sum(delegate(StockRow row) { return row != null ? row.remainingKg : 0m; });
            decimal totalValue = rows.Sum(delegate(StockRow row) { return row != null ? row.totalValue : 0m; });
            StringBuilder html = new StringBuilder();
            html.AppendLine("<div class='summary-card'>");
            html.AppendLine("<h3>Итог по складу</h3>");
            html.AppendLine("<div class='summary-list'>");
            html.AppendLine("<div class='summary-line'><div><strong>Общий остаток</strong><div class='small'>Сумма остатков по всем материалам на складе</div></div><div style='text-align:right'><div class='money'>" + FormatNumber(totalKg) + " кг</div></div></div>");
            html.AppendLine("<div class='summary-line'><div><strong>Остаток на сумму</strong><div class='small'>Текущая стоимость всех складских остатков</div></div><div style='text-align:right'><div class='money'>" + FormatMoney(totalValue) + "</div></div></div>");
            html.AppendLine("</div>");
            html.AppendLine("</div>");
            return html.ToString();
        }

        private static string RenderBatchOptions(AppData data, string materialType, string selectedBatchId, Dictionary<string, BatchBalance> balances, string polyolGroupFilter = null)
        {
            StringBuilder html = new StringBuilder();
            html.AppendLine("<option value=''>Выберите партию</option>");

            List<MaterialBatch> items = data.batches
                .Where(delegate(MaterialBatch batch)
                {
                    if (batch == null || !string.Equals(batch.materialType, materialType, StringComparison.OrdinalIgnoreCase))
                    {
                        return false;
                    }

                    if (string.Equals(materialType, "polyol", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(polyolGroupFilter))
                    {
                        return string.Equals(Safe(batch.polyolGroup), polyolGroupFilter, StringComparison.OrdinalIgnoreCase);
                    }

                    return true;
                })
                .OrderByDescending(delegate(MaterialBatch batch) { return Safe(batch.receiptDate); })
                .ThenBy(delegate(MaterialBatch batch) { return Safe(batch.batchName); })
                .ToList();

            foreach (MaterialBatch batch in items)
            {
                BatchBalance balance = balances.ContainsKey(batch.id) ? balances[batch.id] : new BatchBalance { remainingKg = batch.quantityKg };
                string label = batch.batchName + " / остаток " + FormatNumber(balance.remainingKg) + " кг / " + FormatMoney(batch.costPerKg);
                if (materialType == "polyol")
                {
                    label += " / группа " + batch.polyolGroup;
                }

                html.Append("<option value='").Append(A(batch.id)).Append("' data-group='").Append(A(batch.polyolGroup)).Append("'");
                if (string.Equals(selectedBatchId, batch.id, StringComparison.OrdinalIgnoreCase))
                {
                    html.Append(" selected");
                }
                html.Append(">").Append(H(label)).AppendLine("</option>");
            }

            return html.ToString();
        }

        private static string RenderMaterialTypeOptions(string selected)
        {
            StringBuilder html = new StringBuilder();
            html.Append("<option value='isocyanate'" + Selected(selected == "isocyanate") + ">Изоционат</option>");
            html.Append("<option value='isocyanate_pm'" + Selected(selected == "isocyanate_pm") + ">Изоционат ПМ</option>");
            html.Append("<option value='polyol'" + Selected(selected == "polyol") + ">Полиол</option>");
            return html.ToString();
        }

        private static string RenderPolyolGroupOptions(string selected)
        {
            StringBuilder html = new StringBuilder();
            html.Append("<option value='10'" + Selected(selected == "10") + ">10</option>");
            html.Append("<option value='20'" + Selected(selected == "20") + ">20</option>");
            html.Append("<option value='30'" + Selected(selected == "30") + ">30</option>");
            html.Append("<option value='40'" + Selected(selected == "40") + ">40</option>");
            html.Append("<option value='Заливка'" + Selected(selected == "Заливка") + ">Заливка</option>");
            html.Append("<option value='ПМ'" + Selected(selected == "ПМ") + ">ПМ</option>");
            return html.ToString();
        }

        private static string RenderPolyolTransferSourceOptions(AppData data, Dictionary<string, BatchBalance> balances)
        {
            StringBuilder html = new StringBuilder();
            html.AppendLine("<option value=''>Выберите исходную партию</option>");

            List<MaterialBatch> items = data.batches
                .Where(delegate(MaterialBatch batch)
                {
                    if (batch == null || !string.Equals(batch.materialType, "polyol", StringComparison.OrdinalIgnoreCase))
                    {
                        return false;
                    }

                    BatchBalance balance = balances.ContainsKey(batch.id) ? balances[batch.id] : new BatchBalance { remainingKg = batch.quantityKg };
                    return balance.remainingKg > 0m;
                })
                .OrderByDescending(delegate(MaterialBatch batch) { return Safe(batch.receiptDate); })
                .ThenBy(delegate(MaterialBatch batch) { return Safe(batch.batchName); })
                .ToList();

            foreach (MaterialBatch batch in items)
            {
                BatchBalance balance = balances.ContainsKey(batch.id) ? balances[batch.id] : new BatchBalance { remainingKg = batch.quantityKg };
                string label = batch.batchName
                    + " / группа "
                    + batch.polyolGroup
                    + " / остаток "
                    + FormatNumber(balance.remainingKg)
                    + " кг / "
                    + FormatMoney(batch.costPerKg);
                html.Append("<option value='").Append(A(batch.id)).Append("'>").Append(H(label)).AppendLine("</option>");
            }

            return html.ToString();
        }

        private static string RenderPolyolTransferTargetOptions(AppData data, Dictionary<string, BatchBalance> balances)
        {
            StringBuilder html = new StringBuilder();
            html.AppendLine("<option value=''>Не выбрано — создать новую партию</option>");

            List<MaterialBatch> items = data.batches
                .Where(delegate(MaterialBatch batch)
                {
                    return batch != null && string.Equals(batch.materialType, "polyol", StringComparison.OrdinalIgnoreCase);
                })
                .OrderBy(delegate(MaterialBatch batch) { return GetPolyolGroupSortKey(batch.polyolGroup); })
                .ThenByDescending(delegate(MaterialBatch batch) { return Safe(batch.receiptDate); })
                .ThenBy(delegate(MaterialBatch batch) { return Safe(batch.batchName); })
                .ToList();

            foreach (MaterialBatch batch in items)
            {
                BatchBalance balance = balances.ContainsKey(batch.id)
                    ? balances[batch.id]
                    : new BatchBalance { totalKg = batch.quantityKg, remainingKg = batch.quantityKg };
                string label = batch.batchName
                    + " / группа "
                    + batch.polyolGroup
                    + " / остаток "
                    + FormatNumber(balance.remainingKg)
                    + " кг / текущий приход "
                    + FormatNumber(balance.totalKg)
                    + " кг";
                html.Append("<option value='").Append(A(batch.id)).Append("'>").Append(H(label)).AppendLine("</option>");
            }

            return html.ToString();
        }

        private static string RenderStockAdjustmentTypeOptions(string selected)
        {
            StringBuilder html = new StringBuilder();
            html.Append("<option value='writeoff'" + Selected(string.Equals(selected, "writeoff", StringComparison.OrdinalIgnoreCase)) + ">Списание отходов</option>");
            html.Append("<option value='inventory'" + Selected(string.Equals(selected, "inventory", StringComparison.OrdinalIgnoreCase)) + ">Инвентаризация</option>");
            return html.ToString();
        }

        private static string RenderStockAdjustmentBatchOptions(AppData data, Dictionary<string, BatchBalance> balances)
        {
            StringBuilder html = new StringBuilder();
            html.AppendLine("<option value=''>Выберите партию</option>");

            List<MaterialBatch> items = data.batches
                .Where(delegate(MaterialBatch batch) { return batch != null; })
                .OrderBy(delegate(MaterialBatch batch) { return Safe(batch.materialType); })
                .ThenBy(delegate(MaterialBatch batch) { return GetPolyolGroupSortKey(batch.polyolGroup); })
                .ThenByDescending(delegate(MaterialBatch batch) { return Safe(batch.receiptDate); })
                .ThenBy(delegate(MaterialBatch batch) { return Safe(batch.batchName); })
                .ToList();

            foreach (MaterialBatch batch in items)
            {
                BatchBalance balance = balances.ContainsKey(batch.id)
                    ? balances[batch.id]
                    : new BatchBalance { totalKg = batch.quantityKg, remainingKg = batch.quantityKg };
                string label = DataLabels.BatchDisplay(batch)
                    + " / остаток "
                    + FormatNumber(balance.remainingKg)
                    + " кг / текущий приход "
                    + FormatNumber(balance.totalKg)
                    + " кг";
                html.Append("<option value='").Append(A(batch.id)).Append("'>").Append(H(label)).AppendLine("</option>");
            }

            return html.ToString();
        }

        private static string RenderOptions(List<string> options, string selected)
        {
            StringBuilder html = new StringBuilder();
            foreach (string item in options)
            {
                html.Append("<option value='").Append(A(item)).Append("'");
                if (string.Equals(item, selected, StringComparison.OrdinalIgnoreCase))
                {
                    html.Append(" selected");
                }
                html.Append(">").Append(H(item)).Append("</option>");
            }
            return html.ToString();
        }

        private static List<string> BuildOptionSet(IEnumerable<string> values, IEnumerable<string> defaults)
        {
            List<string> items = new List<string>();
            foreach (string item in defaults)
            {
                if (!string.IsNullOrWhiteSpace(item) && !items.Contains(item))
                {
                    items.Add(item);
                }
            }

            foreach (string item in values)
            {
                if (!string.IsNullOrWhiteSpace(item) && !items.Contains(item))
                {
                    items.Add(item);
                }
            }

            return items;
        }

        private static string RenderMaterialBreakdown(ClientRecord client, ClientCostSummary summary)
        {
            StringBuilder html = new StringBuilder();
            html.Append("<div class='muted-block'>");
            html.Append("Изоционат: ").Append(H(FormatMoney(summary.isocyanateCost)));
            if (!string.IsNullOrWhiteSpace(summary.isocyanateBatchName))
            {
                html.Append("<br>").Append(FormatMultiline(summary.isocyanateBatchName));
            }
            html.Append("<br><span class='pm-material'>Изоционат ПМ</span>: ").Append(H(FormatMoney(summary.isocyanatePmCost)));
            if (!string.IsNullOrWhiteSpace(summary.isocyanatePmBatchName))
            {
                html.Append("<br>").Append(FormatMultiline(summary.isocyanatePmBatchName));
            }
            html.Append("<br>Полиол: ").Append(H(FormatMoney(summary.polyolCost)));
            if (!string.IsNullOrWhiteSpace(summary.polyolBatchName))
            {
                html.Append("<br>").Append(FormatMultiline(summary.polyolBatchName));
            }
            else
            {
                html.Append("<br>Партия полиола не выбрана");
            }
            if (summary.fillingCost > 0m || !string.IsNullOrWhiteSpace(summary.fillingBatchName))
            {
                html.Append("<br>Полиол / Заливка: ").Append(H(FormatMoney(summary.fillingCost)));
                if (!string.IsNullOrWhiteSpace(summary.fillingBatchName))
                {
                    html.Append("<br>").Append(H(summary.fillingBatchName));
                }
            }
            html.Append("</div>");
            return html.ToString();
        }

        private static string RenderMaterialQuantityBreakdown(ClientRecord client)
        {
            if (client == null)
            {
                return string.Empty;
            }

            StringBuilder html = new StringBuilder();
            html.Append("<div class='muted-block'>Изоционат: ");
            html.Append(H(FormatNumber(client.isocyanateKg)));
            html.Append(" кг<br><span class='pm-material'>Изоционат ПМ</span>: ");
            html.Append(H(FormatNumber(client.isocyanatePmKg)));
            html.Append(" кг<br>Полиол: ");
            html.Append(H(FormatNumber(client.polyolKg)));
            if (client.fillingKg > 0m)
            {
                html.Append(" кг<br>Полиол / Заливка: ");
                html.Append(H(FormatNumber(client.fillingKg)));
            }
            html.Append(" кг</div>");
            return html.ToString();
        }

        private static string RenderTransportExpenseBreakdown(ClientRecord client)
        {
            if (client == null || (client.gsmExpense == 0m && client.suppliesExpense == 0m))
            {
                return string.Empty;
            }

            StringBuilder html = new StringBuilder();
            html.Append("<div class='muted-block'>ГСМ: ");
            html.Append(H(FormatMoney(client.gsmExpense)));
            html.Append("<br>Пленка, скотч и т.д.: ");
            html.Append(H(FormatMoney(client.suppliesExpense)));
            html.Append("</div>");
            return html.ToString();
        }

        private static string RenderMaterialUsageEditor(
            AppData data,
            string kind,
            string title,
            List<MaterialUsageEntry> usages,
            Dictionary<string, BatchBalance> balances)
        {
            StringBuilder html = new StringBuilder();
            List<MaterialUsageEntry> items = usages
                .Where(delegate(MaterialUsageEntry entry)
                {
                    return entry != null && entry.quantityKg > 0m;
                })
                .ToList();

            if (items.Count == 0 && !string.Equals(kind, "isocyanatePm", StringComparison.OrdinalIgnoreCase))
            {
                items.Add(new MaterialUsageEntry());
            }

            html.AppendLine("<div class='usage-editor'>");
            html.AppendLine("<div class='usage-head'><strong>" + RenderUsageTitle(kind, title) + " по партиям</strong><span class='usage-total'>Итого: <span id='" + A(kind) + "-usage-total'>0 кг</span></span></div>");
            html.AppendLine("<input type='hidden' name='" + A(kind) + "UsageCount' value='" + A(items.Count.ToString(CultureInfo.InvariantCulture)) + "'>");
            html.AppendLine("<div id='" + A(kind) + "-usage-list' class='usage-list'>");
            for (int index = 0; index < items.Count; index++)
            {
                html.AppendLine(RenderMaterialUsageRow(data, kind, items[index], balances, index));
            }
            html.AppendLine("</div>");
            html.AppendLine("<div class='actions'><button type='button' class='secondary' onclick=\"addUsageRow('" + A(kind) + "')\">Добавить партию</button></div>");
            html.AppendLine("</div>");
            return html.ToString();
        }

        private static string RenderMaterialUsageRow(
            AppData data,
            string kind,
            MaterialUsageEntry usage,
            Dictionary<string, BatchBalance> balances,
            int index)
        {
            StringBuilder html = new StringBuilder();
            string materialType = GetUsageMaterialType(kind);
            string batchId = usage != null ? Safe(usage.batchId) : string.Empty;
            decimal quantityKg = usage != null ? usage.quantityKg : 0m;
            string meta = BuildUsageMeta(data, materialType, batchId, usage != null ? usage.polyolGroup : string.Empty, balances);

            html.Append("<div class='usage-row' data-kind='").Append(A(kind)).Append("' data-index='").Append(index.ToString(CultureInfo.InvariantCulture)).Append("'>");
            html.Append("<label>Партия<select data-usage-batch='1' name='").Append(A(kind)).Append("UsageBatchId_").Append(index.ToString(CultureInfo.InvariantCulture)).Append("'>");
            html.Append(RenderBatchOptions(data, materialType, batchId, balances));
            html.Append("</select></label>");
            html.Append("<label>Количество, кг<input type='number' step='0.01' min='0' data-usage-kg='1' name='").Append(A(kind)).Append("UsageKg_").Append(index.ToString(CultureInfo.InvariantCulture)).Append("' value='").Append(A(ToInputNumber(quantityKg))).Append("'></label>");
            html.Append("<button type='button' class='secondary' onclick='removeUsageRow(this)'>Убрать</button>");
            html.Append("<div class='usage-meta' data-usage-meta='1'>").Append(H(meta)).Append("</div>");
            html.Append("</div>");
            return html.ToString();
        }

        private static string BuildUsageMeta(
            AppData data,
            string materialType,
            string batchId,
            string polyolGroup,
            Dictionary<string, BatchBalance> balances)
        {
            MaterialBatch batch = Calculations.FindBatch(data, batchId);
            if (batch != null)
            {
                BatchBalance balance = balances.ContainsKey(batch.id)
                    ? balances[batch.id]
                    : new BatchBalance { remainingKg = batch.quantityKg };
                string text = "Остаток " + FormatNumber(balance.remainingKg) + " кг, цена " + FormatMoney(batch.costPerKg);
                if (string.Equals(materialType, "polyol", StringComparison.OrdinalIgnoreCase))
                {
                    text += ", группа " + batch.polyolGroup;
                }

                return text;
            }

            if (string.Equals(materialType, "polyol", StringComparison.OrdinalIgnoreCase))
            {
                return "Выберите партию полиола.";
            }

            return "Выберите партию.";
        }

        private static string RenderStockCard(List<StockRow> rows, string materialType, string polyolGroup)
        {
            StockRow row = rows.FirstOrDefault(delegate(StockRow item)
            {
                return string.Equals(item.materialType, materialType, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(Safe(item.polyolGroup), Safe(polyolGroup), StringComparison.OrdinalIgnoreCase);
            });

            string title = RenderMaterialTitle(materialType, materialType == "polyol" ? " " + RenderPolyolGroupLabel(polyolGroup) : string.Empty);

            decimal remainingKg = row != null ? row.remainingKg : 0m;
            decimal totalKg = row != null ? row.totalKg : 0m;
            decimal usedKg = row != null ? row.usedKg : 0m;
            decimal adjustmentKg = row != null ? row.adjustmentKg : 0m;
            decimal totalValue = row != null ? row.totalValue : 0m;
            return "<div class='stat'><span class='small'>" + title + "</span><strong>" + H(FormatNumber(remainingKg) + " кг") + "</strong><div class='stock-card-meta'><div><span class='small'>Приход</span><span class='num'>" + H(FormatNumber(totalKg) + " кг") + "</span></div><div><span class='small'>Расход</span><span class='num'>" + H(FormatNumber(usedKg) + " кг") + "</span></div><div><span class='small'>Корректировки</span><span class='num " + (adjustmentKg < 0m ? "negative" : "positive") + "'>" + H((adjustmentKg > 0m ? "+" : string.Empty) + FormatNumber(adjustmentKg) + " кг") + "</span></div><div><span class='small'>Остаток на сумму</span><span class='money'>" + H(FormatMoney(totalValue)) + "</span></div></div></div>";
        }

        private static string GetUsageMaterialType(string kind)
        {
            if (string.Equals(kind, "polyol", StringComparison.OrdinalIgnoreCase))
            {
                return "polyol";
            }

            if (string.Equals(kind, "isocyanatePm", StringComparison.OrdinalIgnoreCase))
            {
                return "isocyanate_pm";
            }

            return "isocyanate";
        }

        private static string RenderUsageTitle(string kind, string title)
        {
            if (string.Equals(kind, "isocyanatePm", StringComparison.OrdinalIgnoreCase))
            {
                return "<span class='pm-material'>" + H(title) + "</span>";
            }

            return H(title);
        }

        private static string RenderMaterialTitle(string materialType, string suffix)
        {
            string label = H(DataLabels.MaterialType(materialType));
            if (string.Equals(materialType, "isocyanate_pm", StringComparison.OrdinalIgnoreCase))
            {
                label = "<span class='pm-material'>" + label + "</span>";
            }

            return label + suffix;
        }

        private static string RenderPolyolGroupLabel(string group)
        {
            string label = H(string.IsNullOrWhiteSpace(group) ? "10" : group);
            if (string.Equals(group, "ПМ", StringComparison.OrdinalIgnoreCase))
            {
                return "<span class='pm-material'>" + label + "</span>";
            }

            return label;
        }

        private static int GetPolyolGroupSortKey(string group)
        {
            string value = Safe(group);
            if (string.Equals(value, "10", StringComparison.OrdinalIgnoreCase))
            {
                return 10;
            }

            if (string.Equals(value, "20", StringComparison.OrdinalIgnoreCase))
            {
                return 20;
            }

            if (string.Equals(value, "30", StringComparison.OrdinalIgnoreCase))
            {
                return 30;
            }

            if (string.Equals(value, "40", StringComparison.OrdinalIgnoreCase))
            {
                return 40;
            }

            if (string.Equals(value, "Заливка", StringComparison.OrdinalIgnoreCase))
            {
                return 45;
            }

            if (string.Equals(value, "ПМ", StringComparison.OrdinalIgnoreCase))
            {
                return 50;
            }

            if (string.Equals(value, "Смешанные", StringComparison.OrdinalIgnoreCase))
            {
                return 90;
            }

            return 99;
        }

        private static string RenderAuditTarget(AuditEntry item)
        {
            if (item == null)
            {
                return "&mdash;";
            }

            StringBuilder html = new StringBuilder();
            string targetType = GetAuditTargetTypeLabel(item.targetType);
            string targetName = Safe(item.targetName);
            string targetId = Safe(item.targetId);

            html.Append("<div class='audit-target'>");
            html.Append("<div class='audit-kind'>").Append(H(targetType)).Append("</div>");

            if (!string.IsNullOrWhiteSpace(targetName) && !string.Equals(targetName, targetType, StringComparison.OrdinalIgnoreCase))
            {
                html.Append("<div class='audit-name'>").Append(H(targetName)).Append("</div>");
            }

            if (!string.IsNullOrWhiteSpace(targetId) && !string.Equals(targetId, targetName, StringComparison.OrdinalIgnoreCase))
            {
                html.Append("<div class='muted-block'>").Append(H(targetId)).Append("</div>");
            }

            html.Append("</div>");
            return html.ToString();
        }

        private static string RenderJournalNavButton(AuditAttentionSummary summary)
        {
            if (summary == null || summary.AffectedClientCount <= 0)
            {
                return "<a class='button secondary journal-button' href='/journal'>Журнал</a>";
            }

            string count = summary.AffectedClientCount > 99
                ? "99+"
                : summary.AffectedClientCount.ToString(RuCulture);
            return "<a class='button secondary journal-button' href='/journal'>Журнал<span class='journal-badge' title='Есть повторные корректировки карточек клиентов'>" + H(count) + "</span></a>";
        }

        private static string RenderUserAccountsSection(AppData data, string currentUsername, bool canEditAll)
        {
            List<UserAccount> items = (data.userAccounts ?? new List<UserAccount>())
                .Where(delegate(UserAccount item) { return item != null && !string.IsNullOrWhiteSpace(item.username); })
                .OrderBy(delegate(UserAccount item) { return Safe(item.username); }, StringComparer.OrdinalIgnoreCase)
                .ToList();

            StringBuilder html = new StringBuilder();
            html.AppendLine("<section class='section' id='user-accounts'>");
            html.AppendLine("<div class='section-title'><h2>Учетные записи</h2><span class='small'>" + (canEditAll ? "Администратор создает дополнительные логины для ролей Администратор, Учредитель и Монтажник. Системные учетные записи admin и sp остаются в базе всегда." : "Учредитель видит все логины, имена и роли, но не может создавать или удалять учетные записи.") + "</span></div>");
            if (canEditAll)
            {
                html.AppendLine("<form method='post' action='/save-user' class='form-grid'>");
                html.AppendLine("<label>Логин<input name='username' required minlength='3' maxlength='32' placeholder='Например, office_admin'></label>");
                html.AppendLine("<label>Имя пользователя<input name='displayName' required maxlength='80' placeholder='Например, Александр Ч.'></label>");
                html.AppendLine("<label>Пароль<input type='password' name='password' required placeholder='Пароль для входа'></label>");
                html.AppendLine("<label>Роль<select name='role'>" + RenderUserRoleOptions("admin") + "</select></label>");
                html.AppendLine("<div class='actions' style='align-items:end'><button type='submit'>Создать учетную запись</button></div>");
                html.AppendLine("</form>");
                html.AppendLine("<div class='hint' style='margin-top:14px'>Новые пользователи сразу получают доступ к приложению по указанным имени, логину и паролю. Удаление пользовательской учетки завершает её активные сессии.</div>");
            }
            else
            {
                html.AppendLine("<div class='hint' style='margin-top:14px'>Режим просмотра для учредителя: состав пользователей и ролей виден полностью, но управление доступами отключено.</div>");
            }
            html.AppendLine("<div class='table-wrap' style='margin-top:16px'><table><thead><tr><th>Логин</th><th>Имя пользователя</th><th>Роль</th><th>Создана</th><th>Обновлена</th><th>Статус</th><th>Действия</th></tr></thead><tbody>");

            if (items.Count == 0)
            {
                html.AppendLine("<tr><td colspan='7'><span class='small'>Учетных записей пока нет.</span></td></tr>");
            }
            else
            {
                foreach (UserAccount account in items)
                {
                    bool isBuiltIn = IsBuiltInUserAccount(account.username);
                    bool isCurrent = string.Equals(Safe(account.username), Safe(currentUsername), StringComparison.OrdinalIgnoreCase);
                    string status = isBuiltIn
                        ? "Системная"
                        : (isCurrent ? "Текущая сессия" : "Пользовательская");

                    html.AppendLine("<tr>");
                    html.AppendLine("<td><strong>" + H(account.username) + "</strong></td>");
                    html.AppendLine("<td>" + H(DataLabels.UserDisplayName(account)) + "</td>");
                    html.AppendLine("<td>" + H(DataLabels.UserRole(account.role)) + "</td>");
                    html.AppendLine("<td>" + H(FormatShortDate(account.createdAt)) + "</td>");
                    html.AppendLine("<td>" + H(FormatShortDate(account.updatedAt)) + "</td>");
                    html.AppendLine("<td><span class='badge'>" + H(status) + "</span></td>");
                    if (!canEditAll)
                    {
                        html.AppendLine("<td><span class='small'>Только просмотр</span></td>");
                    }
                    else if (isBuiltIn || isCurrent)
                    {
                        html.AppendLine("<td><span class='small'>Удаление недоступно</span></td>");
                    }
                    else
                    {
                        html.AppendLine("<td><form method='post' action='/delete-user' onsubmit='return confirmDeleteUser()'><input type='hidden' name='username' value='" + A(account.username) + "'><button class='danger' type='submit'>Удалить</button></form></td>");
                    }
                    html.AppendLine("</tr>");
                }
            }

            html.AppendLine("</tbody></table></div>");
            html.AppendLine("</section>");
            return html.ToString();
        }

        private static void AppendAuditTable(StringBuilder html, AppData data, List<AuditEntry> items, AuditAttentionSummary auditAttention, string emptyText)
        {
            html.AppendLine("<div class='table-wrap'><table><thead><tr><th>Когда</th><th>Пользователь</th><th>Роль</th><th>Действие</th><th>Объект</th><th>Изменения</th></tr></thead><tbody>");

            if (items == null || items.Count == 0)
            {
                html.AppendLine("<tr><td colspan='6'><span class='small'>" + H(string.IsNullOrWhiteSpace(emptyText) ? "Записей нет." : emptyText) + "</span></td></tr>");
            }
            else
            {
                foreach (AuditEntry item in items)
                {
                    bool isRepeated = auditAttention != null && auditAttention.RepeatedEntryKeys.Contains(GetAuditEntryKey(item));
                    html.AppendLine("<tr" + (isRepeated ? " class='audit-repeat'" : string.Empty) + ">");
                    html.AppendLine("<td>" + H(FormatAuditDate(item.createdAt)) + "</td>");
                    html.AppendLine("<td><strong>" + Blank(ResolveAuditUserDisplayName(data, item)) + "</strong></td>");
                    html.AppendLine("<td>" + Blank(item.userRole) + "</td>");
                    html.AppendLine("<td>" + H(item.action) + (isRepeated ? "<div class='audit-flag'>Повторная корректировка</div>" : string.Empty) + "</td>");
                    html.AppendLine("<td>" + RenderAuditTarget(item) + "</td>");
                    html.AppendLine("<td>" + Blank(item.details) + "</td>");
                    html.AppendLine("</tr>");
                }
            }

            html.AppendLine("</tbody></table></div>");
        }

        private static string ResolveAuditUserDisplayName(AppData data, AuditEntry item)
        {
            string raw = Safe(item != null ? item.username : string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(raw))
            {
                return string.Empty;
            }

            string normalized = raw;
            int suffixIndex = normalized.LastIndexOf(" (", StringComparison.Ordinal);
            if (suffixIndex > 0 && normalized.EndsWith(")", StringComparison.Ordinal))
            {
                normalized = normalized.Substring(0, suffixIndex).Trim();
            }

            if (data != null && data.userAccounts != null)
            {
                UserAccount account = data.userAccounts.FirstOrDefault(delegate(UserAccount candidate)
                {
                    if (candidate == null)
                    {
                        return false;
                    }

                    string username = Safe(candidate.username);
                    string displayName = Safe(candidate.displayName);
                    string combined = string.IsNullOrWhiteSpace(displayName) ? username : displayName + " (" + username + ")";
                    return string.Equals(username, raw, StringComparison.OrdinalIgnoreCase)
                        || string.Equals(username, normalized, StringComparison.OrdinalIgnoreCase)
                        || string.Equals(displayName, raw, StringComparison.OrdinalIgnoreCase)
                        || string.Equals(displayName, normalized, StringComparison.OrdinalIgnoreCase)
                        || string.Equals(combined, raw, StringComparison.OrdinalIgnoreCase);
                });

                if (account != null)
                {
                    return DataLabels.UserDisplayName(account);
                }
            }

            return normalized;
        }

        private static AuditAttentionSummary BuildAuditAttentionSummary(AppData data)
        {
            AuditAttentionSummary summary = new AuditAttentionSummary();
            if (data == null || data.auditEntries == null || data.auditEntries.Count == 0)
            {
                return summary;
            }

            DateTime seenAtUtc = ParseAuditTimestamp(Safe(data.settings != null ? data.settings.journalAttentionSeenAt : string.Empty));
            Dictionary<string, int> writeCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            HashSet<string> affectedClientIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<AuditEntry> entries = data.auditEntries
                .Where(delegate(AuditEntry item) { return item != null && IsClientCardWriteAudit(item); })
                .OrderBy(delegate(AuditEntry item) { return Safe(item.createdAt); })
                .ThenBy(delegate(AuditEntry item) { return Safe(item.id); })
                .ToList();

            foreach (AuditEntry item in entries)
            {
                string clientId = Safe(item.targetId);
                if (string.IsNullOrWhiteSpace(clientId))
                {
                    continue;
                }

                int currentCount = 0;
                writeCounts.TryGetValue(clientId, out currentCount);
                DateTime createdAtUtc = ParseAuditTimestamp(item.createdAt);
                if (currentCount >= 1 && createdAtUtc > seenAtUtc)
                {
                    summary.RepeatedEntryKeys.Add(GetAuditEntryKey(item));
                    summary.RepeatedEntryCount++;
                    affectedClientIds.Add(clientId);
                }

                writeCounts[clientId] = currentCount + 1;
            }

            summary.AffectedClientCount = affectedClientIds.Count;
            return summary;
        }

        private static bool IsClientCardWriteAudit(AuditEntry item)
        {
            return item != null
                && string.Equals(Safe(item.targetType), "client", StringComparison.OrdinalIgnoreCase)
                && (string.Equals(Safe(item.action), "Создание клиента", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(Safe(item.action), "Изменение клиента", StringComparison.OrdinalIgnoreCase));
        }

        private static string GetAuditEntryKey(AuditEntry item)
        {
            if (item == null)
            {
                return string.Empty;
            }

            return Safe(item.id)
                + "|"
                + Safe(item.createdAt)
                + "|"
                + Safe(item.targetType)
                + "|"
                + Safe(item.targetId)
                + "|"
                + Safe(item.action)
                + "|"
                + Safe(item.details);
        }

        private static DateTime ParseAuditTimestamp(string value)
        {
            DateTime parsed;
            if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out parsed))
            {
                return parsed.ToUniversalTime();
            }

            return DateTime.MinValue;
        }

        private static DateTime? GetAuditLocalDate(string value)
        {
            DateTime parsedUtc = ParseAuditTimestamp(value);
            if (parsedUtc == DateTime.MinValue)
            {
                return null;
            }

            return parsedUtc.ToLocalTime().Date;
        }

        private static DateTime? ParseJournalFilterDate(string value)
        {
            DateTime parsed;
            if (DateTime.TryParseExact(Safe(value), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
            {
                return parsed.Date;
            }

            return null;
        }

        private static string FormatJournalGroupDate(DateTime date)
        {
            if (date == DateTime.MinValue)
            {
                return "Дата не определена";
            }

            return date.ToString("dd.MM.yyyy", RuCulture) + " (" + date.ToString("dddd", RuCulture) + ")";
        }

        private static string GetAuditTargetTypeLabel(string targetType)
        {
            switch (Safe(targetType).ToLowerInvariant())
            {
                case "client":
                    return "Клиент";
                case "batch":
                    return "Партия";
                case "cash":
                    return "Расход из кассы";
                case "polyol_transfer":
                    return "Перенос полиола";
                case "stock_adjustment":
                    return "Инвентаризация склада";
                case "settings":
                    return "Настройки";
                case "import":
                    return "Импорт";
                case "user":
                    return "Учетная запись";
                default:
                    return string.IsNullOrWhiteSpace(targetType) ? "Объект" : targetType;
            }
        }

        private static string RenderStat(string title, string value, string note)
        {
            return "<div class='stat'><span class='small'>" + H(title) + "</span><strong>" + H(value) + "</strong><span class='small'>" + H(note) + "</span></div>";
        }

        private static string RenderNumberField(string label, string name, decimal value)
        {
            return "<label>" + H(label) + "<input type='number' step='0.01' min='0' name='" + A(name) + "' value='" + A(ToInputNumber(value)) + "'></label>";
        }

        private static string RenderUserRoleOptions(string selectedRole)
        {
            StringBuilder html = new StringBuilder();
            html.Append("<option value='admin'");
            if (string.Equals(selectedRole, "admin", StringComparison.OrdinalIgnoreCase))
            {
                html.Append(" selected");
            }
            html.Append(">Администратор</option>");
            html.Append("<option value='founder'");
            if (string.Equals(selectedRole, "founder", StringComparison.OrdinalIgnoreCase))
            {
                html.Append(" selected");
            }
            html.Append(">Учредитель</option>");
            html.Append("<option value='installer'");
            if (string.Equals(selectedRole, "installer", StringComparison.OrdinalIgnoreCase))
            {
                html.Append(" selected");
            }
            html.Append(">Монтажник</option>");
            return html.ToString();
        }

        private static bool IsBuiltInUserAccount(string username)
        {
            return string.Equals(Safe(username), "admin", StringComparison.OrdinalIgnoreCase)
                || string.Equals(Safe(username), "sp", StringComparison.OrdinalIgnoreCase);
        }

        private static decimal GetPolyolPrice(AppData data, string group)
        {
            if (data.settings.polyolPrices.ContainsKey(group))
            {
                return data.settings.polyolPrices[group];
            }

            if (string.Equals(group, "Заливка", StringComparison.OrdinalIgnoreCase))
            {
                return data.settings.fillingPrice;
            }

            return 0m;
        }

        private static string GetClientPolyolGroup(ClientRecord client)
        {
            if (client == null || string.IsNullOrWhiteSpace(client.polyolGroup))
            {
                return "10";
            }

            if (client.polyolGroup != "10" && client.polyolGroup != "20" && client.polyolGroup != "30" && client.polyolGroup != "40" && client.polyolGroup != "Заливка" && client.polyolGroup != "ПМ")
            {
                return "10";
            }

            return client.polyolGroup;
        }

        private static int CountLegacyClients(AppData data)
        {
            return data.clients.Count(delegate(ClientRecord client)
            {
                return client != null && Calculations.UsesManualMaterialPricing(data, client);
            });
        }

        private static string BuildBatchCatalogJson(AppData data, Dictionary<string, BatchBalance> balances)
        {
            StringBuilder json = new StringBuilder();
            bool first = true;
            json.Append("{");
            foreach (MaterialBatch batch in data.batches.Where(delegate(MaterialBatch item) { return item != null; }))
            {
                BatchBalance balance = balances.ContainsKey(batch.id) ? balances[batch.id] : new BatchBalance { remainingKg = batch.quantityKg };
                if (!first)
                {
                    json.Append(",");
                }
                first = false;
                json.Append("\"").Append(J(batch.id)).Append("\":{");
                json.Append("\"materialType\":\"").Append(J(batch.materialType)).Append("\",");
                json.Append("\"polyolGroup\":\"").Append(J(batch.polyolGroup)).Append("\",");
                json.Append("\"costPerKg\":").Append(ToInputNumber(batch.costPerKg)).Append(",");
                json.Append("\"remainingKg\":").Append(ToInputNumber(balance.remainingKg)).Append(",");
                json.Append("\"batchName\":\"").Append(J(batch.batchName)).Append("\"");
                json.Append("}");
            }
            json.Append("}");
            return json.ToString();
        }

        private static string BuildChartGrid(decimal minValue, decimal maxValue, double leftPadding, double topPadding, double usableWidth, double usableHeight)
        {
            StringBuilder html = new StringBuilder();
            const int lines = 5;
            int index;
            for (index = 0; index < lines; index++)
            {
                decimal ratio = lines == 1 ? 0m : (decimal)index / (lines - 1);
                decimal value = maxValue - ((maxValue - minValue) * ratio);
                double y = GetChartY(value, minValue, maxValue, topPadding, usableHeight);
                html.Append("<line class='grid-line' x1='")
                    .Append(leftPadding.ToString("0.##", CultureInfo.InvariantCulture))
                    .Append("' y1='")
                    .Append(y.ToString("0.##", CultureInfo.InvariantCulture))
                    .Append("' x2='")
                    .Append((leftPadding + usableWidth).ToString("0.##", CultureInfo.InvariantCulture))
                    .Append("' y2='")
                    .Append(y.ToString("0.##", CultureInfo.InvariantCulture))
                    .AppendLine("' />");
                html.Append("<text class='axis-text' x='12' y='")
                    .Append((y + 4d).ToString("0.##", CultureInfo.InvariantCulture))
                    .Append("'>")
                    .Append(H(FormatMoneyCompact(value)))
                    .AppendLine("</text>");
            }

            return html.ToString();
        }

        private static string BuildChartPolyline(decimal[] values, decimal minValue, decimal maxValue, double leftPadding, double topPadding, double usableWidth, double usableHeight)
        {
            StringBuilder points = new StringBuilder();
            int index;
            for (index = 0; index < values.Length; index++)
            {
                if (points.Length > 0)
                {
                    points.Append(" ");
                }

                points.Append(GetChartX(index, values.Length, leftPadding, usableWidth).ToString("0.##", CultureInfo.InvariantCulture));
                points.Append(",");
                points.Append(GetChartY(values[index], minValue, maxValue, topPadding, usableHeight).ToString("0.##", CultureInfo.InvariantCulture));
            }

            return points.ToString();
        }

        private static string BuildChartPoints(decimal[] values, decimal minValue, decimal maxValue, double leftPadding, double topPadding, double usableWidth, double usableHeight, string cssClass)
        {
            StringBuilder html = new StringBuilder();
            int index;
            for (index = 0; index < values.Length; index++)
            {
                html.Append("<circle class='")
                    .Append(cssClass)
                    .Append("' cx='")
                    .Append(GetChartX(index, values.Length, leftPadding, usableWidth).ToString("0.##", CultureInfo.InvariantCulture))
                    .Append("' cy='")
                    .Append(GetChartY(values[index], minValue, maxValue, topPadding, usableHeight).ToString("0.##", CultureInfo.InvariantCulture))
                    .Append("' r='3.5'></circle>");
            }

            return html.ToString();
        }

        private static string BuildChartPeriodLabels(DateTime periodStart, int totalDays, double leftPadding, double y, double usableWidth)
        {
            StringBuilder html = new StringBuilder();
            HashSet<int> labels = new HashSet<int>();
            int step = totalDays <= 10 ? 1 : (totalDays <= 20 ? 2 : (totalDays <= 45 ? 5 : (totalDays <= 90 ? 10 : 30)));
            int day;
            for (day = 1; day <= totalDays; day += step)
            {
                labels.Add(day);
            }
            labels.Add(totalDays);

            foreach (int currentDay in labels.OrderBy(delegate(int item) { return item; }))
            {
                DateTime currentDate = periodStart.AddDays(currentDay - 1);
                double x = GetChartX(currentDay - 1, totalDays, leftPadding, usableWidth);
                html.Append("<text class='axis-text' x='")
                    .Append(x.ToString("0.##", CultureInfo.InvariantCulture))
                    .Append("' y='")
                    .Append(y.ToString("0.##", CultureInfo.InvariantCulture))
                    .Append("' text-anchor='middle'>")
                    .Append(H(currentDate.ToString("dd.MM", RuCulture)))
                    .AppendLine("</text>");
            }

            return html.ToString();
        }

        private static string BuildAnalyticsQueryString(string query, string source, string status, string dateFrom, string dateTo)
        {
            List<string> parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(query))
            {
                parts.Add("q=" + U(query));
            }

            if (!string.IsNullOrWhiteSpace(source))
            {
                parts.Add("source=" + U(source));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                parts.Add("status=" + U(status));
            }

            if (!string.IsNullOrWhiteSpace(dateFrom))
            {
                parts.Add("date_from=" + U(dateFrom));
            }

            if (!string.IsNullOrWhiteSpace(dateTo))
            {
                parts.Add("date_to=" + U(dateTo));
            }

            return parts.Count == 0 ? string.Empty : "?" + string.Join("&", parts.ToArray());
        }

        private static DateTime ParseCashDateOrDefault(string value, DateTime fallback)
        {
            DateTime parsed;
            if (TryParseClientDate(value, out parsed))
            {
                return parsed.Date;
            }

            return fallback.Date;
        }

        private static DateTime ParseChartDateOrDefault(string value, DateTime fallback)
        {
            DateTime parsed;
            if (TryParseClientDate(value, out parsed))
            {
                return parsed.Date;
            }

            return fallback.Date;
        }

        private static double GetChartX(int index, int totalPoints, double leftPadding, double usableWidth)
        {
            if (totalPoints <= 1)
            {
                return leftPadding + (usableWidth / 2d);
            }

            return leftPadding + ((usableWidth / (totalPoints - 1d)) * index);
        }

        private static double GetChartY(decimal value, decimal minValue, decimal maxValue, double topPadding, double usableHeight)
        {
            decimal range = maxValue - minValue;
            if (range <= 0m)
            {
                return topPadding + (usableHeight / 2d);
            }

            decimal normalized = (value - minValue) / range;
            return topPadding + (double)((1m - normalized) * (decimal)usableHeight);
        }

        private static bool TryParseClientDate(string value, out DateTime result)
        {
            if (DateTime.TryParseExact(Safe(value), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
            {
                return true;
            }

            return DateTime.TryParse(Safe(value), RuCulture, DateTimeStyles.None, out result);
        }

        private static string FormatMoneyCompact(decimal value)
        {
            decimal abs = Math.Abs(value);
            if (abs >= 1000000m)
            {
                return (value / 1000000m).ToString("#,0.##", RuCulture) + " млн руб";
            }

            if (abs >= 1000m)
            {
                return (value / 1000m).ToString("#,0.##", RuCulture) + " тыс руб";
            }

            return value.ToString("#,0.##", RuCulture) + " руб";
        }

        private static string ToInputNumber(decimal value)
        {
            if (value == 0m)
            {
                return string.Empty;
            }

            return value.ToString("0.##", CultureInfo.InvariantCulture);
        }

        private static string FormatMoney(decimal value)
        {
            return value.ToString("#,0.##", RuCulture) + " руб";
        }

        private static void AppendHeroBrandStyles(StringBuilder html)
        {
            html.AppendLine(".hero{background:#000!important;color:#fff;padding:22px 24px;display:flex;justify-content:space-between;gap:18px;align-items:flex-start;flex-wrap:wrap;box-shadow:0 18px 45px rgba(0,0,0,.22);position:sticky;top:0;z-index:1000}.hero-main{display:grid;gap:14px;align-items:start;flex:1 1 520px;min-width:min(100%,320px)}.hero-brand{display:flex;align-items:flex-start;justify-content:flex-start}.hero-logo{display:block;width:min(440px,52vw);max-height:176px;height:auto;object-fit:contain}.hero-copy{display:grid;gap:8px}.hero-copy h1{margin:0}.hero-copy p{margin:0}.hero-actions,.hero-meta-actions{display:flex;gap:10px;align-items:center;flex-wrap:nowrap;white-space:nowrap;overflow-x:auto;max-width:100%;padding-bottom:2px;scrollbar-width:thin}.hero-actions::-webkit-scrollbar,.hero-meta-actions::-webkit-scrollbar{height:6px}.hero-actions::-webkit-scrollbar-thumb,.hero-meta-actions::-webkit-scrollbar-thumb{background:rgba(255,255,255,.24);border-radius:999px}.hero-meta{min-width:0;max-width:100%}.hero .button,.hero button{flex:0 0 auto}.hero .button.secondary,.hero .secondary{background:#f2f5f2!important;color:#111827!important}.hero .user-badge{background:rgba(255,255,255,.12)}main{position:relative;z-index:1}@media(max-width:760px){.hero{padding:20px 16px}.hero-logo{width:min(260px,72vw);max-height:108px}.hero-meta{justify-items:start}.hero-actions,.hero-meta-actions{justify-content:flex-start}}");
        }

        private static string RenderHeroMain(string title, string description)
        {
            return "<div class='hero-main'><div class='hero-brand'><img class='hero-logo' src='" + HeroLogoPath + "' alt='Cover Proff'></div><div class='hero-copy'><h1>" + H(title) + "</h1><p>" + H(description) + "</p></div></div>";
        }

        private static string FormatMultiline(string value)
        {
            return H(value).Replace("\r\n", "<br>").Replace("\n", "<br>");
        }

        private static string FormatAuditDate(string value)
        {
            DateTime parsed;
            if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out parsed))
            {
                return parsed.ToLocalTime().ToString("dd.MM.yyyy HH:mm:ss", RuCulture);
            }

            return Safe(value);
        }

        private static string FormatShortDate(string value)
        {
            DateTime parsed;
            if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out parsed))
            {
                return parsed.ToLocalTime().ToString("dd.MM.yyyy HH:mm", RuCulture);
            }

            return Safe(value);
        }

        private static string FormatNumber(decimal value)
        {
            return value.ToString("#,0.##", RuCulture);
        }

        private static string Blank(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "&mdash;";
            }

            return H(value);
        }

        private static string Selected(bool condition)
        {
            return condition ? " selected" : string.Empty;
        }

        private static string Safe(string value)
        {
            return value ?? string.Empty;
        }

        private static string H(string value)
        {
            return HttpUtility.HtmlEncode(Safe(value));
        }

        private static string A(string value)
        {
            return H(value);
        }

        private static string U(string value)
        {
            return HttpUtility.UrlEncode(Safe(value));
        }

        private static string J(string value)
        {
            return HttpUtility.JavaScriptStringEncode(Safe(value));
        }

        private static string Js(string value)
        {
            return J(value);
        }

        private static decimal GetCashDayExpenses(CashDayRow row)
        {
            return row.materials
                + row.gsm
                + row.supplies
                + row.hotel
                + row.perDiem
                + row.agent
                + row.fzp
                + row.agentCash
                + row.repairEquipment
                + row.advertising;
        }

        private static bool HasCashMovement(CashDayRow row)
        {
            return row != null && (row.received != 0m || GetCashDayExpenses(row) != 0m);
        }

        private static string RenderCashDayBreakdown(CashDayRow row)
        {
            StringBuilder html = new StringBuilder();
            html.Append("<div class='cash-day-breakdown'>");
            AppendCashDayBreakdownItem(html, "Материалы", row.materials);
            AppendCashDayBreakdownItem(html, "ГСМ", row.gsm);
            AppendCashDayBreakdownItem(html, "Пленка, скотч и т.д.", row.supplies);
            AppendCashDayBreakdownItem(html, "Гостиница", row.hotel);
            AppendCashDayBreakdownItem(html, "Суточные", row.perDiem);
            AppendCashDayBreakdownItem(html, "Комиссия агента", row.agent);
            AppendCashDayBreakdownItem(html, "ФЗП", row.fzp);
            AppendCashDayBreakdownItem(html, "Наличные агентам", row.agentCash);
            AppendCashDayBreakdownItem(html, "Ремонт оборудования", row.repairEquipment);
            AppendCashDayBreakdownItem(html, "Реклама", row.advertising);
            html.Append("</div>");
            return html.ToString();
        }

        private static void AppendCashDayBreakdownItem(StringBuilder html, string label, decimal value)
        {
            html.Append("<div><span>");
            html.Append(H(label));
            html.Append("</span><span>");
            html.Append(H(FormatMoney(value)));
            html.Append("</span></div>");
        }

        private static CashDayRow GetCashDayRow(Dictionary<string, CashDayRow> rows, string date)
        {
            CashDayRow row;
            if (!rows.TryGetValue(date, out row))
            {
                row = new CashDayRow();
                DateTime parsed;
                if (TryParseClientDate(date, out parsed))
                {
                    row.hasKnownDate = true;
                    row.dateValue = parsed.Date;
                    row.dateLabel = parsed.ToString("dd.MM.yyyy", RuCulture);
                    row.dateSort = parsed.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
                }
                else
                {
                    row.hasKnownDate = false;
                    row.dateValue = DateTime.MinValue;
                    row.dateLabel = string.IsNullOrWhiteSpace(date) ? "Без даты" : date;
                    row.dateSort = "00000000";
                }

                rows[date] = row;
            }

            return row;
        }

        private sealed class CashDayRow
        {
            public string dateLabel;
            public string dateSort;
            public bool hasKnownDate;
            public DateTime dateValue;
            public decimal received;
            public decimal materials;
            public decimal gsm;
            public decimal supplies;
            public decimal hotel;
            public decimal perDiem;
            public decimal agent;
            public decimal agentCash;
            public decimal repairEquipment;
            public decimal advertising;
            public decimal fzp;
        }

        private sealed class AuditAttentionSummary
        {
            public AuditAttentionSummary()
            {
                RepeatedEntryKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            }

            public HashSet<string> RepeatedEntryKeys { get; private set; }
            public int RepeatedEntryCount { get; set; }
            public int AffectedClientCount { get; set; }
        }
    }
}
