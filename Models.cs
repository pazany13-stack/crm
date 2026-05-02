using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace WarehouseCrm
{
    internal sealed class AppData
    {
        public AppSettings settings { get; set; }
        public List<ClientRecord> clients { get; set; }
        public List<MaterialBatch> batches { get; set; }
        public List<PolyolTransferEntry> polyolTransfers { get; set; }
        public List<StockAdjustmentEntry> stockAdjustments { get; set; }
        public List<AgentCashEntry> agentCashEntries { get; set; }
        public List<AuditEntry> auditEntries { get; set; }
        public List<UserAccount> userAccounts { get; set; }
    }

    internal sealed class AppSettings
    {
        public decimal isocyanatePrice { get; set; }
        public decimal isocyanatePmPrice { get; set; }
        public decimal fillingPrice { get; set; }
        public Dictionary<string, decimal> polyolPrices { get; set; }
        public decimal cashIssuedToAlexander { get; set; }
        public decimal cashIssuedToIlya { get; set; }
        public string journalAttentionSeenAt { get; set; }
    }

    internal sealed class ClientRecord
    {
        public string id { get; set; }
        public string fullName { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public string adSource { get; set; }
        public string requestDate { get; set; }
        public decimal dealAmount { get; set; }
        public string status { get; set; }
        public string comment { get; set; }
        public decimal isocyanateKg { get; set; }
        public decimal isocyanatePmKg { get; set; }
        public decimal polyolKg { get; set; }
        public decimal fillingKg { get; set; }
        public string polyolGroup { get; set; }
        public decimal receivedFromClient { get; set; }
        public decimal gsmExpense { get; set; }
        public decimal suppliesExpense { get; set; }
        public decimal hotelExpense { get; set; }
        public decimal perDiemExpense { get; set; }
        public decimal agentCommission { get; set; }
        public decimal fzpWorker1 { get; set; }
        public decimal fzpWorker2 { get; set; }
        public string createdAt { get; set; }
        public string updatedAt { get; set; }
        public string isocyanateBatchId { get; set; }
        public string isocyanatePmBatchId { get; set; }
        public string polyolBatchId { get; set; }
        public string fillingBatchId { get; set; }
        public List<MaterialUsageEntry> isocyanateUsages { get; set; }
        public List<MaterialUsageEntry> isocyanatePmUsages { get; set; }
        public List<MaterialUsageEntry> polyolUsages { get; set; }
    }

    internal sealed class MaterialUsageEntry
    {
        public string batchId { get; set; }
        public decimal quantityKg { get; set; }
        public string polyolGroup { get; set; }
    }

    internal sealed class MaterialBatch
    {
        public string id { get; set; }
        public string materialType { get; set; }
        public string batchName { get; set; }
        public string supplier { get; set; }
        public string receiptDate { get; set; }
        public string polyolGroup { get; set; }
        public decimal quantityKg { get; set; }
        public decimal costPerKg { get; set; }
        public decimal cashExpense { get; set; }
        public string comment { get; set; }
        public string createdAt { get; set; }
        public string updatedAt { get; set; }
    }

    internal sealed class PolyolTransferEntry
    {
        public string id { get; set; }
        public string sourceBatchId { get; set; }
        public string targetBatchId { get; set; }
        public bool targetExistingBatch { get; set; }
        public string sourcePolyolGroup { get; set; }
        public string targetPolyolGroup { get; set; }
        public string transferDate { get; set; }
        public decimal quantityKg { get; set; }
        public string comment { get; set; }
        public string createdAt { get; set; }
        public string updatedAt { get; set; }
    }

    internal sealed class StockAdjustmentEntry
    {
        public string id { get; set; }
        public string batchId { get; set; }
        public string adjustmentType { get; set; }
        public string operationDate { get; set; }
        public decimal quantityKg { get; set; }
        public decimal deltaKg { get; set; }
        public decimal previousRemainingKg { get; set; }
        public decimal resultingRemainingKg { get; set; }
        public string comment { get; set; }
        public string createdAt { get; set; }
        public string updatedAt { get; set; }
    }

    internal sealed class BatchBalance
    {
        public decimal totalKg { get; set; }
        public decimal usedKg { get; set; }
        public decimal incomingKg { get; set; }
        public decimal adjustmentKg { get; set; }
        public decimal remainingKg { get; set; }
    }

    internal sealed class ClientCostSummary
    {
        public decimal isocyanateCost { get; set; }
        public decimal isocyanatePmCost { get; set; }
        public decimal polyolCost { get; set; }
        public decimal fillingCost { get; set; }
        public decimal totalMaterialCost { get; set; }
        public decimal cashBalance { get; set; }
        public string effectivePolyolGroup { get; set; }
        public string isocyanateBatchName { get; set; }
        public string isocyanatePmBatchName { get; set; }
        public string polyolBatchName { get; set; }
        public string fillingBatchName { get; set; }
    }

    internal sealed class StockRow
    {
        public string materialType { get; set; }
        public string polyolGroup { get; set; }
        public decimal totalKg { get; set; }
        public decimal usedKg { get; set; }
        public decimal adjustmentKg { get; set; }
        public decimal remainingKg { get; set; }
        public decimal totalValue { get; set; }
    }

    internal sealed class AgentCashEntry
    {
        public string id { get; set; }
        public string agentName { get; set; }
        public string issueDate { get; set; }
        public decimal amount { get; set; }
        public string comment { get; set; }
        public string createdAt { get; set; }
        public string updatedAt { get; set; }
    }

    internal sealed class AuditEntry
    {
        public string id { get; set; }
        public string username { get; set; }
        public string userRole { get; set; }
        public string action { get; set; }
        public string targetType { get; set; }
        public string targetId { get; set; }
        public string targetName { get; set; }
        public string details { get; set; }
        public string createdAt { get; set; }
    }

    internal sealed class UserAccount
    {
        public string username { get; set; }
        public string displayName { get; set; }
        public string password { get; set; }
        public string role { get; set; }
        public string createdAt { get; set; }
        public string updatedAt { get; set; }
    }

    internal static class DataStore
    {
        private static readonly JavaScriptSerializer Serializer = CreateSerializer();
        private static readonly Encoding Win1251 = Encoding.GetEncoding(1251);
        private static readonly Encoding Utf8Bom = new UTF8Encoding(true);
        private static string ConnectionString;
        private static string BootstrapFilePath;
        private static string StorageMode;

        public static void Configure(string connectionString, string bootstrapFilePath, string storageMode)
        {
            ConnectionString = connectionString ?? string.Empty;
            BootstrapFilePath = bootstrapFilePath ?? string.Empty;
            StorageMode = storageMode ?? string.Empty;
        }

        public static AppData Load()
        {
            if (UsePostgres())
            {
                EnsureConfigured();

                string json = PostgresDocumentStore.LoadJson(ConnectionString);
                bool shouldPersist = string.IsNullOrWhiteSpace(json);
                if (string.IsNullOrWhiteSpace(json))
                {
                    json = LoadBootstrapJson();
                }

                if (string.IsNullOrWhiteSpace(json))
                {
                    json = Serializer.Serialize(CreateDefault());
                    shouldPersist = true;
                }

                AppData data = Serializer.Deserialize<AppData>(json) ?? CreateDefault();
                string before = Serializer.Serialize(data);
                Normalize(data);
                string after = Serializer.Serialize(data);
                if (shouldPersist || !string.Equals(before, after, StringComparison.Ordinal))
                {
                    PostgresDocumentStore.SaveJson(ConnectionString, after);
                }

                return data;
            }

            return LoadFromJsonFile();
        }

        public static AppData Deserialize(string json)
        {
            AppData data = Serializer.Deserialize<AppData>(json) ?? CreateDefault();
            Normalize(data);
            return data;
        }

        public static void Save(AppData data)
        {
            if (UsePostgres())
            {
                EnsureConfigured();
                Normalize(data);
                string json = Serialize(data);
                PostgresDocumentStore.SaveJson(ConnectionString, json);
                return;
            }

            SaveToJsonFile(data);
        }

        public static string Serialize(AppData data)
        {
            Normalize(data);
            return Serializer.Serialize(data);
        }

        public static AppData CreateDefault()
        {
            AppData data = new AppData();
            data.settings = new AppSettings();
            data.settings.isocyanatePrice = 300m;
            data.settings.isocyanatePmPrice = 300m;
            data.settings.fillingPrice = 300m;
            data.settings.polyolPrices = new Dictionary<string, decimal>
            {
                { "10", 300m },
                { "20", 300m },
                { "30", 300m },
                { "40", 300m },
                { "Заливка", 300m },
                { "ПМ", 300m }
            };
            data.clients = new List<ClientRecord>();
            data.batches = new List<MaterialBatch>();
            data.polyolTransfers = new List<PolyolTransferEntry>();
            data.stockAdjustments = new List<StockAdjustmentEntry>();
            data.agentCashEntries = new List<AgentCashEntry>();
            data.auditEntries = new List<AuditEntry>();
            data.userAccounts = new List<UserAccount>
            {
                CreateDefaultUserAccount("admin", "password", "admin", "Александр Ч."),
                CreateDefaultUserAccount("sp", "password", "installer", "Баландин А.")
            };
            return data;
        }

        public static void Normalize(AppData data)
        {
            if (data == null)
            {
                data = CreateDefault();
            }

            if (data.settings == null)
            {
                data.settings = CreateDefault().settings;
            }

            if (data.settings.polyolPrices == null)
            {
                data.settings.polyolPrices = new Dictionary<string, decimal>();
            }

            EnsurePolyolPrice(data.settings.polyolPrices, "10", 300m);
            EnsurePolyolPrice(data.settings.polyolPrices, "20", 300m);
            EnsurePolyolPrice(data.settings.polyolPrices, "30", 300m);
            EnsurePolyolPrice(data.settings.polyolPrices, "40", 300m);
            EnsurePolyolPrice(data.settings.polyolPrices, "Заливка", data.settings.fillingPrice > 0m ? data.settings.fillingPrice : 300m);
            EnsurePolyolPrice(data.settings.polyolPrices, "ПМ", 300m);
            data.settings.fillingPrice = data.settings.polyolPrices["Заливка"];
            if (data.settings.isocyanatePmPrice <= 0m && data.settings.isocyanatePrice > 0m)
            {
                data.settings.isocyanatePmPrice = data.settings.isocyanatePrice;
            }

            if (data.clients == null)
            {
                data.clients = new List<ClientRecord>();
            }

            if (data.batches == null)
            {
                data.batches = new List<MaterialBatch>();
            }

            if (data.polyolTransfers == null)
            {
                data.polyolTransfers = new List<PolyolTransferEntry>();
            }

            if (data.stockAdjustments == null)
            {
                data.stockAdjustments = new List<StockAdjustmentEntry>();
            }

            if (data.agentCashEntries == null)
            {
                data.agentCashEntries = new List<AgentCashEntry>();
            }

            if (data.auditEntries == null)
            {
                data.auditEntries = new List<AuditEntry>();
            }

            if (data.userAccounts == null)
            {
                data.userAccounts = new List<UserAccount>();
            }

            string now = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
            int index;

            for (index = 0; index < data.batches.Count; index++)
            {
                MaterialBatch batch = data.batches[index];
                if (batch == null)
                {
                    batch = new MaterialBatch();
                    data.batches[index] = batch;
                }

                if (string.IsNullOrWhiteSpace(batch.id))
                {
                    batch.id = Guid.NewGuid().ToString();
                }

                batch.materialType = FixMojibake(batch.materialType);
                batch.batchName = FixMojibake(batch.batchName);
                batch.supplier = FixMojibake(batch.supplier);
                batch.receiptDate = FixMojibake(batch.receiptDate);
                batch.polyolGroup = NormalizePolyolGroupValue(batch.polyolGroup);
                batch.comment = FixMojibake(batch.comment);
                batch.createdAt = FixMojibake(batch.createdAt);
                batch.updatedAt = FixMojibake(batch.updatedAt);

                if (string.IsNullOrWhiteSpace(batch.materialType))
                {
                    batch.materialType = "polyol";
                }
                else if (string.Equals(batch.materialType, "filling", StringComparison.OrdinalIgnoreCase))
                {
                    batch.materialType = "polyol";
                    batch.polyolGroup = "Заливка";
                }

                if (string.IsNullOrWhiteSpace(batch.batchName))
                {
                    batch.batchName = "Без названия";
                }

                if (string.IsNullOrWhiteSpace(batch.receiptDate))
                {
                    batch.receiptDate = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                }

                if (string.IsNullOrWhiteSpace(batch.createdAt))
                {
                    batch.createdAt = now;
                }

                if (string.IsNullOrWhiteSpace(batch.updatedAt))
                {
                    batch.updatedAt = batch.createdAt;
                }

                if (batch.materialType != "polyol")
                {
                    batch.polyolGroup = string.Empty;
                }
                else if (string.IsNullOrWhiteSpace(batch.polyolGroup))
                {
                    batch.polyolGroup = "10";
                }
            }

            for (index = 0; index < data.clients.Count; index++)
            {
                ClientRecord client = data.clients[index];
                if (client == null)
                {
                    client = new ClientRecord();
                    data.clients[index] = client;
                }

                if (string.IsNullOrWhiteSpace(client.id))
                {
                    client.id = Guid.NewGuid().ToString();
                }

                client.fullName = FixMojibake(client.fullName);
                client.phone = FixMojibake(client.phone);
                client.email = FixMojibake(client.email);
                client.adSource = FixMojibake(client.adSource);
                client.requestDate = FixMojibake(client.requestDate);
                client.status = FixMojibake(client.status);
                client.comment = FixMojibake(client.comment);
                client.polyolGroup = NormalizePolyolGroupValue(client.polyolGroup);
                client.createdAt = FixMojibake(client.createdAt);
                client.updatedAt = FixMojibake(client.updatedAt);
                client.isocyanateBatchId = FixMojibake(client.isocyanateBatchId);
                client.isocyanatePmBatchId = FixMojibake(client.isocyanatePmBatchId);
                client.polyolBatchId = FixMojibake(client.polyolBatchId);
                client.fillingBatchId = FixMojibake(client.fillingBatchId);
                client.isocyanateUsages = NormalizeUsageEntries(
                    data,
                    client.isocyanateUsages,
                    client.isocyanateBatchId,
                    client.isocyanateKg,
                    string.Empty);
                client.isocyanatePmUsages = NormalizeUsageEntries(
                    data,
                    client.isocyanatePmUsages,
                    client.isocyanatePmBatchId,
                    client.isocyanatePmKg,
                    string.Empty);
                client.polyolUsages = NormalizeUsageEntries(
                    data,
                    client.polyolUsages,
                    client.polyolBatchId,
                    client.polyolKg,
                    client.polyolGroup);
                if (client.fillingKg > 0m)
                {
                    client.polyolUsages.Add(new MaterialUsageEntry
                    {
                        batchId = client.fillingBatchId ?? string.Empty,
                        quantityKg = client.fillingKg,
                        polyolGroup = "Заливка"
                    });
                    client.polyolUsages = MergeUsageEntries(client.polyolUsages);
                }
                client.fillingKg = 0m;
                client.fillingBatchId = string.Empty;

                if (string.IsNullOrWhiteSpace(client.requestDate))
                {
                    client.requestDate = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                }

                if (string.IsNullOrWhiteSpace(client.status))
                {
                    client.status = "Новый";
                }

                if (string.IsNullOrWhiteSpace(client.polyolGroup))
                {
                    client.polyolGroup = GetPolyolGroupFromBatch(data, client.polyolBatchId);
                }

                if (string.IsNullOrWhiteSpace(client.createdAt))
                {
                    client.createdAt = now;
                }

                if (string.IsNullOrWhiteSpace(client.updatedAt))
                {
                    client.updatedAt = client.createdAt;
                }

                client.isocyanateKg = client.isocyanateUsages.Sum(delegate(MaterialUsageEntry entry)
                {
                    return entry != null ? entry.quantityKg : 0m;
                });
                client.isocyanatePmKg = client.isocyanatePmUsages.Sum(delegate(MaterialUsageEntry entry)
                {
                    return entry != null ? entry.quantityKg : 0m;
                });
                client.polyolKg = client.polyolUsages.Sum(delegate(MaterialUsageEntry entry)
                {
                    return entry != null ? entry.quantityKg : 0m;
                });
                client.isocyanateBatchId = client.isocyanateUsages.Count == 1
                    ? client.isocyanateUsages[0].batchId ?? string.Empty
                    : string.Empty;
                client.isocyanatePmBatchId = client.isocyanatePmUsages.Count == 1
                    ? client.isocyanatePmUsages[0].batchId ?? string.Empty
                    : string.Empty;
                client.polyolBatchId = client.polyolUsages.Count == 1
                    ? client.polyolUsages[0].batchId ?? string.Empty
                    : string.Empty;

                string inferredPolyolGroup = InferPolyolGroup(client.polyolUsages, client.polyolGroup);
                if (!string.IsNullOrWhiteSpace(inferredPolyolGroup))
                {
                    client.polyolGroup = inferredPolyolGroup;
                }
                else if (string.IsNullOrWhiteSpace(client.polyolGroup))
                {
                    client.polyolGroup = "10";
                }
            }

            List<PolyolTransferEntry> normalizedTransfers = new List<PolyolTransferEntry>();
            for (index = 0; index < data.polyolTransfers.Count; index++)
            {
                PolyolTransferEntry transfer = data.polyolTransfers[index];
                if (transfer == null)
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(transfer.id))
                {
                    transfer.id = Guid.NewGuid().ToString();
                }

                transfer.sourceBatchId = FixMojibake(transfer.sourceBatchId);
                transfer.targetBatchId = FixMojibake(transfer.targetBatchId);
                transfer.sourcePolyolGroup = NormalizePolyolGroupValue(transfer.sourcePolyolGroup);
                transfer.targetPolyolGroup = NormalizePolyolGroupValue(transfer.targetPolyolGroup);
                transfer.transferDate = FixMojibake(transfer.transferDate);
                transfer.comment = FixMojibake(transfer.comment);
                transfer.createdAt = FixMojibake(transfer.createdAt);
                transfer.updatedAt = FixMojibake(transfer.updatedAt);

                if (transfer.quantityKg < 0m)
                {
                    transfer.quantityKg = Math.Abs(transfer.quantityKg);
                }

                if (string.IsNullOrWhiteSpace(transfer.transferDate))
                {
                    transfer.transferDate = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                }

                if (string.IsNullOrWhiteSpace(transfer.createdAt))
                {
                    transfer.createdAt = now;
                }

                if (string.IsNullOrWhiteSpace(transfer.updatedAt))
                {
                    transfer.updatedAt = transfer.createdAt;
                }

                if (string.IsNullOrWhiteSpace(transfer.sourceBatchId)
                    || string.IsNullOrWhiteSpace(transfer.targetBatchId)
                    || transfer.quantityKg <= 0m)
                {
                    continue;
                }

                normalizedTransfers.Add(transfer);
            }

            data.polyolTransfers = normalizedTransfers;

            List<StockAdjustmentEntry> normalizedAdjustments = new List<StockAdjustmentEntry>();
            for (index = 0; index < data.stockAdjustments.Count; index++)
            {
                StockAdjustmentEntry entry = data.stockAdjustments[index];
                if (entry == null)
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(entry.id))
                {
                    entry.id = Guid.NewGuid().ToString();
                }

                entry.batchId = FixMojibake(entry.batchId);
                entry.adjustmentType = NormalizeStockAdjustmentType(FixMojibake(entry.adjustmentType));
                entry.operationDate = FixMojibake(entry.operationDate);
                entry.comment = FixMojibake(entry.comment);
                entry.createdAt = FixMojibake(entry.createdAt);
                entry.updatedAt = FixMojibake(entry.updatedAt);

                if (entry.quantityKg < 0m)
                {
                    entry.quantityKg = Math.Abs(entry.quantityKg);
                }

                if (string.IsNullOrWhiteSpace(entry.operationDate))
                {
                    entry.operationDate = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                }

                if (string.IsNullOrWhiteSpace(entry.createdAt))
                {
                    entry.createdAt = now;
                }

                if (string.IsNullOrWhiteSpace(entry.updatedAt))
                {
                    entry.updatedAt = entry.createdAt;
                }

                if (string.IsNullOrWhiteSpace(entry.batchId) || entry.deltaKg == 0m)
                {
                    continue;
                }

                if (entry.adjustmentType == "writeoff" && entry.quantityKg <= 0m)
                {
                    entry.quantityKg = Math.Abs(entry.deltaKg);
                }

                if (entry.adjustmentType == "inventory" && entry.quantityKg < 0m)
                {
                    entry.quantityKg = 0m;
                }

                normalizedAdjustments.Add(entry);
            }

            data.stockAdjustments = normalizedAdjustments;

            for (index = 0; index < data.agentCashEntries.Count; index++)
            {
                AgentCashEntry entry = data.agentCashEntries[index];
                if (entry == null)
                {
                    entry = new AgentCashEntry();
                    data.agentCashEntries[index] = entry;
                }

                if (string.IsNullOrWhiteSpace(entry.id))
                {
                    entry.id = Guid.NewGuid().ToString();
                }

                entry.agentName = NormalizeCashCategory(FixMojibake(entry.agentName));
                entry.issueDate = FixMojibake(entry.issueDate);
                entry.comment = FixMojibake(entry.comment);
                entry.createdAt = FixMojibake(entry.createdAt);
                entry.updatedAt = FixMojibake(entry.updatedAt);

                if (string.IsNullOrWhiteSpace(entry.agentName))
                {
                    entry.agentName = "Александр";
                }

                if (string.IsNullOrWhiteSpace(entry.issueDate))
                {
                    entry.issueDate = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                }

                if (entry.amount < 0m)
                {
                    entry.amount = Math.Abs(entry.amount);
                }

                if (string.IsNullOrWhiteSpace(entry.createdAt))
                {
                    entry.createdAt = now;
                }

                if (string.IsNullOrWhiteSpace(entry.updatedAt))
                {
                    entry.updatedAt = entry.createdAt;
                }
            }

            for (index = 0; index < data.auditEntries.Count; index++)
            {
                AuditEntry entry = data.auditEntries[index];
                if (entry == null)
                {
                    entry = new AuditEntry();
                    data.auditEntries[index] = entry;
                }

                if (string.IsNullOrWhiteSpace(entry.id))
                {
                    entry.id = Guid.NewGuid().ToString();
                }

                entry.username = FixMojibake(entry.username);
                entry.userRole = FixMojibake(entry.userRole);
                entry.action = FixMojibake(entry.action);
                entry.targetType = FixMojibake(entry.targetType);
                entry.targetId = FixMojibake(entry.targetId);
                entry.targetName = FixMojibake(entry.targetName);
                entry.details = FixMojibake(entry.details);
                entry.createdAt = FixMojibake(entry.createdAt);

                if (string.IsNullOrWhiteSpace(entry.createdAt))
                {
                    entry.createdAt = now;
                }
            }

            List<UserAccount> normalizedAccounts = new List<UserAccount>();
            HashSet<string> seenUsernames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (index = 0; index < data.userAccounts.Count; index++)
            {
                UserAccount account = data.userAccounts[index];
                if (account == null)
                {
                    continue;
                }

                account.username = FixMojibake(account.username);
                account.displayName = FixMojibake(account.displayName);
                account.password = FixMojibake(account.password);
                account.role = FixMojibake(account.role);
                account.createdAt = FixMojibake(account.createdAt);
                account.updatedAt = FixMojibake(account.updatedAt);

                if (string.IsNullOrWhiteSpace(account.username))
                {
                    continue;
                }

                if (seenUsernames.Contains(account.username))
                {
                    continue;
                }

                account.password = string.IsNullOrWhiteSpace(account.password) ? "password" : account.password.Trim();
                account.displayName = string.IsNullOrWhiteSpace(account.displayName)
                    ? GetDefaultAccountDisplayName(account.username)
                    : account.displayName.Trim();
                account.role = NormalizeUserRole(account.role);
                if (string.IsNullOrWhiteSpace(account.createdAt))
                {
                    account.createdAt = now;
                }

                if (string.IsNullOrWhiteSpace(account.updatedAt))
                {
                    account.updatedAt = account.createdAt;
                }

                normalizedAccounts.Add(account);
                seenUsernames.Add(account.username);
            }

            EnsureDefaultUserAccount(normalizedAccounts, "admin", "password", "admin", "Александр Ч.", now);
            EnsureDefaultUserAccount(normalizedAccounts, "sp", "password", "installer", "Баландин А.", now);
            data.userAccounts = normalizedAccounts;

            MigrateLegacyAgentCash(data, now);
        }

        private static JavaScriptSerializer CreateSerializer()
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = Int32.MaxValue;
            serializer.RecursionLimit = 256;
            return serializer;
        }

        private static void EnsureDefaultUserAccount(List<UserAccount> accounts, string username, string password, string role, string displayName, string now)
        {
            if (accounts == null)
            {
                return;
            }

            UserAccount existing = accounts.FirstOrDefault(delegate(UserAccount item)
            {
                return item != null && string.Equals(item.username, username, StringComparison.OrdinalIgnoreCase);
            });

            if (existing != null)
            {
                existing.password = password;
                existing.role = role;
                existing.displayName = string.IsNullOrWhiteSpace(displayName) ? existing.displayName : displayName;
                if (string.IsNullOrWhiteSpace(existing.createdAt))
                {
                    existing.createdAt = now;
                }

                existing.updatedAt = now;
                return;
            }

            UserAccount created = CreateDefaultUserAccount(username, password, role, displayName);
            created.createdAt = now;
            created.updatedAt = now;
            accounts.Add(created);
        }

        private static UserAccount CreateDefaultUserAccount(string username, string password, string role, string displayName)
        {
            return new UserAccount
            {
                username = username,
                displayName = displayName,
                password = password,
                role = role,
                createdAt = string.Empty,
                updatedAt = string.Empty
            };
        }

        private static string GetDefaultAccountDisplayName(string username)
        {
            if (string.Equals(username, "admin", StringComparison.OrdinalIgnoreCase))
            {
                return "Александр Ч.";
            }

            if (string.Equals(username, "sp", StringComparison.OrdinalIgnoreCase))
            {
                return "Баландин А.";
            }

            return string.Empty;
        }

        private static void EnsureConfigured()
        {
            if (string.IsNullOrWhiteSpace(ConnectionString))
            {
                throw new InvalidOperationException("WAREHOUSE_CRM_CONNECTION_STRING is not configured.");
            }
        }

        private static bool UsePostgres()
        {
            string mode = (StorageMode ?? string.Empty).Trim().ToLowerInvariant();
            if (mode == "postgres")
            {
                return true;
            }

            if (mode == "json")
            {
                return false;
            }

            return !string.IsNullOrWhiteSpace(ConnectionString);
        }

        private static string LoadBootstrapJson()
        {
            if (string.IsNullOrWhiteSpace(BootstrapFilePath) || !File.Exists(BootstrapFilePath))
            {
                return string.Empty;
            }

            return File.ReadAllText(BootstrapFilePath, Encoding.UTF8);
        }

        private static AppData LoadFromJsonFile()
        {
            string path = ResolveLocalDataFilePath();
            if (!File.Exists(path))
            {
                AppData created = CreateDefault();
                SaveToJsonFile(created);
                return created;
            }

            string json = File.ReadAllText(path, Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(json))
            {
                AppData empty = CreateDefault();
                SaveToJsonFile(empty);
                return empty;
            }

            AppData data = Serializer.Deserialize<AppData>(json) ?? CreateDefault();
            string before = Serializer.Serialize(data);
            Normalize(data);
            string after = Serializer.Serialize(data);
            if (!string.Equals(before, after, StringComparison.Ordinal))
            {
                WriteAtomically(path, after);
            }

            return data;
        }

        private static void SaveToJsonFile(AppData data)
        {
            Normalize(data);
            string json = Serialize(data);
            WriteAtomically(ResolveLocalDataFilePath(), json);
        }

        private static string ResolveLocalDataFilePath()
        {
            if (!string.IsNullOrWhiteSpace(BootstrapFilePath))
            {
                return BootstrapFilePath;
            }

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "client_crm_data.json");
        }

        private static void WriteAtomically(string path, string json)
        {
            string tempPath = path + ".tmp";
            string backupPath = path + ".bak";
            File.WriteAllText(tempPath, json, Utf8Bom);

            if (File.Exists(path))
            {
                if (File.Exists(backupPath))
                {
                    File.Delete(backupPath);
                }

                File.Replace(tempPath, path, backupPath, true);
                if (File.Exists(backupPath))
                {
                    File.Delete(backupPath);
                }

                return;
            }

            File.Move(tempPath, path);
        }

        private static string NormalizeUserRole(string role)
        {
            if (string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase))
            {
                return "admin";
            }

            if (string.Equals(role, "founder", StringComparison.OrdinalIgnoreCase))
            {
                return "founder";
            }

            return "installer";
        }

        private static string NormalizeStockAdjustmentType(string adjustmentType)
        {
            return string.Equals(adjustmentType, "inventory", StringComparison.OrdinalIgnoreCase)
                ? "inventory"
                : "writeoff";
        }

        private static void EnsurePolyolPrice(Dictionary<string, decimal> prices, string key, decimal value)
        {
            if (!prices.ContainsKey(key))
            {
                prices[key] = value;
            }
        }

        private static string NormalizePolyolGroupValue(string value)
        {
            string group = FixMojibake(value);
            if (string.IsNullOrWhiteSpace(group))
            {
                return string.Empty;
            }

            if (string.Equals(group, "filling", StringComparison.OrdinalIgnoreCase)
                || string.Equals(group, "заливка", StringComparison.OrdinalIgnoreCase))
            {
                return "Заливка";
            }

            if (string.Equals(group, "pm", StringComparison.OrdinalIgnoreCase)
                || string.Equals(group, "пм", StringComparison.OrdinalIgnoreCase))
            {
                return "ПМ";
            }

            return group;
        }

        private static string FixMojibake(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            string repaired = value;
            int pass;
            for (pass = 0; pass < 2; pass++)
            {
                if (!LooksLikeMojibake(repaired))
                {
                    break;
                }

                string candidate = TryDecodeCp1251Utf8(repaired);
                if (!LooksBetter(candidate, repaired))
                {
                    break;
                }

                repaired = candidate;
            }

            return repaired;
        }

        private static bool LooksLikeMojibake(string value)
        {
            return CountMojibakeMarkers(value) > 0 || LooksLikeSplitUtf8(value);
        }

        private static string TryDecodeCp1251Utf8(string value)
        {
            try
            {
                return Encoding.UTF8.GetString(Win1251.GetBytes(value));
            }
            catch
            {
                return value;
            }
        }

        private static bool LooksBetter(string candidate, string original)
        {
            if (string.IsNullOrWhiteSpace(candidate))
            {
                return false;
            }

            int originalMarkers = CountMojibakeMarkers(original);
            int candidateMarkers = CountMojibakeMarkers(candidate);
            return candidateMarkers < originalMarkers || (candidateMarkers == 0 && !string.Equals(candidate, original, StringComparison.Ordinal));
        }

        private static int CountMojibakeMarkers(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return 0;
            }

            string[] markers =
            {
                "Р ",
                "РЎ",
                "РЋ",
                "РЉ",
                "РІ",
                "С”",
                "С•",
                "С–",
                "Сѓ",
                "вЂ",
                "В°",
                "В»",
                "Вµ",
                "Вё",
                "В№"
            };

            int count = 0;
            int index;
            int markerIndex;
            for (markerIndex = 0; markerIndex < markers.Length; markerIndex++)
            {
                string marker = markers[markerIndex];
                index = 0;
                while (index >= 0 && index < value.Length)
                {
                    index = value.IndexOf(marker, index, StringComparison.Ordinal);
                    if (index < 0)
                    {
                        break;
                    }

                    count++;
                    index += marker.Length;
                }
            }

            return count;
        }

        private static bool LooksLikeSplitUtf8(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            int letters = 0;
            int suspicious = 0;
            int index;
            for (index = 0; index < value.Length; index++)
            {
                char ch = value[index];
                if (!char.IsLetter(ch))
                {
                    continue;
                }

                letters++;
                if (ch == 'Р' || ch == 'С' || ch == 'В' || ch == 'в')
                {
                    suspicious++;
                }
            }

            return letters >= 6 && suspicious >= 2 && suspicious * 3 >= letters;
        }

        private static string NormalizeCashCategory(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            if (string.Equals(value, "Александр", StringComparison.OrdinalIgnoreCase))
            {
                return "Александр";
            }

            if (string.Equals(value, "Илья", StringComparison.OrdinalIgnoreCase))
            {
                return "Илья";
            }

            if (string.Equals(value, "Ремонт оборудования", StringComparison.OrdinalIgnoreCase))
            {
                return "Ремонт оборудования";
            }

            if (string.Equals(value, "Реклама", StringComparison.OrdinalIgnoreCase))
            {
                return "Реклама";
            }

            return value;
        }

        private static string GetPolyolGroupFromBatch(AppData data, string batchId)
        {
            if (string.IsNullOrWhiteSpace(batchId))
            {
                return "10";
            }

            MaterialBatch batch = data.batches.FirstOrDefault(delegate(MaterialBatch item)
            {
                return item != null && string.Equals(item.id, batchId, StringComparison.OrdinalIgnoreCase);
            });

            if (batch == null || string.IsNullOrWhiteSpace(batch.polyolGroup))
            {
                return "10";
            }

            return NormalizePolyolGroupValue(batch.polyolGroup);
        }

        private static List<MaterialUsageEntry> NormalizeUsageEntries(
            AppData data,
            List<MaterialUsageEntry> source,
            string legacyBatchId,
            decimal legacyQuantityKg,
            string fallbackPolyolGroup)
        {
            List<MaterialUsageEntry> items = new List<MaterialUsageEntry>();
            if (source != null)
            {
                int index;
                for (index = 0; index < source.Count; index++)
                {
                    MaterialUsageEntry entry = source[index];
                    if (entry == null)
                    {
                        continue;
                    }

                    string batchId = FixMojibake(entry.batchId);
                    string polyolGroup = NormalizePolyolGroupValue(entry.polyolGroup);
                    decimal quantityKg = entry.quantityKg;
                    if (quantityKg <= 0m)
                    {
                        continue;
                    }

                    items.Add(new MaterialUsageEntry
                    {
                        batchId = batchId,
                        quantityKg = quantityKg,
                        polyolGroup = ResolveUsagePolyolGroup(data, batchId, polyolGroup, fallbackPolyolGroup)
                    });
                }
            }

            if (items.Count == 0 && (legacyQuantityKg > 0m || !string.IsNullOrWhiteSpace(legacyBatchId)))
            {
                items.Add(new MaterialUsageEntry
                {
                    batchId = FixMojibake(legacyBatchId),
                    quantityKg = legacyQuantityKg > 0m ? legacyQuantityKg : 0m,
                    polyolGroup = ResolveUsagePolyolGroup(data, legacyBatchId, fallbackPolyolGroup, fallbackPolyolGroup)
                });
            }

            return MergeUsageEntries(items);
        }

        private static List<MaterialUsageEntry> MergeUsageEntries(List<MaterialUsageEntry> items)
        {
            Dictionary<string, MaterialUsageEntry> merged = new Dictionary<string, MaterialUsageEntry>(StringComparer.OrdinalIgnoreCase);
            List<string> order = new List<string>();
            int index;
            for (index = 0; index < items.Count; index++)
            {
                MaterialUsageEntry entry = items[index];
                if (entry == null || entry.quantityKg <= 0m)
                {
                    continue;
                }

                string key = (entry.batchId ?? string.Empty) + "|" + (entry.polyolGroup ?? string.Empty);
                MaterialUsageEntry existing;
                if (!merged.TryGetValue(key, out existing))
                {
                    existing = new MaterialUsageEntry
                    {
                        batchId = entry.batchId ?? string.Empty,
                        quantityKg = 0m,
                        polyolGroup = entry.polyolGroup ?? string.Empty
                    };
                    merged[key] = existing;
                    order.Add(key);
                }

                existing.quantityKg += entry.quantityKg;
            }

            return order.Select(delegate(string key)
            {
                return merged[key];
            }).ToList();
        }

        private static string ResolveUsagePolyolGroup(AppData data, string batchId, string entryGroup, string fallbackPolyolGroup)
        {
            MaterialBatch batch = string.IsNullOrWhiteSpace(batchId) ? null : data.batches.FirstOrDefault(delegate(MaterialBatch item)
            {
                return item != null && string.Equals(item.id, batchId, StringComparison.OrdinalIgnoreCase);
            });

            if (batch != null && !string.IsNullOrWhiteSpace(batch.polyolGroup))
            {
                return NormalizePolyolGroupValue(batch.polyolGroup);
            }

            if (!string.IsNullOrWhiteSpace(entryGroup))
            {
                return NormalizePolyolGroupValue(entryGroup);
            }

            if (!string.IsNullOrWhiteSpace(fallbackPolyolGroup))
            {
                return NormalizePolyolGroupValue(fallbackPolyolGroup);
            }

            return "10";
        }

        private static string InferPolyolGroup(List<MaterialUsageEntry> usages, string fallbackPolyolGroup)
        {
            List<string> groups = usages
                .Where(delegate(MaterialUsageEntry entry)
                {
                    return entry != null && !string.IsNullOrWhiteSpace(entry.polyolGroup) && entry.quantityKg > 0m;
                })
                .Select(delegate(MaterialUsageEntry entry)
                {
                    return entry.polyolGroup;
                })
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (groups.Count == 1)
            {
                return groups[0];
            }

            if (!string.IsNullOrWhiteSpace(fallbackPolyolGroup) && fallbackPolyolGroup != "Смешанные")
            {
                return fallbackPolyolGroup;
            }

            return groups.Count > 0 ? groups[0] : "10";
        }

        private static void MigrateLegacyAgentCash(AppData data, string now)
        {
            string today = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            if (data.settings.cashIssuedToAlexander > 0m)
            {
                data.agentCashEntries.Add(new AgentCashEntry
                {
                    id = Guid.NewGuid().ToString(),
                    agentName = "Александр",
                    issueDate = today,
                    amount = data.settings.cashIssuedToAlexander,
                    comment = "Перенесено из накопительного учета",
                    createdAt = now,
                    updatedAt = now
                });
                data.settings.cashIssuedToAlexander = 0m;
            }

            if (data.settings.cashIssuedToIlya > 0m)
            {
                data.agentCashEntries.Add(new AgentCashEntry
                {
                    id = Guid.NewGuid().ToString(),
                    agentName = "Илья",
                    issueDate = today,
                    amount = data.settings.cashIssuedToIlya,
                    comment = "Перенесено из накопительного учета",
                    createdAt = now,
                    updatedAt = now
                });
                data.settings.cashIssuedToIlya = 0m;
            }
        }
    }

    internal static class Calculations
    {
        private static readonly CultureInfo RuCulture = CultureInfo.GetCultureInfo("ru-RU");

        private static string NormalizePolyolGroupValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            if (string.Equals(value, "filling", StringComparison.OrdinalIgnoreCase)
                || string.Equals(value, "заливка", StringComparison.OrdinalIgnoreCase))
            {
                return "Заливка";
            }

            if (string.Equals(value, "pm", StringComparison.OrdinalIgnoreCase)
                || string.Equals(value, "пм", StringComparison.OrdinalIgnoreCase))
            {
                return "ПМ";
            }

            return value;
        }

        public static Dictionary<string, BatchBalance> BuildBatchBalances(AppData data, string ignoredClientId)
        {
            Dictionary<string, decimal> usedMap = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, decimal> incomingMap = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, decimal> adjustmentMap = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, BatchBalance> result = new Dictionary<string, BatchBalance>(StringComparer.OrdinalIgnoreCase);
            int index;

            for (index = 0; index < data.clients.Count; index++)
            {
                ClientRecord client = data.clients[index];
                if (client == null)
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(ignoredClientId) && string.Equals(client.id, ignoredClientId, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                foreach (MaterialUsageEntry usage in GetIsocyanateUsages(client))
                {
                    AddUsage(usedMap, usage.batchId, usage.quantityKg);
                }

                foreach (MaterialUsageEntry usage in GetIsocyanatePmUsages(client))
                {
                    AddUsage(usedMap, usage.batchId, usage.quantityKg);
                }

                foreach (MaterialUsageEntry usage in GetPolyolUsages(data, client))
                {
                    AddUsage(usedMap, usage.batchId, usage.quantityKg);
                }

                AddUsage(usedMap, client.fillingBatchId, client.fillingKg);
            }

            foreach (PolyolTransferEntry transfer in data.polyolTransfers.Where(delegate(PolyolTransferEntry item)
            {
                return item != null;
            }))
            {
                AddUsage(usedMap, transfer.sourceBatchId, transfer.quantityKg);
                if (transfer.targetExistingBatch)
                {
                    AddUsage(incomingMap, transfer.targetBatchId, transfer.quantityKg);
                }
            }

            foreach (StockAdjustmentEntry entry in data.stockAdjustments.Where(delegate(StockAdjustmentEntry item)
            {
                return item != null;
            }))
            {
                AddAmount(adjustmentMap, entry.batchId, entry.deltaKg);
            }

            for (index = 0; index < data.batches.Count; index++)
            {
                MaterialBatch batch = data.batches[index];
                if (batch == null || string.IsNullOrWhiteSpace(batch.id))
                {
                    continue;
                }

                decimal usedKg = usedMap.ContainsKey(batch.id) ? usedMap[batch.id] : 0m;
                decimal incomingKg = incomingMap.ContainsKey(batch.id) ? incomingMap[batch.id] : 0m;
                decimal adjustmentKg = adjustmentMap.ContainsKey(batch.id) ? adjustmentMap[batch.id] : 0m;
                decimal totalKg = batch.quantityKg + incomingKg + adjustmentKg;
                result[batch.id] = new BatchBalance
                {
                    totalKg = totalKg,
                    usedKg = usedKg,
                    incomingKg = incomingKg,
                    adjustmentKg = adjustmentKg,
                    remainingKg = totalKg - usedKg
                };
            }

            return result;
        }

        public static ClientCostSummary CalculateClientCost(AppData data, ClientRecord client)
        {
            ClientCostSummary summary = new ClientCostSummary();
            List<MaterialUsageEntry> isocyanateUsages = GetIsocyanateUsages(client);
            List<MaterialUsageEntry> isocyanatePmUsages = GetIsocyanatePmUsages(client);
            List<MaterialUsageEntry> polyolUsages = GetPolyolUsages(data, client);
            MaterialBatch fillBatch = FindBatch(data, client.fillingBatchId);
            decimal fillingFallbackPrice = data.settings.polyolPrices.ContainsKey("Заливка")
                ? data.settings.polyolPrices["Заливка"]
                : data.settings.fillingPrice;

            summary.isocyanateBatchName = BuildUsageSummary(data, isocyanateUsages, "isocyanate", client.polyolGroup);
            summary.isocyanatePmBatchName = BuildUsageSummary(data, isocyanatePmUsages, "isocyanate_pm", client.polyolGroup);
            summary.polyolBatchName = BuildUsageSummary(data, polyolUsages, "polyol", client.polyolGroup);
            summary.fillingBatchName = fillBatch != null ? DataLabels.BatchDisplay(fillBatch) : string.Empty;

            summary.effectivePolyolGroup = GetEffectivePolyolGroup(data, client);
            summary.isocyanateCost = isocyanateUsages.Sum(delegate(MaterialUsageEntry usage)
            {
                MaterialBatch batch = FindBatch(data, usage.batchId);
                return usage.quantityKg * GetMaterialPrice(data.settings.isocyanatePrice, batch);
            });
            summary.isocyanatePmCost = isocyanatePmUsages.Sum(delegate(MaterialUsageEntry usage)
            {
                MaterialBatch batch = FindBatch(data, usage.batchId);
                return usage.quantityKg * GetMaterialPrice(data.settings.isocyanatePmPrice, batch);
            });
            summary.polyolCost = polyolUsages.Sum(delegate(MaterialUsageEntry usage)
            {
                MaterialBatch batch = FindBatch(data, usage.batchId);
                string polyolGroup = GetUsagePolyolGroup(data, client, usage);
                decimal fallback = data.settings.polyolPrices.ContainsKey(polyolGroup)
                    ? data.settings.polyolPrices[polyolGroup]
                    : 0m;
                return usage.quantityKg * GetMaterialPrice(fallback, batch);
            });
            summary.fillingCost = client.fillingKg * GetMaterialPrice(fillingFallbackPrice, fillBatch);
            summary.totalMaterialCost = summary.isocyanateCost + summary.isocyanatePmCost + summary.polyolCost + summary.fillingCost;
            summary.cashBalance = client.receivedFromClient
                - summary.totalMaterialCost
                - client.gsmExpense
                - client.suppliesExpense
                - client.hotelExpense
                - client.perDiemExpense
                - client.agentCommission
                - client.fzpWorker1
                - client.fzpWorker2;
            return summary;
        }

        public static string GetEffectivePolyolGroup(AppData data, ClientRecord client)
        {
            List<string> groups = GetPolyolUsages(data, client)
                .Where(delegate(MaterialUsageEntry entry)
                {
                    return entry != null && entry.quantityKg > 0m;
                })
                .Select(delegate(MaterialUsageEntry entry)
                {
                    return GetUsagePolyolGroup(data, client, entry);
                })
                .Where(delegate(string group)
                {
                    return !string.IsNullOrWhiteSpace(group);
                })
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (groups.Count > 1)
            {
                return "Смешанные";
            }

            if (groups.Count == 1)
            {
                return groups[0];
            }

            if (string.IsNullOrWhiteSpace(client.polyolGroup))
            {
                return "10";
            }

            return client.polyolGroup;
        }

        public static List<StockRow> BuildStockRows(AppData data)
        {
            Dictionary<string, BatchBalance> balances = BuildBatchBalances(data, null);
            Dictionary<string, StockRow> rows = new Dictionary<string, StockRow>(StringComparer.OrdinalIgnoreCase);
            int index;

            for (index = 0; index < data.batches.Count; index++)
            {
                MaterialBatch batch = data.batches[index];
                if (batch == null)
                {
                    continue;
                }

                string group = batch.materialType == "polyol" ? batch.polyolGroup : string.Empty;
                string key = batch.materialType + "|" + group;
                StockRow row;
                BatchBalance balance = balances.ContainsKey(batch.id) ? balances[batch.id] : new BatchBalance();

                if (!rows.TryGetValue(key, out row))
                {
                    row = new StockRow();
                    row.materialType = batch.materialType;
                    row.polyolGroup = group;
                    rows[key] = row;
                }

                row.totalKg += balance.totalKg;
                row.usedKg += balance.usedKg;
                row.adjustmentKg += balance.adjustmentKg;
                row.remainingKg += balance.remainingKg;
                row.totalValue += balance.remainingKg * batch.costPerKg;
            }

            return rows.Values
                .OrderBy(delegate(StockRow item)
                {
                    return MaterialSortKey(item.materialType);
                })
                .ThenBy(delegate(StockRow item)
                {
                    return GetPolyolGroupSortKey(item.polyolGroup);
                })
                .ToList();
        }

        public static decimal GetTotalReceivedFromClients(AppData data)
        {
            return data.clients
                .Where(delegate(ClientRecord client) { return client != null; })
                .Sum(delegate(ClientRecord client) { return client.receivedFromClient; });
        }

        public static decimal GetTotalClientCashExpenses(AppData data)
        {
            return data.clients
                .Where(delegate(ClientRecord client) { return client != null; })
                .Sum(delegate(ClientRecord client)
                {
                    return client.gsmExpense
                        + client.suppliesExpense
                        + client.hotelExpense
                        + client.perDiemExpense
                        + client.agentCommission
                        + client.fzpWorker1
                        + client.fzpWorker2;
                });
        }

        public static decimal GetTotalBatchCashExpense(AppData data)
        {
            return data.batches
                .Where(delegate(MaterialBatch batch) { return batch != null; })
                .Sum(delegate(MaterialBatch batch) { return batch.cashExpense; });
        }

        public static decimal GetCashJournalTotal(AppData data)
        {
            if (data == null || data.agentCashEntries == null)
            {
                return 0m;
            }

            return data.agentCashEntries
                .Where(delegate(AgentCashEntry entry) { return entry != null; })
                .Sum(delegate(AgentCashEntry entry) { return entry.amount; });
        }

        public static decimal GetAgentCashIssued(AppData data, string agentName)
        {
            if (data == null || data.agentCashEntries == null)
            {
                return 0m;
            }

            return data.agentCashEntries
                .Where(delegate(AgentCashEntry entry)
                {
                    return entry != null && string.Equals(entry.agentName, agentName, StringComparison.OrdinalIgnoreCase);
                })
                .Sum(delegate(AgentCashEntry entry) { return entry.amount; });
        }

        public static decimal GetTotalAgentCashIssued(AppData data)
        {
            return GetAgentCashIssued(data, "Александр")
                + GetAgentCashIssued(data, "Илья");
        }

        public static decimal GetEquipmentRepairExpense(AppData data)
        {
            return GetAgentCashIssued(data, "Ремонт оборудования");
        }

        public static decimal GetAdvertisingExpense(AppData data)
        {
            return GetAgentCashIssued(data, "Реклама");
        }

        public static decimal CalculateRealCashBalance(AppData data)
        {
            return GetTotalReceivedFromClients(data)
                - GetTotalClientCashExpenses(data)
                - GetTotalBatchCashExpense(data)
                - GetCashJournalTotal(data);
        }

        public static MaterialBatch FindBatch(AppData data, string batchId)
        {
            if (string.IsNullOrWhiteSpace(batchId))
            {
                return null;
            }

            return data.batches.FirstOrDefault(delegate(MaterialBatch batch)
            {
                return batch != null && string.Equals(batch.id, batchId, StringComparison.OrdinalIgnoreCase);
            });
        }

        public static PolyolTransferEntry FindPolyolTransfer(AppData data, string transferId)
        {
            if (data == null || data.polyolTransfers == null || string.IsNullOrWhiteSpace(transferId))
            {
                return null;
            }

            return data.polyolTransfers.FirstOrDefault(delegate(PolyolTransferEntry transfer)
            {
                return transfer != null && string.Equals(transfer.id, transferId, StringComparison.OrdinalIgnoreCase);
            });
        }

        public static StockAdjustmentEntry FindStockAdjustment(AppData data, string adjustmentId)
        {
            if (data == null || data.stockAdjustments == null || string.IsNullOrWhiteSpace(adjustmentId))
            {
                return null;
            }

            return data.stockAdjustments.FirstOrDefault(delegate(StockAdjustmentEntry entry)
            {
                return entry != null && string.Equals(entry.id, adjustmentId, StringComparison.OrdinalIgnoreCase);
            });
        }

        public static bool IsBatchReferencedByPolyolTransfer(AppData data, string batchId)
        {
            if (data == null || data.polyolTransfers == null || string.IsNullOrWhiteSpace(batchId))
            {
                return false;
            }

            return data.polyolTransfers.Any(delegate(PolyolTransferEntry transfer)
            {
                return transfer != null
                    && (string.Equals(transfer.sourceBatchId, batchId, StringComparison.OrdinalIgnoreCase)
                        || string.Equals(transfer.targetBatchId, batchId, StringComparison.OrdinalIgnoreCase));
            });
        }

        public static bool IsBatchReferencedByStockAdjustment(AppData data, string batchId)
        {
            if (data == null || data.stockAdjustments == null || string.IsNullOrWhiteSpace(batchId))
            {
                return false;
            }

            return data.stockAdjustments.Any(delegate(StockAdjustmentEntry entry)
            {
                return entry != null && string.Equals(entry.batchId, batchId, StringComparison.OrdinalIgnoreCase);
            });
        }

        public static decimal GetBatchAvailableKg(AppData data, string batchId, string ignoredClientId)
        {
            MaterialBatch batch = FindBatch(data, batchId);
            if (batch == null)
            {
                return 0m;
            }

            Dictionary<string, BatchBalance> balances = BuildBatchBalances(data, ignoredClientId);
            return balances.ContainsKey(batch.id) ? balances[batch.id].remainingKg : batch.quantityKg;
        }

        public static List<MaterialUsageEntry> GetIsocyanateUsages(ClientRecord client)
        {
            return GetUsageEntries(client != null ? client.isocyanateUsages : null, client != null ? client.isocyanateBatchId : null, client != null ? client.isocyanateKg : 0m, string.Empty);
        }

        public static List<MaterialUsageEntry> GetIsocyanatePmUsages(ClientRecord client)
        {
            return GetUsageEntries(client != null ? client.isocyanatePmUsages : null, client != null ? client.isocyanatePmBatchId : null, client != null ? client.isocyanatePmKg : 0m, string.Empty);
        }

        public static List<MaterialUsageEntry> GetPolyolUsages(AppData data, ClientRecord client)
        {
            List<MaterialUsageEntry> usages = GetUsageEntries(client != null ? client.polyolUsages : null, client != null ? client.polyolBatchId : null, client != null ? client.polyolKg : 0m, client != null ? client.polyolGroup : "10");
            int index;
            for (index = 0; index < usages.Count; index++)
            {
                MaterialUsageEntry usage = usages[index];
                if (usage == null)
                {
                    continue;
                }

                usage.polyolGroup = GetUsagePolyolGroup(data, client, usage);
            }

            return usages;
        }

        public static bool UsesManualMaterialPricing(AppData data, ClientRecord client)
        {
            if (client == null)
            {
                return false;
            }

            bool hasManualIso = GetIsocyanateUsages(client).Any(delegate(MaterialUsageEntry entry)
            {
                return entry != null && entry.quantityKg > 0m && string.IsNullOrWhiteSpace(entry.batchId);
            });
            bool hasManualIsoPm = GetIsocyanatePmUsages(client).Any(delegate(MaterialUsageEntry entry)
            {
                return entry != null && entry.quantityKg > 0m && string.IsNullOrWhiteSpace(entry.batchId);
            });
            bool hasManualPolyol = GetPolyolUsages(data, client).Any(delegate(MaterialUsageEntry entry)
            {
                return entry != null && entry.quantityKg > 0m && string.IsNullOrWhiteSpace(entry.batchId);
            });
            return hasManualIso || hasManualIsoPm || hasManualPolyol || (client.fillingKg > 0m && string.IsNullOrWhiteSpace(client.fillingBatchId));
        }

        private static decimal GetMaterialPrice(decimal fallback, MaterialBatch batch)
        {
            if (batch == null)
            {
                return fallback;
            }

            return batch.costPerKg;
        }

        private static List<MaterialUsageEntry> GetUsageEntries(List<MaterialUsageEntry> source, string legacyBatchId, decimal legacyQuantityKg, string fallbackPolyolGroup)
        {
            List<MaterialUsageEntry> items = new List<MaterialUsageEntry>();
            if (source != null)
            {
                items.AddRange(source
                    .Where(delegate(MaterialUsageEntry entry)
                    {
                        return entry != null && entry.quantityKg > 0m;
                    })
                    .Select(delegate(MaterialUsageEntry entry)
                    {
                        return new MaterialUsageEntry
                        {
                            batchId = entry.batchId ?? string.Empty,
                            quantityKg = entry.quantityKg,
                            polyolGroup = NormalizePolyolGroupValue(string.IsNullOrWhiteSpace(entry.polyolGroup) ? fallbackPolyolGroup : entry.polyolGroup)
                        };
                    }));
            }

            if (items.Count == 0 && legacyQuantityKg > 0m)
            {
                items.Add(new MaterialUsageEntry
                {
                    batchId = legacyBatchId ?? string.Empty,
                    quantityKg = legacyQuantityKg,
                    polyolGroup = NormalizePolyolGroupValue(fallbackPolyolGroup)
                });
            }

            return items;
        }

        private static string GetUsagePolyolGroup(AppData data, ClientRecord client, MaterialUsageEntry usage)
        {
            MaterialBatch batch = usage != null ? FindBatch(data, usage.batchId) : null;
            if (batch != null && !string.IsNullOrWhiteSpace(batch.polyolGroup))
            {
                return NormalizePolyolGroupValue(batch.polyolGroup);
            }

            if (usage != null && !string.IsNullOrWhiteSpace(usage.polyolGroup))
            {
                return NormalizePolyolGroupValue(usage.polyolGroup);
            }

            if (client != null && !string.IsNullOrWhiteSpace(client.polyolGroup))
            {
                return NormalizePolyolGroupValue(client.polyolGroup);
            }

            return "10";
        }

        private static string BuildUsageSummary(AppData data, IEnumerable<MaterialUsageEntry> usages, string materialType, string fallbackPolyolGroup)
        {
            List<string> lines = new List<string>();
            foreach (MaterialUsageEntry usage in usages.Where(delegate(MaterialUsageEntry entry)
            {
                return entry != null && entry.quantityKg > 0m;
            }))
            {
                MaterialBatch batch = FindBatch(data, usage.batchId);
                string label;
                if (batch != null)
                {
                    label = DataLabels.BatchDisplay(batch);
                }
                else if (!string.IsNullOrWhiteSpace(usage.batchId))
                {
                    label = "Партия не найдена";
                }
                else if (string.Equals(materialType, "polyol", StringComparison.OrdinalIgnoreCase))
                {
                    label = "Партия полиола не выбрана";
                }
                else
                {
                    label = "Партия не выбрана";
                }

                lines.Add(label + " — " + usage.quantityKg.ToString("#,0.##", RuCulture) + " кг");
            }

            return string.Join("\n", lines.ToArray());
        }

        private static void AddUsage(Dictionary<string, decimal> usedMap, string batchId, decimal quantityKg)
        {
            if (string.IsNullOrWhiteSpace(batchId) || quantityKg <= 0m)
            {
                return;
            }

            if (!usedMap.ContainsKey(batchId))
            {
                usedMap[batchId] = 0m;
            }

            usedMap[batchId] += quantityKg;
        }

        private static void AddAmount(Dictionary<string, decimal> values, string batchId, decimal amount)
        {
            if (string.IsNullOrWhiteSpace(batchId) || amount == 0m)
            {
                return;
            }

            if (!values.ContainsKey(batchId))
            {
                values[batchId] = 0m;
            }

            values[batchId] += amount;
        }

        private static int MaterialSortKey(string materialType)
        {
            if (materialType == "isocyanate")
            {
                return 1;
            }

            if (materialType == "isocyanate_pm")
            {
                return 2;
            }

            if (materialType == "polyol")
            {
                return 3;
            }

            if (materialType == "filling")
            {
                return 4;
            }

            return 9;
        }

        private static int GetPolyolGroupSortKey(string group)
        {
            string normalized = NormalizePolyolGroupValue(group);
            if (normalized == "10")
            {
                return 10;
            }

            if (normalized == "20")
            {
                return 20;
            }

            if (normalized == "30")
            {
                return 30;
            }

            if (normalized == "40")
            {
                return 40;
            }

            if (normalized == "Заливка")
            {
                return 45;
            }

            if (normalized == "ПМ")
            {
                return 50;
            }

            return 99;
        }
    }

    internal static class DataLabels
    {
        public static string MaterialType(string materialType)
        {
            if (string.Equals(materialType, "isocyanate", StringComparison.OrdinalIgnoreCase))
            {
                return "Изоционат";
            }

            if (string.Equals(materialType, "isocyanate_pm", StringComparison.OrdinalIgnoreCase))
            {
                return "Изоционат ПМ";
            }

            if (string.Equals(materialType, "polyol", StringComparison.OrdinalIgnoreCase))
            {
                return "Полиол";
            }

            if (string.Equals(materialType, "filling", StringComparison.OrdinalIgnoreCase))
            {
                return "Заливка";
            }

            return materialType ?? string.Empty;
        }

        public static string BatchDisplay(MaterialBatch batch)
        {
            if (batch == null)
            {
                return string.Empty;
            }

            bool treatAsPolyolGroup = string.Equals(batch.materialType, "polyol", StringComparison.OrdinalIgnoreCase)
                || string.Equals(batch.materialType, "filling", StringComparison.OrdinalIgnoreCase);
            string groupValue = treatAsPolyolGroup
                ? (string.IsNullOrWhiteSpace(batch.polyolGroup)
                    ? (string.Equals(batch.materialType, "filling", StringComparison.OrdinalIgnoreCase) ? "Заливка" : string.Empty)
                    : batch.polyolGroup)
                : string.Empty;
            string groupPart = treatAsPolyolGroup && !string.IsNullOrWhiteSpace(groupValue)
                ? " / группа " + groupValue
                : string.Empty;
            string materialTitle = string.Equals(batch.materialType, "filling", StringComparison.OrdinalIgnoreCase)
                ? MaterialType("polyol")
                : MaterialType(batch.materialType);
            return materialTitle + ": " + batch.batchName + groupPart;
        }

        public static string UserRole(string role)
        {
            if (string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase))
            {
                return "Администратор";
            }

            if (string.Equals(role, "founder", StringComparison.OrdinalIgnoreCase))
            {
                return "Учредитель";
            }

            return "Монтажник";
        }

        public static string UserDisplayName(UserAccount account)
        {
            return UserDisplayName(account != null ? account.displayName : string.Empty, account != null ? account.username : string.Empty);
        }

        public static string UserDisplayName(string displayName, string username)
        {
            return string.IsNullOrWhiteSpace(displayName) ? (username ?? string.Empty) : displayName;
        }

        public static string StockAdjustmentType(string adjustmentType)
        {
            return string.Equals(adjustmentType, "inventory", StringComparison.OrdinalIgnoreCase)
                ? "Инвентаризация"
                : "Списание отходов";
        }
    }
}
