using Microsoft.AspNetCore.Mvc;
using QAndAPortal.BLL.Interfaces.UserService;
using QAndAPortal.DAL.Enums.Status;
using Microsoft.AspNetCore.Authorization;


[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService userService;

    public UserController(IUserService userService)
    {
        this.userService = userService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public ActionResult<List<UserDto>> GetAllUser()
    {
        var users = userService.GetAllUserService();
        return Ok(users);
    }

    [HttpGet("{userId}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UserDto>> GetUserById(int userId)
    {
        var res = await userService.GetUserByIdService(userId);
        if (res == null) return NotFound();
        return Ok(res);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<UserDto>> AddUser(CreateUserDto createUserDto)
    {
        var res = await userService.AddUserService(createUserDto);
        return Ok(res);
    }

    [HttpPatch("{userId}")]
    [Authorize]
    public async Task<ActionResult<UserDto>> UpdateUser(int userId, UpdateUserDto updateUserDto)
    {
        var user = await userService.UpdateUserService(userId, updateUserDto);
        return Ok(user);
    }


    [HttpDelete("{userId}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UserDto>> DeleteUser(int userId)
    {
        var user = await userService.DeleteUserService(userId);
        return user ? Ok() : NotFound();
    }

    [HttpPatch("{userId}/admin-requested")]
    [Authorize(Roles = "User")]
    public Task<ActionResult<UserDto>> RequestAdminRights(int userId) =>
    Execute(userId, Status.Requested);

    [HttpPatch("{userId}/admin-approved")]
    [Authorize(Roles = "Admin")]
    public Task<ActionResult<UserDto>> ApproveAdminRights(int userId) =>
        Execute(userId, Status.Approved);

    [HttpPatch("{userId}/admin-revoked")]
    [Authorize(Roles = "Admin")]
    public Task<ActionResult<UserDto>> RevokeAdminRights(int userId) =>
        Execute(userId, Status.Revoked);

    [HttpPatch("{userId}/admin-rejected")]
    [Authorize(Roles = "Admin")]
    public Task<ActionResult<UserDto>> RejectAdminRights(int userId) =>
        Execute(userId, Status.Rejected);


    private async Task<ActionResult<UserDto>> Execute(int id, Status role)
    {
        var result = await userService.UpdateAdminStatusAsync(id, role);
        return result is null ? NotFound() : Ok(result);
    }


    [HttpPatch("{userId}/privilege-requested")]
    [Authorize(Roles = "User")]
    public Task<ActionResult<UserDto>> RequestPrivilegeRights(int userId) =>
    ExecutePrivilege(userId, Status.Requested);

    [HttpPatch("{userId}/privilege-approved")]
    [Authorize(Roles = "Admin")]
    public Task<ActionResult<UserDto>> ApprovePrivilegeRights(int userId) =>
        ExecutePrivilege(userId, Status.Approved);

    [HttpPatch("{userId}/privilege-revoked")]
    [Authorize(Roles = "Admin")]
    public Task<ActionResult<UserDto>> RevokePrivilegeRights(int userId) =>
        ExecutePrivilege(userId, Status.Revoked);

    [HttpPatch("{userId}/privilege-rejected")]
    [Authorize(Roles = "Admin")]
    public Task<ActionResult<UserDto>> RejectPrivilegeRights(int userId) =>
        ExecutePrivilege(userId, Status.Rejected);


    [HttpGet("pending-or-approved-admin-request")]
    [Authorize(Roles = "Admin")]
    public List<UserDto> PendingAdminRequests() =>
        userService.PendingApprovedAdminRequestsService();

    [HttpGet("pending-or-approved-privilege-request")]
    [Authorize(Roles = "Admin")]
    public List<UserDto> PendingApprovedPrivilegeRequests() =>
        userService.PendingApprovedPrivilegeRequestsService();


    private async Task<ActionResult<UserDto>> ExecutePrivilege(int id, Status status)
    {
        var result = await userService.UpdatePrivilegeStatusAsync(id, status);
        return result is null ? NotFound() : Ok(result);
    }



}