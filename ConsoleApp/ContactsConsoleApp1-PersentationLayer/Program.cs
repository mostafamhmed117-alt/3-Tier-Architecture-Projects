using System;
using System.Data;
using ContactsBusinessLayer;

namespace ContactsConsoleApp1_PersentationLayer
{
    internal class Program
    {
        static void TestFindContact(int ID)
        {
            clsContact Contact1 = clsContact.Find(ID);

            if (Contact1 != null)
            {
                Console.WriteLine($"ContactID : {Contact1.ID}");
                Console.WriteLine($"Name : {Contact1.FirstName} {Contact1.LastName}");
                Console.WriteLine($"Email : {Contact1.Email}");
                Console.WriteLine($"Phone : {Contact1.Phone}");
                Console.WriteLine($"Address : {Contact1.Address}");
                Console.WriteLine($"DateOfBirth : {Contact1.DateOfBirth}");
                Console.WriteLine($"CountryID : {Contact1.CountryID}");
                Console.WriteLine($"ImagePath : {Contact1.ImagePath}");
            }
            else
            {
                Console.WriteLine("Conatct [" + ID + "] Not Found");
            }
        }
        static void TestAddNewContact()
        {
            clsContact Contact1 = new clsContact();

            Contact1.FirstName = "Ramy";
            Contact1.LastName = "Hassan";
            Contact1.Email = "Rm@gmail.com";
            Contact1.Phone = "01154896325";
            Contact1.Address = "El-Mansoura";
            Contact1.DateOfBirth = new DateTime(2000, 8, 15, 10, 30, 0);
            Contact1.CountryID = 2;
            Contact1.ImagePath = "";

            if(Contact1.Save())
            {
                Console.WriteLine("Contact Added Successfully With ID = " + Contact1.ID);
            }
        }

        static void TestUpdateContact(int ID)
        {
            clsContact Contact1 = clsContact.Find(ID);

            if (Contact1 != null)
            {
                Contact1.FirstName = "Abdallah";
                Contact1.LastName = "Mahmoud";
                Contact1.Email = "Abd@gmail.com";
                Contact1.Phone = "01024510";
                Contact1.Address = "El-Aboor";
                Contact1.DateOfBirth = new DateTime(2002, 7, 4, 3, 25, 0);
                Contact1.CountryID = 2;
                Contact1.ImagePath = "";

                if (Contact1.Save())
                {
                    Console.WriteLine("Contact is updated successfully.");
                }
            }
            else
                Console.WriteLine("Not Found");
        }

        static void TestDeleteContact(int ID)
        {

            if(clsContact.isContactFound(ID))
            {
                if (clsContact.DeleteContact(ID))
                {
                    Console.WriteLine("Contact Deleted Successfully.");
                }
                else
                {
                    Console.WriteLine("Not Found.");
                }
            }
            else
            {
                Console.WriteLine("Contact With ID = " + ID + " Is Not Found");
            }
            
        }

        static void ListContacts()
        {
            DataTable dataTable = new DataTable();
            dataTable = clsContact.GetAllContacts();

            Console.WriteLine("Contacts:");

            foreach(DataRow row in dataTable.Rows)
            {
                Console.WriteLine($"{row["ContactID"]}, {row["FirstName"]} {row["LastName"]}");
            }
        }

        static void TestFindCountryByID(int ID)
        {
            clsCountriesBusinessLayer Country = clsCountriesBusinessLayer.FindCountry(ID);

            if(Country != null)
            {
                Console.WriteLine($"CountryID is {ID}");
                Console.WriteLine($"CountryName is {Country.CountryName}");
                Console.WriteLine($"Code is {Country.Code}");
                Console.WriteLine($"PhoneCode is {Country.PhoneCode}");
            }
            else
            {
                Console.WriteLine("Contry With ID " + ID + " Is Not Found!");
            }
        }

        static void TestFindCountryByName(string Name)
        {
            clsCountriesBusinessLayer Country = clsCountriesBusinessLayer.FindCountryByName(Name);

            if(Country != null)
            {
                Console.WriteLine($"Country ID is {Country.ID}");
                Console.WriteLine($"Country Name is {Country.CountryName}");
                Console.WriteLine($"Code is {Country.Code}");
                Console.WriteLine($"PhoneCode is {Country.PhoneCode}");
            }
            else
            {
                Console.WriteLine("Country With Name " + Name + " Is Not Found");
            }
        }

        static void TestAddNewCountry()
        {
            clsCountriesBusinessLayer Country = new clsCountriesBusinessLayer();

            Country.CountryName = "Egypt";
            Country.Code = "222";
            Country.PhoneCode = "020";

            if(Country.Save())
            {
                Console.WriteLine("Country Added Successfully.");
            }
            else
            {
                Console.WriteLine("Failed To Add The New Country Try Again.");
            }

        }

        static void TestUpdateCountry(int ID)
        {
            clsCountriesBusinessLayer Country = clsCountriesBusinessLayer.FindCountry(ID);
            if(Country != null)
            {
                Country.CountryName = "Libya";
                Country.Code = "444";
                Country.PhoneCode = "030";
                if( Country.Save())
                {
                    Console.WriteLine("Country Updated Successfully.");
                }
            }
            else
            {
                Console.WriteLine("Country With Id " + ID + " Is Not Found.");
            }
        }

        static void TestDeleteCountry(int ID)
        {
            if(clsCountriesBusinessLayer.IsCountryFound(ID))
            {
                if(clsCountriesBusinessLayer.DeleteCountryInfo(ID))
                {
                    Console.WriteLine("Country Is Deleted Successfully.");
                }
                else
                {
                    Console.WriteLine("Failed to Delete!");
                }
            }
            else
            {
                Console.WriteLine("Country With ID " + ID + " Is Not Found!");
            }
        }

        static void ListCountry()
        {
            DataTable dataTable = new DataTable();
            dataTable = clsCountriesBusinessLayer.ListAllCountry();

            foreach(DataRow row in dataTable.Rows)
            {
                Console.WriteLine($"{row["CountryID"]} : {row["CountryName"]} , {row["Code"]} , { row["PhoneCode"]}");
            }
        }

        static void Main(string[] args)
        {
            //TestFindCountryByID(1);
            //TestFindCountryByName("Germany");
            //TestAddNewCountry();
            //TestUpdateCountry(6);
            //TestDeleteCountry(6);
            //ListCountry();
            //if (clsCountriesBusinessLayer.IsCountryFoundByName("Germany"))
            //    Console.WriteLine("Is Found.");
            //else
            //    Console.WriteLine("Not Found!");
        }
    }
}
