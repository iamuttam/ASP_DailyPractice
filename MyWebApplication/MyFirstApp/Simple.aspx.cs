using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
namespace MyFirstApp
{
    public partial class Simple : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            /* textBox1.Focus();
             Response.Write(this.IsPostBack + "<br/>");
             if (IsPostBack == true)
                 Response.Write("Value of text " + textBox1.Text+"<br/>");
             if (!IsPostBack)
             {
                 CheckBoxList1.SelectedIndex = 1;                
             } */
            if (!IsPostBack)
            {
                Calendar1.Visible = false;
            }
        }

        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {
            if (Calendar1.Visible)
            {
                Calendar1.Visible = false;
            }
            else {
                Calendar1.Visible = true;
            }
        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
            TextBox1.Text = Calendar1.VisibleDate.ToShortDateString();
            Calendar1.Visible = false;
        }

        /* protected void Button1_Click(object sender, EventArgs e)
         {
             string str1 = textBox1.Text;
         }

         protected void Button2_Click(object sender, EventArgs e)
         {
             if (MaleRadioButton.Checked)
             {
                 Response.Write("Gender is" + MaleRadioButton.Text);
             }
             else if (FemaleRadioButton.Checked)
             {
                 Response.Write("Gender is " + FemaleRadioButton.Text);
             }
             else if (UnknownRadioButton.Checked)
             {
                 Response.Write("Gender is " + UnknownRadioButton.Text);
             }

             StringBuilder sbUserChoice = new StringBuilder();
             if (GraduateCheckBox.Checked)
             {
                 sbUserChoice.Append(GraduateCheckBox.Text);
             }
             if (PostGraduateCheckBox.Checked)
             {
                 sbUserChoice.Append(" , "+PostGraduateCheckBox.Text);
             }
             if (DoctrateCheckBox.Checked)
             {
                 sbUserChoice.Append(", "+DoctrateCheckBox.Text);
             }

             Response.Write("Qualification is : "+sbUserChoice+"<br/> <br/>");


             foreach (ListItem  li in CheckBoxList1.Items)
             {
                 if (li.Selected)
                 {
                     Response.Write("Text = " + li.Text);
                    // Response.Write("Tesxt = " + li.Value);
                    // Response.Write("Text = " + CheckBoxList1.Items.IndexOf(li));
                 }

             }
         }

         protected void Button3_Click(object sender, EventArgs e)
         {
             foreach (ListItem li  in CheckBoxList1.Items)
             {
                 li.Selected = true;
             }
         }

         protected void Button4_Click(object sender, EventArgs e)
         {
             foreach (ListItem li in CheckBoxList1.Items)
             {
                 li.Selected = false;
             }
         }

         protected void Button5_Click(object sender, EventArgs e)
         {
             if (FileUpload1.HasFile)
             {
                 string fileExtension = System.IO.Path.GetExtension(FileUpload1.FileName);
                 if (fileExtension.ToLower() != ".doc" && fileExtension.ToLower() != ".docx")
                 {
                     lblMessage.Text = "Only file with .doc and .docx extension  is allowed.";
                     lblMessage.ForeColor = System.Drawing.Color.Red;
                 }
                 else
                 {
                     int fileSize = FileUpload1.PostedFile.ContentLength;
                     if (fileSize > 2097152)
                     {
                         lblMessage.Text = "File Size Exceeded (2 MB)";
                         lblMessage.ForeColor = System.Drawing.Color.Red;
                     }
                     else { 
                         FileUpload1.SaveAs(Server.MapPath("~/Upload/" + FileUpload1.FileName));
                     lblMessage.Text = "File Uploaded";
                     lblMessage.ForeColor = System.Drawing.Color.Green;
                         }
                 }
             }
             else
             {
                 lblMessage.Text = "Please Select a file to Upload.";
                 lblMessage.ForeColor = System.Drawing.Color.Red;
             }

         } */



    }
}