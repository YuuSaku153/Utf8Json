# Utf8Json

[English](#english) | [日本語 (Japanese)](#日本語)

---

## English

### Overview

**Utf8Json** is a high-performance, memory-efficient JSON parsing library for .NET that operates directly on UTF-8 encoded data. Unlike `System.Text.Json.JsonDocument`, Utf8Json minimizes memory allocations by avoiding unnecessary string copies during parsing.

### Key Features

#### 1. Memory Efficient
Utf8Json is more memory-efficient than `System.Text.Json.JsonDocument` because it does not create internal copies of JSON strings. This results in lower heap memory usage, especially when processing large JSON documents.

#### 2. Support for JSON Larger Than 2GB
Utf8Json can parse JSON documents that exceed 2GB in size, breaking through the limitations of traditional .NET string-based parsers.

#### 3. String Handling Limitations
While Utf8Json can handle JSON documents larger than 2GB, individual string values enclosed in double quotes (`""`) are limited to less than 2GB due to .NET's string length constraints.

#### 4. Multiple Top-Level JSON Values
Utf8Json supports parsing multiple whitespace-separated top-level JSON values in a single stream. Enable this feature using `Utf8JsonParserOptions.AllowMultipleValues`.

```csharp
using YuuSaku.Text;
using YuuSaku.Text.Utf8Json;

var options = new Utf8JsonParserOptions
{
	AllowMultipleValues = true
};

// Parse multiple JSON values separated by whitespace
var parser = new Utf8JsonParserContext(utf8JsonSequence, options);
while (parser.HasNextDocument)
{
	using var document = parser.Parse();
}
```

#### 5. Case-Insensitive Property Names
Property names can be referenced without regard to case sensitivity. Enable this feature using `Utf8JsonParserOptions.PropertyNameCaseInsensitive`.

```csharp
using YuuSaku.Text;
using YuuSaku.Text.Utf8Json;

var options = new Utf8JsonParserOptions
{
	PropertyNameCaseInsensitive = true
};

var parser = new Utf8JsonParserContext(utf8JsonSequence, options);
using var document = parser.Parse();

// Both "Name" and "name" will be found
var value = document.RootElement.GetProperty("name");
```

### Installation

```bash
dotnet add package YuuSaku.Text.Utf8Json
```

### Basic Usage

```csharp
using YuuSaku.Text;
using YuuSaku.Text.Utf8Json;

// Parse JSON data
var utf8Json = new Utf8StringSequence("{\"name\":\"John\",\"age\":30}");
var parser = new Utf8JsonParserContext(utf8Json, options);
using var document = parser.Parse();

// Access properties
var name = document.RootElement.GetProperty("name").GetString();
var age = document.RootElement.GetProperty("age").GetInt32();

// Dispose when done
document.Dispose();
```

### API Reference

#### Utf8JsonDocument
Represents a UTF-8 encoded JSON document that can be parsed and traversed.

- `RootElement`: Gets the root element of the JSON document.
- `PropertyNameCaseInsensitive`: Gets whether property names are case-insensitive.
- `Dispose()`: Releases the resources used by the document.

#### Utf8JsonParserOptions
Configuration options for parsing UTF-8 JSON documents.

- `AllowTrailingCommas`: Allow trailing commas in arrays and objects.
- `AllowReadingFromString`: Allow reading numerical values from string tokens.
- `AllowMultipleValues`: Allow multiple whitespace-separated top-level JSON values.
- `PropertyNameCaseInsensitive`: Enable case-insensitive property name comparison.
- `CommentHandling`: Control comment handling during parsing.
- `MaxDepth`: Set the maximum nesting depth (default: 128).

#### Utf8JsonElement
Represents a JSON element that can be enumerated and converted to various types.

- `[index]`: Get a element by index.
- `[name]`: Get a property by name.
- `GetProperty(name)`: Get a property by name.
- `GetInt32()`, `GetInt64()`, `GetDouble()`, etc.: Get numeric values.
- `GetString()`: Get string value.
- `GetBoolean()`: Get boolean value.
- `EnumerateArray()`: Enumerate array elements.
- `EnumerateObject()`: Enumerate object properties.

### Requirements

- .NET 10.0 or later
- `YuuSaku.Text.Utf8String` package (version 1.3.3 or later)

### License

This project is licensed under the MIT License.

---

## 日本語

### 概要

**Utf8Json** は、UTF-8 エンコードされたデータを直接操作する、高性能でメモリ効率の優れた .NET 用 JSON パースライブラリです。`System.Text.Json.JsonDocument` と異なり、Utf8Json はパース中に不要な文字列のコピーを作成しないため、メモリ割り当てを最小限に抑えます。

### 主な機能

#### 1. メモリ効率の良さ
Utf8Json は、内部で JSON 文字列のコピーを作成しないため、`System.Text.Json.JsonDocument` よりもメモリ効率に優れています。これにより、特に大規模な JSON ドキュメントを処理する際にヒープメモリの使用量を大幅に削減できます。

#### 2. 2GB を超える JSON のサポート
Utf8Json は、2GB を超えるサイズの JSON ドキュメントをパースすることができます。従来の .NET の文字列ベースのパースライブラリの制限を突破します。

#### 3. 文字列の扱いに関する制限
Utf8Json は 2GB を超える JSON ドキュメントを扱えますが、ダブルクォートで囲まれた個々の文字列値は、.NET の文字列長の制限により 2GB 未満までとなります。

#### 4. 複数のトップレベル JSON 値のサポート
Utf8Json は、1 つのストリームで空白で区切られた複数のトップレベル JSON 値のパースをサポートしています。この機能は `Utf8JsonParserOptions.AllowMultipleValues` を使用して有効にします。

```csharp
using YuuSaku.Text;
using YuuSaku.Text.Utf8Json;

var options = new Utf8JsonParserOptions
{
	AllowMultipleValues = true
};

// 空白で区切られた複数の JSON 値をパース
var parser = new Utf8JsonParserContext(utf8JsonSequence, options);
while (parser.HasNextDocument)
{
	using var document = parser.Parse();
}

```

#### 5. プロパティ名の大文字小文字を区別しない参照
プロパティ名は大文字小文字を区別せずに参照できます。この機能は `Utf8JsonParserOptions.PropertyNameCaseInsensitive` を使用して有効にします。

```csharp
using YuuSaku.Text;
using YuuSaku.Text.Utf8Json;

var options = new Utf8JsonParserOptions
{
	PropertyNameCaseInsensitive = true
};

var parser = new Utf8JsonParserContext(utf8JsonSequence, options);
using var document = parser.Parse();

// "Name" と "name" の両方が検索可能
var value = document.RootElement.GetProperty("name");
```

### インストール

```bash
dotnet add package YuuSaku.Text.Utf8Json
```

### 基本的な使い方

```csharp
using YuuSaku.Text;
using YuuSaku.Text.Utf8Json;

// JSON データをパース
var utf8Json = new Utf8StringSequence("{\"name\":\"John\",\"age\":30}");
var parser = new Utf8JsonParserContext(utf8Json, options);
using var document = parser.Parse();

// プロパティにアクセス
var name = document.RootElement.GetProperty("name").GetString();
var age = document.RootElement.GetProperty("age").GetInt32();

// 使用後は破棄
document.Dispose();
```

### API リファレンス

#### Utf8JsonDocument
パースとトラバースが可能な UTF-8 エンコードされた JSON ドキュメントを表します。

- `RootElement`: JSON ドキュメントのルート要素を取得します。
- `PropertyNameCaseInsensitive`: プロパティ名が大文字小文字を区別しないかどうかを取得します。
- `Dispose()`: ドキュメントが使用するリソースを解放します。

#### Utf8JsonParserOptions
UTF-8 JSON ドキュメントの解析用の設定オプションです。

- `AllowTrailingCommas`: 配列およびオブジェクトでの末尾のカンマを許可します。
- `AllowReadingFromString`: 文字列トークンから数値値を読み取ることを許可します。
- `AllowMultipleValues`: 空白で区切られた複数のトップレベル JSON 値を許可します。
- `PropertyNameCaseInsensitive`: プロパティ名の比較で大文字小文字を区別しないようにします。
- `CommentHandling`: 解析中のコメント処理を制御します。
- `MaxDepth`: 最大ネスト深度を設定します（デフォルト：128）。

#### Utf8JsonElement
列挙および各種型への変換が可能な JSON 要素を表します。

- `[index]`: インデックスで要素を取得します。
- `[name]`: 名前でプロパティを取得します。
- `GetProperty(name)`: 名前でプロパティを取得します。
- `GetInt32()`, `GetInt64()`, `GetDouble()`: 数値値を取得します。
- `GetString()`: 文字列値を取得します。
- `GetBoolean()`: 論理値を取得します。
- `EnumerateArray()`: 配列要素を列挙します。
- `EnumerateObject()`: オブジェクトのプロパティを列挙します。

### 要件

- .NET 10.0 以降
- `YuuSaku.Text.Utf8String` パッケージ（バージョン 1.3.3 以降）

### ライセンス

このプロジェクトは MIT ライセンスの下で提供されています。

---

## Comparison with System.Text.Json

| Feature                     | Utf8JsonDocument               | System.Text.Json.JsonDocument |
|-----------------------------|--------------------------------|-------------------------------|
| Memory Efficiency           | Higher (no string copies)      | Standard                      |
| Max JSON Size               | > 2GB                          | < 1.5GB                       |
| Max String Value Size       | < 2GB                          | < 1.5GB                       |
| Case-Insensitive Properties | ✅ Configurable                | ❌ Not supported             |

---

## Contributing

Contributions are welcome! Please feel free to submit pull requests or open issues.

---

## Author

Yuuya Sakurai
