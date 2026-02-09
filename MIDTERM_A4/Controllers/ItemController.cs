using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

[ApiController]
[Route("api/[controller]")]
public class ItemController : ControllerBase
{
    static List<Item> items = new List<Item>();

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(items);
    }

    [HttpPost]
    public IActionResult Add(Item item)
    {
        items.Add(item);
        return Ok(item);
    }
}
