using MVCWithLinq1.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCWithLinq1.Controllers
{
    public class StudentController : Controller
    {
        
        StudentDAL obj = new StudentDAL();

        public ViewResult DisplayStudents()
        {
            List<Student> students = obj.SelectStudent(null, true);
            return View(students);
        }

        public ViewResult DisplayStudent(int Sid)
        {
			// SelectStudent returns List<Student>; extract a single Student instance.
			Student student = obj.SelectStudent(Sid, true).First();
            return View(student);
        }
        [HttpGet]
        public ViewResult AddStudent()
        {
            return View();
        }
        [HttpPost]
        public RedirectToRouteResult AddStudent(Student student, HttpPostedFileBase selectedFile)
        {
            if (selectedFile != null)
            {
                string folderPath = Server.MapPath("~/Uploads");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                string extension = Path.GetExtension(selectedFile.FileName);
                string newFileName = Guid.NewGuid().ToString() + extension;
                var savePath = Path.Combine(folderPath, newFileName);
                selectedFile.SaveAs(savePath);
                student.Photo = newFileName;
            }
            student.Status = true;
            obj.AddStudent(student);
			return RedirectToAction("DisplayStudents");
		}

        public ViewResult EditStudent(int Sid)
        {
            Student student = obj.SelectStudent(Sid, true).First();
			TempData["Photo"] = student.Photo;
			return View(student); 
        }

		public RedirectToRouteResult UpdateStudent(Student student, HttpPostedFileBase selectedFile)
		{
			if (selectedFile != null)
			{
			string folderPath = Server.MapPath("~/Uploads");
			if (!Directory.Exists(folderPath))
			{
				Directory.CreateDirectory(folderPath);
			}
			string extension = Path.GetExtension(selectedFile.FileName);
			string newFileName = Guid.NewGuid().ToString() + extension;
			var savePath = Path.Combine(folderPath, newFileName);
			selectedFile.SaveAs(savePath);
			student.Photo = newFileName;
			}
			else if (TempData["Photo"] != null && TempData["Photo"].ToString() != "")
			{
				student.Photo = TempData["Photo"].ToString();
			}
			obj.UpdateStudent(student);
			return RedirectToAction("DisplayStudents");
		}
		public RedirectToRouteResult DeleteStudent(int Sid)
		{
			obj.DeleteStudent(Sid);
			return RedirectToAction("DisplayStudents");
		}
	}

}

