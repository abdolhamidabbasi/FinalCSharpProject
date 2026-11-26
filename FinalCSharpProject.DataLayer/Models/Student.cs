using FinalCSharpProject.DataLayer.Enum;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace FinalCSharpProject.DataLayer.Models
{
    public class Student : User
    {
        public Student() : base("", "", "", "")
        {

        }

        //constructor
        public Student(string firstName, string lastName, string mobileNumber, string nationalCode) :
            base(firstName, lastName, mobileNumber, nationalCode)
        {

        }

        //this vs base
        public Student(string firstName, string lastName, string mobileNumber, string nationalCode, DateTime birthDate): this (firstName, lastName, mobileNumber, nationalCode)
        {
            if (birthDate == DateTime.MinValue)
                throw new Exception("لطفا تاریخ تولد را به صورت کامل و صحیح وارد نمایید.");

            BirthDate = birthDate;
        }

        //public string GetInfo()
        //{
        //    return $"دانشجویی با نام: {FirstName} و نام خانوادگی: {LastName} ثبت شده است.";
        //}


        //property

        public LastDocumentTypes LastDocument { get; set; }


        public void Register()
        {

        }
    }
}
