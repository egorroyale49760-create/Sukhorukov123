@inject NavigationManager Nav
@inject SignInManager<ApplicationUser> SignInManager
@inject IAuthorizationService Auth

<nav class="navbar navbar-expand-lg navbar-dark bg-primary">
    <div class="container-fluid">
        <NavLink Class="navbar-brand" Href="/">🚤 Boat Production</NavLink>
        <button class="navbar-toggler" @onclick="ToggleNavMenu"><span class="navbar-toggler-icon"></span></button>
        <div class="@NavMenuCssClass navbar-collapse">
            <ul class="navbar-nav ms-auto">
                <li class="nav-item"><NavLink Class="nav-link" Href="/boats" Match="NavLinkMatch.Prefix">📋 Журнал лодок</NavLink></li>
                <li class="nav-item"><NavLink Class="nav-link" Href="/dashboard" Match="NavLinkMatch.All">📊 Дашборд</NavLink></li>

                @if ((await Auth.AuthorizeAsync(User, "Administrator")).Succeeded)
                {
                    <li class="nav-item dropdown">
                        <a class="nav-link dropdown-toggle" data-bs-toggle="dropdown">⚙️ Админка</a>
                        <ul class="dropdown-menu dropdown-menu-end">
                            <li><NavLink Class="dropdown-item" Href="/admin/references">Справочники</NavLink></li>
                            <li><NavLink Class="dropdown-item" Href="/admin/users">Пользователи</NavLink></li>
                            <li><NavLink Class="dropdown-item" Href="/admin/import">Импорт CSV</NavLink></li>
                        </ul>
                    </li>
                }

                <li class="nav-item dropdown">
                    <a class="nav-link dropdown-toggle" data-bs-toggle="dropdown">@User.Identity?.Name</a>
                    <ul class="dropdown-menu dropdown-menu-end">
                        <li><form action="/logout" method="post"><button class="dropdown-item" type="submit">Выход</button></form></li>
                    </ul>
                </li>
            </ul>
        </div>
    </div>
</nav>

@code {
    bool _collapse = true; string NavMenuCssClass => _collapse ? "collapse" : "collapse show";
    void ToggleNavMenu() => _collapse = !_collapse;
}