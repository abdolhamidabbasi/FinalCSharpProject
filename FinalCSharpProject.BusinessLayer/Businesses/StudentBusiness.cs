using FinalCSharpProject.BusinessLayer.Businesses.Abstract;
using FinalCSharpProject.BusinessLayer.Dtos;
using FinalCSharpProject.DataLayer.Enum;
using FinalCSharpProject.DataLayer.Models;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System;


namespace FinalCSharpProject.BusinessLayer.Businesses;

public partial class StudentBusiness : IStudentBusiness
{
    string connectionString = "Data Source=DESKTOP-3CMU10K;Database=FinalCSharpProjectDB;Integrated Security=True;Persist Security Info=False;Pooling=False;" +
        "MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name=\"SQL Server Management Studio\";Command Timeout=0";
    //obj , file , database

    // List<Student> students { get; set; }

    private static List<Student> students = new List<Student>();

    //Register
    public bool Register(RegisterDto dto) 
    {
        Student st = new Student(dto.firstName, dto.lastName, dto.mobileNumber, dto.nationalCode);
        students.Add(st);
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            try
            {
                connection.Open();


                // Create a SQL command to insert a new person record
                string query = $"INSERT INTO dbo.Student([Name],LastName,MobileNumber,NationalCode,BirthDate,LastDocument) " +
                                "VALUES(@Name, @LastName ,@MobileNumber, @NationalCode, @BirthDate, @LastDocument)";

                SqlCommand command = new SqlCommand(query, connection);

                // Add parameters to the SQL command
                command.Parameters.AddWithValue("@Name", st.FirstName);
                command.Parameters.AddWithValue("@LastName", st.LastName);
                command.Parameters.AddWithValue("@MobileNumber", st.MobileNumber);
                command.Parameters.AddWithValue("@NationalCode", st.NationalCode);
                command.Parameters.AddWithValue("@BirthDate", st.BirthDate);
                command.Parameters.AddWithValue("@LastDocument", st.LastDocument);

                // Execute the insert query
                int rowsAffected = command.ExecuteNonQuery();

                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");      
                return false;
            }
            finally
            {
                connection.Close();
            }
        }
    }


    public List<Student> GetStudents()
    {
        //Read From DB

        //Connection to Db
        List<Student> students = new List<Student>();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            try
            {
                connection.Open();

                // Create a SQL command to select data from the table
                string query = $"select * from dbo.Student where Deleted = 0";
                SqlCommand command = new SqlCommand(query, connection);

                // Create a data reader to fetch the data
                SqlDataReader reader = command.ExecuteReader();

                // Read data and map it to Person objects
                while (reader.Read())
                {
                    Student st = new Student
                    {
                        Id = (int)reader["Id"],
                        FirstName = reader["FirstName"].ToString(),
                        LastName = reader["LastName"].ToString(),
                        MobileNumber = reader["MobileNumber"].ToString(),
                        NationalCode = reader["NationalCode"].ToString(),
                        BirthDate = DateTime.Parse(reader["BirthDate"].ToString()),
                        LastDocument = (LastDocumentTypes)reader["LastDocument"],
                    };

                    students.Add(st);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }
            return students;
        }
       // return students;
    }

    public Student GetById(int id)
    {
        Student student = new Student();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            try
            {
                connection.Open();

                // Create a SQL command to select data from the table
                string query = $"SELECT * FROM dbo.Student WHERE Id = {id}";
                SqlCommand command = new SqlCommand(query, connection);
                // Create a data reader to fetch the data
                SqlDataReader reader = command.ExecuteReader();

                // Read data and map it to Person objects
                if (reader.Read())
                {
                    student.Id = int.Parse(reader["Id"].ToString());
                    student.FirstName = reader["FirstName"].ToString();
                    student.LastName = reader["LastName"].ToString();
                    student.MobileNumber = reader["MobileNumber"].ToString();
                    student.NationalCode = reader["NationalCode"].ToString();
                    student.BirthDate = DateTime.Parse(reader["BirthDate"].ToString());
                    student.LastDocument = (LastDocumentTypes)reader["LastDocument"];
                }
                 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                connection.Close();

            }
            return student;
        }
        //return student;
    }

    public bool UbdateStudent(int id,string firstName, String lastName)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            try
            {
                connection.Open();

                // Create a SQL command to select data from the table
                string query = $"Update dbo.Student set FirstName = @FirstName, LastName = @LastName WHERE Id = @Id";
                //string query = $"Update dbo.Student set FirstName = '{firstName}', LastName = '{lastName}' WHERE Id = {id}"; => is correct but dangerous
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@FirstName", firstName);
                command.Parameters.AddWithValue("@LastName", lastName);

                int rowsAffected = command.ExecuteNonQuery();

                return rowsAffected > 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
            finally
            {
                connection.Close();
            }
        }
        //return student;
    }

    public bool DeleteStudent(int id)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            try
            {
                connection.Open();

                // Create a SQL command to select data from the table
                string query = $"Delete from dbo.Student WHERE Id = @Id";
                //string query = $"Update dbo.Student set FirstName = '{firstName}', LastName = '{lastName}' WHERE Id = {id}"; => is correct but dangerous
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Id", id);


                int rowsAffected = command.ExecuteNonQuery();

                return rowsAffected > 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
            finally
            {
                connection.Close();
            }
        }

        //return student;
    }

    public bool hideStudent(int id)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            try
            {
                connection.Open();

                // Create a SQL command to select data from the table
                string query = $"Update dbo.Student set Deleted = 1 WHERE Id = @Id";
                //string query = $"Update dbo.Student set FirstName = '{firstName}', LastName = '{lastName}' WHERE Id = {id}"; => is correct but dangerous
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Id", id);


                int rowsAffected = command.ExecuteNonQuery();

                return rowsAffected > 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
            finally
            {
                connection.Close();
            }
        }

        //return student;
    }
    public bool RegisterByAdmin(RegisterStudentByAdminDto dto)
    {
        bool isSuccessfullRegister = false;
        Student st = new Student(dto.firstName, dto.lastName, dto.mobileNumber, dto.nationalCode, dto.birthDate);
        students.Add(st);
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            try
            {
                connection.Open();


                // Create a SQL command to insert a new person record
                string query = @"INSERT INTO dbo.Student
                    (FirstName, LastName, MobileNumber, NationalCode, BirthDate, LastDocument)
                    VALUES
                    (@FirstName, @LastName, @MobileNumber, @NationalCode, @BirthDate, @LastDocument)";
                SqlCommand command = new SqlCommand(query, connection);

                // Add parameters to the SQL command
                command.Parameters.AddWithValue("@FirstName", st.FirstName);
                command.Parameters.AddWithValue("@LastName", st.LastName);
                command.Parameters.AddWithValue("@MobileNumber", st.MobileNumber);
                command.Parameters.AddWithValue("@NationalCode", st.NationalCode);
                command.Parameters.AddWithValue("@BirthDate", st.BirthDate);
                command.Parameters.AddWithValue("@LastDocument", st.LastDocument);

                // Execute the insert query
                int rowsAffected = command.ExecuteNonQuery();

                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
            finally
            {
                connection.Close();
            }
        }
    }

    public List<Student> LoadStudentMockData()
    {
        string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "MockData", "students.json");
        string json = null;
        // To read the entire file at once

        if (File.Exists(filePath))
        {
            // Read all the content in one string
            // and display the string
            json = File.ReadAllText(filePath);
        }
        else
        {
            throw new Exception(message: "فایل مورد نظر یافت نشد.");
        }

        List<Student> students = JsonConvert.DeserializeObject<List<Student>>(json);
        return students;
    }

    private void NotifyManager()
    {
        //  
    }

}
//using FinalCSharpProject.BusinessLayer.Dtos;
//using FinalCSharpProject.DataLayer.Models;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace FinalCSharpProject.BusinessLayer.Businesses
//{
//    public class StudentBusiness
//    {
//        public bool Register(string firstName, string lastName, string mobileNumber, string nationalCode)
//        {
//            bool isSuccessfullRegistration = false;
//            List<Student> students = new List<Student>();
//            Student st = new Student(firstName, lastName, mobileNumber, nationalCode);
//            students.Add(st);
//            isSuccessfullRegistration = true;
//            if (isSuccessfullRegistration)
//            {
//                NotifyManager();
//            }

//            return isSuccessfullRegistration; //???
//        }

//        public bool RegisterByAdmin(RegisterStudentByAdminDto dto)
//        {
//            bool isSuccessfullRegistration = false;
//            List<Student> students = new List<Student>();
//            Student st = new Student(dto.firstName, dto.lastName, dto.mobileNumber, dto.nationalCode);
//            students.Add(st);
//            isSuccessfullRegistration = true;
//            if (isSuccessfullRegistration)
//            {
//                NotifyManager();
//            }
//            return isSuccessfullRegistration;
//        }

//        private void NotifyManager()
//        {

//        }
//    }
//}
