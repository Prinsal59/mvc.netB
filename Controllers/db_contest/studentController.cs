using mvc.net_b.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace mvc.net_b.Controllers.db_contest
{
    public class StudentController : Controller
    {
        student_db db = new student_db();

        [HttpGet]
        public ActionResult Addstudent()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Addstudent(student s)
        {
            if (ModelState.IsValid)
            {
                db.Student_db(s);
                return RedirectToAction("Addstudent");
            }
            return View(s);
        }

        // GET: Edit Student
        [HttpGet]
        public ActionResult EditStudent()
        {
            return View();
        }

        [HttpPost]
        public ActionResult EditStudent(student s1)
        {
            if (ModelState.IsValid)
            {
                db.UPDATESTUDENT(s1);
                return RedirectToAction("EditStudent");
            }
            return View(s1);
        }
    }
}

