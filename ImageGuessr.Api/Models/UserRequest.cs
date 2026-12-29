using System.ComponentModel.DataAnnotations;

namespace ImageGuessr.Api.Models;

public record UserRequest(
    [Required, StringLength(50)] string Username,
    [Required, StringLength(256), EmailAddress] string Email);
