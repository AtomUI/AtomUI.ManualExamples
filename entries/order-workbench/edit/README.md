# Order_Edit

Open Edit on ORD-1001. The drawer starts with the committed order name. Submit an empty or too-long name, correct it, and compare Cancel with Save. Reset restores the draft's initial values. When the drawer closes, focus returns to the edit button for the same order.

Check Include review notes before reopening the drawer to try scrolling a longer form. Its footer remains available and the order list stays visible. Reset sample orders restores the data from chapter 30.

The independent Browser entry uses AtomUI 6.4.0-preview.1, Avalonia 12.2.2, Alibaba Sans 6.3.2, and Alibaba PuHuiTi 6.3.2 for the Han characters in the sample orders. Run `dotnet restore --locked-mode` and `dotnet publish -c Release --no-restore` with the WebAssembly workload, then serve the published `wwwroot` over HTTP.
