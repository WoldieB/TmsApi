using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagement.Services
{
    public class StudentService
    {
        private readonly List<Student> _students;

        public StudentService()
        {
            _students = new List<Student>();
        }

        // Create
        public void AddStudent(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            _students.Add(student);
        }

        // Read
        public Student GetStudentById(int id)
        {
            return _students.FirstOrDefault(s => s.Id == id);
        }

        public IEnumerable<Student> GetAllStudents()
        {
            return _students;
        }

        // Update
        public bool UpdateStudent(Student updatedStudent)
        {
            var existingStudent = GetStudentById(updatedStudent.Id);
            if (existingStudent == null)
                return false;

            existingStudent.Name = updatedStudent.Name;
            existingStudent.Age = updatedStudent.Age;
            existingStudent.Email = updatedStudent.Email;
            return true;
        }

        // Delete
        public bool DeleteStudent(int id)
        {
            var student = GetStudentById(id);
            if (student == null)
                return false;

            _students.Remove(student);
            return true;
        }
    }

    // Example Student model
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }
}
