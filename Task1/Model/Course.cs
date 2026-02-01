namespace Task1.Model
{
    public class Course
    {
        public Course()
        {
            enrollments = new HashSet<Enrollment>();
        }
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Credits { get; set; }
        public virtual Instructor? Instructor { get; set; }
        public int InstructorId { get; set; }

        public ICollection<Enrollment> enrollments { get; set; }
    }
}
