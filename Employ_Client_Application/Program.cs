using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Employ_Client_Application
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string apiBaseUrl = "http://localhost:5149/api/Employees";
            HttpClient client = new HttpClient();
            try
            {
                Console.WriteLine("Fetching Employees from the Web API");
                List<Employee> employee = await client.GetFromJsonAsync<List<Employee>>(apiBaseUrl);
                if (employee != null && employee.Count > 0)
                {
                    Console.WriteLine("List of Employees from the employee Collection");
                    foreach (Employee emp in employee)
                    {
                        Console.WriteLine("Employee id:" + emp.Id );
                        Console.WriteLine("Employee Name:" + emp.Name);
                        Console.WriteLine("Employee Department:" + emp.Department);
                        Console.WriteLine("Employee MobileNo:" + emp.MobileNo);
                        Console.WriteLine("Employee email:" + emp.Email);
                        Console.WriteLine();
                        Console.WriteLine("---------------------");

                    }

                }
                else
                {
                    Console.WriteLine("No Employees found.");
                }
            }
            catch (HttpRequestException ex)
            {

                Console.WriteLine("Exception from API:" + ex.Message);
            }
            catch(Exception ex)
            {
                Console.WriteLine("Unknown Exception Occured :"+ex.Message);
            }
        }
    }
}
