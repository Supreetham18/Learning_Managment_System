using FLMWebFormsApp.Data.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace FLMWebFormsApp.Data.Dao
{
    public class StudentMasterDao : LmsDao
    {
        public override DataTable GetAllRecords() //gets all records from StudentMaster table
        {
            string query = "SELECT * FROM StudentMaster";
            return GetData(query);
        }

        //gets one record from StudentMaster table based on id
        public override DataTable GetOneRecord(int id) 
        {
            string query = "SELECT * FROM StudentMaster WHERE Id=" + id;
            return GetData(query);
        }

        //gets called for save, update, delete operations on StudentMaster table
        public override int SaveUpdateDelete(object model, string operation)
        {
            string query = "";
            StudentMaster student = (StudentMaster) model;
            if (operation.ToLower() == "save")
            {
                query = "insert into studentmaster(studname, emailid, password, gender, state, city, mobile, address, dob, photo, course) " +
                    "Values('"+student.StudentName+"', '"+student.EmailId+"', '"+student.Password+"', '"+student.Gender+"', '"+student.State+"', '"+student.City+"', '"+student.Mobile+"', '"+student.Address+"', '"+student.DOB+"', '"+student.Photo+"', '"+student.Course+"')";



            }
            else if (operation.ToLower() == "update")
            {
                query = "update studentmaster set";
            }
            else if (operation.ToLower() == "delete")
            {
                query = "delete from studentmaster where id=" +student.Id;
            }
            else 
            {
                return 0;
            }
            return PerformSaveUpdateDelete(query);
        }

    }
}