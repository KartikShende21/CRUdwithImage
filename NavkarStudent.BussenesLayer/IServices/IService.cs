using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NavkarStudentModel.Models;

namespace NavkarStudent.BussenesLayer.IServices
{
    public interface IService
    {
        void Create(Student student);
        void Update(Student student);
        void Delete(int id);
        Student GetById(int id);
        List<Student> GetAll();
    }
}
