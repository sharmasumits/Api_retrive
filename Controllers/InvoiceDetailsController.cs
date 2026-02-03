using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class InvoiceDetailsController : ControllerBase
{
    private readonly AppDbContext _context;

    public InvoiceDetailsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_context.InvoiceDetails.ToList());
    }

    // GET BY ID
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var data = _context.InvoiceDetails.FirstOrDefault(x => x.ID == id);
        if (data == null)
            return NotFound();

        return Ok(data);
    }

}
