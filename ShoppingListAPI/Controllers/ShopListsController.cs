
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingListAPI.Data;
using ShoppingListAPI.Models;

namespace ShoppingListAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ShopListsController : ControllerBase
{
    private readonly ShoppingListContext _context;

    public ShopListsController(ShoppingListContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ShopList>>> GetShopLists()
    {
        return await _context.ShopList.ToListAsync();
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<ShopList>>> SearchShopLists(
        [FromQuery] string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return await _context.ShopList.ToListAsync();

        return await _context.ShopList
            .Where(s => s.Description.Contains(text))
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ShopList>> GetShopList(int id)
    {
        var shopList = await _context.ShopList.FindAsync(id);

        if (shopList == null)
            return NotFound();

        return shopList;
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutShopList(int id, ShopList shopList)
    {
        if (id != shopList.ID)
            return BadRequest();

        bool descriptionExists = await _context.ShopList.AnyAsync(
            s => s.Description == shopList.Description && s.ID != id);

        if (descriptionExists)
            return Conflict("Există deja o listă cu această descriere.");

        _context.Entry(shopList).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.ShopList.AnyAsync(s => s.ID == id))
                return NotFound();

            throw;
        }

        return NoContent();
    }

    [HttpPost]
    public async Task<ActionResult<ShopList>> PostShopList(ShopList shopList)
    {
        bool descriptionExists = await _context.ShopList.AnyAsync(
            s => s.Description == shopList.Description);

        if (descriptionExists)
            return Conflict("Există deja o listă cu această descriere.");

        _context.ShopList.Add(shopList);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetShopList),
            new { id = shopList.ID },
            shopList);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteShopList(int id)
    {
        var shopList = await _context.ShopList.FindAsync(id);

        if (shopList == null)
            return NotFound();

        _context.ShopList.Remove(shopList);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
