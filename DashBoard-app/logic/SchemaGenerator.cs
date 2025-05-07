using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class SchemaGenerator
{
    public JObject GenerateCustomSchema(string json, Dictionary<string, object> config)
    {
        var parsedJson = JObject.Parse(json);
        JObject schema = new JObject
        {
            ["type"] = "object",
            ["properties"] = BuildSchemaProperties(parsedJson, "", config)
        };
        return schema;
    }

    private JObject BuildSchemaProperties(JObject obj, string path, Dictionary<string, object> config)
    {
        JObject properties = new JObject();

        foreach (var prop in obj.Properties())
        {
            var value = prop.Value;
            string currentPath = string.IsNullOrEmpty(path) ? prop.Name : $"{path}.{prop.Name}";

            if (value.Type == JTokenType.Object)
            {
                JObject childObj = (JObject)value;
                var childProperties = BuildSchemaProperties(childObj, currentPath, config);

                properties[prop.Name] = new JObject
                {
                    ["type"] = "object",
                    ["properties"] = childProperties
                };
            }
            else
            {
                properties[prop.Name] = new JObject
                {
                    ["type"] = new JArray("string", "null"),
                    ["mapping"] = currentPath,
                    ["minLength"] = config.ContainsKey("minLength") ? Convert.ToInt32(config["minLength"]) : 1,
                    ["maxLength"] = config.ContainsKey("maxLength") ? Convert.ToInt32(config["maxLength"]) : 100,
                    ["PII"] = config.ContainsKey("PII") && Convert.ToBoolean(config["PII"]),
                    ["inputmode"] = config.ContainsKey("inputmode") ? config["inputmode"]?.ToString() : "manual",
                    ["inheritedProp"] = config.ContainsKey("inheritedProp") ? config["inheritedProp"]?.ToString() : "",
                    ["inheritedEntity"] = config.ContainsKey("inheritedEntity") ? config["inheritedEntity"]?.ToString() : "",
                    ["inheritedEntityRefProp"] = config.ContainsKey("inheritedEntityRefProp") ? config["inheritedEntityRefProp"]?.ToString() : "",
                    ["staticValue"] = config.ContainsKey("staticValue") ? config["staticValue"]?.ToString() : ""
                };
            }
        }

        return properties;
    }

}
