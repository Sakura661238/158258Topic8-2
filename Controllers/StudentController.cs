using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Topic8.Models; 

namespace Topic8.Controllers
{
    public class StudentController : Controller
    {
        private CampusDbContext db = new CampusDbContext();

        // GET: Student - Support searching and campus filtering
        public ActionResult Index(string search, string selectedCampus)
        {
            // Initialize ViewModel
            var viewModel = new StudentIndexViewModel();

            // Get all students and include campus information (prevent null reference)
            var studentsQuery = db.Students.Include(s => s.Campus).AsQueryable();

            // 1. Handle search logic (fuzzy match: Name/Address/Campus Name)
            if (!string.IsNullOrEmpty(search))
            {
                var searchLower = search.ToLower(); // Case-insensitive search
                studentsQuery = studentsQuery.Where(s =>
                    s.Name.ToLower().Contains(searchLower) ||
                    s.Address.ToLower().Contains(searchLower) ||
                    s.Campus.Name.ToLower().Contains(searchLower)
                );
                viewModel.Search = search; // Save search keyword to ViewModel
                ViewBag.CurrentSearch = search;
            }
            else
            {
                ViewBag.CurrentSearch = "";
            }

            // 2. Statistics: Get each campus and its student count (based on current search result)
            viewModel.CampusesWithCount = studentsQuery
                .Where(s => s.Campus != null) // Exclude students without campus
                .GroupBy(s => s.Campus.Name) // Group by campus name
                .Select(group => new StudentIndexViewModel.CampusWithCount
                {
                    CampusName = group.Key,
                    StudentCount = group.Count()
                })
                .OrderBy(c => c.CampusName); // Sort campuses alphabetically

            // 3. Handle campus filtering logic
            if (!string.IsNullOrEmpty(selectedCampus))
            {
                studentsQuery = studentsQuery.Where(s => s.Campus.Name == selectedCampus);
                viewModel.SelectedCampus = selectedCampus; // Save selected campus to ViewModel
            }

            // Assign filtered students to ViewModel
            viewModel.Students = studentsQuery.ToList();

            return View(viewModel); // Return ViewModel to strongly-typed view
        }

        // GET: View details of a single student
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Include(s => s.Campus).FirstOrDefault(s => s.ID == id);
            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }

        // GET: Create new student (load campus drop-down list)
        public ActionResult Create()
        {
            //Bind the data source to the drop-down list (all campuses)
            ViewBag.CampusID = new SelectList(db.UniversityCampuses, "ID", "Name");
            return View();
        }

        //POST: Submit form to create student table
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,Name,Address,CampusID")] Student student)
        {
            if (ModelState.IsValid)
            {
                db.Students.Add(student);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            // When the verification fails, reload the dropdown list (to prevent the dropdown box from being empty)
            ViewBag.CampusID = new SelectList(db.UniversityCampuses, "ID", "Name", student.CampusID);
            return View(student);
        }

        //GET: Edit Student (Load existing data and campus drop-down list)
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            ViewBag.CampusID = new SelectList(db.UniversityCampuses, "ID", "Name", student.CampusID);
            return View(student);
        }

        //POST: Submit the editing student form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,Name,Address,CampusID")] Student student)
        {
            if (ModelState.IsValid)
            {
                db.Entry(student).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CampusID = new SelectList(db.UniversityCampuses, "ID", "Name", student.CampusID);
            return View(student);
        }

        // GET: Delete student (redirect to confirmation page)
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Include(s => s.Campus).FirstOrDefault(s => s.ID == id);
            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }

        // POST: Confirm deletion of student
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Student student = db.Students.Find(id);
            db.Students.Remove(student);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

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