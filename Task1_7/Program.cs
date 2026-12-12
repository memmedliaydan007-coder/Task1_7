using Microsoft.Data.SqlClient;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
string connectionString = "Server=.;Database=UniversityDB;Trusted_Connection=True;TrustServerCertificate=True;";

using SqlConnection conn = new SqlConnection(connectionString);
conn.Open();

Console.WriteLine("--- 1. Cəmi tələbə sayı ---");
using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Students", conn))
{
    int totalStudents = (int)cmd.ExecuteScalar();
    Console.WriteLine($"Cəmi tələbə sayı: {totalStudents}\n");
}


Console.WriteLine("--- 2. Yaş statistikası ---");
string ageQuery = "SELECT AVG(Age * 1.0) AS AvgAge, MIN(Age) AS MinAge, MAX(Age) AS MaxAge FROM Students";
using (SqlCommand cmd = new SqlCommand(ageQuery, conn))
using (SqlDataReader reader = cmd.ExecuteReader())
{
    if (reader.Read())
    {
        Console.WriteLine($"Orta yaş: {reader["AvgAge"]:F2} | Ən kiçik yaş: {reader["MinAge"]} | Ən böyük yaş: {reader["MaxAge"]}\n");
    }
}

Console.WriteLine("--- 3. Fakültələr üzrə tələbə sayı ---");
string facultyGroupQuery = @"
    SELECT f.FacultyName, COUNT(s.StudentId) AS StudentCount
    FROM Students s
    INNER JOIN Faculties f ON s.FacultyId = f.FacultyId
    GROUP BY f.FacultyName";

using (SqlCommand cmd = new SqlCommand(facultyGroupQuery, conn))
using (SqlDataReader reader = cmd.ExecuteReader())
{
    while (reader.Read())
    {
        Console.WriteLine($"{reader["FacultyName"]}: {reader["StudentCount"]} tələbə");
    }
    Console.WriteLine();
}

Console.WriteLine("--- 4. Orta qiyməti 70-dən yuxarı olan tələbələr ---");
string highAvgQuery = @"
    SELECT s.FirstName, s.LastName, AVG(g.Score * 1.0) AS AverageScore
    FROM Students s
    INNER JOIN Grades g ON s.StudentId = g.StudentId
    GROUP BY s.StudentId, s.FirstName, s.LastName
    HAVING AVG(g.Score * 1.0) > 70";

using (SqlCommand cmd = new SqlCommand(highAvgQuery, conn))
using (SqlDataReader reader = cmd.ExecuteReader())
{
    while (reader.Read())
    {
        Console.WriteLine($"{reader["FirstName"]} {reader["LastName"]} - Orta bal: {reader["AverageScore"]:F2}");
    }
}
