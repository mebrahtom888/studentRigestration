using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using StudentRegistrationSystem.Models;

namespace StudentRegistrationSystem.Services
{
    public class StudentService : IStudentService
    {
        private readonly IMongoCollection<Student> _studentsCollection;
        private readonly ILogger<StudentService> _logger;

        public StudentService(IOptions<MongoDbSettings> settings, ILogger<StudentService> logger)
        {
            _logger = logger;
            try
            {
                var client = new MongoClient(settings.Value.ConnectionString);
                var database = client.GetDatabase(settings.Value.DatabaseName);
                _studentsCollection = database.GetCollection<Student>(settings.Value.CollectionName);

                // Ensure unique index on StudentId
                var indexKeys = Builders<Student>.IndexKeys.Ascending(s => s.StudentId);
                var indexOptions = new CreateIndexOptions { Unique = true };
                var indexModel = new CreateIndexModel<Student>(indexKeys, indexOptions);
                _studentsCollection.Indexes.CreateOne(indexModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize MongoDB connection or index.");
                throw;
            }
        }

        public async Task<List<Student>> GetAllStudentsAsync(string? searchTerm = null, string? department = null, string? status = null)
        {
            var filterBuilder = Builders<Student>.Filter;
            var filter = filterBuilder.Empty;

            // Search filter across StudentId, FirstName, LastName, Email, Department
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                // Escape user input so characters like (, [, +, . are treated
                // as literal text instead of regular expression syntax (prevents 500s).
                var cleanTerm = Regex.Escape(searchTerm.Trim());
                var regex = new BsonRegularExpression(cleanTerm, "i");

                var searchFilter = filterBuilder.Or(
                    filterBuilder.Regex(s => s.StudentId, regex),
                    filterBuilder.Regex(s => s.FirstName, regex),
                    filterBuilder.Regex(s => s.LastName, regex),
                    filterBuilder.Regex(s => s.Email, regex),
                    filterBuilder.Regex(s => s.Department, regex)
                );

                filter = filterBuilder.And(filter, searchFilter);
            }

            // Department filter
            if (!string.IsNullOrWhiteSpace(department) && department != "All")
            {
                filter = filterBuilder.And(filter, filterBuilder.Eq(s => s.Department, department));
            }

            // Status filter
            if (!string.IsNullOrWhiteSpace(status) && status != "All")
            {
                filter = filterBuilder.And(filter, filterBuilder.Eq(s => s.Status, status));
            }

            return await _studentsCollection
                .Find(filter)
                .SortByDescending(s => s.EnrollmentDate)
                .ThenBy(s => s.StudentId)
                .ToListAsync();
        }

        public async Task<Student?> GetStudentByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id) || !ObjectId.TryParse(id, out _))
            {
                return null;
            }

            return await _studentsCollection.Find(s => s.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Student?> GetStudentByStudentIdAsync(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId))
            {
                return null;
            }

            var filter = Builders<Student>.Filter.Regex(s => s.StudentId, new BsonRegularExpression($"^{Regex.Escape(studentId.Trim())}$", "i"));
            return await _studentsCollection.Find(filter).FirstOrDefaultAsync();
        }

        public async Task CreateStudentAsync(Student student)
        {
            student.StudentId = student.StudentId.Trim().ToUpperInvariant();
            student.FirstName = student.FirstName.Trim();
            student.LastName = student.LastName.Trim();
            student.Email = student.Email.Trim().ToLowerInvariant();
            student.PhoneNumber = student.PhoneNumber.Trim();
            student.Department = student.Department.Trim();

            await _studentsCollection.InsertOneAsync(student);
        }

        public async Task<bool> UpdateStudentAsync(string id, Student student)
        {
            if (string.IsNullOrEmpty(id) || !ObjectId.TryParse(id, out _))
            {
                return false;
            }

            student.Id = id;
            student.StudentId = student.StudentId.Trim().ToUpperInvariant();
            student.FirstName = student.FirstName.Trim();
            student.LastName = student.LastName.Trim();
            student.Email = student.Email.Trim().ToLowerInvariant();
            student.PhoneNumber = student.PhoneNumber.Trim();
            student.Department = student.Department.Trim();

            var result = await _studentsCollection.ReplaceOneAsync(s => s.Id == id, student);
            return result.IsAcknowledged && result.MatchedCount > 0;
        }

        public async Task<bool> DeleteStudentAsync(string id)
        {
            if (string.IsNullOrEmpty(id) || !ObjectId.TryParse(id, out _))
            {
                return false;
            }

            var result = await _studentsCollection.DeleteOneAsync(s => s.Id == id);
            return result.IsAcknowledged && result.DeletedCount > 0;
        }

        public async Task<bool> IsStudentIdTakenAsync(string studentId, string? currentMongoId = null)
        {
            if (string.IsNullOrWhiteSpace(studentId))
            {
                return false;
            }

            var filterBuilder = Builders<Student>.Filter;
            var filter = filterBuilder.Regex(s => s.StudentId, new BsonRegularExpression($"^{Regex.Escape(studentId.Trim())}$", "i"));

            if (!string.IsNullOrEmpty(currentMongoId))
            {
                filter = filterBuilder.And(filter, filterBuilder.Ne(s => s.Id, currentMongoId));
            }

            var count = await _studentsCollection.CountDocumentsAsync(filter);
            return count > 0;
        }

        public async Task<bool> IsEmailTakenAsync(string email, string? currentMongoId = null)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            var filterBuilder = Builders<Student>.Filter;
            var filter = filterBuilder.Regex(s => s.Email, new BsonRegularExpression($"^{Regex.Escape(email.Trim())}$", "i"));

            if (!string.IsNullOrEmpty(currentMongoId))
            {
                filter = filterBuilder.And(filter, filterBuilder.Ne(s => s.Id, currentMongoId));
            }

            var count = await _studentsCollection.CountDocumentsAsync(filter);
            return count > 0;
        }

        public async Task<(int Total, int Active)> GetStatisticsAsync()
        {
            var total = await _studentsCollection.CountDocumentsAsync(Builders<Student>.Filter.Empty);
            var active = await _studentsCollection.CountDocumentsAsync(Builders<Student>.Filter.Eq(s => s.Status, "Active"));
            return ((int)total, (int)active);
        }

        public async Task<List<string>> GetAllDepartmentsAsync()
        {
            var predefined = new List<string>
            {
                "Computer Science",
                "Information Technology",
                "Software Engineering",
                "Electrical Engineering",
                "Mechanical Engineering",
                "Civil Engineering",
                "Business Administration",
                "Economics",
                "Mathematics & Statistics",
                "Physics"
            };

            try
            {
                var existingDepartments = await _studentsCollection
                    .Distinct<string>("department", Builders<Student>.Filter.Empty)
                    .ToListAsync();

                var all = predefined.Union(existingDepartments.Where(d => !string.IsNullOrWhiteSpace(d)))
                                    .OrderBy(d => d)
                                    .ToList();

                return all;
            }
            catch
            {
                return predefined.OrderBy(d => d).ToList();
            }
        }
    }
}
