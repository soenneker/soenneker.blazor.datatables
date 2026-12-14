using System.Runtime.CompilerServices;
using Soenneker.DataTables.Dtos.ServerSideRequest;
using Soenneker.DataTables.Dtos.ServerResponse;
using Soenneker.Blazor.DataTables.Options;
using System.Text.Json.Serialization.Metadata;
using System.Text.Json.Serialization;
using System.Text.Json;
using System;

namespace Soenneker.Blazor.DataTables;

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, ReadCommentHandling = JsonCommentHandling.Skip, UseStringEnumConverter = true)]
[JsonSerializable(typeof(DataTableOptions))]
[JsonSerializable(typeof(DataTableServerSideRequest))]
[JsonSerializable(typeof(DataTableServerResponse))]
[JsonSerializable(typeof(object))]
[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(bool))]
[JsonSerializable(typeof(int))]
[JsonSerializable(typeof(long))]
[JsonSerializable(typeof(double))]
[JsonSerializable(typeof(decimal))]
[JsonSerializable(typeof(float))]
[JsonSerializable(typeof(System.Text.Json.JsonElement))]
[JsonSerializable(typeof(System.Collections.Generic.Dictionary<string, object?>))]
[JsonSerializable(typeof(System.Collections.Generic.List<object?>))]
[JsonSerializable(typeof(string[]))]
[JsonSerializable(typeof(object[]))]
internal partial class LibraryJsonContext : JsonSerializerContext
{
    internal static JsonTypeInfo<T> Get<T>() =>
        (JsonTypeInfo<T>)(Default.GetTypeInfo(typeof(T)) ?? throw new NotSupportedException($"No generated JSON metadata for {typeof(T)}."));

    private static readonly ConditionalWeakTable<JsonSerializerContext, JsonSerializerOptions> _optionsByContext = new();

    internal static JsonSerializerOptions WithContext(JsonSerializerContext? additionalContext) =>
        additionalContext is null ? Default.Options : _optionsByContext.GetValue(additionalContext, CreateOptions);

    private static JsonSerializerOptions CreateOptions(JsonSerializerContext additionalContext)
    {
        JsonSerializerOptions defaults = Default.Options;
        var options = new JsonSerializerOptions(defaults)
        {
            TypeInfoResolver = JsonTypeInfoResolver.Combine(defaults.TypeInfoResolver!, additionalContext)
        };
        options.MakeReadOnly();
        return options;
    }
}
