using System;
using System.Collections.Generic;
using System.Text;

namespace ClaimsWorkBench.Domain.Enums
{
    public enum ClaimEventType
    {
        ClaimCreated = 1,
        StatusChanged = 2,
        NoteAdded = 3,
        DocumentUploaded = 4,
        AdjusterAssigned = 5,
        RepairerAssigned = 6,
        PaymentRecorded = 7
    }
}
