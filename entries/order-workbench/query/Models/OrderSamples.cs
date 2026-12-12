using System;

namespace OrderWorkbench.Models;

public static class OrderSamples
{
    public static Order[] Create() =>
    [
        new Order("ORD-1001", "办公耗材", new DateOnly(2026, 12, 1)),
        new Order("ORD-1002", "包装耗材", new DateOnly(2026, 12, 3)),
        new Order("ORD-1003", "设备标签", new DateOnly(2026, 12, 8))
    ];
}
