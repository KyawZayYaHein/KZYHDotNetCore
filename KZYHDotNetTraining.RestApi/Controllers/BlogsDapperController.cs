using KZYHDotNetTraining.RestApi.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using Dapper;

namespace KZYHDotNetTraining.RestApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogsDapperController : ControllerBase
    {
        private readonly string _connectionString = "Data Source=.;Initial Catalog=DotNetTraining;User ID=sa;Password=sasa@123;TrustServerCertificate=true";
        [HttpGet]
        public IActionResult GetBlog()
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                string query = @"SELECT
                    [BlogId] AS Id,
                    [BlogTitle] AS Title,
                    [BlogAuthor] AS Author,
                    [BlogContent] AS Content,
                    [DeleteFlag]
                FROM [dbo].[Tbl_Blog];";
                var items = db.Query<BlogViewModel>(query).ToList();
                return Ok(items);
            }

        }

        [HttpGet("{id}")]
        public IActionResult GetBlogsById(int id)
        {
            using(IDbConnection db= new SqlConnection(_connectionString))
            {
                string query = @"SELECT
                    [BlogId] AS Id,
                    [BlogTitle] AS Title,
                    [BlogAuthor] AS Author,
                    [BlogContent] AS Content,
                    [DeleteFlag]
                FROM [dbo].[Tbl_Blog]
                WHERE [DeleteFlag] = 0 AND [BlogId] = @Id;";
                var item = db.Query<BlogViewModel>(query, new BlogViewModel
                {
                    Id = id
                }).FirstOrDefault();
                if(item is null)
                {
                    return NotFound("No Data Found");
                }
                return Ok(item);
            }
        }

        [HttpPost]
        public IActionResult PostBlog(BlogViewModel blog)
        {
            using(IDbConnection db= new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO [dbo].[Tbl_Blog]
                                       ([BlogTitle]
                                       ,[BlogAuthor]
                                       ,[BlogContent])
                                 VALUES
                                       (@Title
                                       ,@Author
                                       ,@Content)";
                var result = db.Execute(query, new BlogViewModel
                {
                    Title = blog.Title,
                    Author = blog.Author,
                    Content=blog.Content
                });
                return Ok(result>0 ? "Updating Successful":"Updating Failed");
            }
            
        }

        [HttpPut("{id}")]
        public IActionResult PutBlog(int id, BlogViewModel blog)
        {
            using(IDbConnection db= new SqlConnection(_connectionString))
            {
                string query = @"UPDATE [dbo].[Tbl_Blog]
                                   SET [BlogTitle] = @Title
                                      ,[BlogAuthor] = @Author 
                                      ,[BlogContent] = @Content
                                 WHERE [BlogId] = @Id AND [DeleteFlag] = 0";
                var item = db.Execute(query, new BlogViewModel
                {
                    Id=id,
                    Title = blog.Title,
                    Author=blog.Author,
                    Content=blog.Content
                });
                return Ok(item>0 ? "Updating Successful":"Updating Failed");
            }
        }

        [HttpPatch("{id}")]
        public IActionResult PatchBlog(int id, BlogViewModel blog)
        {
            using(IDbConnection db=new SqlConnection(_connectionString))
            {
                string condition = "";
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id);

                if (!string.IsNullOrEmpty(blog.Title))
                {
                    condition += "[BlogTitle] = @Title ,";
                    parameters.Add("@Title", blog.Title);
                }
                if (!string.IsNullOrEmpty(blog.Author))
                {
                    condition += "[BlogAuthor] = @Author ,";
                    parameters.Add("@Author", blog.Author);
                }
                if (!string.IsNullOrEmpty(blog.Content))
                {
                    condition+= "[BlogContent] = @Content ,";
                    parameters.Add("@Content", blog.Content);
                }
                if(condition.Length == 0)
                {
                    return BadRequest("No Data Found");
                }
                condition = condition.Substring(0, condition.Length - 2);
                string query = $@"UPDATE [dbo].[Tbl_Blog]
                                   SET {condition}
                                 WHERE [BlogId] = @Id AND [DeleteFlag] = 0";
                var item = db.Execute(query, parameters);
                return Ok(item>0 ? "Updating Successful":"Updating Failed");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBlog(int id)
        {
            using(IDbConnection db= new SqlConnection(_connectionString))
            {
                string query = $@"UPDATE [dbo].[Tbl_Blog]
                                   SET [DeleteFlag] = 1
                                 WHERE [BlogId]={id}";
                var item= db.Execute(query);
                return Ok(item>0 ? "Deleting Successful" : "Deleting Failed");
            }
        }
    }
}
