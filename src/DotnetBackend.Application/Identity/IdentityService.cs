using DotnetBackend.Application.Identity.DTOs;
using DotnetBackend.Application.Identity.Interfaces;
using DotnetBackend.Application.Identity.Models;
using DotnetBackend.Domain.Entities;
using Microsoft.AspNetCore.Identity;

public class IdentityService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;

    private readonly IJwtTokenService _jwtTokenService;

    public IdentityService(
        IUserRepository userRepository,
        IPasswordHasher<User> passwordHasher,
         IJwtTokenService jwtTokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;

    }

    public async Task<Guid> RegisterUserAsync(RegisterRequestDto request)
    {
        var existingUser = await _userRepository.GetByEmailAsync(request.Email);

        if (existingUser is not null)
            throw new InvalidOperationException("Email already exists.");


        var user = new User(request.FirstName, request.LastName, request.Email);

        var passwordHash = _passwordHasher.HashPassword(user, request.Password);

        user.ChangePassword(passwordHash);

        await _userRepository.AddAsync(user);

        return user.Id;

    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request)
    {
        var existingUser = await _userRepository.GetByEmailAsync(request.Email);
        if (existingUser is null)
            return null;
        if (!existingUser.IsActive)
            return null;

        var verificationResult = _passwordHasher.VerifyHashedPassword(existingUser, existingUser.PasswordHash, request.Password);
        //PasswordVerificationResult : Failed ,Success ,SuccessRehashNeeded
        if (verificationResult == PasswordVerificationResult.Failed)
            return null;
        if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
        {
            var newHash = _passwordHasher.HashPassword(
                existingUser,
                request.Password
            );

            existingUser.ChangePassword(newHash);

            await _userRepository.UpdateAsync(existingUser);
        }
        var tokenResult = _jwtTokenService.GenerateToken(existingUser);

        var response = new LoginResponseDto
        {
            FirstName = existingUser.FirstName,
            LastName = existingUser.LastName,
            Email = existingUser.Email,
            AccessToken = tokenResult.AccessToken,
            ExpiresAt = tokenResult.ExpiresAt
        };

        return response;
    }

}
