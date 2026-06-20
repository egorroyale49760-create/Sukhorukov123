@typeparam TItem
@using Microsoft.AspNetCore.Components.Forms

<div class="card mb-3">
    <CardHeader Class="d-flex justify-content-between">
        <span>Добавить запись</span>
    </CardHeader>
    <CardBody>
        <EditForm Model="_newItem" OnValidSubmit="@HandleAdd">
            <DataAnnotationsValidator />
            <div class="row g-2 align-items-end">
                <div class="col-md-4"><InputText @bind-Value="_newItem.Name" Class="form-control" Placeholder="Название" Required /></div>
                @if (_showExtra) { <div class="col-md-3"><InputText @bind-Value="_newItem.Extra" Class="form-control" Placeholder="Доп. поле (Hex для цветов)" /></div>; }
                @if (_showBool) { <div class="col-md-2"><InputCheckbox @bind-Value="_newItem.IsService" Class="form-check-input" /> Служебная</div>; }
                <div class="col-auto"><Button Type="ButtonType.Submit" Color="ButtonColor.Success">Добавить</Button></div>
            </div>
        </EditForm>
    </CardBody>
</div>

<Table TableType="TableType.Striped | TableType.Bordered | TableType.Hover" Class="table-sm">
    <thead><tr><th>ID</th><th>Название</th>@ExtraHeader<th>Действия</th></tr></thead>
    <tbody>
        @foreach (var item in Items)
        {
            <tr>
                <td>@GetId(item)</td>
                <td>@(NameField(item) ?? "")</td>
                @ExtraCell(item)
                <td>
                    <Button Size="ButtonSize.Small" Color="ButtonColor.Primary" @onclick="() => EditItem(item)" Title="Редактировать"><Icon Name="IconName.Pencil" /></Button>
                    <Button Size="ButtonSize.Small" Color="ButtonColor.Danger" @onclick="() => ConfirmDelete(item)" Title="Удалить"><Icon Name="IconName.Trash" /></Button>
                </td>
            </tr>
        }
    </tbody>
</Table>

<!-- Edit Modal -->
<Modal @ref="_editModal" Title="Редактирование" Size="ModalSize.Small">
    <EditForm Model="_editItem" OnValidSubmit="@HandleUpdate">
        <DataAnnotationsValidator />
        <ModalBody>
            <InputText @bind-Value="_editItem.Name" Class="form-control mb-2" Placeholder="Название" Required />
            @if (_showExtra) { <InputText @bind-Value="_editItem.Extra" Class="form-control mb-2" Placeholder="Доп. поле" />; }
            @if (_showBool) { <InputCheckbox @bind-Value="_editItem.IsService" Class="form-check-input" /> Служебная; }
        </ModalBody>
        <ModalFooter>
            <Button Color="ButtonColor.Secondary" DataDismiss="ModalDismiss.Reason.Cancel">Отмена</Button>
            <Button Type="ButtonType.Submit" Color="ButtonColor.Primary">Сохранить</Button>
        </ModalFooter>
    </EditForm>
</Modal>

@code {
    [Parameter] public List<TItem> Items { get; set; } = new();
    [Parameter] public Func<string, string?, Task> OnAdd { get; set; } = default!;
    [Parameter] public Func<TItem, Task> OnUpdate { get; set; } = default!;
    [Parameter] public Func<int, Task> OnDelete { get; set; } = default!;
    [Parameter] public Func<TItem, string> NameField { get; set; } = default!;
    [Parameter] public Func<TItem, string?> ExtraField { get; set; } = default!;
    [Parameter] public string? ColorField { get; set; }
    [Parameter] public bool ShowExtra { get; set; } = true;
    [Parameter] public bool ShowBool { get; set; } = false;

    Modal? _editModal; Modal? _deleteModal;
    TItem? _editItem; TItem? _deleteItem;
    dynamic _newItem = new System.Dynamic.ExpandoObject(); // Упрощение для демо

    bool _showExtra => ShowExtra; bool _showBool => ShowBool;
    string ExtraHeader => _showExtra ? "<th>Доп.</th>" : "";
    string GetId(TItem i) => i.GetType().GetProperty("Id")?.GetValue(i)?.ToString() ?? "";
    string ExtraCell(TItem i) => _showExtra ? $"<td>{ExtraField(i)}</td>" : "";
    
    void EditItem(TItem i) { _editItem = i; _editModal?.Show(); }
    async Task HandleUpdate() { if(_editItem!=null) { await OnUpdate(_editItem); _editModal?.Hide(); } }
    void ConfirmDelete(TItem i) { _deleteItem = i; _deleteModal?.Show(); }
    async Task HandleDelete() { if(_deleteItem!=null) { await OnDelete(GetId(_deleteItem)); _deleteModal?.Hide(); } }
    async Task HandleAdd() { await OnAdd(_newItem.Name, _newItem.Extra); _newItem.Name = ""; _newItem.Extra = ""; }
}