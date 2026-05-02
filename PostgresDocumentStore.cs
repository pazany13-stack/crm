using System;
using Npgsql;
using NpgsqlTypes;

namespace WarehouseCrm
{
    internal static class PostgresDocumentStore
    {
        public static string LoadJson(string connectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                EnsureSchema(connection);

                using (NpgsqlCommand command = new NpgsqlCommand("select payload::text from warehouse_crm_state where id = 1;", connection))
                {
                    object result = command.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                    {
                        return string.Empty;
                    }

                    return Convert.ToString(result) ?? string.Empty;
                }
            }
        }

        public static void SaveJson(string connectionString, string json)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                EnsureSchema(connection);

                const string sql = @"
insert into warehouse_crm_state (id, payload, updated_at)
values (1, @payload, now())
on conflict (id) do update
set payload = excluded.payload,
    updated_at = now();";

                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.Add("payload", NpgsqlDbType.Jsonb).Value = json ?? "{}";
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void EnsureSchema(NpgsqlConnection connection)
        {
            const string sql = @"
create table if not exists warehouse_crm_state
(
    id integer primary key,
    payload jsonb not null,
    updated_at timestamp with time zone not null default now()
);";

            using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }
}
