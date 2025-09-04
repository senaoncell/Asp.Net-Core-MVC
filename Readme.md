<h3>Project Scheme</h3>
<img src="StoreApp\wwwroot\images\ProjectScheme.png" alt="" width="300" height="400">
<br/>
<br/>

```
cd MVC
dotnet new sln -o Store 
dotnet new web -f net8.0 -o .\Store\StoreApp
dotnet sln .\Store\ add .\Store\StoreApp
```

### Entities
```
cd .\Store\
dotnet new classlib -f net8.0 -o Entities
dotnet sln .\Store.sln add .\Entities\
dotnet add .\StoreApp\ reference .\Entities\
dotnet add .\Entities\ package Microsoft.AspNetCore.Identity.EntityFrameworkCore --version 8.0.0
```

### Repositories
```
cd .\Store\
dotnet new classlib -f net8.0 -o Repositories
dotnet sln .\Store.sln add .\Repositories\
dotnet add .\StoreApp\ reference .\Repositories\
dotnet add .\Repositories\ reference .\Entities\

dotnet add .\Repositories\ package Microsoft.EntityFrameworkCore --version 8.0.0
dotnet add .\Repositories\ package Microsoft.EntityFrameworkCore.Sqlite --version 8.0.0
dotnet add .\Repositories\ package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.0
```
### Services
```
cd .\Store\
dotnet new classlib -f net8.0 -o Services
dotnet sln .\Store.sln add .\Services\
dotnet add .\StoreApp\ reference .\Services\
dotnet add .\Services\ reference .\Entities\
dotnet add .\Services\ reference .\Repositories\

dotnet add .\Services\ package AutoMapper.Extensions.Microsoft.DependencyInjection
```
### Presentation
```
cd .\Store\
dotnet new classlib -f net8.0 -o Presentation
dotnet sln .\Store.sln add .\Presentation\
dotnet add .\StoreApp\ reference .\Presentation\
dotnet add .\Presentation\ reference .\Services\

dotnet add .\Presentation\ package Microsoft.AspNetCore.Mvc.Core
```
### Libman CLI
```
cd .\StoreApp\
dotnet tool install -g Microsoft.Web.LibraryManager.Cli
libman init -p cdnjs
libman install bootstrap -d wwwroot/lib/bootstrap
libman install font-awesome -d wwwroot/lib/font-awesome
libman install jquery -d wwwroot/lib/jquery
```

### StoreApp
```
cd .\StoreApp\
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.0
```

### Migrations
```
cd .\StoreApp\
dotnet tool install -g dotnet-ef
dotnet ef migrations add init
dotnet ef database update

dotnet ef database drop
del .\Migrations\
dotnet ef migrations add init
dotnet ef database update
```

### SQL
```
cd MVC
sqlite3 ProductDb.db
.show  .tables  .mode box  .quit
select*from Products;

NOT: The project was initially created with sqlite and later converted to mssql.
```

<h3>Project Web Pages</h3>
<img src="StoreApp\wwwroot\images\ProductCard.png" alt="">
<br/>
<img src="StoreApp\wwwroot\images\Card.png" alt="">
<br/>
<img src="StoreApp\wwwroot\images\Login.png" alt="">
<br/>
<img src="StoreApp\wwwroot\images\Product.png" alt="">
<br/>
<img src="StoreApp\wwwroot\images\User.png" alt="">
<br/>
<img src="StoreApp\wwwroot\images\Dashboard.png" alt="">