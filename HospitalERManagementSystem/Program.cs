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
            Console.WriteLine("\n=== CUSTOM MAP ADT TEST ===");

            CustomMap<string, MedicalRecord> recordMap = new CustomMap<string, MedicalRecord>();
            MedicalRecord rec1 = new MedicalRecord("P001", "2026-11-29", "Fever and cough", "Initial ER intake");
            MedicalRecord rec2 = new MedicalRecord("P002", "2026-11-29", "Chest pain evaluation", "ECG ordered");

            recordMap.Put("P001", rec1);
            recordMap.Put("P002", rec2);

            Console.WriteLine("\nAll stored medical records:");
            recordMap.Display();

            Console.WriteLine("\nLookup P002:");
            if (recordMap.TryGet("P002", out MedicalRecord? foundRecord) && foundRecord != null)
            {
                Console.WriteLine(foundRecord);
            }

            Console.WriteLine("\nRemoving P001:");
            Console.WriteLine($"Removed: {recordMap.Remove("P001")}, Remaining count: {recordMap.Count}");
            recordMap.Display();

            Console.WriteLine("\n=== INTEGRATED ER WORKFLOW DEMO ===");

            CustomSet<string> activePatientIds = new CustomSet<string>();
            CustomQueue<Patient> arrivalQueue = new CustomQueue<Patient>();
            CustomPriorityQueue<Patient> criticalTriage = new CustomPriorityQueue<Patient>();
            CustomStack<ProcedureAction> erActions = new CustomStack<ProcedureAction>();
            CustomMap<string, MedicalRecord> patientRecords = new CustomMap<string, MedicalRecord>();

            Patient p1 = new Patient("P010", "Ana Reyes", 28, "Severe Asthma", 1);
            Patient p2 = new Patient("P011", "Leo Santos", 41, "Sprained Ankle", 3);

            if (activePatientIds.Add("P010"))
            {
                arrivalQueue.Enqueue(p1);
                criticalTriage.Enqueue(p1, 1);
                patientRecords.Put("P010", new MedicalRecord("P010", "2026-11-29", "Severe Asthma", "ER triage registered"));
            }

            if (activePatientIds.Add("P011"))
            {
                arrivalQueue.Enqueue(p2);
                criticalTriage.Enqueue(p2, 3);
                patientRecords.Put("P011", new MedicalRecord("P011", "2026-11-29", "Sprained Ankle", "ER triage registered"));
            }

            Console.WriteLine($"Registered unique IDs: {activePatientIds.Count}");
            Console.WriteLine("Next by arrival (Queue): " + arrivalQueue.Peek());
            Console.WriteLine("Next by severity (PriorityQueue): " + criticalTriage.Dequeue());

            erActions.Push(new ProcedureAction("ACT-10", "P010", "Nebulization", "Administered bronchodilator"));
            erActions.Push(new ProcedureAction("ACT-11", "P010", "Oxygen Check", "SpO2 at 97%"));
            Console.WriteLine("Latest action: " + erActions.Peek());
            Console.WriteLine("Undoing accidental log: " + erActions.Pop());

            if (patientRecords.TryGet("P010", out MedicalRecord? p1Record) && p1Record != null)
            {
                Console.WriteLine("Medical record lookup: " + p1Record);
            }
            Console.ReadKey();
        }
    }
}