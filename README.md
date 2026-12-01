# KZYHDotNetTraining

//DTO => Data Transfer Object(getter setter)


**AsNoTracking

"select * from tbl_blog"
select
both commit and uncommit datas

when someone is doing
update
insert
etc.

the select statement is waiting for the transaction to be completed.

we can use
"select * from tbl_blog with (nolock)"
to prevent this. but we'll not get real time data and not updated data.


*Oracle is unique, it only select commit datas
*That "With (nolock)" is called as no tracking in C#

-----

efcore database first(manual, auto)/ code first	// we don't do code first

dotnet ef dbcontext scaffold "Server=.;Database=DotNetTraining;User Id=sa;Password=sasa@123;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -o Models -c AppDbContext -t Tbl_Name -f


---
ASP .NET Core web API

https://localhost:3000/api/blog

CRUD
get		=>	read
post	=>	create
put		=>	update (update all datas)
patch	=>	update (update only some datas)
delete	=>	delete

blog list

Soft Delete

DeleteFlag = 1

IsDelete
IsActive=0/false

Request Model =>3
Response Model => success+ RespCode + Id
DTO(Data Transefer Object) => Database

