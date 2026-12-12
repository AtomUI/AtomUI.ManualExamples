# DataGrid_RowEditing

Edit the first row, cancel a draft, and recover from a rejected commit.

This independent Browser entry uses AtomUI and DataGrid 6.3.5, Avalonia 12.2.1, Ant Design, and Alibaba Sans 6.3.2. With the .NET WebAssembly workload installed, run `dotnet restore --locked-mode` and `dotnet publish -c Release --no-restore` in this directory, then serve the published `wwwroot` over HTTP.

The scoped style keeps keyboard focus on the cell editor when the user clicks its text in 6.3.5. Select all and replace the name before testing Save, Cancel and Retry. Remove this rule after adopting a package with the corrected LineEdit template.
