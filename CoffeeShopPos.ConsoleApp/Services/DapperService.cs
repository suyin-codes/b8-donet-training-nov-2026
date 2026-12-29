using CoffeeShopPos.ConsoleApp.Dtos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace CoffeeShopPos.ConsoleApp.Services
{
    public class DapperService
    {
        private readonly string _connectionString;

        public DapperService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<ProductDto> GetAll()
        {
            using IDbConnection db = new SqlConnection(_connectionString);
            string query = "SELECT * FROM Products WHERE IsAvailable = 1 ORDER BY ProductID ASC";

            return db.Query<ProductDto>(query).ToList();
        }
         
        public ProductDto? GetById(int productId)
        {
            using IDbConnection db = new SqlConnection(_connectionString);
            string query = "SELECT * FROM Products WHERE ProductID = @ProductID AND IsAvailable = 1";

            return db.QueryFirstOrDefault<ProductDto>(query, new { ProductID = productId });
        }

        public List<ProductDto> SearchByName(string keyword)
        {
            using IDbConnection db = new SqlConnection(_connectionString);
            string query = @"SELECT * FROM Products 
                             WHERE (ProductName LIKE @Keyword OR Category LIKE @Keyword)
                               AND IsAvailable = 1";

            return db.Query<ProductDto>(query, new { Keyword = $"%{keyword}%" }).ToList();
        }

        public int Add(ProductDto product)
        {
            using IDbConnection db = new SqlConnection(_connectionString);
            string query = @"INSERT INTO Products (ProductName, Category, Price, StockQuantity, IsAvailable)
                             VALUES (@ProductName, @Category, @Price, @StockQuantity, @IsAvailable)";

            return db.Execute(query, product);
        }

        public int Update(ProductDto product)
        {
            using IDbConnection db = new SqlConnection(_connectionString);
            string query = @"UPDATE Products 
                             SET ProductName = @ProductName,
                                 Category = @Category,
                                 Price = @Price,
                                 StockQuantity = @StockQuantity,
                                 IsAvailable = @IsAvailable
                             WHERE ProductID = @ProductID AND IsAvailable = 1";

            return db.Execute(query, product);
        }

        public int Delete(int productId)
        {
            using IDbConnection db = new SqlConnection(_connectionString);
            string query = "UPDATE Products SET IsAvailable = 0 WHERE ProductID = @ProductID";

            return db.Execute(query, new { ProductID = productId });
        }
    }
}