using ClaimsWorkBench.Domain.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClaimsWorkBench.App.DTOs.Claims
{
    public class UploadClaimDocumentRequestDto
    {
        public IFormFile File { get; set; } = null!;

        public DocumentType DocumentType { get; set; }

        public Guid AdjusterId { get; set; }
    }
}
