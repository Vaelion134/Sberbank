using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace Sberbank
{
    public class Employee
    {
        public string FullName { get; set; }
        public DateTime HireDate { get; set; }
        public decimal Salary { get; set; }
        public decimal HourRate { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }
    public class Branch
    {
        public string City { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Director { get; set; }
        public string DirectorPhone { get; set; }
    }
    public class Accrual
    {
        public DateTime Date { get; set; }
        public string FullName { get; set; }
        public decimal Hours { get; set; }
        public decimal Rate { get; set; }
        public decimal Sum => Hours * Rate;
    }
    public class CreditRequest
    {
        public string Type { get; set; }
        public string FullName { get; set; }
        public string Passport { get; set; }
        public string Job { get; set; }
        public int Months { get; set; }
        public decimal Amount { get; set; }
        public string Car { get; set; }
        public string Insurance { get; set; }
    }
    public static class Data
    {
        public static List<Employee> Employees = new List<Employee>
        {
            new Employee { FullName="Иванова Анна Петровна", HireDate=new DateTime(2019,3,11), Salary=72000, HourRate=430, Phone="+7 900 111-22-33", Email="ivanova@example.com" },
            new Employee { FullName="Смирнов Олег Игоревич", HireDate=new DateTime(2021,9,1), Salary=65000, HourRate=390, Phone="+7 900 222-33-44", Email="smirnov@example.com" },
            new Employee { FullName="Кузнецова Мария Сергеевна", HireDate=new DateTime(2023,1,16), Salary=58000, HourRate=350, Phone="+7 900 333-44-55", Email="kuznetsova@example.com" }
        };
        public static List<Branch> Branches = new List<Branch>
        {
            new Branch { City="Великий Новгород", Address="ул. Примерная, 1", Phone="+7 900 000-00-01", Director="Петров П. П.", DirectorPhone="+7 900 000-00-11" },
            new Branch { City="Санкт-Петербург", Address="Невский пр., 10", Phone="+7 900 000-00-02", Director="Сидорова Е. В.", DirectorPhone="+7 900 000-00-22" },
            new Branch { City="Москва", Address="ул. Учебная, 5", Phone="+7 900 000-00-03", Director="Орлов Д. А.", DirectorPhone="+7 900 000-00-33" }
        };
        public static ObservableCollection<Accrual> Accruals = new ObservableCollection<Accrual>();
        public static ObservableCollection<CreditRequest> Requests = new ObservableCollection<CreditRequest>();
    }
}
