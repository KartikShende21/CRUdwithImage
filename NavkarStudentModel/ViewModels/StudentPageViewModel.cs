using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using NavkarStudentModel.Models;

namespace NavkarStudentModel.ViewModels
{
    public class StudentPageViewModel
    {
        public Student Student { get; set; }
        public List<Student> GetStudents { get; set; }
        public IFormFile UploadFile { get; set; }
    }

}
