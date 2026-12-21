# Theme_FontsAndIcons

Read the two lines of mixed Latin and Han text and the families resolved by Avalonia's text layout. Toggle font size and line height independently. Compare the 16 and 24 DIP search glyphs, then reach the Search orders icon button with Tab and press Space. The visible count tracks activations.

The Browser entry uses AtomUI 6.4.0-preview.1, Avalonia 12.2.2, Alibaba Sans 6.3.2, and Alibaba PuHuiTi 6.3.2 for Han fallback. With the .NET WebAssembly workload installed, run `dotnet restore --locked-mode` and `dotnet publish -c Release --no-restore`, then serve the published `wwwroot` over HTTP.
