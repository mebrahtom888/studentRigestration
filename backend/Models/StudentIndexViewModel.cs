namespace StudentRegistrationSystem.Models
{
    public class StudentIndexViewModel
    {
        public List<Student> Students { get; set; } = new();
        public string? SearchTerm { get; set; }
        public string? SelectedDepartment { get; set; }
        public string? SelectedStatus { get; set; }
        public List<string> AvailableDepartments { get; set; } = new();

        public int TotalStudents => Students.Count;
        public int ActiveStudentsCount => Students.Count(s => s.Status == "Active");
    }
}
