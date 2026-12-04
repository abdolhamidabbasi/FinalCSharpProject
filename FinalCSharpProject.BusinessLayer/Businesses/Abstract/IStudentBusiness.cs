using FinalCSharpProject.BusinessLayer.Dtos;
using FinalCSharpProject.DataLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinalCSharpProject.BusinessLayer.Businesses.Abstract
{
    public interface IStudentBusiness
    {
        bool Register(RegisterDto dto);
        List<Student> GetStudents();
        Student GetById(int id);
        bool UbdateStudent(int id, string firstName, String lastName);
        bool DeleteStudent(int id);
        bool hideStudent(int id);
        bool RegisterByAdmin(RegisterStudentByAdminDto dto);
        List<Student> LoadStudentMockData();
    }
}
