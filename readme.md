## the workflow of EF Core's queries
When a query is executed, EF Core first transforms the query into proper SQL. 
It takes a few very fast passes in memory to do that. 
Internally, EF Core does hash queries and reuses them to avoid repeating that effort for that application instance. 
Then EF Core opens the connection using the connection string and provider information and executes the SQL command in the database. 
then translate those rows and columns of data back into the relevant objects. We refer to this as materializing the results.


Query Workflow
Express and execute the query -> EF Core reads model, works with provider to work out SQL -> Sends SQL to database
-> receives tabular results(rows) -> EF Core materializes objects from rows -> Adds tracking details to DbContext instance


EF Core parameterized queries prevents SQL injection attacks by ensuring that user input is treated as data, 
not executable code.But we need to make sure when EF COre does parameterized queries and when it doesn't.

•	大多数 LINQ-to-Entities 查询中的变量/常量会被转成参数：EF Core 把可变数据（方法参数、局部变量、表达式中的常量）从 SQL 文本中抽离出来，生成占位符和对应 SQL 参数，从而防止注入并复用执行计划。
•	原始 SQL（Raw SQL）如果使用不当不会参数化：FromSqlRaw / ExecuteSqlRaw 接受原始字符串，不会对插入的值自动参数化；使用字符串拼接会有注入风险。使用 FromSqlInterpolated / ExecuteSqlInterpolated 则会把插值值转为参数。
•	某些表达式会扩展为多个参数或被内联：例如集合用于 Contains 时会扩展为若干参数（每个元素一个参数）；对非常大的集合可能导致参数数量问题。某些上下文相关的静态信息（列名、表名、SQL 函数）不是参数化的。
•	跟踪（tracking）与否不影响参数化；参数化与查询缓存（query caching）相互配合，EF Core 缓存带参数占位符的查询结构。
•   hard coded value也不会参数化




``` c# 
// 良好：LINQ 查询中的变量会被参数化
int minAge = 18;
var q = dbContext.Users.Where(u => u.Age > minAge).ToList();

// 原始 SQL - 不安全（不会自动参数化）
string name = userInput;
var bad = dbContext.Users.FromSqlRaw($"SELECT * FROM Users WHERE Name = '{name}'").ToList();

// 原始 SQL - 安全（插值版会参数化）
var good = dbContext.Users.FromSqlInterpolated($"SELECT * FROM Users WHERE Name = {name}").ToList();

```

常见“gotchas”与建议
•	不要使用字符串拼接或 FromSqlRaw 拼接用户输入。改用插值版本或显式参数。
•	大量元素的 Contains(list) 会产生很多参数，可能导致 SQL 参数数量限制或性能问题。可考虑：
•	把数据先放入临时表或表值参数（TVP，SQL Server）。
•	分批查询或把过滤移到数据库侧的联接操作。
•	一些表达式（例如动态构造列名、动态 ORDER BY）不能参数化 —— 这些必须通过白名单或构建受控 SQL 片段来防止注入。
•	注意 Provider 行为差异：不同数据库提供者（SQL Server、Postgres、Sqlite）在某些边界行为上可能不同（如 IN 列表如何展开、是否支持 TVP）。
•	日志观察：启用 EF Core SQL 日志可以看到生成的 SQL 与参数，便于验证是否参数化。

DbContext
represents a session with the database and can be used to query and save instances of your entities.

DbContext.ChangeTracker
manages a collection of entity instances and tracks changes made to them so that the correct updates 
can be sent to the database when SaveChanges is called.

EntityEntry
state info for each entity being tracked by the ChangeTracker.includes info about the entity's current and original values,
as well as its state (Added, Modified, Deleted, Unchanged, Detached).

Entities
in-memory objects with key (identity) properties that the DbContext is aware of.
DbContext
contains EntityEntry objects with reference pointers to in-memory objects.


Tracking and Saving Workflow
EF Core creates tracking object for each entity ---> DbContext maintains EntityEntries --> On SaveChanges(DbContext updates State for tracked entities,
Works with provider to compose SQL statements,Executes statements on database
)
--> Returns Affected & new PKs --> Update entity PKs and FKs --> Resets state info


How DbContext Discovers about Changes
DBContext.ChangeTracker.DetectChanges()
Reads each object being tracked and updates state details in EntityEntry
DbContext.SaveChanges()
Always calls DetectChanges() before saving to ensure all changes are captured.

DbContext tracks changes to entities in three ways:
1. Snapshot Change Tracking (default): EF Core takes a snapshot of the original values when the entity is queried or attached.
   When SaveChanges is called, it compares the current values to the original values to detect changes.
2. Notification-based Change Tracking: Entities implement interfaces like INotifyPropertyChanged to notify EF Core of changes.
3. Explicitly Calling Methods: Developers can explicitly call methods like DbContext.Entry(entity).State = EntityState.Modified to mark an entity as modified.

