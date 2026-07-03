using System;

namespace CloudLearningApplication.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        public string UserId { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }

        public DateTime EnrollmentDate { get; set; }
        public DateTime? CompletionDate { get; set; }

        public string Status { get; set; }

        public int ProgressPercentage { get; set; }

        public string CertificateUrl { get; set; }
    }
}