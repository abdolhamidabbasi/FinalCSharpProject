using System;
using System.Collections.Generic;
using System.Text;

namespace FinalCSharpProject.DataLayer.Models
{
    public abstract class User
    {
        public User(string firstName, string lastName, string mobileNumber, string nationalCode)
        {
            //if (string.IsNullOrEmpty(mobile) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(nationalCode))
            //{
            //    throw new Exception("لطفا اطلاعات را به صورت کامل وارد نمایید");
            //}
            FirstName = firstName;
            LastName = lastName;
            MobileNumber = mobileNumber;
            NationalCode = nationalCode;
        }

        //(access modifier)
        //public type    { get; set; }
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MobileNumber { get; set; }
        public string NationalCode { get; set; }
        public DateTime BirthDate { get; set; }
    }
}
