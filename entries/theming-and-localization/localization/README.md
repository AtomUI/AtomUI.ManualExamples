# Localization_OrderLayout

Switch the same order among en-US, en-GB, en-IN, and zh-CN. The British English override changes Ship date to Dispatch date. Other English text falls back to the source catalog. The date, time, and USD amount use the selected formatting culture.

Keep en-US selected, open the dispatch note, and compare LTR with RTL. The order data and locale stay fixed as the navigation, directional arrow, and note's anchor alignment move.

The independent Browser entry uses AtomUI 6.4.0-preview.1, Avalonia 12.2.2, Alibaba Sans 6.3.2, and Alibaba PuHuiTi 6.3.2 as the Han fallback. Run `dotnet restore --locked-mode` and `dotnet publish -c Release --no-restore` with the WebAssembly workload, then serve the published `wwwroot` over HTTP.
