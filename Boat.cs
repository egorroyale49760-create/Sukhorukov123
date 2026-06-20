@using BoatProduction.Models.Entities

<Modal @ref="_modal" Title="@_title" Size="ModalSize.Medium">
    <EditForm Model="@_form" OnValidSubmit="@HandleSubmit">
        <DataAnnotationsValidator />
        <ModalBody>
            <div class="mb-3">
                <label class="form-label">Текущий статус: <strong>@_currentStatusName</strong></label>
            </div>
            <div class="mb-3">
                <label class="form-label">Новый статус <span class="text-danger">*</span></label>
                <Select Class="form-select" @bind-Value="_form.NewStatusId" TValue="int" Required>
                    @foreach (var s in Statuses.Where(s => s.SortOrder >= _currentSortOrder)) 
                    { <SelectOption Value="@s.Id">@s.Name</SelectOption> }
                </Select>
            </div>
            <div class="mb-3">
                <label class="form-label">Комментарий</label>
                <InputTextArea @bind-Value="_form.Comment" Class="form-control" Rows="3" />
            </div>
        </ModalBody>
        <ModalFooter>
            <Button Color="ButtonColor.Secondary" DataDismiss="ModalDismiss.Reason.Cancel">Отмена</Button>
            <Button Type="ButtonType.Submit" Color="ButtonColor.Warning">Подтвердить смену</Button>
        </ModalFooter>
    </EditForm>
</Modal>

@code {
    Modal? _modal;
    string _title = "Смена статуса"; string _currentStatusName = ""; int _currentSortOrder = 0;
    
    class FormModel { [Required] public int NewStatusId { get; set; } public string? Comment { get; set; } }
    FormModel _form = new();
    
    [Parameter] public List<Status> Statuses { get; set; } = new();
    [Parameter] public EventCallback<(int StatusId, string? Comment)> OnStatusChange { get; set; }

    public void Show(string currentStatus, int currentSortOrder)
    {
        _currentStatusName = currentStatus; _currentSortOrder = currentSortOrder;
        _form = new FormModel();
        // Предлагаем следующий по порядку
        var next = Statuses.Where(s => s.SortOrder > currentSortOrder).OrderBy(s => s.SortOrder).FirstOrDefault();
        if (next != null) _form.NewStatusId = next.Id;
        _modal?.Show();
    }
    
    async Task HandleSubmit() => await OnStatusChange.InvokeAsync((_form.NewStatusId, _form.Comment));
    public void Hide() => _modal?.Hide();
}