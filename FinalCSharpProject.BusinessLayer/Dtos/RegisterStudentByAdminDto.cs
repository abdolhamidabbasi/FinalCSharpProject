using System;
using System.Collections.Generic;
using System.Text;

namespace FinalCSharpProject.BusinessLayer.Dtos
{
    public sealed class RegisterStudentByAdminDto
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string mobileNumber { get; set; }
        public string nationalCode { get; set; }
        public DateTime birthDate { get; set; }
    }
}
