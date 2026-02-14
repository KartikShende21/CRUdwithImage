using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using NavkarStudent.BussenesLayer.IServices;
using NavkarStudentModel.Models;

namespace NavkarStudent.DataAccesLayer.Services
{
    public class StudentService : IService
    {
        public void Create(Student student)
        {
            SqlConnection con = new SqlConnection("Server=.;Database=Navkar;Integrated security=True;TrustServerCertificate=True;");
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_CreateStudent", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", student.Name);
            cmd.Parameters.AddWithValue("@Email", student.Email);
            cmd.Parameters.AddWithValue("@Address", student.Address);
            cmd.Parameters.AddWithValue("@AnnualFees", student.AnnualFees);
            cmd.Parameters.AddWithValue("@FileData", (object?)student.FileData ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FileName", (object?)student.FileName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ContentType", (object?)student.ContentType ?? DBNull.Value);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void Delete(int id)
        {
            SqlConnection con = new SqlConnection("Server=.;Database=Navkar;Integrated security=True;TrustServerCertificate=True;");
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_DeleteStudent", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);

           
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public List<Student> GetAll()
        {
            List<Student> list= new List<Student>();
            SqlConnection con = new SqlConnection("Server=.;Database=Navkar;Integrated security=True;TrustServerCertificate=True;");
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_GetAllStudents", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new Student
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    Name = dr["Name"].ToString(),
                    Email = dr["Email"].ToString(),
                    Address = dr["Address"].ToString(),
                    AnnualFees = Convert.ToDecimal(dr["AnnualFees"]),
                    FileData = dr["FileData"] as byte[],
                    FileName = dr["FileName"].ToString(),
                    ContentType = dr["ContentType"].ToString()
                });

            }
            con.Close();
            return list;
        }



        public Student GetById(int id)
        {
            Student student = new Student();
            SqlConnection con = new SqlConnection("Server=.;Database=Navkar;Integrated security=True;TrustServerCertificate=True;");
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_GetStudentById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    student.Id = Convert.ToInt32(dr["Id"]);
                    student.Name = dr["Name"].ToString();
                    student.Email = dr["Email"].ToString();
                    student.Address = dr["Address"].ToString();
                    student.AnnualFees = Convert.ToDecimal(dr["AnnualFees"]);
                    student.FileData = dr["FileData"] as byte[];
                    student.FileName = dr["FileName"].ToString();
                    student.ContentType = dr["ContentType"].ToString();
                }

            con.Close();
            return student;
        }


        public void Update(Student student)
        {
            SqlConnection con = new SqlConnection("Server=.;Database=Navkar;Integrated security=True;TrustServerCertificate=True;");
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_UpdateStudent", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", student.Id);
            cmd.Parameters.AddWithValue("@Name", student.Name);
            cmd.Parameters.AddWithValue("@Email", student.Email);
            cmd.Parameters.AddWithValue("@Address", student.Address);
            cmd.Parameters.AddWithValue("@AnnualFees", student.AnnualFees);
            cmd.Parameters.AddWithValue("@FileData", (object?)student.FileData ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FileName", (object?)student.FileName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ContentType", (object?)student.ContentType ?? DBNull.Value);

            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}
