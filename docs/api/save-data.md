# SaveData

`SaveData` is responsible for storing and manipulating runtime variables used by NarrativeCore.

Variables are stored in a dictionary using string keys and string values. The class supports direct assignment, arithmetic operations, and conditional comparisons.

## Properties

### `Data`

```csharp
public Dictionary<string, string> Data { get; set; }
```

Stores all currently registered variables.

- **Type:** `Dictionary<string, string>`
- **Default:** Empty dictionary

Variables can be accessed directly through the dictionary.

```csharp
SaveData save = new SaveData();

save.Data["affection"] = "10";

Console.WriteLine(save.Data["affection"]); // 10
```

Direct dictionary access does not perform arithmetic operations or value validation.

## Methods

### `Update(Dictionary<string, string> newValues)`

```csharp
public void Update(Dictionary<string, string> newValues)
```

Updates multiple variables using the provided dictionary.

Each entry is processed individually through `Update(string key, string value)`.

**Parameters:**

| Parameter | Type | Description |
|---|---|---|
| `newValues` | `Dictionary<string, string>` | Dictionary containing the variables to update and their corresponding values. |

**Example:**

```csharp
SaveData save = new SaveData();

Dictionary<string, string> updates = new()
{
    { "affection", "10" },
    { "anger", "5" },
    { "playerName", "Alex" }
};

save.Update(updates);
```

### `Update(string key, string value)`

```csharp
public void Update(string key, string value)
```

Updates an individual variable.

The method supports three types of updates:

**1. Direct assignment**

If the supplied value is numeric, it replaces the existing value.

```csharp
save.Update("affection", "10");
```

**2. String assignment**

If the supplied value is not numeric and does not begin with an arithmetic operator, it is assigned directly.

```csharp
save.Update("playerName", "Alex");
save.Update("hasKey", "true");
```

**3. Arithmetic operations**

Values beginning with an arithmetic operator are interpreted as operations on the existing variable.

Supported operators:

| Operator | Operation | Example |
|---|---|---|
| `+` | Addition | `"+5"` |
| `-` | Subtraction | `"-3"` |
| `*` | Multiplication | `"*2"` |
| `/` | Division | `"/2"` |

For example:

```csharp
save.Update("affection", "10");
save.Update("affection", "+5");

Console.WriteLine(save.Data["affection"]); // 15
```

If a variable does not already exist, it is initialized to `"0"` before the update is processed.

**Parameters:**

| Parameter | Type | Description |
|---|---|---|
| `key` | `string` | Name of the variable to update. |
| `value` | `string` | New value or arithmetic operation to apply. |

**Exceptions and limitations:**

- Invalid arithmetic expressions are rejected without updating the variable.
- Arithmetic operations require the existing variable to contain a numeric value.
- Division by zero throws `DivideByZeroException`.
- Arithmetic operations use `double` values and invariant culture formatting.

### `Compare(string value)`

```csharp
public bool Compare(string value)
```

Evaluates a comparison expression using the stored variables and returns whether the expression is true.

The method supports numerical and string comparisons.

**Supported operators:**

| Operator | Description |
|---|---|
| `<` | Less than |
| `>` | Greater than |
| `<=` | Less than or equal to |
| `>=` | Greater than or equal to |
| `==` | Equal to |
| `!=` | Not equal to |

**Numerical comparisons**

When both operands can be interpreted as numbers, numerical comparison is performed.

```csharp
save.Update("affection", "15");

bool result = save.Compare("affection >= 10");
// true
```

**String comparisons**

When the operands are not both numeric, only equality and inequality comparisons are supported.

```csharp
save.Update("playerName", "Alex");

bool result = save.Compare("playerName == Alex");
// true
```

String comparisons are case-sensitive.

**Boolean-style conditions**

A variable can also be evaluated directly without a comparison operator.

```csharp
save.Update("hasKey", "true");

bool result = save.Compare("hasKey");
// true
```

This returns `true` only when the stored value is exactly `"true"`.

**Parameters:**

| Parameter | Type | Description |
|---|---|---|
| `value` | `string` | Comparison expression to evaluate. |

**Returns:**

- `true` if the expression evaluates to true.
- `false` if the expression evaluates to false.

**Exceptions:**

- `ArgumentException` is thrown if the expression is invalid.
- `ArgumentException` is thrown if a string comparison attempts to use an unsupported relational operator.

## Notes

- All stored values are represented as strings.
- Numerical operations use `double` precision.
- Numerical parsing and formatting use `CultureInfo.InvariantCulture`.
- Comparisons can reference either stored variable names or literal values.
- Missing variables used as comparison operands are treated as literal strings, not as initialized variables.
