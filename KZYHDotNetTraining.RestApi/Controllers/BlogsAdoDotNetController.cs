using KZYHDotNetTraining.Database.Models;
using KZYHDotNetTraining.RestApi.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace KZYHDotNetTraining.RestApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogsAdoDotNetController : ControllerBase
    {
        private readonly string _connectionString = "Data Source=.;Initial Catalog=DotNetTraining;User ID=sa;Password=sasa@123";
        [HttpGet]
        public IActionResult GetBlog()
        {
            List<BlogViewModel> lst = new List<BlogViewModel>();
            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();

            string query = @"SELECT [BlogId]    
                  ,[BlogTitle]
                  ,[BlogAuthor]
                  ,[BlogContent]
                  ,[DeleteFlag]
              FROM [dbo].[Tbl_Blog]";
            SqlCommand cmd = new SqlCommand(query, connection);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine(reader["BlogId"]);
                Console.WriteLine(reader["BlogTitle"]);
                Console.WriteLine(reader["BlogAuthor"]);
                Console.WriteLine(reader["BlogContent"]);
                Console.WriteLine(reader["DeleteFlag"]);
                //lst.Add(new BlogViewModel
                //{
                //    Id = Convert.ToInt32(reader["Id"]),
                //    Title = Convert.ToString(reader["Title"]),
                //    Author = Convert.ToString(reader["Author"]),
                //    Content = Convert.ToString(reader["Content"]),
                //    DeleteFlag = Convert.ToBoolean(reader["DeleteFlag"]),
                //});

                var item = new BlogViewModel
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Title = Convert.ToString(reader["Title"]),
                    Author = Convert.ToString(reader["Author"]),
                    Content = Convert.ToString(reader["Content"]),
                    DeleteFlag = Convert.ToBoolean(reader["DeleteFlag"]),
                };
                lst.Add(item);

            }
            connection.Close();
            return Ok(lst);
        }

        [HttpPut]
        public IActionResult Post()
        {
            return Ok();
        }

        [HttpPut]
        public IActionResult PutBlog()
        {
            return Ok();
        }

        [HttpPatch]
        public IActionResult PatchBlog()
        {
            return Ok();
        }

        [HttpDelete]
        public IActionResult DeleteBlog()
        {
            return Ok();
        }

    }
}
