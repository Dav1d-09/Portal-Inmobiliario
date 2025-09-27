using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortalInmobiliario.Data;
using PortalInmobiliario.Models;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace PortalInmobiliario.Controllers
{
    [Authorize] // Solo usuarios autenticados
    public class VisitasReservasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VisitasReservasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Agendar Visita
        [HttpGet]
        public async Task<IActionResult> Agendar(int inmuebleId)
        {
            var inmueble = await _context.Inmuebles.FindAsync(inmuebleId);
            if (inmueble == null) return NotFound();

            ViewBag.Inmueble = inmueble;
            return View();
        }

        // POST: Agendar Visita
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Agendar(int inmuebleId, DateTime fechaInicio, DateTime fechaFin, string notas)
        {
            var inmueble = await _context.Inmuebles.FindAsync(inmuebleId);
            if (inmueble == null) return NotFound();

            if (fechaInicio >= fechaFin)
            {
                ModelState.AddModelError("", "La fecha de inicio debe ser anterior a la fecha fin.");
            }

            // Validar horario laboral (8:00 - 19:00)
            if (fechaInicio.Hour < 8 || fechaFin.Hour > 19)
            {
                ModelState.AddModelError("", "Las visitas deben realizarse entre las 08:00 y las 19:00.");
            }

            // Validar solapamiento
            bool solapada = await _context.Visitas
                .AnyAsync(v => v.InmuebleId == inmuebleId &&
                               v.Estado != "Cancelada" &&
                               ((fechaInicio >= v.FechaInicio && fechaInicio < v.FechaFin) ||
                                (fechaFin > v.FechaInicio && fechaFin <= v.FechaFin)));

            if (solapada)
            {
                ModelState.AddModelError("", "Ya existe una visita programada en ese horario para este inmueble.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Inmueble = inmueble;
                return View();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var visita = new Visita
            {
                InmuebleId = inmuebleId,
                UsuarioId = userId,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                Estado = "Solicitada",
                Notas = notas
            };

            _context.Visitas.Add(visita);
            await _context.SaveChangesAsync();

            TempData["MensajeExito"] = "Visita agendada correctamente.";
            return RedirectToAction("Details", "Catalogo", new { id = inmuebleId });
        }

        // POST: Reservar inmueble
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reservar(int inmuebleId)
        {
            var inmueble = await _context.Inmuebles.FindAsync(inmuebleId);
            if (inmueble == null) return NotFound();

            // Verificar reserva activa
            bool reservaActiva = await _context.Reservas
                .AnyAsync(r => r.InmuebleId == inmuebleId && r.FechaExpiracion > DateTime.Now);

            if (reservaActiva)
            {
                TempData["Error"] = "Ya existe una reserva activa para este inmueble.";
                return RedirectToAction("Details", "Catalogo", new { id = inmuebleId });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var reserva = new Reserva
            {
                InmuebleId = inmuebleId,
                UsuarioId = userId,
                FechaCreacion = DateTime.Now,
                FechaExpiracion = DateTime.Now.AddHours(48) // 48 horas de reserva
            };

            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();

            TempData["MensajeExito"] = "Inmueble reservado exitosamente por 48 horas.";
            return RedirectToAction("Details", "Catalogo", new { id = inmuebleId });
        }
    }
}
