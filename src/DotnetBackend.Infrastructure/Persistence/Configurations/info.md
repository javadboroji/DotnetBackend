# HasPrecision
builder.Property(x => x.Price)
    .IsRequired()
    // HasPrecision مستقل از نوع دیتابیس (Database-Agnostic) است.
    // فقط "۱۸ رقم با ۲ رقم اعشار" را تعریف می‌کنیم و EF Core
    // آن را به نوع داده مناسب هر دیتابیس ترجمه می‌کند
    // (مثلاً در SQL Server به decimal(18,2)).
    .HasPrecision(18, 2);
# DeleteBehavior.Restrict
اجازه نمی‌دهد دسته‌بندی‌ای که محصول دارد، به‌صورت فیزیکی حذف شود.

# hasIndex 
ایندکس مثل فهرست انتهای کتاب است. وقتی کاربری می‌خواهد نقشی را بر اساس Name جستجو کند، دیتابیس مجبور نیست کل جدول را بگردد و سریع‌تر نتیجه را پیدا می‌کند. این باعث افزایش چشمگیر سرعت جستجو می‌شود
# Migration
dotnet ef migrations add AddIdentityEntities --project src/DotnetBackend.Infrastructure --startup-project src/DotnetBackend.Api --output-dir Persistence/Migrations

dotnet ef database update --project src/DotnetBackend.Infrastructure --startup-project src/DotnetBackend.Api
# isuue
 -refresh-token
 -cancel token
 -louck use