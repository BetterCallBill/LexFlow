# Chapter 1 — Q&A Notes / 问答笔记

> **English:** Questions asked while learning, with answers. Each answer has simple English first, then Chinese. Code is shown once.
>
> **中文：** 学习过程中提出的问题与解答。每个回答先是简单英文，然后是中文。代码只出现一次。

**Contents / 目录**

1. [Q1. What is `sealed`? / `sealed` 是什么？](#q1-what-is-sealed--sealed-是什么)
2. [Q2. What is `record`? How is it different from `class`? / `record` 和 `class` 的区别](#q2-what-is-record-how-is-it-different-from-class--record-和-class-的区别)
3. [Q3. How do I read a value from `IOptions<T>`? / 如何从 `IOptions<T>` 读值](#q3-how-do-i-read-a-value-from-ioptionst--如何从-ioptionst-读值)
4. [Q4. Is `options.Value` unboxing? / `options.Value` 是 unboxing 吗？](#q4-is-optionsvalue-unboxing--optionsvalue-是-unboxing-吗)
5. [Q5. Why inject `TimeProvider` instead of `DateTime.UtcNow`? / 为什么注入 `TimeProvider`？](#q5-why-inject-timeprovider-instead-of-datetimeutcnow--为什么注入-timeprovider)
6. [Q6. Unit test vs integration test / Unit test 与 integration test 的区别](#q6-unit-test-vs-integration-test--unit-test-与-integration-test-的区别)

---

## Q1. What is `sealed`? / `sealed` 是什么？

```csharp
public sealed class AppInfoService { }
public class MyService : AppInfoService { }   // ❌ compile error CS0509
```

**English**

`sealed` means **no other class can inherit from this class**.

**JS/TS comparison:** JS/TS has no keyword for this. Any class can be `extends`-ed. (`Object.freeze` is a different thing: it freezes the properties of one object, it does not stop inheritance.)

**Why make classes `sealed` by default:**

- **Shows your intent:** this class was not designed to be inherited. To reuse it, use composition or an interface.
- **Safety:** nobody can change its behaviour by inheriting and overriding methods.
- **Small speed gain:** the JIT compiler knows there are no subclasses, so it can call methods directly (devirtualization).
- The built-in analyzer rule **CA1852** suggests sealing internal types that have no subclasses.

> Rule of thumb: make a class `sealed` unless you plan for it to be inherited.

**中文**

`sealed` 表示这个类**不能被继承**（见上面的代码）。

**JS/TS 对比：** JS/TS 没有直接对应的语法，任何 class 都可以 `extends`。`Object.freeze` 是另一回事：它冻结的是对象实例的属性，不是继承关系。

**为什么默认加 `sealed`：**

- **表达设计意图**：这个类不是为继承设计的。想复用请用 composition 或 interface。
- **安全**：别人无法通过继承 + override 改变它的行为。
- **少量性能收益**：JIT 知道没有子类，可以 devirtualize 方法调用。
- 内置 analyzer **CA1852** 会建议把没有子类的 internal 类型标为 `sealed`。

> 经验法则：除非明确要被继承，否则默认 `sealed`。

---

## Q2. What is `record`? How is it different from `class`? / `record` 和 `class` 的区别

### Main difference: equality / 核心区别：相等性

```csharp
public class PersonClass { public string Name { get; init; } = ""; }
public record PersonRecord(string Name);

var c1 = new PersonClass { Name = "Ann" };
var c2 = new PersonClass { Name = "Ann" };
Console.WriteLine(c1 == c2);   // False — class compares references (same object?)

var r1 = new PersonRecord("Ann");
var r2 = new PersonRecord("Ann");
Console.WriteLine(r1 == r2);   // True  — record compares values (all properties equal?)
```

**English**

- A **class** compares **references** by default: two objects are equal only if they are the *same object*.
- A **record** compares **values**: two records are equal if all their properties are equal.
- **JS analogy:** a class is like `{a: 1} === {a: 1}` → `false`. A record is like comparing by content, similar to lodash `isEqual`.

**中文**

- **class** 默认比较**引用**：只有是同一个对象时才相等。
- **record** 比较**值**：所有属性都相等就相等。
- **JS 类比：** class ≈ `{a: 1} === {a: 1}` → `false`；record ≈ 按内容比较，类似 lodash 的 `isEqual`。

### What a positional record generates for you / Positional record 自动生成的内容

**English**

From one line, `public record PersonRecord(string Name);`, the compiler generates:

| Generated | Meaning |
|---|---|
| Constructor `PersonRecord(string name)` | |
| `public string Name { get; init; }` | `init` = can only be set when the object is created; read-only after that (like TS `readonly`) |
| `Equals` / `GetHashCode` / `==` | Compare by value |
| `ToString()` | Prints `PersonRecord { Name = Ann }` (a class only prints its type name) |
| `with` expression | `var r3 = r1 with { Name = "Bob" };` copies and changes one property (like JS `{ ...r1, name: "Bob" }`) |
| `Deconstruct` | `var (name) = r1;` |

Note: a `record` is **still a reference type** (stored on the heap). For a value type, use `record struct`.

**中文**

`public record PersonRecord(string Name);` 一行，编译器会自动生成：

| 生成内容 | 说明 |
|---|---|
| 构造函数 `PersonRecord(string name)` | |
| `public string Name { get; init; }` | `init`：只能在创建时赋值，之后不可变（≈ TS `readonly`） |
| `Equals` / `GetHashCode` / `==` | 按值比较 |
| `ToString()` | 输出 `PersonRecord { Name = Ann }`（class 默认只输出类型名） |
| `with` 表达式 | `var r3 = r1 with { Name = "Bob" };` 复制并修改（≈ JS `{ ...r1, name: "Bob" }`） |
| `Deconstruct` | `var (name) = r1;` |

注意：`record` 默认**仍是引用类型**（分配在 heap 上）。需要值类型时用 `record struct`。

### When to use which / 何时使用

**English**

| Use `record` | Use `class` |
|---|---|
| DTOs, API request/response contracts (e.g. `AppInfoDto`, `HealthResponse`) | Objects with an identity whose state changes |
| Value objects, e.g. `Money(decimal Amount, string Currency)` | **EF Core entities** (e.g. `Matter` in Chapter 2) |
| Immutable data containers | Services (e.g. `AppInfoService`) |

**中文**

| 用 `record` | 用 `class` |
|---|---|
| DTO、API request/response contracts（如 `AppInfoDto`、`HealthResponse`） | 有身份（identity）、状态会变化的对象 |
| Value objects，如 `Money(decimal Amount, string Currency)` | **EF Core entities**（如 Chapter 2 的 `Matter`） |
| 不可变数据载体 | Services（如 `AppInfoService`） |

### `record` (record class) vs `record struct`: when and why / 何时用、为什么

```csharp
public record Address(string Street, string City);               // record class: reference type
public readonly record struct Coordinate(double Lat, double Lng); // value type, immutable
```

**English**

C# has four options. Think of two questions: *Is it a reference type or a value type?* and *Does `==` compare references or values?*

| | Reference type (on the heap, passed by reference) | Value type (on the stack / inline, copied on assignment) |
|---|---|---|
| **Reference equality** (default) | `class` | — |
| **Value equality** | `record` / `record class` | `record struct` / `readonly record struct` |
| (A plain `struct` also uses value equality, but its default `Equals` uses reflection, which is slow.) | | `struct` |

**Key differences:**

| Aspect | `record` (class) | `record struct` |
|---|---|---|
| Memory | Allocated on the heap; cleaned up by the GC | No heap allocation (stored inline as a local variable or field) |
| Assignment / passing to a method | Copies the **reference** (both variables point to the same object) | Copies the **whole value** (each assignment makes a copy) |
| Can be `null` | Yes (`Address? a = null`) | No — unless written as `Coordinate?` (`Nullable<Coordinate>`) |
| Default value | `null` | `default` = all fields at their default (e.g. `new Coordinate()` → `(0, 0)`). **You cannot block this.** |
| Inheritance | Records can inherit from records | No inheritance (can implement interfaces) |
| Positional properties | `{ get; init; }` — **immutable** | `{ get; set; }` — **mutable!** Add `readonly` to make it immutable |
| Cast to `object` / interface | No extra cost | **Boxing** happens (a heap allocation) |

> ⚠️ Trap: in `record struct Point(int X, int Y)` the properties **can be changed**. You almost always want `readonly record struct`.

**When to use `record` (class) — the default choice:**

- DTOs, API contracts, command/query objects (e.g. `AppInfoDto`, `CreateMatterRequest`).
- Larger data (many fields, collections or strings).
- When you need `null` to mean "no value", or need inheritance.
- **Why:** simple rules, cheap to copy (only the reference is copied), and no `default`/boxing traps.

**When to use `readonly record struct` — only with a clear reason:**

- **Small, simple values:** usually 2–3 basic fields, about 16 bytes or less (Microsoft design guideline). Examples: `Coordinate(double Lat, double Lng)`, `DateRange(DateOnly Start, DateOnly End)`, a strongly typed ID `MatterId(Guid Value)`.
- **Created in large numbers and thrown away quickly:** in a hot path or a big collection it avoids thousands of heap allocations and reduces GC pressure.
- **As a `Dictionary` / `HashSet` key:** value equality plus a fast, compiler-generated `GetHashCode`.
- **Why:** speed (no allocation), and it really *is* "just a value", like `int` or `DateTime`.

**When NOT to use `record struct`:**

- Many or large fields: every assignment and method call copies the whole value, which becomes slower.
- When `default` makes no business sense: e.g. `default(Money)` would have `Currency = null`, skipping the checks in your constructor.
- When it is often used as `object` or an interface: boxing removes the speed benefit.

**JS/TS comparison:** JS has no user-defined value types. Objects are always passed by reference; only primitives (`number`, `string`, `boolean`) are passed by value. Think of `readonly record struct` as **"a primitive you define yourself"**.

**Choices in this project:**

| Type | Choice | Reason |
|---|---|---|
| `AppInfoDto`, `HealthResponse` | `sealed record` | DTOs sent to the client, not in a hot path — the default choice is fine |
| `Matter`, `MatterTask` (Ch2) | `class` | EF Core entities: they have an identity and need change tracking |
| Strongly typed IDs (optional enhancement) | `readonly record struct` | Small, immutable, compared often |

**中文**

C# 有 4 种组合，可以沿两个维度理解：**引用类型还是值类型？** 以及 **`==` 比较引用还是值？**（见上面英文部分的第一张表）。

**关键行为差异：**

| 方面 | `record`（class） | `record struct` |
|---|---|---|
| 内存 | heap 分配，由 GC 回收 | 无 heap 分配（作为局部变量或字段内联存储） |
| 赋值 / 传参 | 复制**引用**（两个变量指向同一对象） | 复制**整个值**（每次赋值都是一份拷贝） |
| 可以为 `null` | 可以（`Address? a = null`） | 不可以，除非写成 `Coordinate?`（即 `Nullable<Coordinate>`） |
| 默认值 | `null` | `default` = 所有字段为默认值（如 `new Coordinate()` → `(0, 0)`），**无法禁止** |
| 继承 | 支持 record 之间的继承 | 不支持继承（可以实现 interface） |
| Positional 属性 | `{ get; init; }`，**不可变** | `{ get; set; }`，**可变！** 需加 `readonly` 才不可变 |
| 转为 `object` / interface | 无额外开销 | 会发生 **boxing**（装箱，产生 heap 分配） |

> ⚠️ 陷阱：`record struct Point(int X, int Y)` 的属性是**可变的**。几乎总是应该写 `readonly record struct`。

**何时用 `record`（class）——默认选择：**

- DTO、API contracts、命令/查询对象（如 `AppInfoDto`、`CreateMatterRequest`）。
- 数据较大（多个字段、包含集合或字符串）。
- 需要用 `null` 表示"没有值"，或需要继承 / 多态。
- **为什么**：语义简单，复制成本低（只复制引用），不会遇到 `default` 和 boxing 的陷阱。

**何时用 `readonly record struct`——有明确理由时：**

- **小而简单**的值：通常只有 2–3 个基础类型字段，总大小约 16 字节以内（Microsoft 设计指南）。例：`Coordinate`、`DateRange`、强类型 ID `MatterId(Guid Value)`。
- **大量创建、生命周期很短**：在热路径（hot path）或大型集合中，避免成千上万次 heap 分配，降低 GC 压力。
- 作为 `Dictionary` / `HashSet` 的 key：值相等 + 编译器生成的高效 `GetHashCode`。
- **为什么**：性能（无分配），并且语义上它本来就是"一个值"，像 `int`、`DateTime` 一样。

**何时不要用 `record struct`：**

- 字段多、体积大：每次传参和赋值都要复制整个值，反而更慢。
- `default` 值没有业务意义：比如 `default(Money)` 的 `Currency = null`，会绕过构造函数中的校验。
- 需要频繁当作 `object` / interface 使用：boxing 会抵消性能优势。

**JS/TS 对比：** JS 没有用户自定义的值类型；对象永远按引用传递，只有 primitive（`number`、`string`、`boolean`）按值传递。`readonly record struct` 可以理解为**"你自己定义的一个 primitive"**。

**本项目中的选择：**

| 类型 | 选择 | 原因 |
|---|---|---|
| `AppInfoDto`、`HealthResponse` | `sealed record` | DTO，序列化后发给客户端，不在热路径上，默认选择即可 |
| `Matter`、`MatterTask`（Ch2） | `class` | EF Core entity，有身份并且需要 change tracking |
| 强类型 ID（可选增强） | `readonly record struct` | 小、不可变、频繁比较 |

### Interview point / 面试点

**Q: Why should EF Core entities not be records? / 为什么 EF Core entity 不建议用 record？**

**English:** An entity's equality should be based on its **identity** (`Id`), not on all its field values. Also, EF Core's change tracking needs to track and **change the same instance**. A record's value equality and immutability clash with this: two different database rows that happen to have the same field values would count as "equal".

**中文：** Entity 的相等性应基于身份（`Id`），而不是所有字段的值。而且 EF Core 的 change tracking 需要追踪并**修改同一个实例**。record 的值相等和不可变性与这种工作方式冲突：两个不同的数据库行，如果字段恰好相同，会被判定为"相等"。

---

## Q3. How do I read a value from `IOptions<T>`? / 如何从 `IOptions<T>` 读值

```text
IOptions<AppInfoOptions>      ← the injected wrapper / 注入进来的包装
   └─ .Value                  ← the AppInfoOptions instance (already bound from config) / 已绑定好的配置对象
        ├─ .ApplicationName
        ├─ .Version
        └─ .EnvironmentLabel
```

Example (unrelated to the exercise) / 示例（与练习无关）：

```csharp
public sealed class SmtpOptions
{
    public string Host { get; init; } = "";
    public int Port { get; init; }
}

public sealed class EmailSender(IOptions<SmtpOptions> smtpOptions)
{
    public string Describe()
    {
        var smtp = smtpOptions.Value;          // ① open the wrapper, get SmtpOptions
        return $"{smtp.Host}:{smtp.Port}";     // ② read the properties
    }
}
```

**English**

`IOptions<T>` is a **wrapper**. The real configuration object is on its `.Value` property. Step 1: get `.Value`. Step 2: read the properties you need.

**Why the extra `.Value` step?**

- The object is created, bound to configuration and validated only when `.Value` is read (lazy).
- This extra layer lets the framework offer variants with different behaviour:

| Interface | Lifetime | Behaviour |
|---|---|---|
| `IOptions<T>` | Singleton | Value does not change after startup |
| `IOptionsSnapshot<T>` | Scoped | Re-read for each request; supports live config changes |
| `IOptionsMonitor<T>` | Singleton | Reads the latest value and can listen for changes (`OnChange`) |

**Common mistakes:**

| Wrong code | Result |
|---|---|
| `options.ToString()` / `options.Value.ToString()` | Returns the type name `"LexFlow.Application.Options.AppInfoOptions"`, not the config values (a class's default `ToString()`) |
| `options.ApplicationName` | Compile error: `IOptions<T>` has no such property — use `.Value` first |
| A hard-coded `""` instead of the config value | The test fails, and the value can no longer be changed by appsettings or environment variables |

**中文**

`IOptions<T>` 是一个**包装**，真正的配置对象在它的 `.Value` 属性上。第一步：拿到 `.Value`；第二步：读取需要的属性。

**为什么要多一层 `.Value`？**

- 读取 `.Value` 时才会创建对象、绑定配置、执行校验（lazy）。
- 这一层抽象让框架可以提供不同行为的变体：

| 接口 | Lifetime | 行为 |
|---|---|---|
| `IOptions<T>` | Singleton | 启动后值不变 |
| `IOptionsSnapshot<T>` | Scoped | 每个请求重新读取，支持配置热更新 |
| `IOptionsMonitor<T>` | Singleton | 可读取最新值并监听变化（`OnChange`） |

**常见错误：**

| 错误写法 | 结果 |
|---|---|
| `options.ToString()` / `options.Value.ToString()` | 得到类型名 `"LexFlow.Application.Options.AppInfoOptions"`，不是配置值（class 默认的 `ToString()`） |
| `options.ApplicationName` | 编译错误：`IOptions<T>` 本身没有这个属性，要先 `.Value` |
| 用硬编码 `""` 代替配置值 | 测试失败，且配置无法再通过 appsettings / 环境变量改变 |

---

## Q4. Is `options.Value` unboxing? / `options.Value` 是 unboxing 吗？

```csharp
int n = 42;
object o = n;      // boxing: allocate a new object on the heap and copy 42 into it
int m = (int)o;    // unboxing: check the type, then copy the value back out
```

```csharp
ArrayList list = new(); list.Add(1);    // elements are object → the int is boxed (.NET 1.x style)
List<int> list2 = new(); list2.Add(1);  // generic → no boxing
```

**English**

**No.** The "wrapper" in Q3 is a design idea (an extra layer). It has nothing to do with boxing.

**What boxing/unboxing really is:** it only happens when converting between a **value type** and `object` / an interface. Both must be true: ① one side is a value type (`int`, `struct`, `record struct`); ② the other side is `object` or an interface.

**Why `options.Value` is not unboxing:**

- `AppInfoOptions` is a **class** (a reference type). It already lives on the heap.
- `.Value` is a normal **property access**. It returns a reference to the same object: no conversion, no copy, no allocation.
- `IOptions<T>` is declared with `where T : class`, so `T` must be a reference type. Boxing is impossible here.

**Related: generics avoid boxing.** Because `IOptions<T>` is generic, the type of `options.Value` is already `AppInfoOptions` — no cast is needed.

| | `IOptions<T>.Value` | Boxing / unboxing |
|---|---|---|
| What it is | A design-level layer (wrapper) | A runtime conversion between value type and reference type |
| Purpose | Lazy binding, validation, Snapshot/Monitor variants | Let a value type be used as `object` / an interface |
| Cost | One property access | Heap allocation + copy (boxing); type check + copy (unboxing) |

**Interview point:** boxing performance problems usually come from: putting value types into non-generic collections; casting a struct to an interface; passing value types to string formatting (much improved in modern .NET). Fixes: use generics, and generic constraints with `readonly record struct`.

**中文**

**不是。** Q3 里的"包装"只是比喻，指一个设计上的间接层，和 boxing 无关。

**Boxing / unboxing 的定义：** 只发生在**值类型** ↔ `object` / interface 之间的转换。两个条件必须同时满足：① 一侧是值类型（`int`、`struct`、`record struct`）；② 另一侧是 `object` 或 interface。

**为什么 `options.Value` 不是 unboxing：**

- `AppInfoOptions` 是 **class**（引用类型），本来就在 heap 上。
- `.Value` 只是普通的**属性访问**，返回指向同一对象的引用：没有类型转换、没有复制、没有分配。
- `IOptions<T>` 的定义带有约束 `where T : class`，`T` 必须是引用类型，所以这里不可能出现 boxing。

**相关点：泛型避免 boxing。** 因为是泛型，`options.Value` 的静态类型直接就是 `AppInfoOptions`，不需要强制转换。

| | `IOptions<T>.Value` | Boxing / unboxing |
|---|---|---|
| 本质 | 设计上的间接层（wrapper） | 运行时值类型 ↔ 引用类型的转换 |
| 目的 | 延迟绑定、校验、Snapshot/Monitor 变体 | 让值类型可以被当作 `object` / interface 使用 |
| 开销 | 一次属性访问 | heap 分配 + 复制（boxing）；类型检查 + 复制（unboxing） |

**面试点：** boxing 的性能问题通常出现在：把值类型放进非泛型集合；把 struct 转成 interface；在字符串格式化中传入值类型（新版 .NET 已大量优化）。解决方法：使用泛型，以及泛型约束 + `readonly record struct`。

---

## Q5. Why inject `TimeProvider` instead of `DateTime.UtcNow`? / 为什么注入 `TimeProvider`？

```text
DateTime.UtcNow / DateTimeOffset.UtcNow
   → hidden dependency, hard-wired to the system clock / 隐藏依赖，硬编码到系统时钟
   → different result on every run / 每次运行结果不同
   → a test cannot check "returned time == a known value" / 测试无法断言确定的时间

TimeProvider (injected / 注入)
   → explicit dependency, visible in the constructor / 显式依赖，写在构造函数里
   → production: TimeProvider.System (real clock) / 生产环境：真实时钟
   → tests: FixedTimeProvider (fixed clock) / 测试：固定时钟
```

**English**

- Switching to `DateTimeOffset.UtcNow` does **not** fix the problem. The only difference between it and `DateTime.UtcNow` is the **return type** (`DateTimeOffset` includes a time-zone offset).
- The real problem is that both are **static calls** that read the system clock directly. The caller cannot control them.
- With an injected `TimeProvider`, production code uses the real clock, and tests pass in a clock that always returns the same time. So the test can check the exact value.
- **Why it matters later:** Chapter 6 checks whether a deadline is overdue (`dueDate < now`). To test "due yesterday → overdue" and "due tomorrow → not overdue", you must control "now". Otherwise the tests are impossible to write, or they pass and fail at random (**flaky tests**).
- **JS comparison:** in JS you would use `vi.useFakeTimers()` / `vi.setSystemTime()` to replace `Date` globally. C# makes time an **explicit, injected dependency** instead of changing global state.

**Try it (2 minutes):** temporarily replace `timeProvider.GetUtcNow()` with `DateTimeOffset.UtcNow`, run `dotnet test`, read the error in `AppInfoServiceTests` and the new build warning, then change it back.

**中文**

- 换成 `DateTimeOffset.UtcNow` **不能**解决问题。它和 `DateTime.UtcNow` 的区别只是**返回类型**（`DateTimeOffset` 带时区偏移）。
- 真正的问题是：两者都是 **static 调用**，直接读系统时钟，调用方无法控制。
- 注入 `TimeProvider` 后，生产环境用真实时钟，测试传入一个固定时间的时钟，于是测试可以断言确切的值。
- **对后面的意义：** Chapter 6 要判断 deadline 是否 overdue（`dueDate < now`）。要测试"昨天到期 → overdue"和"明天到期 → 不 overdue"，必须能控制 now，否则测试写不出来，或者时好时坏（**flaky test**）。
- **JS 对比：** JS 里会用 `vi.useFakeTimers()` / `vi.setSystemTime()` 全局"劫持" `Date`；C# 则把时间作为一个**显式依赖注入**，而不是修改全局状态。

**动手验证（2 分钟）：** 临时把 `timeProvider.GetUtcNow()` 改成 `DateTimeOffset.UtcNow`，运行 `dotnet test`，看 `AppInfoServiceTests` 的报错和 build 时新出现的 warning，然后改回来。

---

## Q6. Unit test vs integration test / Unit test 与 integration test 的区别

**English**

| | `AppInfoServiceTests` (unit test) | `AppInfoEndpointTests` (integration test) |
|---|---|---|
| How the object under test is created | You `new` it yourself and pass dependencies by hand (`Options.Create(...)`, `FixedTimeProvider`) | `WebApplicationFactory` **runs the real `Program.cs`** |
| DI container | None | The real container, with the registrations from `Program.cs` |
| Configuration | Values written in the test | The real `appsettings.json` (that's why it can check for `"LexFlow"`) |
| HTTP | None | Yes, through an in-memory **TestServer** — no real network port, not Kestrel |
| What it checks | Is this class's **logic** correct? | Is the **wiring** correct: DI registration, routing, middleware, JSON serialization (camelCase) |
| Speed / finding the cause of a failure | Fast; failures point to the exact problem | Slower; a failure can come from any layer |

**Connection to Q5:** `AppInfoEndpointTests` uses the real `TimeProvider.System`, so it can only check that `serverTimeUtc` **exists**, not its exact value. Only the unit test can check the exact time. The two kinds of test complement each other.

**中文**

| | `AppInfoServiceTests`（unit test） | `AppInfoEndpointTests`（integration test） |
|---|---|---|
| 被测对象如何创建 | 你自己 `new`，依赖也是手动传入（`Options.Create(...)`、`FixedTimeProvider`） | `WebApplicationFactory` **运行真正的 `Program.cs`** |
| DI 容器 | 不存在 | 真实容器，用的是 `Program.cs` 里的注册 |
| 配置 | 测试里写死的值 | 真实的 `appsettings.json`（所以能断言 `"LexFlow"`） |
| HTTP | 没有 | 有，但走的是内存中的 **TestServer**——不打开真实端口，不是 Kestrel |
| 验证什么 | 这个类的**逻辑**是否正确 | **wiring** 是否正确：DI 注册、路由、middleware、JSON 序列化（camelCase） |
| 速度 / 失败定位 | 快，失败时定位精确 | 较慢，失败可能来自任何一层 |

**和 Q5 的联系：** `AppInfoEndpointTests` 用的是真实的 `TimeProvider.System`，所以它只能断言 `serverTimeUtc` **存在**，不能断言具体值；确切的时间值只有 unit test 能验证。两种测试互补。

---

## Q7. Why should the controller depend on `IAppInfoService`, not `AppInfoService`? / 为什么 Controller 要依赖 `IAppInfoService` 而不是 `AppInfoService`？

**English**

**What happened in Exercise 3:** the controller asked for `AppInfoService`, but `Program.cs` registered only `IAppInfoService`. The DI container works like a dictionary: the **key** is the registered type. `AppInfoService` was not a key, so the container threw `InvalidOperationException: Unable to resolve service for type ...` and the request returned **500**. The compiler could not catch it, because DI resolves services **at runtime**.

**Why depend on the interface:**

1. **Testability** — a test can pass a fake `IAppInfoService` to the controller.
2. **Loose coupling** — the controller knows the contract (what), not the implementation (how).
3. **Swap implementations without touching callers** — change one line in `Program.cs`, for example a cached version or a decorator that adds logging.
4. **Dependency Inversion Principle (the "D" in SOLID)** — high-level code (HTTP) and low-level code (the service) both depend on an abstraction.
5. **Layer boundaries** — the Api only needs `Application.Interfaces`. Only `Program.cs` (the composition root) knows the concrete class, so `AppInfoService` could even become `internal`.
6. **Smaller blast radius** — changes inside the implementation (new constructor dependencies, private helpers) do not affect the controller.

**Nuance (interview point):** an interface with only one implementation is sometimes called "ceremony". In .NET it is still the common default: mocking libraries can only fake interfaces or `virtual` members, and it keeps the layer boundary clear. Skip interfaces for simple value types and DTOs.

**中文**

**Exercise 3 中发生了什么：** Controller 请求的是 `AppInfoService`，但 `Program.cs` 只注册了 `IAppInfoService`。DI 容器就像一本字典，**key** 是注册的类型。`AppInfoService` 不是 key，所以容器抛出 `InvalidOperationException: Unable to resolve service for type ...`，请求返回 **500**。编译器发现不了这个问题，因为 DI 是在**运行时**解析服务的。

**为什么要依赖接口：**

1. **可测试性**——测试可以给 Controller 传入一个假的 `IAppInfoService`。
2. **松耦合**——Controller 只知道契约（做什么），不知道实现（怎么做）。
3. **替换实现时不用改调用方**——只改 `Program.cs` 的一行，比如换成带缓存的版本，或加一个记录日志的 decorator。
4. **依赖倒置原则（SOLID 中的 "D"）**——高层代码（HTTP）和低层代码（service）都依赖抽象。
5. **分层边界**——Api 只需要 `Application.Interfaces`。只有 `Program.cs`（composition root）知道具体类，所以 `AppInfoService` 甚至可以改成 `internal`。
6. **影响范围更小**——实现内部的改动（新增构造函数依赖、私有方法）不会影响 Controller。

**细节（面试点）：** 只有一个实现的接口有时被批评为"形式主义"。但在 .NET 中它仍是常见默认做法：mock 库只能伪造 interface 或 `virtual` 成员，而且它让分层边界更清晰。简单的值类型和 DTO 不需要接口。

---

## Q8. What does `Promise<AppInfo>` mean? / `Promise<AppInfo>` 是什么写法？

**English**

It is a TypeScript **generic**. `Promise` is the container; `AppInfo` is the type of the value you get when the promise resolves.

```ts
function getAppInfo(signal?: AbortSignal): Promise<AppInfo>
const info = await getAppInfo()   // info is typed as AppInfo
```

| TypeScript | C# |
|---|---|
| `Promise<AppInfo>` | `Task<AppInfoDto>` |
| `Promise<void>` | `Task` |
| `async function f(): Promise<T>` | `async Task<T> FAsync()` |
| `Array<T>` / `T[]` | `List<T>` |

**Difference:** TypeScript types exist only at compile time and are erased at runtime. C# generics still exist at runtime. So `as T` in `getJson<T>` is only a promise to the compiler. Nothing checks at runtime that the JSON really matches `AppInfo`. Chapter 5 adds runtime validation with Zod.

**中文**

这是 TypeScript 的**泛型（generic）**。`Promise` 是容器，`AppInfo` 是这个 Promise 完成后得到的值的类型。上表是它和 C# 的对应关系。

**区别：** TypeScript 的类型只在编译期存在，运行时会被擦除；C# 的泛型在运行时仍然存在。所以 `getJson<T>` 里的 `as T` 只是对编译器的承诺，运行时没有任何东西检查 JSON 是否真的符合 `AppInfo`。Chapter 5 会用 Zod 做运行时校验。

---

## Q9. What is `getJson` and why use it? / `getJson` 是什么？为什么用？

**English**

`getJson<T>` in `frontend/src/api/http.ts` is a shared wrapper around `fetch`. It does three things every GET needs:

1. Sends the request with `Accept: application/json` and the `signal`.
2. **Checks `response.ok`.** `fetch()` rejects only on network failure. HTTP 404/500 still **resolve**, so without this check an error response would be treated as data.
3. Throws an `ApiError` with the `status` on failure; otherwise parses the JSON and returns it as `T`.

**Why:** one place for HTTP and error handling (DRY). Adding auth headers, logging or a base URL later means changing one file. API functions such as `getAppInfo` only say which endpoint to call and which type comes back. This is the same split as Controller (HTTP) vs Service (logic). It is similar to `HttpClient` + `EnsureSuccessStatusCode()` in C#.

**中文**

`frontend/src/api/http.ts` 中的 `getJson<T>` 是一个共享的 `fetch` 封装，做了每个 GET 都需要的三件事：

1. 发请求，带上 `Accept: application/json` 和 `signal`。
2. **检查 `response.ok`。** `fetch()` 只在网络失败时 reject。HTTP 404/500 仍然会 **resolve**，不检查的话，错误响应会被当成数据。
3. 失败时抛出带 `status` 的 `ApiError`；成功时解析 JSON 并作为 `T` 返回。

**为什么：** HTTP 和错误处理只放在一个地方（DRY）。以后加认证 header、日志或 base URL，只改这一个文件。`getAppInfo` 这样的 API 函数只负责"调哪个 endpoint、返回什么类型"。这和 Controller（HTTP）与 Service（逻辑）的分工一样，也类似 C# 中的 `HttpClient` + `EnsureSuccessStatusCode()`。

---

## Q10. What is `signal` and why use it? / `signal` 是什么？为什么用？

**English**

`signal` is an **`AbortSignal`**. It lets you **cancel a request that is still running**.

- `AbortController` is the remote control: you call `controller.abort()`.
- `controller.signal` is the signal you pass to `fetch`. When aborted, `fetch` stops and rejects with an `AbortError`.

```ts
const controller = new AbortController()
fetch('/api/x', { signal: controller.signal })
controller.abort()    // the request stops; the promise rejects with AbortError
```

**Why in React:** a component can unmount before the response arrives (the user navigates away, or StrictMode mounts → unmounts → mounts in development). Without cancelling, you waste network and server work, and a late old response can overwrite newer state (a race condition). `HealthStatusCard.tsx` creates the controller inside `useEffect` and calls `controller.abort()` in the cleanup function.

| JavaScript | C# |
|---|---|
| `AbortController` | `CancellationTokenSource` |
| `AbortSignal` | `CancellationToken` |
| `controller.abort()` | `cts.Cancel()` |
| rejects with `AbortError` | throws `OperationCanceledException` |

Same pattern on both sides: the creator holds the controller and **passes the signal all the way down** (component → `getAppInfo` → `getJson` → `fetch`; Controller → Service → EF Core). Do not drop it halfway. Chapter 4 goes deeper.

**中文**

`signal` 是 **`AbortSignal`**，用来**取消一个还在进行中的请求**。

- `AbortController` 是"遥控器"：你调用 `controller.abort()`。
- `controller.signal` 是传给 `fetch` 的"信号"。被 abort 后，`fetch` 停止并以 `AbortError` reject。

**为什么在 React 中需要：** 组件可能在响应返回之前就卸载了（用户切换页面，或开发模式下 StrictMode 执行 mount → unmount → mount）。不取消的话，会浪费网络和服务器资源，而且晚到的旧响应可能覆盖较新的 state（race condition）。`HealthStatusCard.tsx` 在 `useEffect` 中创建 controller，并在 cleanup 函数中调用 `controller.abort()`。

上表是它和 C# 的对应关系。两边的模式相同：创建者持有"遥控器"，并把信号**一路传下去**（组件 → `getAppInfo` → `getJson` → `fetch`；Controller → Service → EF Core）。不要在中间断掉。Chapter 4 会深入讲解。

---

## Q11. What is DRY? / 什么是 DRY？

**English**

**DRY = Don't Repeat Yourself** (from *The Pragmatic Programmer*). Each piece of **knowledge** — a rule, some logic, a setting — should have **one source of truth** in the system.

- **In this project:** without `getJson`, every API function would repeat `fetch` + the `response.ok` check + JSON parsing. Ten endpoints would mean ten copies, and changing error handling would mean ten edits. Other examples: `AppInfoOptions.SectionName` (the config section name is defined once) and `Directory.Build.props` (shared build settings for every `.csproj`).
- **Common mistake (interview point):** DRY is about duplicated **knowledge**, not code that **looks** the same. If two pieces of code change for different reasons (for example, Matter validation vs Task validation), merging them creates the wrong coupling. The **Rule of Three** says to wait until the third copy before abstracting. A wrong abstraction is often worse than duplication.

**中文**

**DRY = Don't Repeat Yourself（不要重复自己）**，出自《The Pragmatic Programmer》。每一份**知识**——规则、逻辑、配置——在系统中应该只有**一个权威来源**。

- **本项目中的例子：** 没有 `getJson` 的话，每个 API 函数都要重复 `fetch` + `response.ok` 检查 + JSON 解析。10 个 endpoint 就有 10 份副本，改错误处理就要改 10 处。其他例子：`AppInfoOptions.SectionName`（配置节名字只定义一次）、`Directory.Build.props`（所有 `.csproj` 共享的构建设置）。
- **常见误区（面试点）：** DRY 针对的是**知识**重复，而不是代码**看起来**一样。如果两段代码改变的原因不同（比如 Matter 校验和 Task 校验），强行合并会造成错误的耦合。**Rule of Three**：同样的东西出现第三次再抽象。错误的抽象往往比重复更糟。

---

## Q12. Why check `controller.signal.aborted` in `catch`? / 为什么要在 `catch` 里判断 `controller.signal.aborted`？

**English**

**Mechanism:** the `useEffect` cleanup calls `controller.abort()`. Aborting makes the `fetch` promise **reject with an `AbortError`**, so the `catch` runs. Without the check, a request **we cancelled on purpose** is shown as a real error. The line means: "this failure came from my own cancel — ignore it."

**What you see without it (development):** StrictMode runs mount → unmount → mount:

```text
mount #1   → request A starts
unmount    → cleanup: abort A
mount #2   → request B starts
           → A rejects with AbortError → catch → setState(error)   ← the bug
           → B returns → setState(success)
```

The card **flashes an error** (e.g. `signal is aborted without reason`, wording depends on the browser), then shows the data. On a slow network the error stays visible longer. If B fails or is slow, the user sees a fake error. With effect dependencies (e.g. loading by `matterId` in Chapter 5), an old request's AbortError can overwrite the new matter's screen.

**Production:** no StrictMode double run, but navigating away still aborts. The component is gone, and React 18+ silently ignores the `setState`. StrictMode simply exposes the bug early.

**Try it:** comment out the line, set DevTools → Network to **Slow 4G**, reload, watch the error flash and the **canceled** request, then restore the line.

**中文**

**机制：** `useEffect` 的 cleanup 调用 `controller.abort()`。abort 会让 `fetch` 的 Promise **以 `AbortError` reject**，于是进入 `catch`。不加这个判断，**我们主动取消的请求**会被当成真正的错误显示。这行代码的意思是："这次失败是我自己取消造成的——忽略它。"

**删掉后会看到什么（开发模式）：** StrictMode 会执行 mount → unmount → mount（见上图）。卡片会**先闪一下错误**（如 `signal is aborted without reason`，文字因浏览器而异），然后显示数据。网络慢时错误停留更久。如果 B 失败或很慢，用户看到的就是一个假错误。effect 有依赖时（如 Chapter 5 按 `matterId` 加载），旧请求的 AbortError 可能覆盖新 matter 的界面。

**生产环境：** 没有 StrictMode 的双重执行，但离开页面时同样会 abort。组件已经卸载，React 18+ 会静默忽略这次 `setState`。StrictMode 只是把这个 bug 提前暴露出来。

**动手验证：** 注释掉这一行，DevTools → Network 设为 **Slow 4G**，刷新页面，观察闪过的错误和状态为 **canceled** 的请求，然后恢复这一行。

---

## Official documentation / 官方文档

- Options pattern: https://learn.microsoft.com/aspnet/core/fundamentals/configuration/options
- Records: https://learn.microsoft.com/dotnet/csharp/fundamentals/types/records
- Structure types (struct): https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/struct
- `sealed` modifier: https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/sealed
- Boxing and unboxing: https://learn.microsoft.com/dotnet/csharp/programming-guide/types/boxing-and-unboxing
- TimeProvider: https://learn.microsoft.com/dotnet/standard/datetime/timeprovider-overview
- Integration tests: https://learn.microsoft.com/aspnet/core/test/integration-tests
- Dependency injection (lifetimes, scope validation): https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection
- TypeScript generics: https://www.typescriptlang.org/docs/handbook/2/generics.html
- `fetch` and `response.ok`: https://developer.mozilla.org/docs/Web/API/Fetch_API/Using_Fetch
- `AbortController`: https://developer.mozilla.org/docs/Web/API/AbortController
