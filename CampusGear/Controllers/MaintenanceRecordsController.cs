
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CampusGear.models;
using Microsoft.AspNetCore.Mvc.Rendering;

public class MaintenanceRecordsController : Controller
{
    private readonly AppDbContext _context;

    public MaintenanceRecordsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: MAINTENANCERECORDS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.MaintenanceRecords
       .Include(m => m.Equipment)
       .ToListAsync());
    }

    // GET: MAINTENANCERECORDS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var maintenancerecord = await _context.MaintenanceRecords
            .Include(m => m.Equipment)
            .FirstOrDefaultAsync(m => m.MaintenanceRecordId == id);

        if (maintenancerecord == null)
        {
            return NotFound();
        }

        return View(maintenancerecord);
    }

    // GET: MAINTENANCERECORDS/Create
    public IActionResult Create()
    {
        ViewBag.EquipmentId = new SelectList(
       _context.Equipments.Where(e => e.IsAvailable == true),
       "EquipmentId",
       "EquipmentName");

        return View();
    }

    // POST: MAINTENANCERECORDS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
   
    public async Task<IActionResult> Create(
    [Bind("EquipmentId,Description")] MaintenanceRecord maintenancerecord)
    {
        ModelState.Remove("Equipment");

        var equipment = await _context.Equipments
            .FindAsync(maintenancerecord.EquipmentId);

        if (equipment == null || equipment.IsAvailable == false)
        {
            ModelState.AddModelError("EquipmentId",
                "Equipment is not available.");
        }

        if (ModelState.IsValid && equipment != null)
        {
            maintenancerecord.StartedAt = DateTime.Now;
            maintenancerecord.CompletedAt = null;

            equipment.IsAvailable = false;

            _context.Add(maintenancerecord);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        ViewBag.EquipmentId = new SelectList(
            _context.Equipments.Where(e => e.IsAvailable == true),
            "EquipmentId",
            "EquipmentName");

        return View(maintenancerecord);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int id)
    {
        var maintenancerecord = await _context.MaintenanceRecords
            .FindAsync(id);

        if (maintenancerecord == null)
        {
            return NotFound();
        }

        var equipment = await _context.Equipments
            .FindAsync(maintenancerecord.EquipmentId);

        if (equipment != null && maintenancerecord.CompletedAt == null)
        {
            maintenancerecord.CompletedAt = DateTime.Now;

            equipment.IsAvailable = true;

            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
    // GET: MAINTENANCERECORDS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var maintenancerecord = await _context.MaintenanceRecords
            .FindAsync(id);

        if (maintenancerecord == null)
        {
            return NotFound();
        }

        return View(maintenancerecord);
    }

    // POST: MAINTENANCERECORDS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
    int id, [Bind("Description")] MaintenanceRecord maintenancerecord)
    {
        var record = await _context.MaintenanceRecords.FindAsync(id);

        if (record == null)
        {
            return NotFound();
        }

        ModelState.Remove("Equipment");
        ModelState.Remove("EquipmentId");

        if (ModelState.IsValid)
        {
            record.Description = maintenancerecord.Description;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        record.Description = maintenancerecord.Description;

        return View(record);
    }


   

    // GET: MAINTENANCERECORDS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var maintenancerecord = await _context.MaintenanceRecords
            .Include(m => m.Equipment)
            .FirstOrDefaultAsync(m => m.MaintenanceRecordId == id);

        if (maintenancerecord == null)
        {
            return NotFound();
        }

        return View(maintenancerecord);
    }
    // POST: MAINTENANCERECORDS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var maintenancerecord = await _context.MaintenanceRecords
            .FindAsync(id);

        if (maintenancerecord == null)
        {
            return NotFound();
        }

        if (maintenancerecord.CompletedAt == null)
        {
            return BadRequest("Complete maintenance before deleting the record.");
        }

        _context.MaintenanceRecords.Remove(maintenancerecord);

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    
}
