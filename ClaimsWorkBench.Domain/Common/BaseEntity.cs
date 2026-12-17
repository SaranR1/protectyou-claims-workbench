using System;
using System.Collections.Generic;
using System.Text;

namespace ClaimsWorkBench.Domain.Common
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public DateTimeOffset CreatedAtUtc { get; set; }
            = DateTimeOffset.UtcNow;

        public DateTimeOffset? UpdatedAtUtc { get; set; }
    }
}
