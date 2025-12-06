<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DepartmentAndEmployeePage.aspx.cs" Inherits="EmployeeManagementSystem_with_SQL_DB.DepartmentAndEmployeePage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Employee Management System</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.3/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-rbsA2VBKQhggwzxH7pPCaAqO46MgnOM80zW1RWuH61DGLwZJEdK2Kadq2F9CUG65" crossorigin="anonymous"/>
</head>
<body>

    <nav class="navbar bg-white shadow-sm border-bottom border-success mb-4 py-3 sticky-top">
        <div class="container-fluid d-flex justify-content-between align-items-center">
            <h1 class="h4 fw-bold text-success m-0">Employee Management System</h1>
            <span class="text-muted">Admin Portal</span>
        </div>
    </nav>

    <form id="form1" runat="server" class="container-fluid py-4">
        <%-- Inputs --%>
        <div class="w-100 d-flex flex-row justify-content-center gap-4">
            <%-- Department --%>
            <div class="card shadow-sm w-50 p-4">
                <div class="form-group d-flex flex-column gap-3">
                    <h2 class="text-center fw-bold text-success">Add Department</h2>
                    <asp:TextBox ID="Department_Name_Input" runat="server" placeholder="Enter Department Name" class="form-control"></asp:TextBox>
                    <asp:TextBox ID="Department_Des_Input" runat="server" placeholder="Enter Department Description" class="form-control"></asp:TextBox>
                    <%-- Button Insert Department --%>
                    <asp:Button ID="Add_Departtment" runat="server" Text="Add Department" class="btn btn-primary" OnClick="Add_Departtment_Click" />
                    <asp:Button ID="Update_Department" runat="server" Text="Update Department" class="btn btn-primary" OnClick="Update_Department_Click" Visible="false" />
                    <asp:Label runat="server" ID="DepartmentInsertMessage" CssClass="mt-3 fw-semibold text-center"></asp:Label>
                </div>
            </div>

            <%-- Employee --%>
            <div class="card shadow-sm w-50 p-4">
                <div class="form-group d-flex flex-column gap-3">
                    <h2 class="text-center fw-bold text-success">Add Employee</h2>
                    <asp:TextBox ID="Employee_Name_Input" runat="server" placeholder="Enter Employee Name" class="form-control"></asp:TextBox>
                    <asp:TextBox ID="Employee_Email_Input" runat="server" placeholder="Enter Employee Email" class="form-control"></asp:TextBox>
                    <asp:TextBox ID="Employee_Phone_Input" runat="server" placeholder="Enter Employee Phone" class="form-control"></asp:TextBox>
                    <asp:TextBox ID="Employee_Salary_Input" runat="server" placeholder="Enter Employee Salary" class="form-control"></asp:TextBox>
                    <asp:TextBox ID="Employee_Join_Date" runat="server" placeholder="Enter Employee Joining" TextMode="Date" class="form-control"></asp:TextBox>
                    <%-- Drop Down --%>
                    <asp:DropDownList ID="MyDropDownList" runat="server" CssClass="form-select">
                    </asp:DropDownList>
                    <%-- Button Insert Employee --%>
                    <asp:Button ID="Add_Employee" runat="server" Text="Add Employee" class="btn btn-primary" OnClick="Add_Employee_Click" />
                    <asp:Button ID="Update_Employee" runat="server" Text="Update Department" class="btn btn-primary" OnClick="Update_Employee_Click" Visible="false" />
                    <asp:Label runat="server" ID="EmployeeInsertMessage" CssClass="mt-3 fw-semibold text-center"></asp:Label>
                </div>
            </div>
        </div>
        <%-- List --%>
        <div class="container-fluid mt-5">

            <div class="row g-4">
                <%-- Department List --%>
                <div class="col-md-6 col-12">
                    <asp:Label runat="server" ID="DeparmentListLabel"
                        CssClass="d-block text-center mb-2 fw-semibold text-success bg-success bg-opacity-10 border border-success rounded py-1" Visible="false">
                    </asp:Label>
                    <div class="card shadow border-success">
                        <div class="card-header bg-success text-white fw-bold text-center fs-5">
                            Department List
                        </div>

                        <div class="card-body table-responsive">
                            <asp:GridView ID="GridView1" runat="server"
                                AutoGenerateColumns="false"
                                DataKeyNames="DepartmentId"
                                CssClass="table table-hover align-middle text-center table-striped text-nowrap">

                                <Columns>
                                    <asp:BoundField HeaderText="Department ID" DataField="DepartmentId" />
                                    <asp:BoundField HeaderText="Department Name" DataField="DepartmentName" />
                                    <asp:BoundField HeaderText="Description" DataField="DepartmentDescription" />

                                    <%-- Action --%>
                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <div class="d-flex justify-content-center gap-2">
                                                <asp:Button runat="server" Text="Edit"
                                                    CssClass="btn btn-sm btn-outline-primary me-1" OnClick="Edit_Deparment_Click" />
                                                <asp:Button runat="server" Text="Delete"
                                                    CssClass="btn btn-sm btn-outline-danger" OnClick="Delete_Deparment_Click" />
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>

                <%-- Employee List --%>
                <div class="col-md-6 col-12">
                    <asp:Label runat="server" ID="EmployeeListLabel"
                        CssClass="d-block text-center mb-2 fw-semibold text-success bg-success bg-opacity-10 border border-success rounded py-1" Visible="false">
                    </asp:Label>

                    <div class="card shadow border-success">
                        <div class="card-header bg-success text-white fw-bold text-center fs-5">
                            Employee List
                        </div>

                        <div class="card-body table-responsive">
                            <asp:GridView ID="GridView2" runat="server"
                                AutoGenerateColumns="false"
                                DataKeyNames="EmployeeId"
                                CssClass="table table-hover align-middle text-center table-striped text-nowrap">

                                <Columns>
                                    <asp:BoundField HeaderText="Name" DataField="FullName" />
                                    <asp:BoundField HeaderText="Email" DataField="Email" />
                                    <asp:BoundField HeaderText="Phone" DataField="Phone" />
                                    <asp:BoundField HeaderText="Salary" DataField="Salary" />
                                    <asp:BoundField HeaderText="Join Date" DataField="JoinDate" />
                                    <asp:BoundField HeaderText="Department ID" DataField="DepartmentId" />

                                    <%-- Action --%>
                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <div class="d-flex justify-content-center gap-2">
                                                <asp:Button runat="server" Text="Edit"
                                                    CssClass="btn btn-sm btn-outline-primary me-1" OnClick="Edit_Employee_Click" />
                                                <asp:Button runat="server" Text="Delete"
                                                    CssClass="btn btn-sm btn-outline-danger" OnClick="Delete_Employee_Click"  OnClientClick="return confirm('Are you sure you want to delete this employee?');"/>
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>

                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.2.3/dist/js/bootstrap.bundle.min.js" integrity="sha384-kenU1KFdBIe4zVF0s0G1M5b4hcpxyD9F7jL+jjXkk+Q2h455rYXK/7HAuoJl+0I4" crossorigin="anonymous"></script>
</body>
</html>
