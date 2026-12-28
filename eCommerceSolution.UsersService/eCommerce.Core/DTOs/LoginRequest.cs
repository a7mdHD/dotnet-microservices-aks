using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.Core.DTOs;

public record LoginRequest(
    string Email,
    string Password
);
