namespace Task1.Model
{
    public class Student
    {
        public Student()
        {
            enrollments = new HashSet<Enrollment>();
        }
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;

        public ICollection<Enrollment> enrollments { get; set; }
    }
}
