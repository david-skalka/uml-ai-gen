using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UmlAiGenApi.Models;

namespace UmlAiGenApi.Controllers;

[ApiController]
[Route("api/gallery")]
[Authorize]
public class GalleryController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<GalleryItem>> GetAll() =>
        Ok(Enumerable.Range(1, 24)
            .Select(id => new GalleryItem(
                id,
                $"Gallery item {id}",
                $"https://picsum.photos/seed/umlaigen-{id}/400/300"))
            .ToList());
}
