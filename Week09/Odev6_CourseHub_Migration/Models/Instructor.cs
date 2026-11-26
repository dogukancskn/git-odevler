using System;
using System.ComponentModel.DataAnnotations;

namespace Odev5_CourseHub_Ef.Models;

public class Instructor
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    //bir eğitmenin birden fazla kursu olma durumu için
    public IEnumerable<Course> Courses { get; set; } = new List<Course>();
}
