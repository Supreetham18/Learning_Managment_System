using FLMWebFormsApp.Data.Dao;
using FLMWebFormsApp.Data.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FLMWebFormsApp
{
    public partial class StudRegistation : System.Web.UI.Page
    {
        public object FileStudPhoto { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            //1st time page load the dropdown default value set to select state is 0
            if (!IsPostBack) { 
                DdlState.SelectedIndex = 0;
                ImgPhoto.Visible = false;
            }
        }

        protected void DdlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DdlState.SelectedIndex > 0) { 
                ListItem selectedItem = new ListItem("Select the city", "Select the city");
                DdlCity.Items.Clear();
                DdlCity.Items.Add(selectedItem);

                if (DdlState.SelectedIndex == 1)
                {
                    DdlCity.Items.Add(new ListItem("Hyderabad", "Hyderabad"));
                    DdlCity.Items.Add(new ListItem("Warangal", "Warangal"));
                    DdlCity.Items.Add(new ListItem("Nalgonda", "Nalgonda"));  
                }
                else if (DdlState.SelectedIndex == 2)
                {
                    DdlCity.Items.Add(new ListItem("Hyderabad2", "Hyderabad2"));
                    DdlCity.Items.Add(new ListItem("Warangal2", "Warangal2"));
                    DdlCity.Items.Add(new ListItem("Nalgonda2", "Nalgonda2"));
                }

                else if (DdlState.SelectedIndex == 3)
                {
                    DdlCity.Items.Add(new ListItem("Hyderabad3", "Hyderabad3"));
                    DdlCity.Items.Add(new ListItem("Warangal3", "Warangal3"));
                    DdlCity.Items.Add(new ListItem("Nalgonda3", "Nalgonda3"));
                }
                else if (DdlState.SelectedIndex == 4)
                {
                    DdlCity.Items.Add(new ListItem("Hyderabad", "Hyderabad"));
                    DdlCity.Items.Add(new ListItem("Warangal", "Warangal"));
                    DdlCity.Items.Add(new ListItem("Nalgonda", "Nalgonda"));
                }
                else if (DdlState.SelectedIndex == 5)
                {
                    DdlCity.Items.Add(new ListItem("Hyderabad", "Hyderabad"));
                    DdlCity.Items.Add(new ListItem("Warangal", "Warangal"));
                    DdlCity.Items.Add(new ListItem("Nalgonda", "Nalgonda"));
                }
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            CalDOB.Visible = true;
        }

        protected void CalDob_SelectionChanged(object sender, EventArgs e)
        {
            CalDOB.Visible = false;
            LblDob.Visible = true;
            LblDob.Text = CalDOB.SelectedDate.ToShortDateString();
        }

        protected void BtnUpload_Click(object sender, EventArgs e)
        {
            if (!(FileStudphoto.PostedFile.FileName.EndsWith(".png") || FileStudphoto.PostedFile.FileName.EndsWith(".jpg")))
            {
                LblError.Text = "Please select image only : type jpg/png";
                return;
            }
            else
            {
                string path = Server.MapPath("./Uploads/") + FileStudphoto.PostedFile.FileName;
                FileStudphoto.SaveAs(path);   
                ImgPhoto.ImageUrl = path;
                ImgPhoto.Visible = true;
            }
        }

        protected void BtnRegistor_Click(object sender, EventArgs e)
        {
            StudentMaster student = new StudentMaster();
            student.StudentName = TxtStudName.Text;
            student.EmailId = TxtEmail.Text;
            student.Password = TxtPassword.Text;
            student.Gender = RbtMale.Checked;
            student.State = DdlState.SelectedItem.Text;
            student.City = DdlCity.SelectedItem.Text;
            student.Mobile = TxtMobile.Text;
            student.Address = TxtAddress.Text;
            student.DOB = CalDOB.SelectedDate;
            student.Photo = Server.MapPath("./Uploads/") + FileStudphoto.PostedFile.FileName;
            student.Course = DdlCourse.SelectedValue;

            StudentMasterDao dao = new StudentMasterDao();
            int rowsAffected = dao.SaveUpdateDelete(student, "save");
            if (rowsAffected > 0)
            {
               Response.Redirect("StudentLogin.aspx");
            }
            else
            {
                LblError.Text = "Error occured while saving the data";
            }

        }
    }
}