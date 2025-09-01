using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RandomCourseFBook.Models
{
    public class StudentRecordsVM
    {
        private Random rndGen = new Random();
        public List<Student> Students { get; set; }
        public List<Image> Images { get; set; }

        public string GetImageOf(int StudentId)
        {
            var results = Images.Where(img => img.StudentID == StudentId).ToList();
            if (results.Count == 0)
                return ""; // Or return a placeholder base64 image

            return results[rndGen.Next(results.Count)].ImageRaw;
        }

    }
}