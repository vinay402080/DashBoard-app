using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class SchemaGenerator
{
    public JObject GenerateCustomSchema(string json)
    {
        var parsedJson = JObject.Parse(json);
        JObject schema = new JObject
        {
            ["type"] = "object",
            ["properties"] = BuildSchemaProperties(parsedJson, "")
        };
        return schema;
    }

    private JObject BuildSchemaProperties(JObject obj, string path)
    {
        JObject properties = new JObject();

        foreach (var prop in obj.Properties())
        {
            var value = prop.Value;
            string currentPath = string.IsNullOrEmpty(path) ? prop.Name : $"{path}.{prop.Name}";

            if (value.Type == JTokenType.Object)
            {
                JObject childObj = (JObject)value;

                var childProperties = BuildSchemaProperties(childObj, currentPath);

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
                    ["minLength"] = 1,
                    ["maxLength"] = 100,
                    ["PII"] = false,
                    ["inputmode"] = "manual",
                    ["inheritedProp"] = "",
                    ["inheritedEntity"] = "",
                    ["inheritedEntityRefProp"] = "",
                    ["staticValue"] = ""
                };
            }
        }

        return properties;
    }
}
