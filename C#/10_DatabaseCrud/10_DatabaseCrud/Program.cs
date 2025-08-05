using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10_DatabaseCrud
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                //Crud-->Create-Read-Update-Delete

                Console.WriteLine("**** Menü Sipariş İşlemi Paneli ****");
                Console.WriteLine();

                Console.WriteLine("------------------------------");


                #region Kategori_Ekleme_İşlemi

                //Console.WriteLine("Eklemek İstediğiniz Kategori Adı:");
                //string categoryName = Console.ReadLine();

                //SqlConnection connection = new SqlConnection("Data Source=.\\SQLEXPRESS;initial catalog= EğitimKampiDb; integrated security=true");

                //connection.Open();
                //SqlCommand command = new SqlCommand("insert into dbo.TblCategory (CategoryName) values (@p1)", connection);
                //command.Parameters.AddWithValue("@p1", categoryName);
                //command.ExecuteNonQuery();
                //connection.Close();

                //Console.Write("Kategori Başarıyla Eklendi:");

                #endregion


                #region Ürün_Ekleme_İşlemi

                //string productName;
                //decimal productPrice;
                //bool productStatus;

                //Console.Write("Ürün Adı: ");
                //productName =Console.ReadLine();
                //Console.Write("Ürün Fiyatı: ");
                //productPrice = decimal.Parse(Console.ReadLine());   


                //SqlConnection connection = new SqlConnection("Data Source=.\\SQLEXPRESS;initial catalog= EğitimKampiDb; integrated security=true");
                //connection.Open();
                //SqlCommand command = new SqlCommand("insert into dbo.TblProduct (ProductName, ProductPrice, ProductStatus) values (@ProductName,@ProductPrice,@ProductStatus)", connection);
                //command.Parameters.AddWithValue("@productName", productName);
                //command.Parameters.AddWithValue("@productPrice", productPrice);
                //command.Parameters.AddWithValue("@productStatus", true);
                //command.ExecuteNonQuery();
                //connection.Close();
                //Console.WriteLine("Ürün Eklemesi Başarılı!");


                #endregion


                #region Ürün_Listeleme_İşlemi

                //SqlConnection connection = new SqlConnection("Data Source=.\\SQLEXPRESS;initial catalog= EğitimKampiDb; integrated security=true");

                //connection.Open();
                //SqlCommand command = new SqlCommand("select * from dbo.TblProduct", connection);
                //SqlDataAdapter adapter = new SqlDataAdapter(command);
                //DataTable dataTable = new DataTable();
                //adapter.Fill(dataTable);

                //foreach (DataRow row in dataTable.Rows)
                //{
                //    foreach (var item in row.ItemArray)

                //        Console.WriteLine(item.ToString() + " ");
                //}
                //Console.WriteLine();

            }
            #endregion


            #region Ürün_Silme_İşlemi

            //Console.Write("Silmek İstediğiniz Ürün ID'sini Giriniz:");
            //int productId = int.Parse(Console.ReadLine());

            //SqlConnection connection = new SqlConnection("Data Source=.\\SQLEXPRESS;initial catalog= EğitimKampiDb; integrated security=true");

            //connection.Open();

            //SqlCommand command = new SqlCommand("Delete From dbo.TblProduct Where Productid=@productid",connection);
            //command.Parameters.AddWithValue("@productid", productId);
            //command.ExecuteNonQuery();

            //connection.Close();

            //Console.WriteLine("Silme İşlemi Yapıldı!");

            #endregion


            #region Ürün Güncelleme İşlemi

            //Console.Write("Güncellemek İstediğiniz Ürün ID'sini Giriniz:");
            //int productid = int.Parse(Console.ReadLine());
                
            //Console.Write("Güncellemek İstediğiniz Ürün Adını Giriniz:");
            //string productName = Console.ReadLine();

            //Console.Write("Güncellemek İstediğiniz Ürün Fiyatını Giriniz:");
            //decimal productPrice = decimal.Parse(Console.ReadLine());

            //SqlConnection connection = new SqlConnection("Data Source=.\\SQLEXPRESS;initial catalog= EğitimKampiDb; integrated security=true");
            //connection.Open();
            //SqlCommand command = new SqlCommand("Update dbo.TblProduct Set ProductName=@productName, ProductPrice=@productPrice Where Productid=@productid", connection);
            //command.Parameters.AddWithValue("@productid", productid);
            //command.Parameters.AddWithValue("@productName", productName);
            //command.Parameters.AddWithValue("@productPrice", productPrice);
            //command.ExecuteNonQuery();

            //connection.Close();

            //Console.WriteLine("Güncelleme İşlemi Başarılı!");

            #endregion




        }

    }
    }

