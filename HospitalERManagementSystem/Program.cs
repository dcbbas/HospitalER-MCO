using System;
using HospitalERManagementSystem.ADTs;
using HospitalERManagementSystem.Models;

namespace HospitalERManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== DAY 1: CUSTOM SET ADT TEST ===");

            CustomSet<string> patientAllergies = new CustomSet<string>();
            patientAllergies.Add("Penicillin");
            patientAllergies.Add("Peanuts");
            patientAllergies.Add("Penicillin"); // Duplicate test

            Console.WriteLine("\nPatient Allergies Set:");
            patientAllergies.Display();

            CustomSet<string> restrictedMeds = new CustomSet<string>();
            restrictedMeds.Add("Penicillin");
            restrictedMeds.Add("Aspirin");

            Console.WriteLine("\nRestricted Medications Set:");
            restrictedMeds.Display();

            Console.WriteLine("\n--- Set Operations ---");
            Console.WriteLine("Union (Allergies U Restricted):");
            patientAllergies.Union(restrictedMeds).Display();

            Console.WriteLine("\nIntersection (Common items):");
            patientAllergies.Intersection(restrictedMeds).Display();

            Console.WriteLine("\nDifference (Allergies - Restricted):");
            patientAllergies.Difference(restrictedMeds).Display();

            Console.WriteLine("\n=== DAY 2: CUSTOM QUEUE ADT TEST ===");

            CustomQueue<Patient> erQueue = new CustomQueue<Patient>();
            erQueue.Enqueue(new Patient("P001", "Ana Reyes", 28, "Fever", 3));
            erQueue.Enqueue(new Patient("P002", "Carlo Santos", 45, "Sprain", 4));

            Console.WriteLine("\nCurrent ER Queue:");
            erQueue.Display();

            Console.WriteLine("\nNext patient (Peek):");
            Console.WriteLine(erQueue.Peek());

            Console.WriteLine("\nDequeued patient:");
            Console.WriteLine(erQueue.Dequeue());

            Console.WriteLine($"\nRemaining in queue: {erQueue.Count} (IsEmpty: {erQueue.IsEmpty()})");
            erQueue.Display();
            Console.WriteLine("\n=== DAY 3: CUSTOM STACK ADT TEST ===");

            CustomStack<ProcedureAction> procedureHistory = new CustomStack<ProcedureAction>();
            procedureHistory.Push(new ProcedureAction("A001", "P001", "Triage Assessment", "Recorded vitals and fever"));
            procedureHistory.Push(new ProcedureAction("A002", "P001", "Administer Medication", "Gave paracetamol 500mg"));

            Console.WriteLine("\nCurrent Procedure Stack (Top first):");
            procedureHistory.Display();

            Console.WriteLine("\nLatest action (Peek):");
            Console.WriteLine(procedureHistory.Peek());

            Console.WriteLine("\nUndoing last action (Pop):");
            Console.WriteLine(procedureHistory.Pop());

            Console.WriteLine($"\nRemaining actions: {procedureHistory.Count} (IsEmpty: {procedureHistory.IsEmpty()})");
            procedureHistory.Display();
            Console.WriteLine("\n=== DAY 3: CUSTOM PRIORITY QUEUE ADT TEST ===");

            CustomPriorityQueue<Patient> triageQueue = new CustomPriorityQueue<Patient>();
            triageQueue.Enqueue(new Patient("P003", "Liza Cruz", 34, "Mild Cough", 4), 4);
            triageQueue.Enqueue(new Patient("P004", "Marco Diaz", 52, "Chest Pain", 1), 1);
            triageQueue.Enqueue(new Patient("P005", "Nina Lim", 19, "High Fever", 2), 2);

            Console.WriteLine("\nCurrent Triage Queue (Highest priority first):");
            triageQueue.Display();

            Console.WriteLine("\nMost critical next patient (Peek):");
            Console.WriteLine(triageQueue.Peek());

            Console.WriteLine("\nTreating most critical patient (Dequeue):");
            Console.WriteLine(triageQueue.Dequeue());

            Console.WriteLine($"\nRemaining in triage: {triageQueue.Count} (IsEmpty: {triageQueue.IsEmpty()})");
            triageQueue.Display();
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}