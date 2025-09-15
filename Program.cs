using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_02
{
    public interface IWorkable
    {
        void Work(); 
    }
    public interface ISalaryCalculatable
    {
        void CalculateSalary(); 
    }
    public abstract class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        protected Person(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Персона: {FirstName} {LastName}");
        }
        public abstract void Introduce();
    }
    public class Employee : Person, IWorkable,  ISalaryCalculatable
    {
        public string Department { get; set; }
        public Employee(string firstName, string lastName, string department)
            : base(firstName, lastName) 
        {
            Department = department;
        }
        public override void Introduce()
        {
            Console.WriteLine($"Я служащий: {FirstName} {LastName}, отдел: {Department}");
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Служащий: {FirstName} {LastName}, Отдел: {Department}");
        }
        public void Work()
        {
            Console.WriteLine($"{FirstName} выполняет офисную работу");
        }

        public void CalculateSalary()
        {
            Console.WriteLine($"{FirstName}: Расчет зарплаты по окладу");
        }
    }
    public class Worker : Person, IWorkable, ISalaryCalculatable
    {
        public string Workshop { get; set; }

        public Worker(string firstName, string lastName, string workshop)
            : base(firstName, lastName)
        {
            Workshop = workshop;
        }
        public override void Introduce()
        {
            Console.WriteLine($"Я рабочий: {FirstName} {LastName}, цех: {Workshop}");
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Рабочий: {FirstName} {LastName}, Цех: {Workshop}");
        }
        public void Work()
        {
            Console.WriteLine($"{FirstName} работает на станке");
        }
        public void CalculateSalary()
        {
            Console.WriteLine($"{FirstName}: Расчет зарплаты по часовой ставке");
        }
    }
    public class Engineer : Person, IWorkable,  ISalaryCalculatable
    {
        public string Project { get; set; }
        public Engineer(string firstName, string lastName, string project)
            : base(firstName, lastName)
        {
            Project = project;
        }
        public override void Introduce()
        {
            Console.WriteLine($"Я инженер: {FirstName} {LastName}, проект: {Project}");
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Инженер: {FirstName} {LastName}, Проект: {Project}");
        }
        public void Work()
        {
            Console.WriteLine($"{FirstName} разрабатывает техническую документацию");
        }
        public void CalculateSalary()
        {
            Console.WriteLine($"{FirstName}: Расчет зарплаты по проектной ставке");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" ДЕМОНСТРАЦИЯ ПОЛИМОРФИЗМА ");
            Person[] people = new Person[]
            {
                new Employee("Иван","Петров","Бухгалтерия"),
                new Worker("Алексей","Сидоров","Механический цех"),
                new Engineer("Мария","Иванова","Разработка нового продукта")
            };
            Console.WriteLine("---Вызов переопределенных методов---");
            foreach (var person in people)
            {
                person.DisplayInfo(); 
                person.Introduce();
                Console.WriteLine();
            }

            Console.WriteLine("---Работа с интерфейсами---");

            IWorkable[] workers = new IWorkable[]
            {
                new Employee("Иван","Петров","Бухгалтерия"),
                new Worker("Алексей","Сидоров","Механический цех"),
                new Engineer("Мария","Иванова","Разработка нового продукта")
            };
            foreach (var worker in workers)
            {
                worker.Work();
            }
            Console.WriteLine("---Расчет зарплаты---");
            ISalaryCalculatable[] employees = new ISalaryCalculatable[]
            {
                new Employee("Иван","Петров","Бухгалтерия"),
                new Worker("Алексей","Сидоров","Механический цех"),
                new Engineer("Мария","Иванова","Разработка нового продукта")
            };
            foreach (var employee in employees)
            {
                employee.CalculateSalary(); 
            }
    
        }
    }
}