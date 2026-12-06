using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Allatmenhely.Model.Enums
{
    public enum ApplicationStatus
    {
        [JsonStringEnumMemberName("elbírálás alatt")]
        ELBIRALAS_ALATT,
        [JsonStringEnumMemberName("próbaidős")]
        PROBAIDOS,
        [JsonStringEnumMemberName("elfogadott")]
        ELFOGADOTT,
        [JsonStringEnumMemberName("elutasított")]
        ELUTASITOTT,
    }
}
