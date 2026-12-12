# Form_Basics

This Browser entry accompanies Chapter 16 of the AtomUI manual. It uses AtomUI 6.3.5, Avalonia 12.2.1, the Ant Design desktop theme, and Alibaba Sans 6.3.2.

1. Open the preview and check the draft for `ORD-1001`. The order name is `Office supplies` and the review note is `Check quantities`.
2. Click the text in **Order name**, press **Command+A** on macOS or **Ctrl+A** on Windows and Linux, then **Backspace**. Select **Submit**. The required-field error appears, focus returns to the name, and there is no successful submission. Enter 25 characters and submit again to see the length error.
3. Select all in each field and replace its value with `Office supplies (rush)` and `Ready for review`, respectively. Select **Submit**. The result shows both edited values.
4. Select all text in the name field again, press **Backspace**, and submit. The error appears while the result still shows the last successful submission.
5. Select **Reset**. Both inputs return to their initial values, current field errors clear, and the last successful submission stays visible.

The published 6.3.5 template allows the decorative frame to take keyboard focus. The view applies the framework fix locally to its line editors. Remove that scoped style when upgrading to a package that includes the template fix.

With the .NET WebAssembly workload installed, run these commands from the entry directory.

```sh
dotnet restore --locked-mode
dotnet publish -c Release --no-restore
```

Serve the published `wwwroot` with a local HTTP server to run the preview.
