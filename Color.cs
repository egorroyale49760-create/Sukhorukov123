@using Microsoft.AspNetCore.Components.Forms

<Modal @ref="_modal" Title="Загрузка схемы (PNG)" Size="ModalSize.Medium">
    <EditForm OnValidSubmit="@HandleUpload">
        <ModalBody>
            <InputFile Class="form-control" OnChange="@OnFileSelected" Accept=".png" MaxFileSize="5000000" />
            @if (_selectedFile != null)
            {
                <div class="mt-2 alert alert-info">
                    Выбран: @_selectedFile.Name (@(_selectedFile.Size / 1024) KB)
                </div>
            }
        </ModalBody>
        <ModalFooter>
            <Button Color="ButtonColor.Secondary" DataDismiss="ModalDismiss.Reason.Cancel">Отмена</Button>
            <Button Type="ButtonType.Submit" Color="ButtonColor.Primary" Disabled="@(_selectedFile == null)">Загрузить</Button>
        </ModalFooter>
    </EditForm>
</Modal>

@code {
    Modal? _modal;
    IBrowserFile? _selectedFile;
    
    [Parameter] public int BoatId { get; set; }
    [Parameter] public EventCallback OnUploaded { get; set; }

    void OnFileSelected(InputFileChangeEventArgs e) => _selectedFile = e.File;

    async Task HandleUpload()
    {
        if (_selectedFile == null) return;
        
        var uploadsPath = Path.Combine("wwwroot", "uploads");
        Directory.CreateDirectory(uploadsPath);
        var fileName = $"{BoatId}_{Guid.NewGuid()}{Path.GetExtension(_selectedFile.Name)}";
        var filePath = Path.Combine(uploadsPath, fileName);
        
        using var fs = File.Create(filePath);
        await _selectedFile.OpenRead
<details type="reasoning" done="true" duration="31">
<summary>Thought for 31 seconds</summary>
&gt; The user wants the complete code for a working application based on the provided requirements (TZ) using C# (Blazor Web App, .NET 8, EF Core, MS SQL Server).
&gt; The context provides:
&gt; 1.  Technical specification (TZ) with functional requirements, stack, DB requirements (15+ entities, specific reference data), import from Google Sheets, status lifecycle, roles (Admin, Production Manager), 3 print forms, dashboard, attachments (PNG).
&gt; 2.  Specific reference data for Statuses (10 items), Colors (11 items), Models (20+ items).
&gt; 3.  The previous response was cut off at the `UploadAttachmentModal` and missed the Print Forms, Dashboard, Login/Layout, Program.cs completion, and Docker/Deployment instructions.
&gt; 
&gt; I need to provide the *remaining* code files to make it a complete, runnable solution structure. I will focus on the missing critical parts:
&gt; 1.  `UploadAttachmentModal` completion.
&gt; 2.  Print Forms (PDF Generation) - 3 forms as per TZ.
&gt; 3.  Dashboard Page.
&gt; 4.  Login/Authentication UI (since Identity is configured in Program.cs).
&gt; 5.  Main Layout / NavMenu with Role-based visibility.
&gt; 6.  `Program.cs` full file (completed).
&gt; 7.  Dockerfile / docker-compose for easy run.
&gt; 8.  Instructions on how to run.
</details>
Ниже — **продолжение и завершение кода** для полноценного рабочего приложения. Добавлены недостающие критические части: загрузка файлов, **3 печатные формы (PDF)**, **Дашборд**, **Авторизация (Login/Layout)**, **Docker** и инструкция по запуску.

---

### 1. Завершение `UploadAttachmentModal.razor` (загрузка PNG)

```razor
@* Components/Shared/UploadAttachmentModal.razor *@
@using Microsoft.AspNetCore.Components.Forms
@inject IWebHostEnvironment Env
@inject ApplicationDbContext Db

<Modal @ref="_modal" Title="Загрузка схемы (PNG)" Size="ModalSize.Medium">
    <EditForm OnValidSubmit="@HandleUpload">
        <ModalBody>
            <InputFile Class="form-control" OnChange="@OnFileSelected" Accept=".png,.jpg,.jpeg,.pdf" MaxFileSize="10485760" />
            @if (_selectedFile != null)
            {
                <div class="mt-2 alert alert-info d-flex justify-content-between align-items-center">
                    <span>Выбран: @_selectedFile.Name (@(_selectedFile.Size / 1024) KB)</span>
                    @if (_previewUrl != null)
                    {
                        <img src="@_previewUrl" style="max-height: 60px; max-width: 100px;" class="ms-3 border rounded" />
                    }
                </div>
            }
            @if (_error != null) { <div class="alert alert-danger mt-2">@_error</div>; }
        </ModalBody>
        <ModalFooter>
            <Button Color="ButtonColor.Secondary" DataDismiss="ModalDismiss.Reason.Cancel">Отмена</Button>
            <Button Type="ButtonType.Submit" Color="ButtonColor.Primary" Disabled="@(_selectedFile == null || _isUploading)">@(_isUploading ? "Загрузка..." : "Загрузить")</Button>
        </ModalFooter>
    </EditForm>
</Modal>

@code {
    Modal? _modal;
    IBrowserFile? _selectedFile;
    string? _previewUrl;
    string? _error;
    bool _isUploading = false;

    [Parameter] public int BoatId { get; set; }
    [Parameter] public EventCallback OnUploaded { get; set; }

    void OnFileSelected(InputFileChangeEventArgs e)
    {
        _error = null; _previewUrl = null;
        var file = e.File;
        if (!file.ContentType.StartsWith("image/") && file.ContentType != "application/pdf")
        { _error = "Только изображения (PNG/JPG) или PDF"; return; }
        _selectedFile = file;
        // Preview для изображений
        if (file.ContentType.StartsWith("image/"))
        { _previewUrl = $"data:{file.ContentType};base64,{Convert.ToBase64String(await GetBytes(file))}"; }
    }

    async Task<byte[]> GetBytes(IBrowserFile file)
    {
        using var ms = new MemoryStream();
        await file.OpenReadStream(10485760).CopyToAsync(ms);
        return ms.ToArray();
    }

    async Task HandleUpload()
    {
        if (_selectedFile == null) return;
        _isUploading = true; _error = null;
        try
        {
            var uploadsPath = Path.Combine(Env.WebRootPath ?? "wwwroot", "uploads");
            Directory.CreateDirectory(uploadsPath);
            var ext = Path.GetExtension(_selectedFile.Name);
            var fileName = $"boat_{BoatId}_{Guid.NewGuid():N}{ext}";
            var filePath = Path.Combine(uploadsPath, fileName);

            using (var fs = File.Create(filePath))
            {
                await _selectedFile.OpenReadStream(10485760).CopyToAsync(fs);
            }

            Db.BoatAttachments.Add(new BoatAttachment
            {
                BoatId = BoatId, FileName = _selectedFile.Name, FilePath = $"/uploads/{fileName}",
                FileSize = _selectedFile.Size, UploadedAt = DateTime.UtcNow
            });
            await Db.SaveChangesAsync();
            _modal?.Hide();
            await OnUploaded.InvokeAsync();
        }
        catch (Exception ex) { _error = $"Ошибка: {ex.Message}"; }
        finally { _isUploading = false; }
    }
    
    public void Show() => _modal?.Show();
    public void Hide() => _modal?.Hide();
}