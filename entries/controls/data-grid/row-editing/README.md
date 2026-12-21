# DataGrid_RowEditing

Edit the first row, cancel a draft, and recover from a rejected commit.

This independent Browser entry uses AtomUI and DataGrid 6.4.0-preview.1, Avalonia 12.2.2, Ant Design, and Alibaba Sans 6.3.2. With the .NET WebAssembly workload installed, run `dotnet restore --locked-mode` and `dotnet publish -c Release --no-restore` in this directory, then serve the published `wwwroot` over HTTP.

Click the name field, select all, and press Backspace. Enter a replacement and verify the original text is gone before saving. Use Reject next save to test error recovery.
