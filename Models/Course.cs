using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CloudLearningApplication.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Course title is required")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 200 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Instructor name is required")]
        public string Instructor { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public string Category { get; set; }

        [Range(0, 1000, ErrorMessage = "Duration must be between 0 and 1000 hours")]
        public int DurationHours { get; set; }

        [Range(0, 10000, ErrorMessage = "Price must be between 0 and 10000")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        public string Level { get; set; }

        public bool IsPublished { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public List<Lesson> Lessons { get; set; } = new List<Lesson>();
    }
}