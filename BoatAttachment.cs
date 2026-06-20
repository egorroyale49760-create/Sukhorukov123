@inject ReferenceDataService RefService

<Card><CardHeader>Порядок статусов (Drag & Drop для изменения SortOrder)</CardHeader><CardBody>
    <p class="text-muted small">Перетаскивайте строки. Порядок определяет логику перехода "Вперед".</p>
    <Table Class="table-sm" Id="statusSortTable">
        <thead><tr><th>#</th><th>Название</th><th>Порядок</th><th>Финальный?</th></tr></thead>
        <tbody>
            @foreach (var s in Items.OrderBy(x => x.SortOrder))
            { <tr data-id="@s.Id"><td>@s.Id</td><td>@s.Name</td><td>@s.SortOrder</td><td>@(s.IsFinal ? "Да" : "Нет")</td></tr> }
        </tbody>
    </Table>
    <Button Color="ButtonColor.Primary" @onclick="SaveOrder">Сохранить порядок</Button>
</CardBody></Card>

@code {
    [Parameter] public List<Status> Items { get; set; } = new();
    [Parameter] public EventCallback<Dictionary<int, int>> OnUpdateOrder { get; set; }

    async Task SaveOrder()
    {
        // В реальности читаем порядок из DOM через JS Interop
        // Здесь заглушка: сохраняем текущий порядок списка
        var map = Items.OrderBy(x => x.SortOrder).Select((s, i) => new { s.Id, Order = i + 1 }).ToDictionary(x => x.Id, x => x.Order);
        await OnUpdateOrder.InvokeAsync(map);
    }
}