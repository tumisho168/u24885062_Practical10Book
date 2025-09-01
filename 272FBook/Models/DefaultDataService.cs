using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data.SqlClient;
using System.Collections;
using System.Web.Configuration;


namespace RandomCourseFBook.Models
{
    public class DefaultDataService
    {
        private String ConnectionString;
        public static List<MarkRange> markRanges = null;

        public DefaultDataService() {

            

            ConnectionString = ConfigurationManager.ConnectionStrings["MyDbConnection"].ConnectionString;

            markRanges = new List<MarkRange>();
            markRanges.Add(new MarkRange { Symbol = "F", MinOfRange = 0, MaxOfRange = 59 });
            markRanges.Add(new MarkRange { Symbol = "D", MinOfRange = 60, MaxOfRange = 64 });
            markRanges.Add(new MarkRange { Symbol = "D+", MinOfRange = 65, MaxOfRange = 69 });
            markRanges.Add(new MarkRange { Symbol = "C", MinOfRange = 70, MaxOfRange = 74 });
            markRanges.Add(new MarkRange { Symbol = "C+", MinOfRange = 75, MaxOfRange = 79 });
            markRanges.Add(new MarkRange { Symbol = "B", MinOfRange = 80, MaxOfRange = 84 });
            markRanges.Add(new MarkRange { Symbol = "B+", MinOfRange = 85, MaxOfRange = 89 });
            markRanges.Add(new MarkRange { Symbol = "A", MinOfRange = 90, MaxOfRange = 94 });
            markRanges.Add(new MarkRange { Symbol = "A+", MinOfRange = 95, MaxOfRange = 100 });
        }


        public List<Student> GetStudentsBySymbol(string symbol)
        {
            if (string.IsNullOrWhiteSpace(symbol))
                return new List<Student>();

          
            symbol = symbol.Trim().ToUpper();

            var range = markRanges.FirstOrDefault(r => r.Symbol.ToUpper() == symbol);

            if (range == null)
            {
               
                return new List<Student>();
            }

            return getAllStudentsByMarkRange(range.MinOfRange, range.MaxOfRange);
        }


        public List<Student> getAllStudentsByMarkRange(int min, int max)
        {
            List<Student> students = new List<Student>();

            //TODO: get all students whose grade falls between min and max (inclusive)
            string connectionString = ConfigurationManager.ConnectionStrings["MyDbConnection"].ConnectionString;


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Students WHERE Grade BETWEEN @min AND @max";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@min", min);
                    cmd.Parameters.AddWithValue("@max", max);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Student student = new Student
                            {
                                ID = Convert.ToInt32(reader["ID"]),
                                FirstName = reader["FirstName"].ToString(),
                                LastName = reader["LastName"].ToString(),  
                                Grade = Convert.ToInt32(reader["Grade"])
                            };

                            students.Add(student);
                        }
                    }
                }
            }

            return students;
        }


        public List<Student> getAllStudentsBySexAndMarkRange(String sex, int min, int max)
        {
            List<Student> students = new List<Student>();
            //TODO: get all students whose grade falls between min and max (inclusive) and whose recorded sex matches the method's first argument

            string connectionString = ConfigurationManager.ConnectionStrings["MyDbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Students WHERE Grade BETWEEN @min AND @max AND Sex = @sex";


                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@min", min);
                    cmd.Parameters.AddWithValue("@max", max);
                    cmd.Parameters.AddWithValue("@sex", sex);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Student student = new Student
                            {
                                ID = Convert.ToInt32(reader["ID"]),
                                FirstName = reader["FirstName"].ToString(),
                                LastName = reader["LastName"].ToString(),  
                                Grade = Convert.ToInt32(reader["Grade"]),
                                 Sex = reader["Sex"].ToString()
                            };

                            students.Add(student);
                        }
                    }
                }
            }
            return students;
        }

       public List<Image> getAllImages()
        {//TODO: get all students images found at the Images table

            List<Image> images = new List<Image>();
    string connectionString = WebConfigurationManager.ConnectionStrings["MyDbConnection"].ConnectionString;

    using (SqlConnection conn = new SqlConnection(connectionString))
    {
        string query = "SELECT * FROM Images";

        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
                    conn.Open();

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Image img = new Image
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        StudentID = Convert.ToInt32(reader["StudentID"]),
                        ImageRaw = reader["b64Image"].ToString()
                    };

                    images.Add(img);
                }
            }
        }
    }

    return images;
    }

    }
}