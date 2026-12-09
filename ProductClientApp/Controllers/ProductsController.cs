using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProductClientApp.Models;
using ProductClientApp.Services;
using System.Diagnostics;
using System.Text.Json;

namespace ProductClientApp.Controllers;

public class ProductsController : Controller
{

    private readonly ILogger<ProductsController> _logger;

    private readonly ProductClientService _productClientService;

    public ProductsController(ILogger<ProductsController> logger, ProductClientService productClientService)
    {
        _logger = logger;
        _productClientService = productClientService;
    }
        


    [HttpGet]
    public async Task<IActionResult> Index()
    {

        var productData = await _productClientService.GetProductAll();

        return View(productData);
    }

    // фильтрация
    [HttpPost]
    public async Task<IActionResult> Index(string? search)  //не забыть добавить категорию в фильтр
    {

        var responseData = await _productClientService.SearchProducts(search);

        return View(responseData);
    }

    [HttpPost]
    public async Task<RedirectToActionResult> Create(Product product)
    {

        await _productClientService.CreateProduct(product);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var categories = await _productClientService.GetCategoriesAll();
        ViewBag.Categories = new SelectList(categories, "Id", "Name");
        return View(categories);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {

        var responseData = await _productClientService.GetProductById(id);

        return View(responseData);
    }

    //редактирование
    [HttpPost]
    public async Task<IActionResult> Edit(Product product)
    {
        await _productClientService.Edit(product);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {

        await _productClientService.Delete(id);

        return RedirectToAction(nameof(Index));
    }
}