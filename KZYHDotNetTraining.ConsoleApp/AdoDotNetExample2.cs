using KZYHDotNetTraining.Shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace KZYHDotNetTraining.ConsoleApp
{
    public class AdoDotNetExample2
    {
        private readonly string _connectionString = "Data Source=.;Initial Catalog=DotNetTraining;User ID=sa;Password=sasa@123";
        private readonly AdoDotNetServices _adoDotNetServices;
        public AdoDotNetExample2()
        {
            _adoDotNetServices = new AdoDotNetServices(_connectionString);
        }

        public void Read()
        {
            string query = @"SELECT [BlogId]    
                  ,[BlogTitle]
                  ,[BlogAuthor]
                  ,[BlogContent]
                  ,[DeleteFlag]
              FROM [dbo].[Tbl_Blog]";
            var dt = _adoDotNetServices.Query(query, null);
            foreach(DataRow dr in dt.Rows)
            {
                Console.WriteLine(dr["BlogId"]);
                Console.WriteLine(dr["BlogTitle"]);
                Console.WriteLine(dr["BlogAuthor"]);
                Console.WriteLine(dr["BlogContent"]);
                Console.WriteLine(dr["DeleteFlag"]);
            }
        }

        public void ReadBy()
        {
            Console.WriteLine("Enter Id");
            string id = Console.ReadLine();
            string query = @"SELECT [BlogId]
                          ,[BlogTitle]
                          ,[BlogAuthor]
                          ,[BlogContent]
                          ,[DeleteFlag]
                      FROM [dbo].[Tbl_Blog] where [BlogId]=@BlogId";

            SqlParameterModel model = new SqlParameterModel();
            model.ParameterName = "@BlogId";
            model.Value = id;
            var dt = _adoDotNetServices.Query(query, [model]);

            if (dt.Rows.Count == 0)
            {
                Console.WriteLine("No Data Found");
                return;
            }

            DataRow dr = dt.Rows[0];
            Console.WriteLine("Blog Id: " + dr["BlogId"]);
            Console.WriteLine("BlogTitle: " + dr["BlogTitle"]);
            Console.WriteLine("BlogAuthor: " + dr["BlogAuthor"]);
            Console.WriteLine("BlogContent: " + dr["BlogContent"]);
        }

        public void Create()
        {
            Console.WriteLine("Blog Title : ");
            String title = Console.ReadLine();

            Console.WriteLine("Blog Author : ");
            String author = Console.ReadLine();

            Console.WriteLine("Blog Content : ");
            String content = Console.ReadLine();

            string query = $@"INSERT INTO [dbo].[Tbl_Blog]
           ([BlogTitle]
           ,[BlogAuthor]
           ,[BlogContent]
           ,[DeleteFlag])
     VALUES
           (@BlogTitle
           ,@BlogAuthor
           ,@BlogContent
           ,0)";

            SqlParameterModel model1 = new SqlParameterModel();
            model1.ParameterName = "@BlogTitle";
            model1.Value = title;
            SqlParameterModel model2 = new SqlParameterModel();
            model2.ParameterName = "@BlogAuthor";
            model2.Value = author;
            SqlParameterModel model3 = new SqlParameterModel();
            model3.ParameterName = "@BlogContent";
            model3.Value = content;
            var result = _adoDotNetServices.ExecuteQuery(query, [model1, model2, model3]);
            Console.WriteLine(result == 1 ? "Saving Successful." : "Saving Failed.");
        }

        public void Update()
        {
            Console.WriteLine("Blog Id : ");
            String id = Console.ReadLine();

            Console.WriteLine("Blog Title : ");
            String title = Console.ReadLine();

            Console.WriteLine("Blog Author : ");
            String author = Console.ReadLine();

            Console.WriteLine("Blog Content : ");
            String content = Console.ReadLine();

            String query = $@"UPDATE [dbo].[Tbl_Blog]
                               SET [BlogTitle] = @BlogTitle
                                  ,[BlogAuthor] = @BlogAuthor
                                  ,[BlogContent] = @BlogContent
                                  ,[DeleteFlag] = 0
                             WHERE BlogId=@BlogId";

            SqlParameterModel model1 = new SqlParameterModel();
            model1.ParameterName = "@BlogId";
            model1.Value = id;
            SqlParameterModel model2 = new SqlParameterModel();
            model2.ParameterName = "@BlogTitle";
            model2.Value = title;
            SqlParameterModel model3 = new SqlParameterModel();
            model3.ParameterName = "@BlogAuthor";
            model3.Value = author;
            SqlParameterModel model4 = new SqlParameterModel();
            model4.ParameterName = "@BlogContent";
            model4.Value = content;

            var result = _adoDotNetServices.ExecuteQuery(query, [model1, model2, model3, model4]);
            Console.WriteLine(result == 1 ? "Update Successful." : "Update Failed.");
        }

        public void Delete()
        {
            Console.WriteLine("Blog Id : ");
            String id = Console.ReadLine();
            String queryInsert = $@"UPDATE [dbo].[Tbl_Blog]
                               SET [DeleteFlag] = 1
                             WHERE BlogId=@BlogId";
            SqlParameterModel model = new SqlParameterModel();
            model.ParameterName = "@BlogId";
            model.Value = id;
            var result = _adoDotNetServices.ExecuteQuery(queryInsert, [model]);
            Console.WriteLine(result == 1 ? "Delete Successful." : "Delete Failed.");
        }
    }
}
