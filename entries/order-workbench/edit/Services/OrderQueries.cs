using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using OrderWorkbench.Models;

namespace OrderWorkbench.Services;

public sealed record OrderQuery(string Keyword, DateOnly? Start, DateOnly? End, int Page);

public sealed record OrderPage(Order[] Rows, int Total, int Page);

public sealed class OrderQueryFailedException : Exception
{
    public OrderQueryFailedException() : base("示例服务暂时不可用。")
    {
    }
}

public sealed class OrderQueries
{
    private const int PageSize = 2;
    private readonly Order[] _orders = OrderSamples.Create();

    public async Task<OrderPage> FindAsync(OrderQuery query, bool simulateFailure,
                                           CancellationToken cancellationToken)
    {
        if (query.Keyword.Equals("ORD", StringComparison.OrdinalIgnoreCase))
        {
            // 用于复现旧请求迟到，模拟服务无法中断已经发出的回包。
            await Task.Delay(1500);
        }
        else
        {
            await Task.Delay(400, cancellationToken);
        }

        if (simulateFailure)
        {
            throw new OrderQueryFailedException();
        }

        var matches = _orders
            .Where(order =>
                (order.OrderNumber.Contains(query.Keyword, StringComparison.OrdinalIgnoreCase) ||
                 order.Name.Contains(query.Keyword, StringComparison.OrdinalIgnoreCase)) &&
                (query.Start is null || order.OrderDate >= query.Start.Value) &&
                (query.End is null || order.OrderDate <= query.End.Value))
            .OrderBy(order => order.OrderNumber, StringComparer.Ordinal)
            .ToArray();

        var lastPage = Math.Max(1, (matches.Length + PageSize - 1) / PageSize);
        var page = Math.Clamp(query.Page, 1, lastPage);
        var rows = matches.Skip((page - 1) * PageSize).Take(PageSize).ToArray();
        return new OrderPage(rows, matches.Length, page);
    }
}
