using Microsoft.AspNetCore.Mvc;
using NJsonSchema;
using NJsonSchema.Generation;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;



namespace DashBoard_app.Controllers
{
    public class JsonSchemaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GenerateSchema(string jsonInput, string config = "{}")
        {
            try
            {
                var configDict = JsonConvert.DeserializeObject<Dictionary<string, object>>(config);
                var generator = new SchemaGenerator();
                var schema = generator.GenerateCustomSchema(jsonInput, configDict);
                return Json(new { success = true, schema = schema.ToString(Formatting.Indented) });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }






















    }

}
