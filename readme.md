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