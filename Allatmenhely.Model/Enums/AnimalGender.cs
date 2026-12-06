using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Allatmenhely.Model.Enums
{
    public enum AnimalGender
    {
        [JsonStringEnumMemberName("nőstény")]
        NOSTENY,
        [JsonStringEnumMemberName("kan")]
        KAN,
    }
}
