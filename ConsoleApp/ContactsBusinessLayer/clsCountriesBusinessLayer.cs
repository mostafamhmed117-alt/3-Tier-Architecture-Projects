using System;
using System.Data;
using ContactsDataAccessLayer;

namespace ContactsBusinessLayer
{
    public class clsCountriesBusinessLayer
    {
        public enum enMode { AddNew=0, Update=1 };
        public enMode Mode = enMode.AddNew;

        public int ID { get; set; }
        public string CountryName { get; set; }
        public string Code { get; set; }
        public string PhoneCode { get; set; }

        private clsCountriesBusinessLayer(int CountryID,string Name, string code, string phoneCode)
        {
            ID = CountryID;
            CountryName = Name;
            Mode = enMode.Update;
            Code = code;
            PhoneCode = phoneCode;
        }

        public clsCountriesBusinessLayer()
        {
            ID = -1;
            CountryName = "";
            Code = "";
            PhoneCode = "";
            Mode = enMode.AddNew;
        }
        
        public static clsCountriesBusinessLayer FindCountry(int ID)
        {
            string CountryName = "", Code = "", PhoneCode = "";
            if(clsCountriesDataAccess.GetCountryInfoByID(ID,ref CountryName, ref Code, ref PhoneCode))
            {
                return new clsCountriesBusinessLayer(ID,CountryName,Code,PhoneCode);
            }
            return null;
        }

        public static clsCountriesBusinessLayer FindCountryByName(string Name)
        {
            int CountryID = -1;
            string Code = "", PhoneCode = "";
            if (clsCountriesDataAccess.GetCountryInfoByName(ref CountryID, Name, ref Code, ref PhoneCode))
            {
                return new clsCountriesBusinessLayer(CountryID, Name, Code, PhoneCode);
            }
            return null;
        }

        private bool _AddNewCountry()
        {
            this.ID = clsCountriesDataAccess.AddNewCountry(this.CountryName,this.Code,this.PhoneCode);
            return (this.ID != -1);
        }

        private bool _UpdateCountry()
        {
            return clsCountriesDataAccess.UpdateCountry(this.ID,this.CountryName,this.Code,this.PhoneCode);
        }

        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if(_AddNewCountry())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    if(_UpdateCountry())
                        return true;
                    else
                        return false;
            }
            return false;
        }

        public static bool DeleteCountryInfo(int ID)
        {
            return clsCountriesDataAccess.DeleteCountry(ID);
        }

        public static bool IsCountryFound(int ID)
        {
            return clsCountriesDataAccess.IsCountryFound(ID);
        }

        public static bool IsCountryFoundByName(string Name)
        {
            return clsCountriesDataAccess.IsCountryFoundByName(Name);
        }

        public static DataTable ListAllCountry()
        {
            return clsCountriesDataAccess.GetAllCountry();
        }
    }
}
