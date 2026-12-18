using Microsoft.AspNetCore.Mvc;
using StudentRegistrationSystem.Models;
using StudentRegistrationSystem.Services;

namespace StudentRegistrationSystem.Controllers
{
    public class StudentsController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(IStudentService studentService, ILogger<StudentsController> logger)
        {
            _studentService = studentService;
            _logger = logger;
        }

        // GET: /Students or /
        // Supports viewing, searching, and filtering
        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm, string? department, string? status)
        {
            var students = await _studentService.GetAllStudentsAsync(searchTerm, department, status);
            var departments = await _studentService.GetAllDepartmentsAsync();
            var stats = await _studentService.GetStatisticsAsync();

            var viewModel = new StudentIndexViewModel
            {
                Students = students,
                SearchTerm = searchTerm,
                SelectedDepartment = department,
                SelectedStatus = status,
                AvailableDepartments = departments,
                TotalRegistered = stats.Total,
                ActiveRegistered = stats.Active
            };

            return View(viewModel);
        }

        // GET: /Students/Details/{id}
        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["ErrorMessage"] = "Invalid student record identifier.";
                return RedirectToAction(nameof(Index));
            }

            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
            {
                TempData["ErrorMessage"] = "Student record not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(student);
        }

        // GET: /Students/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Departments = await _studentService.GetAllDepartmentsAsync();
            var student = new Student
            {
                DateOfBirth = DateTime.Today.AddYears(-18),
                EnrollmentDate = DateTime.Today,
                Status = "Active",
                Gender = "Male"
            };
            return View(student);
        }

        // POST: /Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            // Check if student ID is unique
            if (!string.IsNullOrWhiteSpace(student.StudentId))
            {
                if (await _studentService.IsStudentIdTakenAsync(student.StudentId))
                {
                    ModelState.AddModelError("StudentId", $"A student with ID '{student.StudentId}' already exists.");
                }
            }

            // Check if email is already registered
            if (!string.IsNullOrWhiteSpace(student.Email))
            {
                if (await _studentService.IsEmailTakenAsync(student.Email))
                {
                    ModelState.AddModelError("Email", $"A student with email '{student.Email}' is already registered.");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _studentService.CreateStudentAsync(student);
                    TempData["SuccessMessage"] = $"Student '{student.FullName}' ({student.StudentId}) registered successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error registering student.");
                    ModelState.AddModelError("", "An unexpected error occurred while saving the student. Please try again.");
                }
            }

            ViewBag.Departments = await _studentService.GetAllDepartmentsAsync();
            return View(student);
        }

        // GET: /Students/Edit/{id}
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["ErrorMessage"] = "Invalid student record identifier.";
                return RedirectToAction(nameof(Index));
            }

            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
            {
                TempData["ErrorMessage"] = "Student record not found.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Departments = await _studentService.GetAllDepartmentsAsync();
            return View(student);
        }

        // POST: /Students/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Student student)
        {
            if (id != student.Id)
            {
                TempData["ErrorMessage"] = "Mismatched student identifier.";
                return RedirectToAction(nameof(Index));
            }

            if (!string.IsNullOrWhiteSpace(student.StudentId))
            {
                if (await _studentService.IsStudentIdTakenAsync(student.StudentId, id))
                {
                    ModelState.AddModelError("StudentId", $"A student with ID '{student.StudentId}' already exists.");
                }
            }

            if (!string.IsNullOrWhiteSpace(student.Email))
            {
                if (await _studentService.IsEmailTakenAsync(student.Email, id))
                {
                    ModelState.AddModelError("Email", $"A student with email '{student.Email}' is already registered.");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var updated = await _studentService.UpdateStudentAsync(id, student);
                    if (updated)
                    {
                        TempData["SuccessMessage"] = $"Student '{student.FullName}' updated successfully!";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Student could not be updated or record was not found.";
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating student.");
                    ModelState.AddModelError("", "An error occurred while updating the student record.");
                }
            }

            ViewBag.Departments = await _studentService.GetAllDepartmentsAsync();
            return View(student);
        }

        // GET: /Students/Delete/{id}
        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["ErrorMessage"] = "Invalid student record identifier.";
                return RedirectToAction(nameof(Index));
            }

            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
            {
                TempData["ErrorMessage"] = "Student record not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(student);
        }

        // POST: /Students/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            var studentName = student?.FullName ?? id;

            var deleted = await _studentService.DeleteStudentAsync(id);
            if (deleted)
            {
                TempData["SuccessMessage"] = $"Student record for '{studentName}' was successfully deleted.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete student record.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Helper action for quick initial demo seeding if user wants sample students
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SeedSampleData()
        {
            var existing = await _studentService.GetAllStudentsAsync();
            if (existing.Count == 0)
            {
                var samples = new List<Student>
                {
                    new()
                    {
                        StudentId = "STU-1001",
                        FirstName = "Alexander",
                        LastName = "Wright",
                        Email = "alex.wright@university.edu",
                        PhoneNumber = "+1 555-0142",
                        DateOfBirth = new DateTime(2003, 5, 14),
                        Gender = "Male",
                        Department = "Computer Science",
                        EnrollmentDate = new DateTime(2022, 9, 1),
                        Address = "742 Evergreen Terrace, Springfield",
                        Status = "Active"
                    },
                    new()
                    {
                        StudentId = "STU-1002",
                        FirstName = "Sophia",
                        LastName = "Martinez",
                        Email = "sophia.m@university.edu",
                        PhoneNumber = "+1 555-0189",
                        DateOfBirth = new DateTime(2002, 11, 20),
                        Gender = "Female",
                        Department = "Software Engineering",
                        EnrollmentDate = new DateTime(2021, 9, 1),
                        Address = "1204 Pine Hill Rd, Riverdale",
                        Status = "Active"
                    },
                    new()
                    {
                        StudentId = "STU-1003",
                        FirstName = "David",
                        LastName = "Chen",
                        Email = "dchen@university.edu",
                        PhoneNumber = "+1 555-0233",
                        DateOfBirth = new DateTime(2004, 2, 8),
                        Gender = "Male",
                        Department = "Information Technology",
                        EnrollmentDate = new DateTime(2023, 1, 15),
                        Address = "88 Harbor Blvd, Bay City",
                        Status = "Active"
                    },
                    new()
                    {
                        StudentId = "STU-1004",
                        FirstName = "Emma",
                        LastName = "Watson",
                        Email = "emma.watson@university.edu",
                        PhoneNumber = "+1 555-0377",
                        DateOfBirth = new DateTime(2001, 8, 30),
                        Gender = "Female",
                        Department = "Business Administration",
                        EnrollmentDate = new DateTime(2020, 9, 1),
                        Address = "45 Elm Street, Oakville",
                        Status = "Graduated"
                    }
                };

                foreach (var s in samples)
                {
                    await _studentService.CreateStudentAsync(s);
                }

                TempData["SuccessMessage"] = "Sample students loaded successfully!";
            }
            else
            {
                TempData["InfoMessage"] = "Database already contains student records.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
