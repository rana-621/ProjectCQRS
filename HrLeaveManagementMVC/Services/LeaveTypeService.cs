using HrLeaveManagementMVC.Contracts;
using HrLeaveManagementMVC.Models;
using HrLeaveManagementMVC.Services.Base;

namespace HrLeaveManagementMVC.Services
{
    public class LeaveTypeService : ILeaveTypeService
    {
        public Task<Response<int>> CreateLeaveType(CreateLeaveTypeVM leaveType)
        {
            throw new NotImplementedException();
        }

        public Task DeleteLeaveType(LeaveTypeVM leaveType)
        {
            throw new NotImplementedException();
        }

        public Task<LeaveTypeVM> GetLeaveTypeDetails(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<LeaveTypeVM>> GetLeaveTypes()
        {
            throw new NotImplementedException();
        }

        public Task UpdateLeaveType(LeaveTypeVM leaveType)
        {
            throw new NotImplementedException();
        }
    }
}
