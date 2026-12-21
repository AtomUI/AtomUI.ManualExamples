# Order assistant

Chapter 38 uses a deterministic local reply source with AtomUI 6.4.0-preview.1, Avalonia.Browser 12.2.2 and Alibaba Sans 6.3.2. The sample does not contact a model service.

1. Choose **Send**. Scroll up during the reply, then choose **Latest** and **Stop**. The partial answer stays visible and the completed count remains one.
2. Choose **Fail once**. When interrupted, select **Retry**. The same answer finishes in place and the completed count increases once.
3. Enter a draft and switch to **Inventory**. Each conversation retains its own draft and history. Changing conversations stops the previous stream.
4. Choose **Reset** to restore both initial conversations.

Build with `dotnet restore --locked-mode` and `dotnet publish -c Release --no-restore`. Serve the published wwwroot over HTTP.
