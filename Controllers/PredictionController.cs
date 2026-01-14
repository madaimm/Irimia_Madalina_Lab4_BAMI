using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using Irimia_Madalina_Lab4_BAMI; // Namespace-ul tău principal

namespace Irimia_Madalina_Lab4_BAMI.Controllers
{
    public class PredictionController : Controller
    {
        // Metoda pentru afișarea paginii
        [HttpGet]
        public IActionResult Price()
        {
            return View();
        }

        // Metoda pentru procesarea formularului (aici se face predicția)
        [HttpPost]
        public IActionResult Price(PricePredictionModel.ModelInput input)
        {
            // Verificăm dacă regulile de [Range] din ModelInput sunt respectate
            if (!ModelState.IsValid)
            {
                return View(input);
            }

            // Realizăm predicția folosind modelul ML.NET
            var result = PricePredictionModel.Predict(input);

            // Trimitem rezultatul către View
            ViewBag.Price = result.Score;

            return View(input);
        }
    }
}