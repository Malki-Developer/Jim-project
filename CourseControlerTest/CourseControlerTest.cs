using Jim_Project;
using Jim_Project.Classes;
using Jim_Project.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ControlerTest
{
    public class CourseControlerTest
    {
        private readonly Fake_Contaxt fakeContext = new Fake_Contaxt();
        [Fact]
        //הפונקציה בודקת שהפעולה מחזירה רשימה מסוג קורס
        public void Get_ReturnList()
        {
            var controller = new CourseController(fakeContext);
            var result = controller.Get();
            Assert.IsType<List<Coures>>(result);
        }

        [Fact]
        //הפונקציה בודקת שמספר האברים שברשימה המוחזרת נכון
        public void Get_ReturnCount()
        {
            var controller = new CourseController(fakeContext);
            var result = controller.Get();
            Assert.Equal(3, result.Count());
        }

        [Fact]
        //הפונקציה בודקת האם הערך המוחזר הינו מסוג ok  
        public void GetById_ReturnOk()
        {
            var id = 89;
            var controller = new CourseController(fakeContext);
            var result = controller.Get(id);
            Assert.IsType<OkObjectResult>(result);
        }
       

    }
}