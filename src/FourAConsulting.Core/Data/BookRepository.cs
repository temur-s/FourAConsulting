using FourAConsulting.Core.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Xml.Linq;

namespace FourAConsulting.Core.Data
{
    public class BookRepository : IBookRepository
    {
        private readonly string _connectionString;

        public BookRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        public List<Book> GetAll()
        {
            List<Book> books = new();
            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("sp_GetAllBooks", conn) { CommandType = CommandType.StoredProcedure };
            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while(reader.Read())
            {
                books.Add(new Book
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Title = reader["Title"].ToString()!,
                    Author = reader["Author"].ToString()!,
                    PublishYear = Convert.ToInt32(reader["PublishYear"]),
                    Description = reader["Description"] as string,
                    TableOfContents = ExtractHtml(reader["TableOfContents"] as string),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                });
            }
            return books;
        }

        public Book? GetById(int id)
        {
            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("sp_GetBookById", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if(reader.Read())
            {
                return new Book
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Title = reader["Title"].ToString()!,
                    Author = reader["Author"].ToString()!,
                    PublishYear = Convert.ToInt32(reader["PublishYear"]),
                    Description = reader["Description"] as string,
                    TableOfContents = ExtractHtml(reader["TableOfContents"] as string),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                };
            }
            return null;
        }

        public void Insert(Book book)
        {
            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("sp_InsertBook", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Title", book.Title);
            cmd.Parameters.AddWithValue("@Author", book.Author);
            cmd.Parameters.AddWithValue("@PublishYear", book.PublishYear);
            cmd.Parameters.AddWithValue("@Description", (object?)book.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TableOfContents", (object?)FormatXml(book.TableOfContents) ?? DBNull.Value);

            SqlParameter outParam = new("@NewId", SqlDbType.Int) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(outParam);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Update(Book book)
        {
            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("sp_UpdateBook", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Id", book.Id);
            cmd.Parameters.AddWithValue("@Title", book.Title);
            cmd.Parameters.AddWithValue("@Author", book.Author);
            cmd.Parameters.AddWithValue("@PublishYear", book.PublishYear);
            cmd.Parameters.AddWithValue("@Description", (object?)book.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TableOfContents", (object?)FormatXml(book.TableOfContents) ?? DBNull.Value);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("sp_DeleteBook", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        private static string? FormatXml(string? rawInput)
        {
            if(string.IsNullOrWhiteSpace(rawInput))
            {
                return null;
            }

            string trimmed = rawInput.Trim();

            // Quill produces "<p><br></p>" when the editor is completely empty
            if(trimmed == "<p><br></p>" || trimmed == "<p></p>" || trimmed == "<br>")
            {
                return null;
            }

            // If it's already a well-formed custom XML structure (like seed data), keep it as-is
            if(trimmed.StartsWith("<toc>", StringComparison.OrdinalIgnoreCase) &&
               trimmed.EndsWith("</toc>", StringComparison.OrdinalIgnoreCase))
            {
                return trimmed;
            }

            // Always wrap HTML content safely in CDATA to prevent XML malformation errors
            return $"<toc><content><![CDATA[{trimmed}]]></content></toc>";
        }

        private static string? ExtractHtml(string? xml)
        {
            if(string.IsNullOrWhiteSpace(xml))
                return null;

            string? content = null;

            try
            {
                var doc = XDocument.Parse(xml);
                content = doc.Root?.Element("content")?.Value;
            }
            catch
            {
                content = xml;
            }

            if(string.IsNullOrEmpty(content))
                return null;

            // Decode HTML entities if they were double-escaped in the database
            while(content.Contains("&lt;") || content.Contains("&gt;") || content.Contains("&amp;"))
            {
                string decoded = WebUtility.HtmlDecode(content);
                if(decoded == content) break;
                content = decoded;
            }

            return content;
        }
    }
}
