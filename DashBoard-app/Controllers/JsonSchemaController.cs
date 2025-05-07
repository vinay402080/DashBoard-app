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
        public ActionResult GenerateSchema(string jsonInput)
        {
            try
            {
                var generator = new SchemaGenerator();
                var schema = generator.GenerateCustomSchema(jsonInput);
                var schemaJson = schema.ToString(Formatting.Indented);
                return Json(new { success = true, schema = schemaJson });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }




















    }

}
