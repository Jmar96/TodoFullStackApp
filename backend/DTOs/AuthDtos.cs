using System;
using System.ComponentModel.DataAnnotations;

namespace TodoApi.DTOs;

// public class AuthDtos
// {

// }

public record RegisterDto(
    [Required] string FullName,
    [Required][EmailAddress] string Email,
    [Required][MinLength(6)] string Password
);

public record LoginDto(
    [Required][EmailAddress] string Email,
    [Required] string Password
);

public record AuthResponseDto(
    string Token,
    string Email,
    string FullName,
    DateTime Expiration
);