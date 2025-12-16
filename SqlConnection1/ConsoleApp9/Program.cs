
using System.Data;
using System.Data.SqlTypes;
using System.Runtime.InteropServices;
using ConsoleApp9;
using Microsoft.Data.SqlClient;
using System.Threading;

//PizzaMizza-nın menyu sistemini yığın.
/*1.Pizzalara bax
2. Pizza əlavə et
3. Pizza sil*/


using SqlConnection connection = new SqlConnection("Server=DESKTOP-4JGMDM6\\SQLEXPRESS;Database=PizzaMizzaDB;Trusted_Connection=true;TrustServerCertificate=true");
connection.Open();
Pizzas pizzas = new("Leziz", 21, 5);
Console.WriteLine("PizzaMizza-ya Xos Gelmisiniz!\n");
MAIN:
Console.WriteLine("----------------------------");
Console.WriteLine("1. Pizzalara bax");
Console.WriteLine("2. Pizza Elave et");
Console.WriteLine("3. Pizza Sil");
Console.WriteLine("0. Tetbiqden Cixmaq Ucun");
Console.WriteLine("----------------------------\n");

int choice = Convert.ToInt32(Console.ReadLine());
switch (choice)
{
    case 1:
        Console.WriteLine("Menyudaki Pizzalar:\n");
        ShowAllItems(connection);
        goto MAIN;

    case 2:
    InsertPart:
        Console.WriteLine($"Menyuya Elave Etmek Istediyin Pizza: {pizzas.Name}");
        SqlCommand InsertCommand = new SqlCommand($"insert into Pizzas values('{pizzas.Name}',{pizzas.Price},{pizzas.IngredientCount})", connection);
        var insertResult = InsertCommand.ExecuteNonQuery();
        if (insertResult == 0)
        {
            Console.WriteLine("Problem Yarandi.Menyuya elave edilmedi! ");
            goto InsertPart;
        }
        else
        {
            Console.WriteLine("Menyuya Ugurla Elave Edildi ");
        }
        goto MAIN;

    case 3:
    DeletePart:
        ShowAllItems(connection);
        Console.Write("Menyudan Sileceyin Pizzanin ID-sini Daxil Et: ");
        int idForDelete = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine(" ");
        SqlCommand DeleteCommand = new SqlCommand($"DELETE FROM Pizzas WHERE Id ={idForDelete}", connection);
        var deleteResult = DeleteCommand.ExecuteNonQuery();
        if (deleteResult == 0)
        {
            Console.WriteLine("Daxil Etdiyiniz ID-e Uygun Pizza Tapilmadi!");
            goto DeletePart;
        }
        else
        {
            Console.WriteLine("Pizza Menyudan Ugurla Silindi");
        }

        goto MAIN;

    case 0:
        break;

    default:
        Console.WriteLine(" ");
        Console.WriteLine("1,2,3(ve ya 0) Secimlerinden Birini Secdiyinize Emin Olun!\n");
        goto MAIN;
}

static void ShowAllItems(SqlConnection connection)
{
    SqlCommand ShowCommand = new SqlCommand("Select * From Pizzas", connection);
    SqlDataAdapter adapter = new SqlDataAdapter(ShowCommand);
    DataSet ds = new DataSet();
    adapter.Fill(ds);
    foreach (DataRow row in ds.Tables[0].Rows)
    {
        Console.WriteLine($"ID: {row["Id"]} | Ad: {row["Name"]} | Qiymet: {row["Price"]}$ | ErzaqSayi: {row["IngredientCount"]}\n");
    }
    return;
}