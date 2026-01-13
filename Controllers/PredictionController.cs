using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using Irimia_Madalina_Lab4_BAMI; // Namespace-ul principal al proiectului Lab 4

namespace Irimia_Madalina_Lab4_BAMI.Controllers
{
    public class PredictionController : Controller
    {
        [HttpGet]
        public IActionResult PredictDuration()
        {
            return View();
        }

        [HttpPost]
        public IActionResult PredictDuration(DurationPredictionModel.ModelInput input)
        {
            // Folosește noul model creat pentru durată
            var result = DurationPredictionModel.Predict(input);

            // Salvăm rezultatul pentru a-l afișa în View
            ViewBag.Duration = result.Score; // Score va fi timpul în secunde

            return View(input);
        }
    }
}