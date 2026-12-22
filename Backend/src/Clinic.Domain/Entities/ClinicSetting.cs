using System;
using System.Collections.Generic;

namespace Clinic.Domain.Entities;

public partial class ClinicSetting
{
    public string SettingKey { get; set; } = null!;

    public string SettingValue { get; set; } = null!;

    public string? Description { get; set; }
}
