using System.Data;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using PlantPal.Models;

namespace PlantPal.Database
{
    public static class DatabaseQueries
    {
        private static string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=PlantPal;Integrated Security=true;TrustServerCertificate=true;";

        private static SqlConnection GetConnection() => new SqlConnection(connectionString);

        // ========== PASSWORD ==========
        public static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }

        // ========== AUTHENTICATION (READ) ==========
        public static UserInfo? AuthenticateUser(string username, string password)
        {
            string query = @"
                SELECT u.UserId, u.Username, u.Email, r.Name, u.IsActive
                FROM dbo.Users u
                INNER JOIN dbo.Roles r ON u.RoleId = r.RoleId
                WHERE u.Username = @Username AND u.PasswordHash = @PasswordHash";

            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(password));
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    return new UserInfo
                    {
                        UserId   = r.GetInt32(0),
                        Username = r.GetString(1),
                        Email    = r.IsDBNull(2) ? null : r.GetString(2),
                        Role     = r.GetString(3),
                        IsActive = r.GetBoolean(4)
                    };
                }
            }
        }

        // ========== UPDATE last login ==========
        public static void UpdateLastLogin(int userId)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(
                "UPDATE dbo.Users SET LastLogin = @Now WHERE UserId = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Now", DateTime.UtcNow);
                cmd.Parameters.AddWithValue("@Id", userId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ========== CHECK username exists (READ) ==========
        public static bool UsernameExists(string username)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(
                "SELECT COUNT(1) FROM dbo.Users WHERE Username = @U", conn))
            {
                cmd.Parameters.AddWithValue("@U", username);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        // ========== CREATE user ==========
        public static bool RegisterUser(string username, string email, string password)
        {
            if (UsernameExists(username)) return false;

            string query = @"
                INSERT INTO dbo.Users (Username, PasswordHash, Email, RoleId, IsActive)
                VALUES (@Username, @PasswordHash, @Email, 2, 1)";

            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(password));
                cmd.Parameters.AddWithValue("@Email", (object)email ?? DBNull.Value);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ========== CREATE plant ==========
        public static int AddPlant(Plant p)
        {
            string query = @"
                INSERT INTO dbo.Plants
                    (UserId, Name, Species, PlantType, Location, PurchaseDate, LastWatered, Notes)
                VALUES
                    (@UserId, @Name, @Species, @PlantType, @Location, @PurchaseDate, @LastWatered, @Notes);
                SELECT SCOPE_IDENTITY();";

            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserId", p.UserId);
                cmd.Parameters.AddWithValue("@Name", p.Name);
                cmd.Parameters.AddWithValue("@Species", (object)p.Species ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PlantType", p.GetType().Name);
                cmd.Parameters.AddWithValue("@Location", (object)p.Location ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PurchaseDate", p.PurchaseDate);
                cmd.Parameters.AddWithValue("@LastWatered", p.LastWatered);
                cmd.Parameters.AddWithValue("@Notes", (object)p.Notes ?? DBNull.Value);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // ========== READ plants ==========
        public static List<Plant> GetPlantsByUser(int userId)
        {
            var list = new List<Plant>();
            string query = @"
                SELECT PlantId, UserId, Name, Species, PlantType, Location,
                       PurchaseDate, LastWatered, Notes
                FROM dbo.Plants
                WHERE UserId = @UserId
                ORDER BY Name";

            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read()) list.Add(MapPlant(r));
                }
            }
            return list;
        }

        private static Plant MapPlant(SqlDataReader r)
        {
            Plant p = PlantFactory.Create(r.GetString(4));
            p.PlantId      = r.GetInt32(0);
            p.UserId       = r.GetInt32(1);
            p.Name         = r.GetString(2);
            p.Species      = r.IsDBNull(3) ? null : r.GetString(3);
            p.Location     = r.IsDBNull(5) ? null : r.GetString(5);
            p.PurchaseDate = r.GetDateTime(6);
            p.LastWatered  = r.GetDateTime(7);
            p.Notes        = r.IsDBNull(8) ? null : r.GetString(8);
            return p;
        }

        // ========== UPDATE plant ==========
        public static bool UpdatePlant(Plant p)
        {
            string query = @"
                UPDATE dbo.Plants
                SET Name = @Name, Species = @Species, PlantType = @PlantType,
                    Location = @Location, PurchaseDate = @PurchaseDate,
                    LastWatered = @LastWatered, Notes = @Notes
                WHERE PlantId = @PlantId AND UserId = @UserId";

            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Name", p.Name);
                cmd.Parameters.AddWithValue("@Species", (object)p.Species ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PlantType", p.GetType().Name);
                cmd.Parameters.AddWithValue("@Location", (object)p.Location ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PurchaseDate", p.PurchaseDate);
                cmd.Parameters.AddWithValue("@LastWatered", p.LastWatered);
                cmd.Parameters.AddWithValue("@Notes", (object)p.Notes ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PlantId", p.PlantId);
                cmd.Parameters.AddWithValue("@UserId", p.UserId);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ========== DELETE plant ==========
        public static bool DeletePlant(int plantId, int userId)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(
                "DELETE FROM dbo.Plants WHERE PlantId = @Id AND UserId = @UserId", conn))
            {
                cmd.Parameters.AddWithValue("@Id", plantId);
                cmd.Parameters.AddWithValue("@UserId", userId);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
