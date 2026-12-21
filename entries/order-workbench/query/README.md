# OrderWorkbench_Query

Use the same three orders as chapter 30. Search by order number or name, or confirm an inclusive range in the date picker. Query results are sliced into pages of two. Try the second page with ORD and December 1–8, 2026, then edit the draft filter and use Reload submitted filters.

An ORD query deliberately responds late. Submit another keyword immediately afterwards to see the newer results stay in place. Simulate query failure and Retry exercise the same submitted query. The case keeps these filters while the view is mounted.

The Browser entry uses AtomUI 6.4.0-preview.1, Avalonia 12.2.2, Alibaba Sans 6.3.2, and Alibaba PuHuiTi 6.3.2 for the Han characters in the source orders. Run `dotnet restore --locked-mode` and `dotnet publish -c Release --no-restore` with the WebAssembly workload, then serve the published `wwwroot` over HTTP.
