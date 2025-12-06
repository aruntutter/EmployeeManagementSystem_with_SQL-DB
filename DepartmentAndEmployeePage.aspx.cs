using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeManagementSystem_with_SQL_DB
{
    public partial class DepartmentAndEmployeePage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DisplayData();
                DisplayDropDown();
            }
        }

        private SqlConnection GetDeparmentConnection() { return new SqlConnection(ConfigurationManager.ConnectionStrings["EmployeeManagementDBConnection"].ConnectionString); }

        void ClearDepartmentFields()
        {
            Department_Name_Input.Text = "";
            Department_Des_Input.Text = "";
        }
        void ClearEmployeeFields()
        {
            Employee_Name_Input.Text = "";
            Employee_Email_Input.Text = "";
            Employee_Phone_Input.Text = "";
            Employee_Salary_Input.Text = "";
            Employee_Join_Date.Text = "";
            MyDropDownList.SelectedIndex = 0;

        }

        //Display Data
        protected void DisplayData()
        {
            using (SqlConnection conStr = GetDeparmentConnection())
            {
                SqlCommand DepartmentCmd = new SqlCommand("SELECT DepartmentId, DepartmentName, DepartmentDescription FROM Department", conStr);
                SqlCommand EmployeeCmd = new SqlCommand("SELECT EmployeeId, FullName, Email, Phone, Salary, JoinDate, DepartmentId FROM Employee", conStr);

                SqlDataAdapter departmentData = new SqlDataAdapter(DepartmentCmd);
                DataTable departmentDt = new DataTable();
                departmentData.Fill(departmentDt);
                GridView1.DataSource = departmentDt;
                GridView1.DataBind();

                SqlDataAdapter employeeData = new SqlDataAdapter(EmployeeCmd);
                DataTable employeeDt = new DataTable();
                employeeData.Fill(employeeDt);
                GridView2.DataSource = employeeDt;
                GridView2.DataBind();
            }
        }

        // Display DropDown
        protected void DisplayDropDown()
        {
            using (SqlConnection conStr = GetDeparmentConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT DepartmentId, DepartmentName FROM Department", conStr);
                DataTable dt = new DataTable();
                da.Fill(dt);

                MyDropDownList.DataSource = dt;
                MyDropDownList.DataTextField = "DepartmentName";
                MyDropDownList.DataValueField = "DepartmentId";
                MyDropDownList.DataBind();

                MyDropDownList.Items.Insert(0, new ListItem("-- Select Department --", "0"));
            }

        }

        //Insert Department
        protected void Add_Departtment_Click(object sender, EventArgs e)
        {
            string departmentName = Department_Name_Input.Text;
            string departmentDescription = Department_Des_Input.Text;


            if (departmentName != "")
            {
                using (SqlConnection conStr = GetDeparmentConnection())
                {
                    SqlCommand cmd = new SqlCommand("INSERT INTO Department(DepartmentName, DepartmentDescription) VALUES(@dname, @ddescription)", conStr);
                    cmd.Parameters.AddWithValue("@dname", departmentName);
                    cmd.Parameters.AddWithValue("@ddescription", departmentDescription);
                    conStr.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        // Success
                        DepartmentInsertMessage.Text = "Department Inserted Successfully!";
                        DepartmentInsertMessage.CssClass = "mt-2 text-success fw-bold";
                    }
                    else
                    {
                        // Failed
                        DepartmentInsertMessage.Text = "Department Insertion Failled!";
                        DepartmentInsertMessage.CssClass = "mt-2 text-warning fw-bold";
                    }

                    conStr.Close();
                }

                DisplayData();
                DisplayDropDown();
                ClearDepartmentFields();
            }
            else
            {
                DepartmentInsertMessage.Text = "Department Name is required!";
                DepartmentInsertMessage.CssClass = "mt-2 text-warning fw-bold";
            }
        }

        //Insert Employee
        protected void Add_Employee_Click(object sender, EventArgs e)
        {
            string fullname = Employee_Name_Input.Text;
            string email = Employee_Email_Input.Text.Trim();
            bool isValid = Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

            if (!isValid)
            {
                EmployeeInsertMessage.Text = "Invalid email address!";
                EmployeeInsertMessage.CssClass = "mt-2 text-danger fw-bold";
                Employee_Email_Input.Focus();
                return;
            }

            if (email != "")
            {
                using (SqlConnection conStr = GetDeparmentConnection())
                {
                    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Employee WHERE Email = @Email", conStr);
                    cmd.Parameters.AddWithValue("@Email", email);
                    conStr.Open();
                    int emailCount = Convert.ToInt32(cmd.ExecuteScalar());
                    conStr.Close();
                    if (emailCount > 0)
                    {
                        EmployeeInsertMessage.Text = "Email already exists!";
                        EmployeeInsertMessage.CssClass = "mt-2 text-danger fw-bold";
                        Employee_Email_Input.Focus();
                        return;
                    }
                }
            }

            string phone = string.IsNullOrWhiteSpace(Employee_Phone_Input.Text) ? "-" : Employee_Phone_Input.Text;
            decimal salary = string.IsNullOrWhiteSpace(Employee_Salary_Input.Text) ? 0 : Convert.ToDecimal(Employee_Salary_Input.Text);
            DateTime joinDate = string.IsNullOrWhiteSpace(Employee_Join_Date.Text) ? DateTime.Today : Convert.ToDateTime(Employee_Join_Date.Text);

            if (joinDate > DateTime.Today)
            {
                EmployeeInsertMessage.Text = "Join date cannot be in the future!";
                EmployeeInsertMessage.CssClass = "text-danger fw-bold";
                return;
            }

            int departmentId = Convert.ToInt32(MyDropDownList.SelectedValue);

            if (fullname != "" && email != "" && joinDate != DateTime.MinValue && departmentId != 0)
            {
                using (SqlConnection conStr = GetDeparmentConnection())
                {
                    SqlCommand cmd = new SqlCommand("INSERT INTO Employee(FullName, Email, Phone, Salary, JoinDate, DepartmentId) VALUES(@fname, @email, @phone, @salary, @joindate, @did)", conStr);
                    cmd.Parameters.AddWithValue("@fname", fullname);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@salary", salary);
                    cmd.Parameters.AddWithValue("@joindate", joinDate);
                    cmd.Parameters.AddWithValue("did", departmentId);
                    conStr.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        // Success
                        EmployeeInsertMessage.Text = "Employee Inserted Successfully!";
                        EmployeeInsertMessage.CssClass = "mt-2 text-success fw-bold";
                    }
                    else
                    {
                        // Failed
                        EmployeeInsertMessage.Text = "Employee Insertion Failled!";
                        EmployeeInsertMessage.CssClass = "mt-2 text-warning fw-bold";
                    }

                    conStr.Close();
                }

                DisplayData();
                ClearEmployeeFields();
            }
            else
            {
                EmployeeInsertMessage.Text = "Please fill the required fileds!";
                EmployeeInsertMessage.CssClass = "mt-2 text-warning fw-bold";
            }
        }

        // Update Department
        protected void Edit_Deparment_Click(object sender, EventArgs e)
        {

            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            int SelectedID = Convert.ToInt32(GridView1.DataKeys[row.RowIndex].Value);

            ViewState["EditID"] = SelectedID;

            Add_Departtment.Visible = false;
            Update_Department.Visible = true;

            using (SqlConnection conStr = GetDeparmentConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT DepartmentId, DepartmentName, DepartmentDescription FROM Department WHERE DepartmentId = @did", conStr);
                cmd.Parameters.AddWithValue("@did", SelectedID);
                conStr.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Department_Name_Input.Text = reader["DepartmentName"].ToString();
                    Department_Des_Input.Text = reader["DepartmentDescription"].ToString();
                }
            }

        }

        protected void Update_Department_Click(object sender, EventArgs e)
        {
            string departmentName = Department_Name_Input.Text;
            string departmentDescription = Department_Des_Input.Text;
            int SelectedID = Convert.ToInt32(ViewState["EditID"]);

            if (departmentName != "")
            {
                using (SqlConnection conStr = GetDeparmentConnection())
                {
                    SqlCommand cmd = new SqlCommand("UPDATE Department SET DepartmentName = @dname, DepartmentDescription = @ddescription WHERE DepartmentId = @did", conStr);
                    cmd.Parameters.AddWithValue("@dname", departmentName);
                    cmd.Parameters.AddWithValue("@ddescription", departmentDescription);
                    cmd.Parameters.AddWithValue("@did", SelectedID);
                    conStr.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        // Success
                        DeparmentListLabel.Visible = true;
                        DeparmentListLabel.Text = "Department Updated Successfully!";
                        DeparmentListLabel.CssClass = "d-block text-center mb-2 fw-semibold text-success bg-success bg-opacity-10 border border-success rounded py-1";
                    }
                    else
                    {
                        // Failed
                        DeparmentListLabel.Visible = true;
                        DeparmentListLabel.Text = "Department Updation Failed!";
                        DeparmentListLabel.CssClass = "d-block text-center mb-2 fw-semibold text-danger bg-danger bg-opacity-10 border border-danger rounded py-1";
                    }

                    conStr.Close();
                }

                Add_Departtment.Visible = true;
                Update_Department.Visible = false;
                DisplayData();
                DisplayDropDown();
                ClearDepartmentFields();
            }
            else
            {
                DeparmentListLabel.Text = "Department name is required!";
                DeparmentListLabel.CssClass = "d-block text-center mb-2 fw-semibold text-warning bg-warning bg-opacity-10 border border-warning rounded py-1";
            }
        }

        // Update Employee
        protected void Edit_Employee_Click(object sender, EventArgs e)
        {

            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            int SelectedID = Convert.ToInt32(GridView2.DataKeys[row.RowIndex].Value);

            ViewState["EmployeeEditID"] = SelectedID;

            Add_Employee.Visible = false;
            Update_Employee.Visible = true;

            using (SqlConnection conStr = GetDeparmentConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT EmployeeId, FullName, Email, Phone, Salary, JoinDate, DepartmentId FROM Employee WHERE EmployeeId = @eid", conStr);
                cmd.Parameters.AddWithValue("@eid", SelectedID);
                conStr.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Employee_Name_Input.Text = reader["FullName"].ToString();
                    Employee_Email_Input.Text = reader["Email"].ToString();
                    Employee_Phone_Input.Text = reader["Phone"].ToString();
                    Employee_Salary_Input.Text = reader["Salary"].ToString();
                    DateTime jd = Convert.ToDateTime(reader["JoinDate"]);
                    Employee_Join_Date.Text = jd.ToString("yyyy-MM-dd");
                    MyDropDownList.SelectedValue = reader["DepartmentId"].ToString();
                }
            }

        }

        protected void Update_Employee_Click(object sender, EventArgs e)
        {
            string fullname = Employee_Name_Input.Text;
            string email = Employee_Email_Input.Text;
            string phone = string.IsNullOrWhiteSpace(Employee_Phone_Input.Text) ? "-" : Employee_Phone_Input.Text;
            decimal salary = string.IsNullOrWhiteSpace(Employee_Salary_Input.Text) ? 0 : Convert.ToDecimal(Employee_Salary_Input.Text);
            DateTime joinDate = string.IsNullOrWhiteSpace(Employee_Join_Date.Text) ? DateTime.Today : Convert.ToDateTime(Employee_Join_Date.Text);
            int departmentId = Convert.ToInt32(MyDropDownList.SelectedValue);
            int SelectedID = Convert.ToInt32(ViewState["EmployeeEditID"]);

            if (fullname != "")
            {
                using (SqlConnection conStr = GetDeparmentConnection())
                {
                    SqlCommand cmd = new SqlCommand("UPDATE Employee SET FullName = @fname, Email = @email,Phone = @phone, Salary = @salary, JoinDate = @joindate, DepartmentId = @did WHERE EmployeeId = @eid", conStr);
                    cmd.Parameters.AddWithValue("@fname", fullname);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@salary", salary);
                    cmd.Parameters.AddWithValue("@joindate", joinDate);
                    cmd.Parameters.AddWithValue("did", departmentId);
                    cmd.Parameters.AddWithValue("@eid", SelectedID);
                    conStr.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        // Success
                        EmployeeListLabel.Visible = true;
                        EmployeeListLabel.Text = "Employee Updated Successfully!";
                        EmployeeListLabel.CssClass = "d-block text-center mb-2 fw-semibold text-success bg-success bg-opacity-10 border border-success rounded py-1";
                    }
                    else
                    {
                        // Failed
                        EmployeeListLabel.Visible = true;
                        EmployeeListLabel.Text = "Employee Updation Failed!";
                        EmployeeListLabel.CssClass = "d-block text-center mb-2 fw-semibold text-danger bg-danger bg-opacity-10 border border-danger rounded py-1";
                    }

                    conStr.Close();
                }

            }
            else
            {
                EmployeeListLabel.Text = "Employee name is required!";
                EmployeeListLabel.CssClass = "d-block text-center mb-2 fw-semibold text-warning bg-warning bg-opacity-10 border border-warning rounded py-1";
            }

            Add_Employee.Visible = true;
            Update_Employee.Visible = false;
            DisplayData();
            ClearDepartmentFields();

            Employee_Name_Input.Text = "";
            Employee_Email_Input.Text = "";
            Employee_Phone_Input.Text = "";
            Employee_Salary_Input.Text = "";
            Employee_Join_Date.Text = "";
            MyDropDownList.SelectedIndex = 0;

        }

        // Delete Department
        protected void Delete_Deparment_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            int SelectedID = Convert.ToInt32(GridView1.DataKeys[row.RowIndex].Value);

            using (SqlConnection conStr = GetDeparmentConnection())
            {
                SqlCommand EmployeeeCmd = new SqlCommand("SELECT COUNT(*) FROM Employee WHERE DepartmentId = @departmentID", conStr);
                SqlCommand DepartmentCmd = new SqlCommand("DELETE FROM Department WHERE DepartmentId = @selectedID", conStr);
                conStr.Open();
                EmployeeeCmd.Parameters.AddWithValue("@departmentID", SelectedID);
                int count = Convert.ToInt32(EmployeeeCmd.ExecuteScalar());

                if (count > 0)
                {
                    DeparmentListLabel.Visible = true;
                    DeparmentListLabel.Text = "Employee exists in this Department, can't delete!";
                    DeparmentListLabel.CssClass = "d-block text-center mb-2 fw-semibold text-warning bg-warning bg-opacity-10 border border-warning rounded py-1";
                }
                else
                {
                    DepartmentCmd.Parameters.AddWithValue("@selectedID", SelectedID);
                    int rowsAffected = DepartmentCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        DeparmentListLabel.Visible = true;
                        DeparmentListLabel.Text = "Department Deleted Successfully!";
                        DeparmentListLabel.CssClass = "d-block text-center mt-2 fw-semibold text-success bg-success bg-opacity-10 border border-success rounded py-1";
                    }
                    else
                    {
                        DeparmentListLabel.Visible = true;
                        DeparmentListLabel.Text = "Employee exists in this Department, can't delete!";
                        DeparmentListLabel.CssClass = "d-block text-center mb-2 fw-semibold text-warning bg-warning bg-opacity-10 border border-warning rounded py-1";
                    }

                }
            }

            DisplayData();
        }
        // Delete Employee
        protected void Delete_Employee_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            int SelectedID = Convert.ToInt32(GridView2.DataKeys[row.RowIndex].Value);

            using (SqlConnection conStr = GetDeparmentConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Employee WHERE EmployeeId = @employeeID", conStr);
                cmd.Parameters.AddWithValue("@employeeID", SelectedID);
                conStr.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    EmployeeListLabel.Visible = true;
                    EmployeeListLabel.Text = "Employee Deleted Successfully!";
                    EmployeeListLabel.CssClass = "d-block text-center mb-2 fw-semibold text-success bg-success bg-opacity-10 border border-success rounded py-1";
                }
                else
                {
                    EmployeeListLabel.Visible = true;
                    EmployeeListLabel.Text = "Employee Deletion Failed!";
                    EmployeeListLabel.CssClass = "d-block text-center mb-2 fw-semibold text-danger bg-danger bg-opacity-10 border border-danger rounded py-1";
                }

            }

            DisplayData();
        }
    }
}