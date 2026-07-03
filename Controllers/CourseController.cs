using CloudLearningApplication.Models;
using CloudLearningApplication.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CloudLearningApplication.Controllers
{
    public class CourseController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly ILogger<CourseController> _logger;

        public CourseController(ICourseService courseService, ILogger<CourseController> logger)
        {
            _courseService = courseService;
            _logger = logger;
        }

        // GET: Course
        public async Task<IActionResult> Index(string searchTerm, string category)
        {
            try
            {
                var courses = string.IsNullOrEmpty(searchTerm)
                    ? await _courseService.GetAllCoursesAsync()
                    : await _courseService.SearchCoursesAsync(searchTerm);

                if (!string.IsNullOrEmpty(category))
                {
                    courses = await _courseService.GetCoursesByCategoryAsync(category);
                }

                ViewBag.SearchTerm = searchTerm;
                ViewBag.SelectedCategory = category;
                ViewBag.Categories = await GetCategoriesAsync();

                return View(courses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving courses");
                return RedirectToAction("Error", "Home");
            }
        }

        // GET: Course/Details/5
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var course = await _courseService.GetCourseByIdAsync(id);
                if (course == null)
                {
                    return NotFound();
                }

                // Simulate current user (in real app, get from authentication)
                var userId = "user-1";
                var enrollments = await _courseService.GetUserEnrollmentsAsync(userId);
                var isEnrolled = enrollments.Any(e => e.CourseId == id);

                ViewBag.IsEnrolled = isEnrolled;
                return View(course);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving course with ID {id}");
                return RedirectToAction("Error", "Home");
            }
        }

        // GET: Course/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Course/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Description,Instructor,Category,DurationHours,Price,StartDate,Level")] Course course)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _courseService.CreateCourseAsync(course);
                    TempData["Success"] = "Course created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                return View(course);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating course");
                ModelState.AddModelError("", "An error occurred while creating the course.");
                return View(course);
            }
        }

        // GET: Course/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var course = await _courseService.GetCourseByIdAsync(id);
                if (course == null)
                {
                    return NotFound();
                }
                return View(course);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving course with ID {id} for editing");
                return RedirectToAction("Error", "Home");
            }
        }

        // POST: Course/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Instructor,Category,DurationHours,Price,StartDate,Level,IsPublished")] Course course)
        {
            try
            {
                if (id != course.Id)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    await _courseService.UpdateCourseAsync(course);
                    TempData["Success"] = "Course updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                return View(course);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating course with ID {id}");
                ModelState.AddModelError("", "An error occurred while updating the course.");
                return View(course);
            }
        }

        // GET: Course/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var course = await _courseService.GetCourseByIdAsync(id);
                if (course == null)
                {
                    return NotFound();
                }
                return View(course);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving course with ID {id} for deletion");
                return RedirectToAction("Error", "Home");
            }
        }

        // POST: Course/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _courseService.DeleteCourseAsync(id);
                TempData["Success"] = "Course deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting course with ID {id}");
                TempData["Error"] = "An error occurred while deleting the course.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Course/Enroll/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enroll(int courseId)
        {
            try
            {
                // In real app, get userId from authentication
                var userId = "user-1";
                var result = await _courseService.EnrollUserAsync(courseId, userId);

                if (result)
                {
                    TempData["Success"] = "You have been enrolled in the course!";
                }
                else
                {
                    TempData["Error"] = "Unable to enroll in the course.";
                }
                return RedirectToAction(nameof(Details), new { id = courseId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error enrolling in course {courseId}");
                TempData["Error"] = "An error occurred while enrolling.";
                return RedirectToAction(nameof(Details), new { id = courseId });
            }
        }

        private async Task<List<string>> GetCategoriesAsync()
        {
            var courses = await _courseService.GetAllCoursesAsync();
            return courses.Select(c => c.Category).Distinct().ToList();
        }
    }
}