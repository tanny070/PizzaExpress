using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace PizzaExpress.Core.Enum
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum OrderStatus
    {
        Registered=0,
        Preparation=1,
        ReadyForDelivery=3,
        Delivered=4
    }
}
