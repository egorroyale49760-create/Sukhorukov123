@using BoatProduction.Models.DTOs
@using Microsoft.AspNetCore.Components.Forms

<Modal @ref="_modal" Title="@_title" Size="ModalSize.Large" PreventScroll="true">
    <EditForm Model="@_model" OnValidSubmit="@HandleSubmit">
        <DataAnnotationsValidator />
        <ValidationSummary Class="text-danger" />
        
        <ModalBody>
            <div class="row g-3">
                <div class="col-md-6">
                    <label class="form-label">VIN <span class="text-danger">*</span></label>
                    <InputText @bind-Value="_model.Vin" Class="form-control" Required />
                </div>
                <div class="col-md-6">
                    <label class="form-label">Номер (присвоенный)</label>
                    <InputText @bind-Value="_model.Number" Class="form-control" />
                </div>
                <div class="col-md-6">
                    <label class="form-label">Модель <span class="text-danger">*</span></label>
                    <Select Class="form-select" @bind-Value="_model.ModelId" TValue="int" Required>
                        @foreach (var m in Models) { <SelectOption Value="@m.Id">@m.Name</SelectOption> }
                    </Select>
                </div>
                <div class="col-md-6">
                    <label class="form-label">Цвет <span class="text-danger">*</span></label>
                    <Select Class="form-select" @bind-Value="_model.ColorId" TValue="int" Required>
                        @foreach (var c in Colors) { <SelectOption Value="@c.Id">@c.Name</SelectOption> }
                    </Select>
                </div>
                <div class="col-md-6">
                    <label class="form-label">Заказ-наряд</label>
                    <InputText @bind-Value="_model.WorkOrderNumber" Class="form-control" />
                </div>
                <div class="col-md-6">
                    <label class="form-label">Факт. размер груза</label>
                    <InputText @bind-Value="_model.ActualCargoSize" Class="form-control" />
                </div>
                <div class="col-md-6">
                    <label class="form-label">Исполнитель</label>
                    <InputText @bind-Value="_model.AssignedExecutor" Class="form-control" />
                </div>
                <div class="col-md-6">
                    <label class="form-label">Плановая дата завершения</label>
                    <InputDate @bind-Value="_model.EstimatedCompletionDate" Class="form-control" />
                </div>
                @if (_isEdit)
                {
                    <div class="col-md-6">
                        <label class="form-label">ОТК (Принял)</label>
                        <InputText @bind-Value="_model.QualityInspector" Class="form-control" />
                    </div>
                    <div class="col-md-6">
                        <label class="form-label">Место хранения</label>
                        <InputText @bind-Value="_model.StorageLocation" Class="form-control" />
                    </div>
                }
            </div>
        </ModalBody>
        <ModalFooter>
            <Button Color="ButtonColor.Secondary" DataDismiss="ModalDismiss.Reason.Cancel">Отмена</Button>
            <Button Type="ButtonType.Submit" Color="ButtonColor.Primary">@_btnText</Button>
        </ModalFooter>
    </EditForm>
</Modal>

@code {
    Modal? _modal;
    string _title = "Новая лодка"; string _btnText = "Создать"; bool _isEdit = false;
    CreateBoatDto _model = new(); // Create/Update DTO совместимы по полям
    
    [Parameter] public List<Model> Models { get; set; } = new();
    [Parameter] public List<Color> Colors { get; set; } = new();
    [Parameter] public EventCallback<CreateBoatDto> OnValidSubmit { get; set; }

    public void Show(BoatDetailDto? boat = null)
    {
        _isEdit = boat != null;
        _title = _isEdit ? $"Редактирование: {boat!.Vin}" : "Новая лодка";
        _btnText = _isEdit ? "Сохранить" : "Создать";
        
        _model = new CreateBoatDto
        {
            Vin = boat?.Vin ?? "", Number = boat?.Number,
            ModelId = boat?.ModelName != null ? Models.First(m => m.Name == boat.ModelName).Id : 0,
            ColorId = boat?.ColorName != null ? Colors.First(c => c.Name == boat.ColorName).Id : 0,
            WorkOrderNumber = boat?.WorkOrderNumber,
            ActualCargoSize = boat?.ActualCargoSize,
            AssignedExecutor = boat?.AssignedExecutor,
            EstimatedCompletionDate = boat?.EstimatedCompletionDate
        };
        _modal?.Show();
    }
    
    void HandleSubmit() => OnValidSubmit.InvokeAsync(_model);
    public void Hide() => _modal?.Hide();
}