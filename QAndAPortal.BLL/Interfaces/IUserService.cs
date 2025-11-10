using QAndAPortal.DAL.Enums.Status;

namespace QAndAPortal.BLL.Interfaces.UserService;

public interface IUserService
{
    public List<UserDto> GetAllUserService();
    public Task<UserDto> GetUserByIdService(int userId);
    public Task<UserDto> AddUserService(CreateUserDto createUserDto);
    public Task<UserDto> UpdateUserService(int userId, UpdateUserDto updateUserDto);
    public Task<bool> DeleteUserService(int userId);
    public Task<UserDto?> UpdateAdminStatusAsync(int userId, Status newRole);
    public Task<UserDto?> UpdatePrivilegeStatusAsync(int userId, Status status);
    public List<UserDto> PendingApprovedAdminRequestsService();
    public List<UserDto> PendingApprovedPrivilegeRequestsService();
}