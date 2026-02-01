namespace Task1.Model
{
    public class Instructor
    {

        public Instructor()
        {
            courses = new HashSet<Course>();
        }
        public int InstructorId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;

        public ICollection<Course> courses { get; set; }

    }
}
