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
                var schema = JsonSchema.FromSampleJson(jsonInput);
                var schemaJson = schema.ToJson();
                return Json(new { success = true, schema = schemaJson.ToString() });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }



















    }

}
