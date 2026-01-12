using ContactsDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactsBusinessLayer
{
    public class clsContact
    {
        private enum enMod { AddNew, Update };
        private enMod Mode = enMod.AddNew;

        public int ID { get; private set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int CountryID { get; set; }
        public string ImagePath { get; set; }

        public clsContact()
        {
            this.ID = -1;
            this.FirstName = string.Empty;
            this.LastName = string.Empty;
            this.Email = string.Empty;
            this.Phone = string.Empty;
            this.Address = string.Empty;
            this.DateOfBirth = DateTime.Now;
            this.CountryID = 1;
            this.ImagePath = string.Empty;

            Mode = enMod.AddNew;
        }

        private clsContact(int id, string firstName, string lastName, string email,
            string phone, string address, DateTime dateOfBirth,
            int countryID, string imagePath)
        {
            this.ID = id;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Email = email;
            this.Phone = phone;
            this.Address = address;
            this.DateOfBirth = dateOfBirth;
            this.CountryID = countryID;
            this.ImagePath = imagePath;

            Mode = enMod.Update;
        }

        public static clsContact Find(int ID)
        {
            string FirstName = "", LastName = "", Email = "", Phone = "", Address = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            int CountryID = -1;

            if(clsContactData.GetContactInfoByID(ID,ref FirstName, ref LastName,
                ref Email, ref Phone, ref Address, ref DateOfBirth, 
                ref CountryID, ref ImagePath))
            {
                return new clsContact(ID, FirstName, LastName, Email, Phone,
                    Address, DateOfBirth, CountryID, ImagePath);
            }
            else
            {
                return null;
            }
        }

        private bool _AddNewContact()
        {
            this.ID = clsContactData.AddNewContact(this.FirstName, this.LastName,
                this.Email, this.Phone, this.Address,
                this.DateOfBirth, this.CountryID, this.ImagePath);

            return this.ID != -1;
        }

        private bool _UpdateContact()
        {
            return clsContactData.UpdateContact(this.ID, this.FirstName, this.LastName,
                this.Email, this.Phone, this.Address,
                this.DateOfBirth, this.CountryID, this.ImagePath);
        }

        public bool Save()
        {

            switch (this.Mode)
            {
                case enMod.AddNew:

                    if (_AddNewContact()) 
                    {
                        Mode = enMod.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMod.Update:
                    return _UpdateContact();

                default:
                    return false;
            }

        }

        public static bool DeleteContact(int ID)
        {
            return clsContactData.DeleteContact(ID);
        }

        public static DataTable GetAllContacts()
        {
            return clsContactData.GetAllContacts();
        }

        public static bool IsContactExists(int ID)
        {
            return clsContactData.IsContactExists(ID);
        }

    }


}

