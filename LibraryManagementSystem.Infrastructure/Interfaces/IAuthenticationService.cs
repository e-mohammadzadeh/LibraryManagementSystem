using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.ValueObjects;

namespace LibraryManagementSystem.Infrastructure.Interfaces;

public interface IAuthenticationService
{
	ServiceResult<AuthUserDto> Login(Email email, string password);
	ServiceResult<string> Logout();
	ServiceResult<AuthUserDto> Register(UserDto dto);
}