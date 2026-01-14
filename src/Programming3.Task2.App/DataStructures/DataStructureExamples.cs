using System;
using System.Collections.Generic;

namespace Programming3.Task2.App.DataStructures
{
    public static class DataStructureExamples
    {
        public static void ShowExamples()
        {
            showArrayExample();
            showListExample();
            showDictionaryExample();
        }

        private static void showArrayExample()
        {
            Console.WriteLine("Array example:");

            int[] scores = { 85, 90, 78 };

            for (int i = 0; i < scores.Length; i++)
            {
                Console.WriteLine("Score at position " + i + ": " + scores[i]);
            }

            Console.WriteLine();
        }

        private static void showListExample()
        {
            Console.WriteLine("List example:");

            List<string> students = new List<string>();
            students.Add("Alice");
            students.Add("Bob");
            students.Add("Carlos");

            foreach (string student in students)
            {
                Console.WriteLine("Student name: " + student);
            }

            Console.WriteLine();
        }

        private static void showDictionaryExample()
        {
            Console.WriteLine("Dictionary example:");

            Dictionary<int, string> employees = new Dictionary<int, string>();
            employees.Add(101, "Laura");
            employees.Add(102, "David");

            foreach (KeyValuePair<int, string> employee in employees)
            {
                Console.WriteLine("Employee ID: " + employee.Key + ", Name: " + employee.Value);
            }

            Console.WriteLine();
        }
    }
}