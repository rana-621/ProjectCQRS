using AutoMapper;
using HrLeaveManagementMVC.Contracts;
using HrLeaveManagementMVC.Models;
using HrLeaveManagementMVC.Services.Base;

namespace HrLeaveManagementMVC.Services
{
    public class LeaveTypeService : BaseHttpService, ILeaveTypeService
    {

        private readonly ILocalStorageService _localStorage;
        private readonly IMapper _mapper;
        private readonly IClient _client;

        public LeaveTypeService(ILocalStorageService localStorage, IMapper mapper, IClient client) : base(client, localStorage)
        {
            _localStorage = localStorage;
            _mapper = mapper;
            _client = client;
        }

        public Task<Response<int>> CreateLeaveType(CreateLeaveTypeVM leaveType)
        {
            try
            {
                var response = new Response<int>();
                CreateLeaveTypeDto createLeaveType = _mapper.Map<CreateLeaveTypeDto>(leaveType);
                AddBearerToken();
                var apiResponse = _client.LeaveTypesPOSTAsync(createLeaveType);
                if (apiResponse.Success)
                {
                    response.Data = apiResponse.Id;
                    response.Success = true;

                }
                else
                {
                    foreach (var error in apiResponse.Errors)
                    {
                        response.ValidationErrors += error + Environment.NewLine;
                    }
                }
                return response;
            }
            catch (ApiException ex)
            {
                return ConvertApiExceptions<int>(ex);
            }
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
