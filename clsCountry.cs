using ContactsDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactsBusinessLayer
{
    public class clsCountry
    {
        public int ID { get; private set; }
        public string CountryName { get; set; }
        public string Code { get; set; }
        public string PhoneCode { get; set; }

        enum enMode { AddNew, Update };
        enMode Mode;

        public clsCountry()
        {
            this.ID = -1;
            this.CountryName = string.Empty;
            this.Code = string.Empty;
            this.PhoneCode = string.Empty;
            Mode = enMode.AddNew;
        }

        private clsCountry(int id, string CountryName, string Code, string PhoneCode)
        {
            this.ID = id;
            this.CountryName = CountryName;
            this.Code = Code;
            this.PhoneCode = PhoneCode;
            Mode = enMode.Update;
        }

        public static clsCountry Find(int CountryID)
        {
            string CountryName = string.Empty;
            string Code = string.Empty;
            string PhoneCode = string.Empty;

            if (clsCountryData.GetCountryInfoByID(CountryID, ref CountryName, ref Code, ref PhoneCode))
            {
                return new clsCountry(CountryID, CountryName, Code, PhoneCode);
            }
            else
            {
                return null;
            }
        }

        public static clsCountry Find(string CountryName)
        {
            int CountryID = -1;
            string Code = string.Empty;
            string PhoneCode = string.Empty;

            if (clsCountryData.GetCountryInfoByCountryName(ref CountryID, CountryName, ref Code, ref PhoneCode))
            {
                return new clsCountry(CountryID, CountryName, Code, PhoneCode);
            }
            else
            {
                return null;
            }
        }
        private bool _AddNewCountry()
        {

            this.ID = clsCountryData.AddNewCountry(this.CountryName, this.Code, this.PhoneCode);

            return (this.ID != -1);
        }

        private bool _UpdateCountry()
        {
            return clsCountryData.UpdateCountry(this.ID, this.CountryName, this.Code, this.PhoneCode);
        }

        public bool Save()
        {
            switch (this.Mode)
            {
                case enMode.AddNew:
                    if (_AddNewCountry())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateCountry();

                

            }
            return false;
        }

        public static bool DeleteCountry(int CountryID)
        {
            return clsCountryData.DeleteCountry(CountryID);
        }

        public static DataTable GetCountryList()
        {
            return clsCountryData.GetAllCountries();
        }

        public static bool IsCountryExists(int CountryID)
        {
            return clsCountryData.IsCountryExists(CountryID);
        }

        public static bool IsCountryExists(string CountryName)
        {
            return clsCountryData.IsCountryExists(CountryName);
        }

    }

}
