using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Allatmenhely.Model.Enums
{
    public enum AnimalType
    {
        [JsonStringEnumMemberName("macska")]
        MACSKA,
        [JsonStringEnumMemberName("kutya")]
        KUTYA,
    }
}
