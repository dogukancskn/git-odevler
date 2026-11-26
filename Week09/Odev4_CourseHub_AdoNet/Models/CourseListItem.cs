using System;

namespace Odev4_CourseHub_AdoNet.Models;

public class CourseListItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Level { get; set; } = string.Empty;
    public int EnrolledCount { get; set; }
    public int Capacity { get; set; }
    
}
