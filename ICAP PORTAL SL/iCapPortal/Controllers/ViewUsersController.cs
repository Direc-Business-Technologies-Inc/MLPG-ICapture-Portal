using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using DomainLayer.ViewModels;
using iCapPortal.Helpers;
using iCapPortal.Models;

namespace iCapPortal.Controllers
{
    [SessionCheck]
    public class ViewUsersController : ApiController
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: api/ViewUsers
        public IQueryable<ViewUser> GetViewUsers()
        {
            return db.ViewUsers;
        }

        // GET: api/ViewUsers/5
        [ResponseType(typeof(ViewUser))]
        public IHttpActionResult GetViewUser(string id)
        {
            ViewUser viewUser = db.ViewUsers.Find(id);
            if (viewUser == null)
            {
                return NotFound();
            }

            return Ok(viewUser);
        }

        // PUT: api/ViewUsers/5
        [ResponseType(typeof(void))]
        public IHttpActionResult PutViewUser(string id, ViewUser viewUser)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != viewUser.Id)
            {
                return BadRequest();
            }

            db.Entry(viewUser).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ViewUserExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return StatusCode(HttpStatusCode.NoContent);
        }

        // POST: api/ViewUsers
        [ResponseType(typeof(ViewUser))]
        public IHttpActionResult PostViewUser(ViewUser viewUser)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.ViewUsers.Add(viewUser);

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                if (ViewUserExists(viewUser.Id))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtRoute("DefaultApi", new { id = viewUser.Id }, viewUser);
        }

        // DELETE: api/ViewUsers/5
        [ResponseType(typeof(ViewUser))]
        public IHttpActionResult DeleteViewUser(string id)
        {
            ViewUser viewUser = db.ViewUsers.Find(id);
            if (viewUser == null)
            {
                return NotFound();
            }

            db.ViewUsers.Remove(viewUser);
            db.SaveChanges();

            return Ok(viewUser);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool ViewUserExists(string id)
        {
            return db.ViewUsers.Count(e => e.Id == id) > 0;
        }
    }
}