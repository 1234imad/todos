using Microsoft.AspNetCore.Mvc;

[HttpPost]
public IActionResult Edit(TodoVM model)
{
    if (!ModelState.IsValid)
    {
        return View(model);
    }

    // Sauvegarde (DB ou liste)
    return RedirectToAction("Index");
}
