using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class User
{
    public string Id { get; set; } = null!;

    public string? Name { get; set; }

    public string? Email { get; set; }

    public DateTime? EmailVerifiedAt { get; set; }

    public string? Password { get; set; }

    public string? RememberToken { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? Username { get; set; }

    public byte? IsAdmin { get; set; }

    public string? AssignedToBranch { get; set; }

    public string? Role { get; set; }

    public bool? IsActive { get; set; }

    public string? BusinessCode { get; set; }

    public string? Phone { get; set; }

    public string? PhoneExtension { get; set; }

    public string? AgentCode { get; set; }
}
