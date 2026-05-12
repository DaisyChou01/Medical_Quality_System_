using System;
using System.Collections.Generic;

namespace MyProject.Models;

public partial class ProjectFile
{
    public int? ProjectId { get; set; }

    public string? FileName { get; set; }

    public string? FilePath { get; set; }

    public DateOnly? UploadDate { get; set; }

    public virtual Project? Project { get; set; }
}
