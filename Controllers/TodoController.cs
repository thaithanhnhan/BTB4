using BTB4.Models;
using Microsoft.AspNetCore.Mvc;

namespace BTB4.Controllers;

public class TodoController : Controller
{
    private static readonly List<TodoTask> Tasks =
    [
        new() { Id = 1, Name = "Đi chợ", IsCompleted = true },
        new() { Id = 2, Name = "Chơi thể thao", IsCompleted = false },
        new() { Id = 3, Name = "Chơi game", IsCompleted = false },
        new() { Id = 4, Name = "Học bài", IsCompleted = true }
    ];

    public IActionResult Index()
    {
        return View(Tasks.OrderBy(task => task.Id).ToList());
    }

    public IActionResult Details(int id)
    {
        var task = FindTask(id);
        if (task is null)
        {
            return NotFound();
        }

        return View(task);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(TodoTask task)
    {
        if (Tasks.Any(item => item.Id == task.Id))
        {
            ModelState.AddModelError(nameof(TodoTask.Id), "Mã công việc đã tồn tại");
        }

        if (!ModelState.IsValid)
        {
            return View(task);
        }

        Tasks.Add(task);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var task = FindTask(id);
        if (task is null)
        {
            return NotFound();
        }

        return View(CloneTask(task));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, TodoTask task)
    {
        if (id != task.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(task);
        }

        var existingTask = FindTask(id);
        if (existingTask is null)
        {
            return NotFound();
        }

        existingTask.Name = task.Name;
        existingTask.IsCompleted = task.IsCompleted;

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id)
    {
        var task = FindTask(id);
        if (task is null)
        {
            return NotFound();
        }

        return View(task);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var task = FindTask(id);
        if (task is null)
        {
            return NotFound();
        }

        Tasks.Remove(task);
        return RedirectToAction(nameof(Index));
    }

    private static TodoTask? FindTask(int id)
    {
        return Tasks.FirstOrDefault(task => task.Id == id);
    }

    private static TodoTask CloneTask(TodoTask task)
    {
        return new TodoTask
        {
            Id = task.Id,
            Name = task.Name,
            IsCompleted = task.IsCompleted
        };
    }
}
