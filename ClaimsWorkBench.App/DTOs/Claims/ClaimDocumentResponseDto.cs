using System;
using System.Collections.Generic;
using System.Text;

namespace ClaimsWorkBench.App.DTOs.Claims
{
    public class ClaimDocumentResponseDto
    {
        public Guid Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string DocumentType { get; set; } = string.Empty;
        public DateTimeOffset CreatedAtUtc { get; set; }
    }
}
