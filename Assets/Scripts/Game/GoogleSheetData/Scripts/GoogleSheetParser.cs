using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SimpleJSON;

namespace GoogleSheetData.Scripts
{
	public static class GoogleSheetParser
	{
		public static List<T> ParseSheetData<T>(string rawJson) where T : IGoogleSheetParsable, new()
		{
			int start = rawJson.IndexOf('{');
			int end = rawJson.LastIndexOf('}');
			if (start < 0 || end < start)
			{
				throw new FormatException("The Google Sheet response does not contain a JSON object.");
			}

			using var json = new JsonTextReader(new StringReader(rawJson.Substring(start, end - start + 1)));
			json.DateParseHandling = DateParseHandling.None;
			var response = JObject.Load(json);
			var rows = (JArray)response["table"]["rows"];
			var result = new List<T>();
			for (int index = 0; index < rows.Count; index++)
			{
				var row = new SheetNode(rows[index]);
				if (index == 0 && string.Equals(Cell(row, 0).Trim(), "Id", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}

				var record = new T();
				record.FromGoogleSheetRow(row);
				result.Add(record);
			}
			return result;
		}

		internal static string Cell(JSONNode row, int column)
		{
			return row["c"]?[column]?["v"]?.Value ?? string.Empty;
		}

		public static int ParseInt(string raw, int defaultValue = 0)
		{
			return int.TryParse(raw, out int value) ? value : defaultValue;
		}

		public static float ParseFloat(string raw, float defaultValue = 0f)
		{
			return float.TryParse(raw, out float value) ? value : defaultValue;
		}

		public static bool ParseBool(string raw, bool defaultValue = false)
		{
			return bool.TryParse(raw, out bool value) ? value : defaultValue;
		}

		public static TEnum ParseEnum<TEnum>(string raw, TEnum defaultValue = default) where TEnum : struct, Enum
		{
			return Enum.TryParse(raw, true, out TEnum value) ? value : defaultValue;
		}

		public static List<string> ParseList(string raw, char separator = ',', bool trim = true)
		{
			return ParseList(raw, value => value, separator, trim);
		}

		public static List<T> ParseList<T>(string raw, Func<string, T> converter, char separator = ',', bool trim = true)
		{
			var result = new List<T>();
			if (!string.IsNullOrEmpty(raw))
			{
				foreach (string value in raw.Split(separator))
				{
					result.Add(converter(trim ? value.Trim() : value));
				}
			}
			return result;
		}

		public static Dictionary<string, int> ParseDictionaryStringToInt(string raw, char pairSeparator = ',', char kvSeparator = ':')
		{
			var result = new Dictionary<string, int>();
			foreach (var (key, value) in ParsePairs(raw, pairSeparator, kvSeparator))
			{
				if (int.TryParse(value, out int number))
				{
					result[key] = number;
				}
			}
			return result;
		}

		public static Dictionary<string, string> ParseDictionaryStringToString(string raw, char pairSeparator = ',', char kvSeparator = ':')
		{
			return ParseDictionary(raw, key => key, value => value, pairSeparator, kvSeparator);
		}

		public static Dictionary<TKey, TValue> ParseDictionary<TKey, TValue>(string raw, Func<string, TKey> keyParser, Func<string, TValue> valueParser, char pairSeparator = ',', char kvSeparator = ':')
		{
			var result = new Dictionary<TKey, TValue>();
			foreach (var (key, value) in ParsePairs(raw, pairSeparator, kvSeparator))
			{
				result[keyParser(key)] = valueParser(value);
			}
			return result;
		}

		internal static IEnumerable<(string Key, string Value)> ParsePairs(string raw, char pairSeparator, char kvSeparator)
		{
			if (string.IsNullOrEmpty(raw))
			{
				yield break;
			}

			foreach (string pair in raw.Split(pairSeparator))
			{
				string[] fields = pair.Split(kvSeparator);
				if (fields.Length == 2)
				{
					yield return (fields[0].Trim(), fields[1].Trim());
				}
			}
		}

		private sealed class SheetNode : JSONObject
		{
			private readonly JToken token;

			public SheetNode(JToken token)
			{
				this.token = token;
			}

			public override JSONNode this[string key]
			{
				get => token is JObject obj && obj.TryGetValue(key, out JToken child) ? new SheetNode(child) : null;
			}

			public override JSONNode this[int index]
			{
				get => token is JArray array && index >= 0 && index < array.Count ? new SheetNode(array[index]) : null;
			}

			public override string Value
			{
				get => token.Type == JTokenType.Null
					? "null"
					: (token as JValue)?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
			}
		}
	}
}
