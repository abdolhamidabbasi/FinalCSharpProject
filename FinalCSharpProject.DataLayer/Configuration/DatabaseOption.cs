using System;
using System.Collections.Generic;
using System.Text;

namespace FinalCSharpProject.DataLayer.Configuration
{
    public sealed class DatabaseOption
    {
        public const string SectionName = "Database";

        public string ConnectionString { get; set; } = string.Empty;
    }
}

/// <summary>
/// تنظیمات اتصال به بانک اطلاعاتی.
/// Connection String نباید در کد (Hard Code) نوشته شود؛ از فایل تنظیمات خوانده می شود.
/// </summary>

