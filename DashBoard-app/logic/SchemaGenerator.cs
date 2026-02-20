using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class SchemaGenerator
{
    public JObject GenerateCustomSchema(string json, Dictionary<string, object> config)
    {
        var parsedJson = JObject.Parse(json);
        return new JObject
        {
            ["type"] = "object",
            ["properties"] = BuildSchemaProperties(parsedJson, "", config)
        };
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
                JObject fieldSchema = new JObject
                {
                    ["type"] = new JArray("string", "null"),
                    ["mapping"] = currentPath
                };

                // Apply config values
                //fieldSchema["minLength"] = Convert.ToInt32(config["minLength"]);
                //fieldSchema["maxLength"] = Convert.ToInt32(config["maxLength"]);
                fieldSchema["PII"] = Convert.ToBoolean(config["PII"]);
                fieldSchema["inputmode"] = config["inputmode"]?.ToString();
                fieldSchema["inheritedProp"] = config["inheritedProp"]?.ToString();
                fieldSchema["inheritedEntity"] = config["inheritedEntity"]?.ToString();
                fieldSchema["inheritedEntityRefProp"] = config["inheritedEntityRefProp"]?.ToString();
                fieldSchema["staticValue"] = config["staticValue"]?.ToString();

                properties[prop.Name] = fieldSchema;
            }
        }

        return properties;
    }

}
