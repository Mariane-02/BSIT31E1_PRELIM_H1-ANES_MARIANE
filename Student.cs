namespace StudentManagementSystem
{
    class Student
    {
        private string name;
        private double grade1;
        private double grade2;
        private double grade3;

        public Student(string name, double grade1, double grade2, double grade3)
        {
            this.name   = name;
            this.grade1 = grade1;
            this.grade2 = grade2;
            this.grade3 = grade3;
        }

        public double ComputeAverage()
        {
            return (grade1 + grade2 + grade3) / 3.0;
        }

        public double GetHighestGrade()
        {
            double highest = grade1;
            if (grade2 > highest) highest = grade2;
            if (grade3 > highest) highest = grade3;
            return highest;
        }

        public string GetName()
        {
            return name;
        }

        public void Display()
        {
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Grades: {grade1}, {grade2}, {grade3}");
            Console.WriteLine($"Average: {ComputeAverage():F2}");
        }
    }
}
