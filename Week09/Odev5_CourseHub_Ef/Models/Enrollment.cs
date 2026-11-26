using System;

namespace Odev5_CourseHub_Ef.Models;

public class Enrollment
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public Student? Student { get; set; }

    public int CourseId { get; set; }

    public Course? Course { get; set; }

    public DateTime EnrolledAt { get; set; } = DateTime.Now;

    public int? Score { get; set; }
}
