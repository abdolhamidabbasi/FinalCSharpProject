using System;
using System.Collections.Generic;
using System.Text;

namespace FinalCSharpProject.DataLayer.Models
{
    public class Master : User
    {
        public Master(string firstName, string lastName, string mobileNumber, string nationalCode, string card) :
            base(firstName, lastName, mobileNumber, nationalCode)
        {
            Card = card;
        }

        public string Card { get; set; }
    }
}
