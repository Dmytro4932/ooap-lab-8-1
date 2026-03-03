namespace EmployeeIteratorApp
{
    // Базовий клас працівника
    public abstract class Employee
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }

        public abstract string EmploymentType { get; }

        public string FullName => $"{FirstName} {LastName}";

        protected Employee(string firstName, string lastName, int age, decimal salary)
        {
            FirstName = firstName;
            LastName = lastName;
            Age = age;
            Salary = salary;
        }
    }

    // Працівник із самозайнятістю
    public class SelfEmployed : Employee
    {
        public SelfEmployed(string firstName, string lastName, int age, decimal salary)
            : base(firstName, lastName, age, salary) { }

        public override string EmploymentType => "Self-Employed";
    }

    // Працівник з постійним окладом
    public class SalariedEmployee : Employee
    {
        public SalariedEmployee(string firstName, string lastName, int age, decimal salary)
            : base(firstName, lastName, age, salary) { }

        public override string EmploymentType => "Salaried";
    }

    // Тимчасово безробітний
    public class Unemployed : Employee
    {
        public Unemployed(string firstName, string lastName, int age)
            : base(firstName, lastName, age, 0) { }

        public override string EmploymentType => "Unemployed";
    }
}