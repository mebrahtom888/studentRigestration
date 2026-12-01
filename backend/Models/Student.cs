using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace StudentRegistrationSystem.Models
{
    public class Student
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [Required(ErrorMessage = "Student ID / Roll Number is required.")]
        [Display(Name = "Student ID")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "Student ID must be between 2 and 20 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9\-_]+$", ErrorMessage = "Student ID can only contain letters, numbers, hyphens, and underscores.")]
        [BsonElement("studentId")]
        public string StudentId { get; set; } = string.Empty;

        [Required(ErrorMessage = "First name is required.")]
        [Display(Name = "First Name")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
        [BsonElement("firstName")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [Display(Name = "Last Name")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters.")]
        [BsonElement("lastName")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Email Address")]
        [BsonElement("email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [Display(Name = "Phone Number")]
        [BsonElement("phoneNumber")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        [BsonElement("dateOfBirth")]
        public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-18);

        [Required(ErrorMessage = "Gender selection is required.")]
        [Display(Name = "Gender")]
        [BsonElement("gender")]
        public string Gender { get; set; } = "Male";

        [Required(ErrorMessage = "Department is required.")]
        [Display(Name = "Department / Course")]
        [BsonElement("department")]
        public string Department { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Enrollment Date")]
        [BsonElement("enrollmentDate")]
        public DateTime EnrollmentDate { get; set; } = DateTime.Today;

        [Display(Name = "Residential Address")]
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters.")]
        [BsonElement("address")]
        public string? Address { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        [Display(Name = "Status")]
        [BsonElement("status")]
        public string Status { get; set; } = "Active";

        [BsonIgnore]
        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}
