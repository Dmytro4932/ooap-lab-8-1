using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeIteratorApp
{
    public class EmployeeCollection : IEnumerable<Employee>
    {
        private readonly List<Employee> _employees = new List<Employee>();

        public void Add(Employee employee)
        {
            _employees.Add(employee);
        }

        public IEnumerator<Employee> GetEnumerator()
        {
            return new EmployeeIterator(_employees);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // Ітератор
        private class EmployeeIterator : IEnumerator<Employee>
        {
            private readonly List<Employee> _list;
            private int _position = -1;

            public EmployeeIterator(List<Employee> employees)
            {
                // Сортування за замовчуванням: Salary DESC, Age ASC
                _list = employees.OrderByDescending(e => e.Salary)
                                 .ThenBy(e => e.Age)
                                 .ToList();
            }

            public Employee Current => _list[_position];

            object IEnumerator.Current => Current;

            public bool MoveNext()
            {
                _position++;
                return _position < _list.Count;
            }

            public void Reset()
            {
                _position = -1;
            }

            public void Dispose() { }
        }

        // Метод для сортування за двома ознаками
        public List<Employee> GetSorted(string primary, string secondary, bool ascending1, bool ascending2)
        {
            Func<Employee, object> key1 = e => primary switch
            {
                "Salary" => e.Salary,
                "Age" => e.Age,
                "FullName" => e.FullName,
                _ => e.Salary
            };

            Func<Employee, object> key2 = e => secondary switch
            {
                "Salary" => e.Salary,
                "Age" => e.Age,
                "FullName" => e.FullName,
                _ => e.Age
            };

            var sorted = ascending1
                ? _employees.OrderBy(key1)
                : _employees.OrderByDescending(key1);

            sorted = ascending2
                ? sorted.ThenBy(key2)
                : sorted.ThenByDescending(key2);

            return sorted.ToList();
        }
    }
}