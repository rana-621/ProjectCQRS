using AutoMapper;
using HrLeaveManagementMVC.Models;
using HrLeaveManagementMVC.Services.Base;

namespace HrLeaveManagementMVC
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateLeaveTypeDto, CreateLeaveTypeVM>().ReverseMap();
            CreateMap<LeaveTypeDto, LeaveTypeVM>().ReverseMap();

        }
    }
}
