using System.ComponentModel.DataAnnotations;

namespace CloudLearningApplication.Models
{
    public class Lesson
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public string VideoUrl { get; set; }

        public string ResourceUrl { get; set; }

        public int OrderNumber { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }
    }
}