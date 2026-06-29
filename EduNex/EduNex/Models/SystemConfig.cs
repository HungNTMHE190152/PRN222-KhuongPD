using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class SystemConfig
{
    public int ConfigId { get; set; }

    public string ConfigKey { get; set; } = null!;

    public string? ConfigValue { get; set; }

    public string? Description { get; set; }
}
