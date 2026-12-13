using Riok.Mapperly.Abstractions;
using EventPhotographer.Core.Features.Users.Entities;
using EventPhotographer.App.Users.Dto.Response;
using System.Security.Claims;
using EventPhotographer.Core.Features.Authorization;

namespace EventPhotographer.App.Users.Mappers;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class UserMapper
{
    public static UserLoginResponseDto ToLoginResponseDto(User user, IEnumerable<Claim>? Claims = null)
    {
        return new UserLoginResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email ?? "",
            EmailConfirmed = user.EmailConfirmed,
            Permissions = Claims?.Select(c => c.Value)
                .Where(c => c.StartsWith(Permissions.ClaimPrefix, System.StringComparison.InvariantCulture)) 
                ?? new List<string>(),
        };
    }
}