namespace Lab3
{
    public class Student
    {
        public int StudentID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
        public static int TotalStudent { get; set; } = 0;

        public Student()
        {
            StudentID = 0;
            FirstName = "John";
            LastName = "Doe";
            DateOfBirth = null;
            TotalStudent++;
        }   
        public Student(int studentId, string firstName, string lastName, DateTime? dateOfBirth = null)
        {
            StudentID = studentId;
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            TotalStudent++;
        }

    }
}