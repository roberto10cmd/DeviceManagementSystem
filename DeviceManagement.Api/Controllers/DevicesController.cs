using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DeviceManagement.Api.Data;
using DeviceManagement.Api.Models;

namespace DeviceManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DevicesController : ControllerBase
    {
        private readonly DeviceManagementContext _context;

        public DevicesController(DeviceManagementContext context)
        {
            _context = context;
        }

        // GET: api/Devices
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Device>>> GetDevices()
        {
            return await _context.Devices
                .Include(d => d.User)
                .ToListAsync();
        }

        // GET: api/Devices/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Device>> GetDevice(int id)
        {
            var device = await _context.Devices
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (device == null)
            {
                return NotFound($"Device cu ID {id} nu a fost găsit.");
            }

            return device;
        }

        // PUT: api/Devices/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDevice(int id, Device device)
        {
            if (id != device.Id)
            {
                return BadRequest("ID-ul din URL nu corespunde cu ID-ul din obiect.");
            }

            // Verifică dacă user-ul există (dacă e specificat)
            if (device.UserId.HasValue)
            {
                var userExists = await _context.Users.AnyAsync(u => u.Id == device.UserId.Value);
                if (!userExists)
                {
                    return BadRequest("User-ul specificat nu există.");
                }
            }

            device.UpdatedAt = DateTime.UtcNow;
            _context.Entry(device).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DeviceExists(id))
                {
                    return NotFound($"Device cu ID {id} nu a fost găsit.");
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Devices
        [HttpPost]
        public async Task<ActionResult<Device>> PostDevice(Device device)
        {
            // Verifică dacă user-ul există (dacă e specificat)
            if (device.UserId.HasValue)
            {
                var userExists = await _context.Users.AnyAsync(u => u.Id == device.UserId.Value);
                if (!userExists)
                {
                    return BadRequest("User-ul specificat nu există.");
                }
            }

            device.CreatedAt = DateTime.UtcNow;
            device.UpdatedAt = DateTime.UtcNow;
            
            _context.Devices.Add(device);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDevice", new { id = device.Id }, device);
        }

        // DELETE: api/Devices/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDevice(int id)
        {
            var device = await _context.Devices.FindAsync(id);
            if (device == null)
            {
                return NotFound($"Device cu ID {id} nu a fost găsit.");
            }

            _context.Devices.Remove(device);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // PUT: api/Devices/5/assign/3 (Assign device to user)
        [HttpPut("{deviceId}/assign/{userId}")]
        public async Task<IActionResult> AssignDeviceToUser(int deviceId, int userId)
        {
            var device = await _context.Devices.FindAsync(deviceId);
            if (device == null)
            {
                return NotFound($"Device cu ID {deviceId} nu a fost găsit.");
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound($"User cu ID {userId} nu a fost găsit.");
            }

            device.UserId = userId;
            device.UpdatedAt = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // PUT: api/Devices/5/unassign (Remove device from user)
        [HttpPut("{deviceId}/unassign")]
        public async Task<IActionResult> UnassignDevice(int deviceId)
        {
            var device = await _context.Devices.FindAsync(deviceId);
            if (device == null)
            {
                return NotFound($"Device cu ID {deviceId} nu a fost găsit.");
            }

            device.UserId = null;
            device.UpdatedAt = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/Devices/unassigned (Get unassigned devices)
        [HttpGet("unassigned")]
        public async Task<ActionResult<IEnumerable<Device>>> GetUnassignedDevices()
        {
            return await _context.Devices
                .Where(d => d.UserId == null)
                .ToListAsync();
        }

        private bool DeviceExists(int id)
        {
            return _context.Devices.Any(e => e.Id == id);
        }
    }
}