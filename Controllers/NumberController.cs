using Microsoft.AspNetCore.Mvc;
using ProjectTes_PT_Bentang_Altur_Teknologia.Models;
using System.Collections.Generic;
using System.Linq;

namespace ProjectTes_PT_Bentang_Altur_Teknologia.Controllers
{
    public class NumberController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string numbers, string actionType)
        {
            if (string.IsNullOrWhiteSpace(numbers))
            {
                ViewBag.Result = "Please enter numbers!";
                return View();
            }

            List<int> listNumbers = numbers.Split(',')
                                           .Select(n => int.TryParse(n.Trim(), out int value) ? value : 0)
                                           .ToList();

            BaseClass baseObj;

            switch (actionType)
            {
                case "Even":
                    baseObj = new EvenClass();
                    break;
                case "Odd":
                    baseObj = new OddClass();
                    break;
                case "Prime":
                    baseObj = new PrimeClass();
                    break;
                default:
                    baseObj = new BaseClass();
                    break;
            }

            var result = baseObj.Find(listNumbers);
            ViewBag.Result = string.Join(",", result);
            ViewBag.Input = numbers;
            return View();
        }
    }
}
