using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission06_Rasmussen.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Mission06_Rasmussen.Controllers;

public class HomeController : Controller
{
    private MovieCollectionContext _context;

    public HomeController(MovieCollectionContext temp)
    {
        _context = temp;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult GetToKnowJoel()
    {
        return View();
    }

    [HttpGet]
    public IActionResult EnterMovie()
    {
        ViewBag.Categories = _context.Categories.OrderBy(x => x.CategoryName).ToList();
        return View("EnterMovie", new Movie());
    }

    [HttpPost]
    public IActionResult EnterMovie(Movie response)
    {
        if (ModelState.IsValid)
        {
            _context.Movies.Add(response);
            _context.SaveChanges();
            return View("Confirmation", response);
        }
        ViewBag.Categories = _context.Categories.OrderBy(x => x.CategoryName).ToList();
        return View("EnterMovie", response);
    }

    [HttpGet]
    public IActionResult MovieList()
    {
        var movies = _context.Movies.Include(x => x.Category).ToList();
        return View(movies);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var recordToEdit = _context.Movies.Single(x => x.MovieId == id);
        ViewBag.Categories = _context.Categories.OrderBy(x => x.CategoryName).ToList();
        return View("EnterMovie", recordToEdit);
    }

    [HttpPost]
    public IActionResult Edit(Movie updatedInfo)
    {
        if (ModelState.IsValid)
        {
            _context.Update(updatedInfo);
            _context.SaveChanges();
            return RedirectToAction("MovieList");
        }
        ViewBag.Categories = _context.Categories.OrderBy(x => x.CategoryName).ToList();
        return View("EnterMovie", updatedInfo);
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var recordToDelete = _context.Movies.Single(x => x.MovieId == id);
        return View(recordToDelete);
    }

    [HttpPost]
    public IActionResult Delete(Movie movie)
    {
        _context.Movies.Remove(movie);
        _context.SaveChanges();
        return RedirectToAction("MovieList");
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
}