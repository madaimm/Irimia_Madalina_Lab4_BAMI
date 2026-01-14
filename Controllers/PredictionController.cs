using Irimia_Madalina_Lab4_BAMI;
using Irimia_Madalina_Lab4_BAMI.Data;   // Necesar pentru AppDbContext
using Irimia_Madalina_Lab4_BAMI.Models; // Necesar pentru PredictionHistory
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using System;

namespace Irimia_Madalina_Lab4_BAMI.Controllers
{
    public class PredictionController : Controller
    {
        private readonly AppDbContext _context;

        // Injectăm contextul bazei de date
        public PredictionController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Price()
        {
            return View();
        }

  

        [HttpPost]
        public async Task<IActionResult> Price(PricePredictionModel.ModelInput input)
        {
            if (!ModelState.IsValid)
            {
                return View(input);
            }

            var result = PricePredictionModel.Predict(input);
            ViewBag.Price = result.Score;

            // Salvarea în baza de date conform Sarcinii 7
            var history = new PredictionHistory
            {
                PassengerCount = input.Passenger_count,
                TripTimeInSecs = input.Trip_time_in_secs,
                TripDistance = input.Trip_distance,
                PaymentType = input.Payment_type,
                PredictedPrice = result.Score,
                CreatedAt = DateTime.Now
            };

            _context.PredictionHistories.Add(history);
            await _context.SaveChangesAsync();

            return View(input);
        }

        [HttpGet]
        public async Task<IActionResult> History()
        {
            var history = await _context.PredictionHistories
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
            return View(history);
        }
    }
}