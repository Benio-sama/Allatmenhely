using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Allatmenhely.Model.Enums
{
    public enum AnimalStatus
    {
        [JsonStringEnumMemberName("örökbefogadható")]
        OROKBEFOGADHATO,
        [JsonStringEnumMemberName("karanténban/kezelés alatt")]
        KARANTENBAN,
        [JsonStringEnumMemberName("próbaidőn")]
        PROBAIDON,
        [JsonStringEnumMemberName("örökbe fogadott")]
        OROKBEFOGADOTT,
    }
}
