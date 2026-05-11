using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace Gym_Management_System.Database
{
    public class DatabaseManager
    {
        private static readonly string DbPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, 
            "GymManagement.db"
        );

        private static readonly string ConnectionString = $"Data Source={DbPath};Version=3;";

        public DatabaseManager()
        {
            InitializeDatabase();
        }

        public static void InitializeDatabase()
        {
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();

                    // Create tables if they don't exist
                    string createTablesQuery = @"
                        CREATE TABLE IF NOT EXISTS Members (
                            MemberId INTEGER PRIMARY KEY AUTOINCREMENT,
                            Email TEXT UNIQUE NOT NULL,
                            Password TEXT NOT NULL,
                            FirstName TEXT NOT NULL,
                            LastName TEXT,
                            PhoneNumber TEXT,
                            JoinDate DATETIME DEFAULT CURRENT_TIMESTAMP,
                            MembershipStatus TEXT DEFAULT 'Active',
                            MembershipPlan TEXT DEFAULT 'Basic',
                            CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                        );

                        CREATE TABLE IF NOT EXISTS AdminUsers (
                            AdminId INTEGER PRIMARY KEY AUTOINCREMENT,
                            Email TEXT UNIQUE NOT NULL,
                            Password TEXT NOT NULL,
                            FullName TEXT NOT NULL,
                            CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                        );

                        CREATE TABLE IF NOT EXISTS Classes (
                            ClassId INTEGER PRIMARY KEY AUTOINCREMENT,
                            ClassName TEXT NOT NULL,
                            InstructorName TEXT NOT NULL,
                            ScheduleDate DATETIME NOT NULL,
                            Duration INTEGER,
                            MaxCapacity INTEGER,
                            CurrentEnrollment INTEGER DEFAULT 0,
                            Description TEXT,
                            CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                        );

                        CREATE TABLE IF NOT EXISTS Memberships (
                            MembershipId INTEGER PRIMARY KEY AUTOINCREMENT,
                            MemberId INTEGER NOT NULL,
                            PlanName TEXT NOT NULL,
                            MonthlyFee REAL NOT NULL,
                            StartDate DATETIME NOT NULL,
                            EndDate DATETIME,
                            Status TEXT DEFAULT 'Active',
                            CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
                            FOREIGN KEY(MemberId) REFERENCES Members(MemberId)
                        );

                        CREATE TABLE IF NOT EXISTS Attendance (
                            AttendanceId INTEGER PRIMARY KEY AUTOINCREMENT,
                            MemberId INTEGER NOT NULL,
                            ClassId INTEGER NOT NULL,
                            AttendanceDate DATETIME DEFAULT CURRENT_TIMESTAMP,
                            FOREIGN KEY(MemberId) REFERENCES Members(MemberId),
                            FOREIGN KEY(ClassId) REFERENCES Classes(ClassId)
                        );

                        CREATE TABLE IF NOT EXISTS Payments (
                            PaymentId INTEGER PRIMARY KEY AUTOINCREMENT,
                            MemberId INTEGER NOT NULL,
                            MembershipId INTEGER,
                            Amount REAL NOT NULL,
                            PaymentMethod TEXT NOT NULL,
                            PaymentStatus TEXT DEFAULT 'Pending',
                            TransactionId TEXT UNIQUE,
                            PaymentDate DATETIME DEFAULT CURRENT_TIMESTAMP,
                            Description TEXT,
                            Notes TEXT,
                            CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
                            FOREIGN KEY(MemberId) REFERENCES Members(MemberId),
                            FOREIGN KEY(MembershipId) REFERENCES Memberships(MembershipId)
                        );

                        CREATE TABLE IF NOT EXISTS PaymentMethods (
                            PaymentMethodId INTEGER PRIMARY KEY AUTOINCREMENT,
                            MemberId INTEGER NOT NULL,
                            CardholderName TEXT NOT NULL,
                            CardNumber TEXT NOT NULL,
                            CardType TEXT NOT NULL,
                            ExpiryDate TEXT NOT NULL,
                            CVV TEXT NOT NULL,
                            IsDefault INTEGER DEFAULT 0,
                            CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
                            FOREIGN KEY(MemberId) REFERENCES Members(MemberId)
                        );
                    ";

                    using (SQLiteCommand command = new SQLiteCommand(createTablesQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Insert default admin user if not exists
                    InsertDefaultAdmin(connection);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void InsertDefaultAdmin(SQLiteConnection connection)
        {
            try
            {
                string checkQuery = "SELECT COUNT(*) FROM AdminUsers WHERE Email = 'admin123'";
                using (SQLiteCommand checkCmd = new SQLiteCommand(checkQuery, connection))
                {
                    int count = (int)(long)checkCmd.ExecuteScalar();
                    if (count == 0)
                    {
                        string insertQuery = @"
                            INSERT INTO AdminUsers (Email, Password, FullName) 
                            VALUES ('admin123', 'admin321', 'Admin User')
                        ";
                        using (SQLiteCommand insertCmd = new SQLiteCommand(insertQuery, connection))
                        {
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inserting default admin: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static DataTable ExecuteQuery(string query)
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, connection))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Query execution error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

        public static bool ExecuteNonQuery(string query)
        {
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Execution error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static object ExecuteScalar(string query)
        {
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        return command.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Scalar execution error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Member operations
        public static bool ValidateMember(string email, string password)
        {
            string query = $"SELECT COUNT(*) FROM Members WHERE Email = '{email}' AND Password = '{password}'";
            object result = ExecuteScalar(query);
            return result != null && (long)result > 0;
        }

        public static bool ValidateAdmin(string email, string password)
        {
            string query = $"SELECT COUNT(*) FROM AdminUsers WHERE Email = '{email}' AND Password = '{password}'";
            object result = ExecuteScalar(query);
            return result != null && (long)result > 0;
        }

        public static int GetMemberId(string email)
        {
            string query = $"SELECT MemberId FROM Members WHERE Email = '{email}' LIMIT 1";
            object result = ExecuteScalar(query);
            return result != null ? Convert.ToInt32(result) : -1;
        }

        public static DataRow GetMemberInfo(string email)
        {
            string query = $"SELECT * FROM Members WHERE Email = '{email}' LIMIT 1";
            DataTable dt = ExecuteQuery(query);
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static bool AddMember(string email, string password, string firstName, string lastName = "")
        {
            string query = $@"
                INSERT INTO Members (Email, Password, FirstName, LastName, MembershipPlan, MembershipStatus) 
                VALUES ('{email}', '{password}', '{firstName}', '{lastName}', 'Premium', 'Active')
            ";
            return ExecuteNonQuery(query);
        }

        public static DataTable GetUpcomingClasses(int limit = 10)
        {
            string query = $@"
                SELECT ClassId, ClassName, InstructorName, ScheduleDate, Duration 
                FROM Classes 
                WHERE ScheduleDate > datetime('now') 
                ORDER BY ScheduleDate ASC 
                LIMIT {limit}
            ";
            return ExecuteQuery(query);
        }

        public static DataTable GetMembershipInfo(int memberId)
        {
            string query = $@"
                SELECT PlanName, MonthlyFee, StartDate, EndDate, Status 
                FROM Memberships 
                WHERE MemberId = {memberId} AND Status = 'Active' 
                ORDER BY StartDate DESC 
                LIMIT 1
            ";
            return ExecuteQuery(query);
        }

        public static int GetClassesAttendedThisWeek(int memberId)
        {
            string query = $@"
                SELECT COUNT(*) FROM Attendance 
                WHERE MemberId = {memberId} 
                AND AttendanceDate >= datetime('now', '-7 days')
            ";
            object result = ExecuteScalar(query);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public static double GetTotalHoursThisMonth(int memberId)
        {
            string query = $@"
                SELECT COALESCE(SUM(c.Duration), 0) FROM Attendance a
                JOIN Classes c ON a.ClassId = c.ClassId
                WHERE a.MemberId = {memberId} 
                AND strftime('%Y-%m', a.AttendanceDate) = strftime('%Y-%m', 'now')
            ";
            object result = ExecuteScalar(query);
            return result != null ? Convert.ToDouble(result) / 60.0 : 0; // Convert minutes to hours
        }

        // Payment operations
        public static bool ProcessPayment(int memberId, int? membershipId, decimal amount, string paymentMethod, string description)
        {
            try
            {
                string transactionId = GenerateTransactionId();
                using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    string query = @"
                        INSERT INTO Payments (MemberId, MembershipId, Amount, PaymentMethod, PaymentStatus, TransactionId, Description) 
                        VALUES (@MemberId, @MembershipId, @Amount, @PaymentMethod, 'Completed', @TransactionId, @Description)
                    ";
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MemberId", memberId);
                        command.Parameters.AddWithValue("@MembershipId", membershipId.HasValue ? (object)membershipId.Value : DBNull.Value);
                        command.Parameters.AddWithValue("@Amount", amount);
                        command.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                        command.Parameters.AddWithValue("@TransactionId", transactionId);
                        command.Parameters.AddWithValue("@Description", description);
                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Payment processing error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static DataTable GetPaymentHistory(int memberId)
        {
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT PaymentId, Amount, PaymentMethod, PaymentStatus, TransactionId, PaymentDate, Description 
                        FROM Payments 
                        WHERE MemberId = @MemberId 
                        ORDER BY PaymentDate DESC
                    ";
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MemberId", memberId);
                        SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving payment history: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new DataTable();
            }
        }

        public static DataTable GetAllPayments()
        {
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT p.PaymentId, m.FirstName, m.LastName, p.Amount, p.PaymentMethod, p.PaymentStatus, p.PaymentDate, p.TransactionId
                        FROM Payments p
                        JOIN Members m ON p.MemberId = m.MemberId
                        ORDER BY p.PaymentDate DESC
                    ";
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving all payments: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new DataTable();
            }
        }

        public static bool AddPaymentMethod(int memberId, string cardholderName, string cardNumber, string cardType, string expiryDate, string cvv)
        {
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    string query = @"
                        INSERT INTO PaymentMethods (MemberId, CardholderName, CardNumber, CardType, ExpiryDate, CVV) 
                        VALUES (@MemberId, @CardholderName, @CardNumber, @CardType, @ExpiryDate, @CVV)
                    ";
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MemberId", memberId);
                        command.Parameters.AddWithValue("@CardholderName", cardholderName);
                        command.Parameters.AddWithValue("@CardNumber", cardNumber);
                        command.Parameters.AddWithValue("@CardType", cardType);
                        command.Parameters.AddWithValue("@ExpiryDate", expiryDate);
                        command.Parameters.AddWithValue("@CVV", cvv);
                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding payment method: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static DataTable GetPaymentMethods(int memberId)
        {
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT PaymentMethodId, CardholderName, CardType, ExpiryDate 
                        FROM PaymentMethods 
                        WHERE MemberId = @MemberId
                        ORDER BY CreatedAt DESC
                    ";
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MemberId", memberId);
                        SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving payment methods: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new DataTable();
            }
        }

        public static decimal GetTotalPaid(int memberId)
        {
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT COALESCE(SUM(Amount), 0) FROM Payments 
                        WHERE MemberId = @MemberId AND PaymentStatus = 'Completed'
                    ";
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MemberId", memberId);
                        object result = command.ExecuteScalar();
                        return result != null ? Convert.ToDecimal(result) : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error calculating total paid: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        public static int GetTotalMembersCount()
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Members";
                object result = ExecuteScalar(query);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting total members count: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        private static string GenerateTransactionId()
        {
            return "TRX" + DateTime.Now.Ticks.ToString().Substring(0, 12);
        }
    }
}
