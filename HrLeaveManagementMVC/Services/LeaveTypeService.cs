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

        public LeaveTypeService(ILocalStorageService localStorage, IMapper mapper, Client client) : base(client, localStorage)
        {
            this._localStorage = localStorage;
            this._mapper = mapper;
            this._client = client;
        }

        public async Task<Response<int>> CreateLeaveType(CreateLeaveTypeVM leaveType)
        {
            try
            {
                var response = new Response<int>();
                CreateLeaveTypeDto createLeaveType = _mapper.Map<CreateLeaveTypeDto>(leaveType);
                AddBearerToken();
                var apiResponse = await _client.LeaveTypesPOSTAsync(createLeaveType);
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


        public async Task<LeaveTypeVM> GetLeaveTypeDetails(int id)
        {
            var leaveType = await _client.GetLeaveTypeByIdAsync(id);
            return _mapper.Map<LeaveTypeVM>(leaveType);
        }

        public Task<List<LeaveTypeVM>> GetLeaveTypes()
        {
            throw new NotImplementedException();
        }

        public Task<Response<int>> UpdateLeaveType(int id, LeaveTypeVM leaveType)
        {
            throw new NotImplementedException();
        }

        public Task<Response<int>> DeleteLeaveType(int id)
        {
            throw new NotImplementedException();
        }
    }
}
