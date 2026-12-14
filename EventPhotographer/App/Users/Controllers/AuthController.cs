using EventPhotographer.App.Users.Dto.Request;
using EventPhotographer.App.Users.Dto.Response;
using EventPhotographer.App.Users.Mappers;
using EventPhotographer.Core;
using EventPhotographer.Core.Features.Authorization;
using EventPhotographer.Core.Features.Users.Entities;
using EventPhotographer.UseCases.Common.Commands;
using EventPhotographer.UseCases.Users.Commands;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventPhotographer.App.Users.Controllers;

public class AuthController(
    UserManager<User> userManager,
    SignInManager<User> signInManager,
    PermissionsProvider permissionsProvider) 
    : ApiController
{
    [Route("login")]
    [HttpPost]
    public async Task<ActionResult<UserLoginResponseDto>> Login(
        [FromBody]LoginRequestDto loginRequest,
        [FromServices]IValidator<LoginRequestDto> validator)
    {
        await validator.ValidateAndThrowAsync(loginRequest);

        var user = await userManager.FindByEmailAsync(loginRequest.Email);

        if (user == null
            || !await signInManager.CanSignInAsync(user))
        {
            return Unauthorized();
        }

        var signInResult = await signInManager.PasswordSignInAsync(
            user,
            loginRequest.Password,
            loginRequest.RememberMe,
            false
        );

        if (!signInResult.Succeeded)
        {
            return Unauthorized();
        }

        return Ok(UserMapper.ToLoginResponseDto(user, await permissionsProvider.GetUserPermissionsAsync(user)));
    }

    [Route("register")]
    [HttpPost]
    public async Task<ActionResult<UserLoginResponseDto>> Register(
        [FromBody]RegisterRequestDto request,
        [FromServices]IValidator<RegisterRequestDto> validator,
        [FromServices]ICommandHandler<StartAccountVerification, StartAccountVerificationResult> verifyCommandHandler)
    {
        await validator.ValidateAndThrowAsync(request);

        var user = new User
        {
            Email = request.Email,
            UserName = request.Email,
            Name = request.Name,
            EmailConfirmed = false,
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        await signInManager.SignInAsync(user, false);
        await verifyCommandHandler.HandleAsync(new StartAccountVerification { User = user });

        return Ok(UserMapper.ToLoginResponseDto(user, await permissionsProvider.GetUserPermissionsAsync(user)));
    }

    [Route("logout")]
    [HttpGet]
    [Authorize]
    public async Task<ActionResult> Logout()
    {
        await signInManager.SignOutAsync();

        return Ok();
    }

    [Route("user")]
    [HttpGet]
    [Authorize]
    public async Task<ActionResult<UserLoginResponseDto>> GetUser()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            return Unauthorized();
        }

        var permissions = User.Claims?
            .Select(c => c.Value)
            .Where(c => c.StartsWith(Permissions.ClaimPrefix, System.StringComparison.InvariantCulture));

        return Ok(UserMapper.ToLoginResponseDto(user, permissions));
    }
}