the entities are just plain objects and donot communicate their changes to the DbContext, but the context does have its references to 
each of those entities and detect changes is able to go and read the values and determine their state.

the context isn't limited to focusing on one type of change at a time or even one type at a time.


update untracking entity, how many ways to do that?
There are several ways to update an untracked entity in Entity Framework Core:
1. Attach and Modify State:
   You can attach the untracked entity to the DbContext and then set its state to Modified.
   ```csharp
   var entity = new YourEntity { Id = existingId, PropertyToUpdate = newValue };
   dbContext.Attach(entity);
   dbContext.Entry(entity).State = EntityState.Modified;
   dbContext.SaveChanges();
   ```
2. Update Method:
   You can use the Update method, which attaches the entity and marks it as Modified in one step.
   ```csharp
   var entity = new YourEntity { Id = existingId, PropertyToUpdate = newValue };
   dbContext.Update(entity);
   dbContext.SaveChanges();
   ```
3. Raw SQL:
   You can execute a raw SQL command to update the entity directly in the database.
   ```csharp
   dbContext.Database.ExecuteSqlRaw("UPDATE YourEntities SET PropertyToUpdate = {0} WHERE Id = {1}", newValue, existingId);
   ```
4. Find and Update:
   If you have the primary key, you can find the entity first, then update its properties.
   ```csharp
   var entity = dbContext.YourEntities.Find(existingId);
   if (entity != null)
   {
	   entity.PropertyToUpdate = newValue;
	   dbContext.SaveChanges();
   }
   ```
DbContext is scoped, once leave the scope, the tracking info is lost.

 The Update command has no way to know what got updated, so it tells the ChangeTracker that every field is modified, it mat has 
 some performance implications if you have a large number of fields.

 Update isnot typically needed when object is tracked, because the ChangeTracker is already aware of the changes.

 update and add and remove are important for untracked objects
 
 your app logic will need to know when to call update, add or remove.


 deleting without querying
1. Fake object with key property filled in --> Attach to DbContext --> Mark state as Deleted --> SaveChanges()
2. stored procedure via raw SQL for untracked data
3. soft delete via global query filters
4. Bulk delete, ExecuteDelete() for untracked data in EF Core 7+


we can also use the range methods directly on the DbContext. 
In addition to the benefit of the DbContext methods enabling you to write generic code, 
the DbContextRange method also allows you to pass in various types at once, so it doesn't have to be a list of authors. 
It can be a mix of types, authors, books, widgets, contacts, whatever.
The context can discover what each type is and create the appropriate EntityEntry object. 


ExecuteUpdate
Set a simple value
[Query].ExecuteUpdate(e => e.SetProperty(p => p.PropertyName, p => newValue));
Set a value based on a property
[Query].ExecuteUpdate(e => e.SetProperty(p => p.PropertyName, p => p.PropertyName + 1));

Execute means Do it Now
1. executes right away
2. does not interact with CHangeTracker
3. returns # of rows affacted

One bit of very important advice is that you should not use these two methods when the Change Tracker is involved with the same objects.
If you use these methods to update or delete objects that are already being tracked, the Change Tracker will have no idea about it and 
chaos may ensue in your application.


EF Core needs to comprehend the DB schema
1. build sql from LINQ queries
2. materialize query results into objects
3. build sql to save data into database

 In order to do that, it has a comprehension about how the data model you've defined through DbContext 
 maps to the schema of the database, and it performs that logic at runtime by reading the DbContext and 
 using its own conventions combined with any additional custom mapping information that you've provided to it 
 to infer the schema of the database.

 DbContext + Conventional and custom mappings = Database schema

 Mapping knowledge can also be used to evolve the database schema.


 EF core Basic Migrations workflow
 Define/change Model -> Create a Migration file -> Apply migration to DB or script

 creating and executing migrations happens at design time


 EF Core tools depends on Ef core design, ef core design depends on EF core relational




 using migrations in visual studio when ef core is in a class library project
 1. install EF core tools package into executable project
 2. ensure the executable project is the startup ptoject
 3. set package manager console default project to class library project where EF Core is installed and the DbContext is defined.
 4. Run EF Core migration powerShell command in PMC
	
get-help entityframework

add-migration InitialCreate will create a migration class named InitialCreate

add-migration tasks for inital schema
1. read dbcontext and determine data model
2. create a migration file describing how to construct the database schema

add-migration tasks for model changes

read DbContext to determine data model and any seeding code --> compare data model to last migration model snapshot --> generate migration file to apply the deltas --> create updated snapshot file

maps strings to Non-Nullable Columns by default

