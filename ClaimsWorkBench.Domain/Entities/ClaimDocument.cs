using ClaimsWorkBench.Domain.Common;
using ClaimsWorkBench.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClaimsWorkBench.Domain.Entities
{
    public class ClaimDocument : BaseEntity
    {
        public Guid ClaimId { get; set; }

        public Claim Claim { get; set; } = null!;

        public string FileName { get; set; } = string.Empty;

        public string StorageKey { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public DocumentType DocumentType { get; set; }

        public Guid? UploadedByAdjusterId { get; set; }

        public Adjuster? UploadedByAdjuster { get; set; }
    }
}
