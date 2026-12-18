using StudentRegistrationSystem.Models;

namespace StudentRegistrationSystem.Services
{
    public interface IStudentService
    {
        Task<List<Student>> GetAllStudentsAsync(string? searchTerm = null, string? department = null, string? status = null);
        Task<Student?> GetStudentByIdAsync(string id);
        Task<Student?> GetStudentByStudentIdAsync(string studentId);
        Task CreateStudentAsync(Student student);
        Task<bool> UpdateStudentAsync(string id, Student student);
        Task<bool> DeleteStudentAsync(string id);
        Task<bool> IsStudentIdTakenAsync(string studentId, string? currentMongoId = null);
        Task<bool> IsEmailTakenAsync(string email, string? currentMongoId = null);
        Task<(int Total, int Active)> GetStatisticsAsync();
        Task<List<string>> GetAllDepartmentsAsync();
    }
}
