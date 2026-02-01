namespace Task1.Model
{
    public class Enrollment
    {
        public int Id { get; set; }
        public DateTime EnrollmentDate { get; set; } 
        public string Grade { get; set; } = string.Empty;
        public virtual Student? Student { get; set; }
        public int StudentId { get; set; }

        public virtual Course? Course { get; set; }
        public int CourseId { get; set; }
    }
}
