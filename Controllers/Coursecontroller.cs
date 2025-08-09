    using Microsoft.AspNetCore.Mvc;
    using dotnet_basics.Models;
    namespace dotnet_basics.Controllers;

    public class CourseController : Controller  // Controllerlar birer siniftir ve sinif adinin sonunda Controller olmalidir asp.net icin
    {

        
            
      List<Course> courses = new()
                {
                    new Course { Id=1,Title = "Javascript", Image = "1.jpg", IsActive = true,IsHome=true },
                    new Course { Id=2,Title = "react",      Image = "2.jpg", IsActive = true ,IsHome=true},
                    new Course { Id=3,Title = "asp.net",    Image = "3.jpg", IsActive = true,IsHome=true },
                    new Course { Id=4,Title = "Javascript", Image = "1.jpg", IsActive = true,IsHome=true },
                    new Course { Id=5,Title = "react",      Image = "2.jpg", IsActive = true ,IsHome=true},
                    new Course { Id=6,Title = "asp.net",    Image = "3.jpg", IsActive = true,IsHome=true },
                    new Course { Id=7,Title = "Javascript", Image = "1.jpg", IsActive = true,IsHome=true },
                    new Course { Id=8,Title = "react",      Image = "2.jpg", IsActive = true ,IsHome=true},
                    new Course { Id=9,Title = "asp.net",    Image = "3.jpg", IsActive = true,IsHome=true }
                };
        
     public ActionResult Index() 

        
    {


        return View(courses);
    }

    
     public ActionResult Details(int id)
     
    {   Course? course=courses.Where(a=>a.Id==id).FirstOrDefault();

        return View(course);
    }
    public ActionResult List()
    {
      return View(courses);
        
    }

 
    }
        
    