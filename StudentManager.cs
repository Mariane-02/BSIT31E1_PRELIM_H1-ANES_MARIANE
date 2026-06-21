namespace StudentManagementSystem
{
    class StudentManager
    {
        private List<Student> students;

        public StudentManager()
        {
            students = new List<Student>();
        }

        public void AddStudent()
        {
            Console.Write("Enter student name: ");
            string name = Console.ReadLine();

            Console.Write("Enter grade 1: ");
            double g1 = double.Parse(Console.ReadLine());

            Console.Write("Enter grade 2: ");
            double g2 = double.Parse(Console.ReadLine());

            Console.Write("Enter grade 3: ");
            double g3 = double.Parse(Console.ReadLine());

            students.Add(new Student(name, g1, g2, g3));

            Console.WriteLine("Student added successfully!");
        }

        public void ViewAllStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students found.");
                return;
            }

            foreach (Student student in students)
            {
                student.Display();
            }
        }

        public void ComputeClassAverage()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students found.");
                return;
            }

            double total = 0;
            foreach (Student student in students)
            {
                total += student.ComputeAverage();
            }

            double classAverage = total / students.Count;

            Console.WriteLine("===== CLASS AVERAGE =====");
            Console.WriteLine($"Overall Average Grade: {classAverage:F2}");
        }

        public void FindHighestGrade()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students found.");
                return;
            }

            Student topStudent  = students[0];
            double highestGrade = students[0].GetHighestGrade();

            foreach (Student student in students)
            {
                double studentHighest = student.GetHighestGrade();
                if (studentHighest > highestGrade)
                {
                    highestGrade = studentHighest;
                    topStudent   = student;
                }
            }

            Console.WriteLine("===== HIGHEST GRADE =====");
            Console.WriteLine($"Top Student: {topStudent.GetName()}");
            Console.WriteLine($"Highest Grade: {highestGrade}");
        }
    }
}
