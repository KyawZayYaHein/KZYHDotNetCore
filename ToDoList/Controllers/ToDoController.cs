using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoList.Data;
using ToDoList.DataModel;

namespace ToDoList.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ToDoController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult GetToDo()
        {
            var lst = _db.Tbl_ToDo.AsNoTracking().Where(t => !t.DeleteFlag).ToList();
            return Ok(lst);
        }

        [HttpGet("{id}")]
        public IActionResult GetToDo(int id)
        {
            var item = _db.Tbl_ToDo.AsNoTracking().FirstOrDefault(x => x.DeleteFlag == false && x.ToDoId == id);
            if (item is null)
            {
                return NotFound();
            }
            return Ok(item);
        }

        [HttpPost]
        public IActionResult PostToDo(ToDoDataModel model)
        {
            if (model is null)
            {
                return BadRequest();
            }
            model.CreatedDate = DateTime.Now;
            _db.Tbl_ToDo.Add(model);
            int result = _db.SaveChanges();
            return Ok(result > 0 ? "Creating Successful" : "Creating Failed");
        }

        [HttpPut("{id}")]
        public IActionResult PutToDo(int id, ToDoDataModel model)
        {
            if(model is null)
            {
                return BadRequest();
            }
            var item = _db.Tbl_ToDo.FirstOrDefault(x => x.ToDoId == id && x.DeleteFlag == false);

            if(item is null)
            {
                return NotFound();
            }

            item.Title = model.Title;
            item.Description = model.Description;
            item.IsCompleted = model.IsCompleted;
            item.DueDate = model.DueDate;
            item.DeleteFlag = model.DeleteFlag;
            var result = _db.SaveChanges();
            return Ok(result > 0 ? "Updating Successful" : "Updating Failed");
        }

        [HttpPatch("{id}")]
        public IActionResult PatchToDo(int id, ToDoPatchModel model)
        {
            if(model is null)
            {
                return BadRequest();
            }

            var item = _db.Tbl_ToDo.FirstOrDefault(x => x.ToDoId == id && x.DeleteFlag == false);
            if(item is null)
            {
                return NotFound();
            }
            if(!(model.Title is null))
            {
                item.Title = model.Title;
            }
            if (!(model.Description is null))
            {
                item.Description = model.Description;
            }
            if (!(model.IsCompleted is null))
            {
                item.IsCompleted = model.IsCompleted.Value;
            }
            if (!(model.DueDate is null))
            {
                item.DueDate = model.DueDate;
            }
            if (!(model.DeleteFlag is null))
            {
                item.DeleteFlag = model.DeleteFlag.Value;
            }

            int result = _db.SaveChanges();
            return Ok(result > 0 ? "Updating Successful" : "Updating Failed");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteToDo(int id)
        {
            var item = _db.Tbl_ToDo.FirstOrDefault(x => x.ToDoId == id && !x.DeleteFlag);
            if(item is null)
            {
                return NotFound();
            }
            item.DeleteFlag = true;
            int result = _db.SaveChanges();
            return Ok(result > 0 ? "Deleting Successful" : "Deleting Failed");
        }
    }
}
