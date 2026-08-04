using BanGachApp.Models.Users;

namespace BanGachApp;

public static class Session
{
    public static UserDto? CurrentUser { get; set; }
}
