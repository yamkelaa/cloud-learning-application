using CloudLearningApplication.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CloudLearningApplication.Services
{
    public interface ICourseService
    {
        Task<List<Course>> GetAllCoursesAsync();
        Task<Course> GetCourseByIdAsync(int id);
        Task<Course> CreateCourseAsync(Course course);
        Task<Course> UpdateCourseAsync(Course course);
        Task<bool> DeleteCourseAsync(int id);
        Task<List<Course>> SearchCoursesAsync(string searchTerm);
        Task<List<Course>> GetCoursesByCategoryAsync(string category);
        Task<bool> EnrollUserAsync(int courseId, string userId);
        Task<bool> UpdateProgressAsync(int enrollmentId, int progress);
        Task<List<Enrollment>> GetUserEnrollmentsAsync(string userId);
    }
}