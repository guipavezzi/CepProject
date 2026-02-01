using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CepProject.Models;

namespace CepProject.Controllers;

public class HomeController : Controller
{
    private readonly GetCepUseCase _getCepUseCase;
    private readonly GetCepByUfUseCase _getCepByUfUseCase;
    private readonly GetAllCepsUseCase _getAllCepsUseCase;

    public HomeController(GetCepUseCase getCepUseCase,
                          GetCepByUfUseCase getCepByUfUseCase,
                          GetAllCepsUseCase getAllCepsUseCase)
    {
        _getCepUseCase = getCepUseCase;
        _getCepByUfUseCase = getCepByUfUseCase;
        _getAllCepsUseCase = getAllCepsUseCase;
    }

    public async Task<IActionResult> Index()
    {
        var ceps = await _getAllCepsUseCase.Execute();
        return View(ceps);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [HttpPost]
    public async Task<IActionResult> BuscarCep(string cep)
    {
        var cepResultado = await _getCepUseCase.Execute(cep);
        return Json(cepResultado);
    }

    [HttpGet]
    public async Task<IActionResult> BuscarCepPeloUf(string uf)
    {
        var cepsPorUf = await _getCepByUfUseCase.Execute(uf);
        return Json(cepsPorUf);
    }
}
