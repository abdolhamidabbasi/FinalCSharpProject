using FinalCSharpProject.DataLayer.Enum;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace FinalCSharpProject.DataLayer.Models
{
    public class StudentTerm
    {
        public int Id {  get; set; }
        public int StudentId { get; set; }
        public  Student Student { get; set; }
        public int TermId { get; set; }
        public Term Term { get; set; }
        public RegistrationStatus RegistrationStatus { get; set; }
        public DateTime RegisteredAt { get; set; }
        public DateTime PaidAmount { get; set; }


    }
}

