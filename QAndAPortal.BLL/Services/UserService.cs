using AutoMapper;
using QAndAPortal.DAL.Enums.Status;
using QAndAPortal.DAL.Enums.UserRole;
using QAndAPortal.BLL.Interfaces.UserService;
using QAndAPortal.DAL.Entities.User;
using QAndAPortal.DAL;


public class UserService : IUserService
{
    private readonly IMapper mapper;
    private readonly AppDbContext dbContext;
    public UserService(IMapper mapper, AppDbContext dbContext)
    {
        this.mapper = mapper;
        this.dbContext = dbContext;
    }

    public List<UserDto> GetAllUserService()
    {
        var user = dbContext.User;
        var res = mapper.Map<List<UserDto>>(user);
        return res;
    }

    public async Task<UserDto> GetUserByIdService(int userId)
    {
        var user = await dbContext.User.FindAsync(userId);
        if (user == null) return null;

        var res = mapper.Map<UserDto>(user);
        return res;
    }

    public async Task<UserDto> AddUserService(CreateUserDto createUserDto)
    {
        // if (createUserDto.Role == UserRole.Admin) createUserDto.Privilege = Status.Approved;
        var user = mapper.Map<User>(createUserDto);
        dbContext.Add(user);
        await dbContext.SaveChangesAsync();
        var res = mapper.Map<UserDto>(user);
        return res;
    }

    public async Task<bool> DeleteUserService(int userId)
    {
        var user = await dbContext.User.FindAsync(userId);
        if (user == null)
            return false;

        dbContext.User.Remove(user);
        await dbContext.SaveChangesAsync();
        return true;
    }


    public async Task<UserDto> UpdateUserService(int userId, UpdateUserDto updateUserDto)
    {
        var user = await dbContext.User.FindAsync(userId);
        if (user == null) return null;
        mapper.Map(updateUserDto, user);
        await dbContext.SaveChangesAsync();
        var res = mapper.Map<UserDto>(user);
        return res;
    }

    public async Task<UserDto?> UpdateAdminStatusAsync(int userId, Status newRole)
    {
        var user = await dbContext.User.FindAsync(userId);
        if (user == null) return null;

        user.AdminStatus = newRole;
        if (user.AdminStatus == Status.Approved)
        {
            user.Role = UserRole.Admin;
        }
        else user.Role = UserRole.User;
        await dbContext.SaveChangesAsync();
        return mapper.Map<UserDto>(user);
    }
    public async Task<UserDto?> UpdatePrivilegeStatusAsync(int userId, Status status)
    {
        var user = await dbContext.User.FindAsync(userId);
        if (user == null) return null;

        user.Privilege = status;

        await dbContext.SaveChangesAsync();
        return mapper.Map<UserDto>(user);
    }
    public List<UserDto> PendingApprovedAdminRequestsService()
    {
        var user = dbContext.User.Where(u => u.AdminStatus == Status.Approved || u.AdminStatus == Status.Requested).ToList();
        return mapper.Map<List<UserDto>>(user);
    }
    public List<UserDto> PendingApprovedPrivilegeRequestsService()
    {
        var user = dbContext.User.Where(u => u.Privilege == Status.Approved || u.Privilege == Status.Requested).ToList();
        return mapper.Map<List<UserDto>>(user);
    }



}