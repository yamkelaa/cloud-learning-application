using CloudLearningApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CloudLearningApplication.Services
{
    public class CourseService : ICourseService
    {
        private readonly List<Course> _courses = new();
        private readonly List<Enrollment> _enrollments = new();
        private int _nextCourseId = 1;
        private int _nextEnrollmentId = 1;

        public CourseService()
        {
            // Seed some sample data
            SeedCourses();
        }

        private void SeedCourses()
        {
            _courses.AddRange(new List<Course>
            {
                new Course
                {
                    Id = _nextCourseId++,
                    Title = "Azure DevOps Fundamentals",
                    Description = "Learn the basics of Azure DevOps including CI/CD pipelines, repositories, and project management.",
                    Instructor = "John Doe",
                    Category = "DevOps",
                    DurationHours = 40,
                    Price = 499.99m,
                    StartDate = DateTime.Now.AddDays(30),
                    Level = "Beginner",
                    IsPublished = true,
                    CreatedAt = DateTime.Now,
                    Lessons = new List<Lesson>
                    {
                        new Lesson { Id = 1, Title = "Introduction to DevOps", Content = "Understanding DevOps principles", OrderNumber = 1 },
                        new Lesson { Id = 2, Title = "Azure DevOps Setup", Content = "Setting up Azure DevOps", OrderNumber = 2 }
                    }
                },
                new Course
                {
                    Id = _nextCourseId++,
                    Title = "Advanced Azure Architecture",
                    Description = "Deep dive into Azure architecture patterns, microservices, and serverless computing.",
                    Instructor = "Jane Smith",
                    Category = "Architecture",
                    DurationHours = 60,
                    Price = 799.99m,
                    StartDate = DateTime.Now.AddDays(45),
                    Level = "Advanced",
                    IsPublished = true,
                    CreatedAt = DateTime.Now
                },
                new Course
                {
                    Id = _nextCourseId++,
                    Title = "Kubernetes in Azure",
                    Description = "Master Kubernetes deployment and management in Azure using AKS.",
                    Instructor = "Mike Johnson",
                    Category = "Containers",
                    DurationHours = 35,
                    Price = 599.99m,
                    StartDate = DateTime.Now.AddDays(15),
                    Level = "Intermediate",
                    IsPublished = true,
                    CreatedAt = DateTime.Now
                }
            });
        }

        public async Task<List<Course>> GetAllCoursesAsync()
        {
            return await Task.FromResult(_courses);
        }

        public async Task<Course> GetCourseByIdAsync(int id)
        {
            return await Task.FromResult(_courses.FirstOrDefault(c => c.Id == id));
        }

        public async Task<Course> CreateCourseAsync(Course course)
        {
            course.Id = _nextCourseId++;
            course.CreatedAt = DateTime.Now;
            course.IsPublished = false;
            _courses.Add(course);
            return await Task.FromResult(course);
        }

        public async Task<Course> UpdateCourseAsync(Course course)
        {
            var existing = _courses.FirstOrDefault(c => c.Id == course.Id);
            if (existing != null)
            {
                existing.Title = course.Title;
                existing.Description = course.Description;
                existing.Instructor = course.Instructor;
                existing.Category = course.Category;
                existing.DurationHours = course.DurationHours;
                existing.Price = course.Price;
                existing.StartDate = course.StartDate;
                existing.Level = course.Level;
                existing.UpdatedAt = DateTime.Now;
            }
            return await Task.FromResult(existing);
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            var course = _courses.FirstOrDefault(c => c.Id == id);
            if (course != null)
            {
                _courses.Remove(course);
                return await Task.FromResult(true);
            }
            return await Task.FromResult(false);
        }

        public async Task<List<Course>> SearchCoursesAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllCoursesAsync();

            return await Task.FromResult(_courses.Where(c =>
                c.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                c.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                c.Category.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                c.Instructor.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
            ).ToList());
        }

        public async Task<List<Course>> GetCoursesByCategoryAsync(string category)
        {
            return await Task.FromResult(_courses.Where(c =>
                c.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList());
        }

        public async Task<bool> EnrollUserAsync(int courseId, string userId)
        {
            var course = await GetCourseByIdAsync(courseId);
            if (course == null) return false;

            var enrollment = new Enrollment
            {
                Id = _nextEnrollmentId++,
                CourseId = courseId,
                UserId = userId,
                EnrollmentDate = DateTime.Now,
                Status = "Enrolled",
                ProgressPercentage = 0
            };

            _enrollments.Add(enrollment);
            return await Task.FromResult(true);
        }

        public async Task<bool> UpdateProgressAsync(int enrollmentId, int progress)
        {
            var enrollment = _enrollments.FirstOrDefault(e => e.Id == enrollmentId);
            if (enrollment == null) return false;

            enrollment.ProgressPercentage = Math.Min(100, Math.Max(0, progress));
            if (enrollment.ProgressPercentage == 100)
            {
                enrollment.Status = "Completed";
                enrollment.CompletionDate = DateTime.Now;
            }
            else
            {
                enrollment.Status = "InProgress";
            }

            return await Task.FromResult(true);
        }

        public async Task<List<Enrollment>> GetUserEnrollmentsAsync(string userId)
        {
            return await Task.FromResult(_enrollments.Where(e => e.UserId == userId).ToList());
        }
    }
}