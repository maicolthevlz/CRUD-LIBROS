using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Http;
using System.Web.Http.Cors;
using Back_End_libros.Data;
using Back_End_libros.Models;

namespace Back_End_libros.Controllers
{
    [EnableCors(
        origins: "http://localhost:4200",
        headers: "*",
        methods: "*"
    )]
    public class LibrosController : ApiController
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: api/libros
        public IHttpActionResult GetLibros()
        {
            List<Libro> libros = db.Libros.ToList();
            return Ok(libros);
        }

        // GET: api/libros/5
        public IHttpActionResult GetLibro(int id)
        {
            Libro libro = db.Libros.Find(id);
            if (libro == null)
            {
                return NotFound();
            }
            return Ok(libro);
        }

        // POST: api/libros
        public IHttpActionResult PostLibro(Libro libro)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.Libros.Add(libro);
            db.SaveChanges();

            return Ok(libro);
        }

        // PUT: api/libros/5
        public IHttpActionResult PutLibro(int id, Libro libro)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != libro.Id)
            {
                return BadRequest("El ID de la URL no coincide con el ID del cuerpo.");
            }

            db.Entry(libro).State = EntityState.Modified;
            db.SaveChanges();

            return StatusCode(HttpStatusCode.NoContent);
        }

        // DELETE: api/libros/5
        public IHttpActionResult DeleteLibro(int id)
        {
            Libro libro = db.Libros.Find(id);
            if (libro == null)
            {
                return NotFound();
            }

            db.Libros.Remove(libro);
            db.SaveChanges();

            return Ok(libro);
        }

        // Cerrar la conexión con la base de datos al destruir el controlador
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}