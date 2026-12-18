namespace StudentRegistrationSystem.Models
{
    public class StudentIndexViewModel
    {
        public List<Student> Students { get; set; } = new();
        public string? SearchTerm { get; set; }
        public string? SelectedDepartment { get; set; }
        public string? SelectedStatus { get; set; }
        public List<string> AvailableDepartments { get; set; } = new();

        // Unfiltered totals for the statistics cards (not affected by search/filters)
        public int TotalRegistered { get; set; }
        public int ActiveRegistered { get; set; }

        public bool HasAnyStudents => TotalRegistered > 0;
    }
}
