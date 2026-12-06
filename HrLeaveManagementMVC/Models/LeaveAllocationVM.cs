using System.ComponentModel.DataAnnotations;

namespace HrLeaveManagementMVC.Models;

public class LeaveAllocationVM
{
    public int Id { get; set; }
}

public class CreateLeaveTypeVM
{
    [Required]
    public string Name { get; set; }

    [Required]
    [Display(Name = "Default Number Of Days")]
    public int DefaultDays { get; set; }
}