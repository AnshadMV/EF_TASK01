using System;

namespace YourNamespace.Models
{
    public class Employee
    {
        public int Id { get; set; }          // Primary Key

        public string Name { get; set; }     // Employee Name

        public decimal Salary { get; set; }  // Salary

        public DateTime JoiningDate { get; set; } // Date of joining
    }
}
