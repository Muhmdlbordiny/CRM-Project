using CRM.Application.DTOs.Auth;
using CRM.Application.DTOs.Common;
using CRM.Application.Interfaces;
using CRM.Domain.Entities;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace CRM.Application.Services;

public interface IAuthService
{
    Task<ApiResponse<LoginResponseDto>> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LoginResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken = default);
    Task<bool> LogoutAsync(string refreshToken, CancellationToken cancellationToken = default);
}

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepository,
        IJwtTokenService jwtTokenService,
        IUnitOfWork unitOfWork,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _jwtTokenService = jwtTokenService;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<LoginResponseDto>> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default)
    {
        // Check if email already exists
        var existingUserByEmail = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (existingUserByEmail != null)
        {
            return ApiResponse<LoginResponseDto>.ErrorResponse("Email is already registered");
        }

        // Check if username already exists
        var existingUserByUserName = await _userRepository.GetByUserNameAsync(request.UserName, cancellationToken);
        if (existingUserByUserName != null)
        {
            return ApiResponse<LoginResponseDto>.ErrorResponse("Username is already taken");
        }

        // Validate password match
        if (request.Password != request.ConfirmPassword)
        {
            return ApiResponse<LoginResponseDto>.ErrorResponse("Passwords do not match");
        }

        // Hash password
        var passwordHash = HashPassword(request.Password);

        // Get default role (Sales) - يمكن تغييره حسب احتياجاتك
        // إذا لم يكن موجود، استخدم Support أو أنشئ Role جديد
        var defaultRole = await _unitOfWork.Roles.FirstOrDefaultAsync(r => r.Name == "Sales", cancellationToken);
        if (defaultRole == null)
        {
            // جرب Support كبديل
            defaultRole = await _unitOfWork.Roles.FirstOrDefaultAsync(r => r.Name == "Support", cancellationToken);
        }
        
        if (defaultRole == null)
        {
            // إذا لم يوجد أي Role، أنشئ Sales Role تلقائياً
            defaultRole = new Role
            {
                Name = "Sales",
                Description = "Sales Role"
            };
            await _unitOfWork.Roles.AddAsync(defaultRole, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        // Create new user
        var user = new User
        {
            UserName = request.UserName,
            Email = request.Email,
            PasswordHash = passwordHash,
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber,
            IsActive = true
        };

        await _unitOfWork.Users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Assign default role
        var userRole = new UserRole
        {
            UserId = user.Id,
            RoleId = defaultRole.Id
        };

        await _unitOfWork.UserRoles.AddAsync(userRole, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Get user with roles to generate token
        var createdUser = await _userRepository.GetByIdWithRolesAsync(user.Id, cancellationToken);
        if (createdUser == null)
        {
            return ApiResponse<LoginResponseDto>.ErrorResponse("Failed to load user after creation");
        }

        var roles = createdUser.UserRoles.Select(ur => ur.Role.Name).ToList();
        var accessToken = _jwtTokenService.GenerateAccessToken(createdUser, roles);
        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        await _jwtTokenService.SaveRefreshTokenAsync(createdUser.Id, refreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new LoginResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = 900,
            User = new UserDto
            {
                Id = createdUser.Id,
                UserName = createdUser.UserName,
                Email = createdUser.Email,
                FirstName = createdUser.FirstName,
                LastName = createdUser.LastName,
                Roles = roles
            }
        };

        return ApiResponse<LoginResponseDto>.SuccessResponse(response);
    }

    public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (user == null)
        {
            _logger.LogWarning("Login attempt with non-existent email: {Email}", request.Email);
            return ApiResponse<LoginResponseDto>.ErrorResponse("Invalid email or password");
        }

        if (!user.IsActive)
        {
            _logger.LogWarning("Login attempt for inactive user: {Email}", request.Email);
            return ApiResponse<LoginResponseDto>.ErrorResponse("Account is inactive. Please contact administrator.");
        }

        var passwordMatches = VerifyPassword(request.Password, user.PasswordHash);
        if (!passwordMatches)
        {
            _logger.LogWarning("Invalid password attempt for user: {Email}", request.Email);
            return ApiResponse<LoginResponseDto>.ErrorResponse("Invalid email or password");
        }

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        var accessToken = _jwtTokenService.GenerateAccessToken(user, roles);
        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        await _jwtTokenService.SaveRefreshTokenAsync(user.Id, refreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new LoginResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = 900, // 15 minutes
            User = new UserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Roles = roles
            }
        };

        return ApiResponse<LoginResponseDto>.SuccessResponse(response);
    }

    public async Task<ApiResponse<LoginResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken = default)
    {
        var isValid = await _jwtTokenService.ValidateRefreshTokenAsync(request.RefreshToken, cancellationToken);
        if (!isValid)
        {
            return ApiResponse<LoginResponseDto>.ErrorResponse("Invalid refresh token");
        }

        var refreshTokenEntity = await _unitOfWork.RefreshTokens.FirstOrDefaultAsync(
            rt => rt.Token == request.RefreshToken && rt.IsActive,
            cancellationToken);

        if (refreshTokenEntity == null)
        {
            return ApiResponse<LoginResponseDto>.ErrorResponse("Refresh token not found");
        }

        var user = await _userRepository.GetByIdWithRolesAsync(refreshTokenEntity.UserId, cancellationToken);
        if (user == null || !user.IsActive)
        {
            return ApiResponse<LoginResponseDto>.ErrorResponse("User not found or inactive");
        }

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        var newAccessToken = _jwtTokenService.GenerateAccessToken(user, roles);
        var newRefreshToken = _jwtTokenService.GenerateRefreshToken();

        await _jwtTokenService.RevokeRefreshTokenAsync(request.RefreshToken, cancellationToken);
        await _jwtTokenService.SaveRefreshTokenAsync(user.Id, newRefreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new LoginResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            ExpiresIn = 900,
            User = new UserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Roles = roles
            }
        };

        return ApiResponse<LoginResponseDto>.SuccessResponse(response);
    }

    public async Task<bool> LogoutAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        await _jwtTokenService.RevokeRefreshTokenAsync(refreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    private bool VerifyPassword(string password, string passwordHash)
    {
        // Simplified - في Production استخدم BCrypt أو ASP.NET Identity PasswordHasher
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        var hash = Convert.ToBase64String(hashedBytes);
        return hash == passwordHash;
    }

    private string HashPassword(string password)
    {
        // Simplified - في Production استخدم BCrypt أو ASP.NET Identity PasswordHasher
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }
}
