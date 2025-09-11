

namespace CarStatisticsApp.DTO
{
    using System;
    using System.Collections.Generic;

    using System.Text.Json;
    using System.Text.Json.Serialization;
    using System.Globalization;

    public partial class TableInfo
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("text")]
        public string Text { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("unit")]
        public string Unit { get; set; }

        [JsonPropertyName("suppressedDataValue")]
        [JsonConverter(typeof(ParseStringConverter))]
        public long SuppressedDataValue { get; set; }

        [JsonPropertyName("updated")]
        public DateTimeOffset Updated { get; set; }

        [JsonPropertyName("active")]
        public bool Active { get; set; }

        [JsonPropertyName("contacts")]
        public List<Contact> Contacts { get; set; }

        [JsonPropertyName("documentation")]
        public Documentation Documentation { get; set; }

        [JsonPropertyName("footnote")]
        public Footnote Footnote { get; set; }

        [JsonPropertyName("variables")]
        public List<Variable> Variables { get; set; }
    }

    public partial class Contact
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("phone")]
        public string Phone { get; set; }

        [JsonPropertyName("mail")]
        public string Mail { get; set; }
    }

    public partial class Documentation
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        [JsonPropertyName("url")]
        public Uri Url { get; set; }
    }

    public partial class Footnote
    {
        [JsonPropertyName("text")]
        public string Text { get; set; }

        [JsonPropertyName("mandatory")]
        public bool Mandatory { get; set; }
    }

    public partial class Variable
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("text")]
        public string Text { get; set; }

        [JsonPropertyName("elimination")]
        public bool Elimination { get; set; }

        [JsonPropertyName("time")]
        public bool Time { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [JsonPropertyName("map")]
        public string Map { get; set; }

        [JsonPropertyName("values")]
        public List<Value> Values { get; set; }
    }

    public partial class Value
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("text")]
        public string Text { get; set; }
    }
}