some EF core Mapping conventions
1. Dbset name is the table name
2. class property name is the column name


applying migrations into a sql script
1. read migration file
2. generate sql
3. default displays sql in editor
4. use parameters to target file name etc

migration recommandations
development databse using update-database
production database using script-migration


what if database does not exist?
update-database
API's internal code will create the database before executing migration code
script-migration
you must create the database before executing the script


modelBuilder.Entity<EntityType>().HasData(parameters)
specify Seed data with ModelBuilder HasData method in OnModelCreating
provide all non-nullable parameters including keys and foreign keys
HasData will get translated into migrations
insert will get interpreted into SQL
Data  will get inserted during migration are executed

seeding with hasData will not cover all use cases for seeding


use cases for seeding wirth HasData
1. mostly static seed data that rarely changes
2. sole means of seeding
3. no dependency on anything else in the database
4. provide test data with a consistent starting point
5. hasdata will also be recognized and applied by EnsureCreated()

update-database knew to only apply the latest migrarion, that is because part of the update-database logic is to check the migration history table in the database to see which migrations have already been applied.

 the default behavior of script migration when we have more than one migration file. Script migration scripted out all of the logic from all of the migrations, so if you're going to use scripting, keep in mind what scenarios this makes sense for, for example, testing where you might be starting with a fresh database each time.
 
 ``` bash
 script-migration -idempotent
 script-migration -from Initial -to SeedAuthors
 script-migration -output "C:\migrations\migrationScript.sql"
 script-migration initial

```

  The smartest option in my opinion is to use the idempotent parameter, which is ‑idempotent. This will generate SQL that checks to make sure something doesn't exist before it creates it, and it does this by checking which migrations are listed in the migration history table. The script wraps each command in an IF NOT EXISTS statement checking for the particular migration in the history table.
  
. There is one other facet of scripting I want to be sure you're aware of. Looking at the detailed help for script migrations, notice that two of its parameters are from and to. Both of these arguments have defaults. From defaults to  the very beginning, and it doesn't matter what you named that migration, I just happen to name it an initial. If you run script migration without those parameters and without leveraging the idempotent parameter, your script will attempt to create all of the tables from scratch, and that of course, can be problematic if you've already got some of those tables in the database, but if you want to control it, from can be a little confusing. It doesn't mean the first migration you want to run, in other words, the seed authors. What it means is what starting point are you working from? So you would specify the latest migration that was run, so that means my from should be my migration called initial. When I use initial as my argument, then the script only has whatever logic came after initial, in my case, the seed author logic.

we use migrations to create a database from a DbContext and classes.It's also possible to create a DbContext and classes from an existing database. This is called reverse engineering, and EF Core provides a command for that called Scaffold-DbContext.Typically, this is a one-time operation that you do when you have an existing database and you want to create a code-based model for it. You can also use it to refresh your model if the database schema changes outside of EF Core.

Scaffolding is able to discover tables and views in the database and create entities from them. At some point, EF Core will support updating the model with database changes, but that's not yet possible with EF Core 8. Also with a current version, it's not easy to begin by reverse engineering an existing database and then migrate the database with model changes, so I'll provide a link in the resources to a blog post by Christos Matskas that explains how to make sure you can use migrations after creating your model from an existing database

updating model when database changes is not currently supported in EF Core 8.transition to migration is not pretty

``` bash
scaffold-DbContext "connectionString" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context "YourDbContextName" -Force
Scaffold-DbContext "Data Source = (localdb)\ProjectModels; Initial Catalog = PubDatabaseEF; Integrated Security = True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context "PubDbContext" -Force
```
Scaffold-DbContext
 -Connection: The connection string to the database.
 -Provider: The EF Core provider to use (e.g., Microsoft.EntityFrameworkCore.SqlServer).
 -OutputDir: The directory where the generated model classes will be placed.
 -Context: The name of the generated DbContext class.
 -Force: Overwrites existing files in the output directory.
```


dotnet ef dbcontext scaffold "connectionString" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context "YourDbContextName" -Force
```
how EF core determines mappings to DB
- conventions
  default assumptions: 
   - class name to table name
   - property name to column name
   - property type to column type
- data annotations
   - apply in entity
   - attributes applied to classes and properties
   ``` c#
      [Column("MainTitle")]
      public string Title { get; set; }
   ```
- Fluent API
   - apply in DbContext.OnModelCreating
   ``` c#
      modelBuilder.Entity<Book>()
          .Property(b => b.Title)
          .HasColumnName("MainTitle");
   ```
# scaffolding
1. scaffolded classes are a stake in the ground to get you started
2. you can refactor to incorporate your business logic
3. be cautious about re-scaffolding as it will overwrite changes
4. consider using partial classes to extend functionality without modifying generated code
5. there is a lot of flexibility and even other tools













