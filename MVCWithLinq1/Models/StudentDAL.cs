using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace MVCWithLinq1.Models
{
	public class StudentDAL
	{
		MVCDB26DataContext dc;

		public StudentDAL()
		{
			string ConStr = ConfigurationManager.ConnectionStrings["ConStr"].ConnectionString;
			dc = new MVCDB26DataContext(ConStr);

		}

		public List<Student> SelectStudent(int? Sid, bool? Status)
		{
			try
			{
				List<Student> students = new List<Student>();

				if (Sid != null && Status != null)
				{
					students = (from S in dc.Students where S.Sid == Sid && S.Status == Status select S).ToList();
				}
				else if (Sid != null && Status == null)
				{
					students = (from S in dc.Students where S.Sid == Sid select S).ToList();

				}
				else if (Sid == null && Status != null)
				{
					students = (from S in dc.Students where S.Status == Status select S).ToList();
				}
				else if (Sid == null && Status == null)
				{
					students = (from S in dc.Students select S).ToList();
				}
				return students;
			}
			
			catch(Exception ex)
			{
				throw ex;
			}

		}

		public void AddStudent(Student student)
		{
			try
			{
				dc.Students.InsertOnSubmit(student);
				dc.SubmitChanges();

			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void UpdateStudent(Student newValues)
		{
			try
			{
				Student oldValues = dc.Students.Single(S => S.Sid == newValues.Sid);
				oldValues.Name = newValues.Name;
				oldValues.Class = newValues.Class;
				oldValues.Fees = newValues.Fees;
				oldValues.Photo = newValues.Photo;
				dc.SubmitChanges();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		public void DeleteStudent(int Sid)
		{
			try
			{
				Student oldValues = dc.Students.First(S => S.Sid == Sid);
				oldValues.Status = false;     
				dc.SubmitChanges();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
	}




}



