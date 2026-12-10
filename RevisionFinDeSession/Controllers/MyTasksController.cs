using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RevisionFinDeSession.Data;
using RevisionFinDeSession.Models;

namespace RevisionFinDeSession.Controllers
{
    public class MyTasksController : Controller
    {
        private readonly RevisionFinDeSessionContext _context;

        public MyTasksController(RevisionFinDeSessionContext context)
        {
            _context = context;
        }

        // GET: Taches
        public async Task<IActionResult> Index()
        {
            var myTasks = await _context.MyTasks.Include(d=>d.Project).ToListAsync();

            return View(myTasks);
        }

        // GET: Taches/Create
        public IActionResult Create()
        {
          ViewBag.Projects = new SelectList(_context.Projects.ToList(), "Id", "Name");//Ajout d'un select list dans le get 

            return View();
        }

        // POST: Taches/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MyTask tache)
        {

           
            if (ModelState.IsValid)// Si ModelState est invalide sans raison visible : vérifier les propriétés de
                                   // navigation non nullables (Project sans "?"). Voir la note dans MyTask.cs.
            {
                _context.Add(tache);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Projects = new SelectList(_context.Projects.ToList(), "Id", "Name");//Vérifie le DB Context sinon ça ne marchera pas si il est vide il faut rajouter des données..
                                                                                        // SelectList : toujours la recréer dans le POST avant de retourner la vue
                                                                                        //     ViewBag.Projects = new SelectList(_context.Projects.ToList(), "Id", "Name");
                                                                                        // sinon le menu est vide quand la validation échoue.
                                                                                        //
                                                                                        // Option vide du select : value="" (pas value="value"), sinon le binding de
                                                                                        // ProjectId (int) échoue. <-ça c dans la vue.

            return View(tache);
        }

        private bool TacheExists(int id)
        {
            return _context.MyTasks.Any(e => e.Id == id);
        }

        // TODO: Ajouter une méthode Complete pour marquer une tâche comme complétée et retourner un JsonResult

          public async Task<IActionResult> Complete(int id)// Si le javascript on dit que c'est un get alors la fonction lier aussi.
          {
            var tache = await _context.MyTasks.FindAsync(id);

            if (tache==null)
            {
                return NotFound();
            }
            tache.CompletionDate=DateTime.Now;

            await _context.SaveChangesAsync();
                return Json(tache.CompletionDate);
          }




        // TODO: Ajouter une méthode Delete pour supprimer une tâche
        public async Task<IActionResult>Delete(int id) 
        {
            var tache= await _context.MyTasks.FindAsync(id);

            if (tache==null)
            {
                return NotFound(); ;
            }
              _context.MyTasks.Remove(tache);
            await   _context.SaveChangesAsync();
            return Ok();
        }

        
    }
}
