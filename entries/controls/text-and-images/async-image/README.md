# AsyncImage_Load

Hold an image in the loading state, simulate a decode failure, and replace the source.

Click Load slowly or Fail decoding. Click Load side while a slow request is running to replace it.

This independent Browser entry uses AtomUI 6.4.0-preview.1, Avalonia 12.2.2, Ant Design desktop, and Alibaba Sans 6.3.2. With the .NET WebAssembly workload installed, run `dotnet restore --locked-mode` and `dotnet publish -c Release --no-restore` in this directory, then serve the published `wwwroot` over HTTP.

The included PNGs in `Assets/` are synthetic illustrations created for the manual.
