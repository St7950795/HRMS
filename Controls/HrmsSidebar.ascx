<%@ Control Language="C#" %>
<%
    var page = (HRMS_Main.Controllers.DashboardPage)Page;
    var dashboard = page.DashboardUrl;
    var ticketRole = page.IsAdmin ? "Admin" : page.SidebarRole == "Manager" ? "Manager" : "Employee";
%>
<% if (page.SignedInProfile != null) { %>
<form id="HrmsLogoutForm" method="post" action="<%: ResolveUrl("~/login.aspx") %>" hidden>
    <input type="hidden" name="LogoutToken" value="<%: page.LogoutToken %>" />
</form>
<% } %>
<div class="sidebar" id="sidebar">
    <div class="sidebar-logo">
        <a href="<%: dashboard %>" class="logo logo-normal"><img src="/html/template/assets/img/logo.svg" alt="HRMS"></a>
        <a href="<%: dashboard %>" class="logo-small"><img src="/html/template/assets/img/logo-small.svg" alt="HRMS"></a>
        <a href="<%: dashboard %>" class="dark-logo"><img src="/html/template/assets/img/logo-white.svg" alt="HRMS"></a>
    </div>
    <div class="sidebar-inner slimscroll">
        <nav id="sidebar-menu" class="sidebar-menu" aria-label="Main menu">
            <ul>
                <li class="menu-title"><span>MAIN MENU</span></li>
                <% if (page.SidebarRole == "Admin") { %>
                    <li class="submenu">
						<a href="javascript:void(0);" >
							<i class="ti ti-smart-home"></i><span>Dashboard</span>
							<span class="badge badge-danger fs-10 fw-medium text-white p-1">Hot</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a href="<%: dashboard %>">Admin Dashboard</a></li>
							<li><a href="<%: ResolveUrl("~/OrganizationList.aspx") %>">Organisation List</a></li>
						</ul>
					</li>
					<li class="submenu">
						<a href="javascript:void(0);">
							<i class="ti ti-users"></i><span>Employees</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a href="<%: ResolveUrl("~/departments.aspx") %>">Add Department</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Add Role</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Add Designation</a></li>
							<li><a href="<%: dashboard %>#team-members">Employee List</a></li>
							<li><a href="<%: dashboard %>#team-members">Employee Grid</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Employee Details</a></li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<i class="ti ti-users"></i><span>Events</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a href="<%: ResolveUrl("~/Addevent.aspx") %>">Add  Event</a></li>
							<li><a href="<%: ResolveUrl("~/Eventtype.aspx") %>">Add Master Event</a></li>
							<li><a href="<%: ResolveUrl("~/Eventlist.aspx") %>">Event List</a></li>
							<li><a href="<%: ResolveUrl("~/Events.aspx") %>">Event Calendar</a></li>
							<li><a href="<%: ResolveUrl("~/FmEventCalendar.aspx") %>">Compact Event Calendar</a></li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<i class="ti ti-edit"></i><span>Training</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a href="<%: ResolveUrl("~/AddTraining.aspx") %>">Training List</a></li>
							<li><a href="<%: ResolveUrl("~/Trainers.aspx") %>">Trainers</a></li>
							<li><a href="<%: ResolveUrl("~/Addtrainingtype.aspx") %>">Training Type</a></li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<i class="ti ti-file"></i><span>Performance &amp; Goal</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li class="submenu">
								<a href="javascript:void(0);">Performance <span class="menu-arrow"></span></a>
								<ul>
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Performance Indicators</a></li>
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Performance Appraisal</a></li>
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Performance Review</a></li>
								</ul>
							</li>

							<li class="submenu">
								<a href="javascript:void(0);">Goal <span class="menu-arrow"></span></a>
								<ul>
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Goal Type</a></li>
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Goal Tracking</a></li>
								</ul>
							</li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<i class="ti ti-file"></i><span>Master Documents</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li class="submenu">
								<a href="javascript:void(0);">Add Master Documents <span class="menu-arrow"></span></a>
								<ul>
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Add Document Name(Admin)</a></li>
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Add Document Name(Employee)</a></li>
								</ul>
							</li>

							<li class="submenu">
								<a href="javascript:void(0);">Master Document List <span class="menu-arrow"></span></a>
								<ul>
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Admin Document List</a></li>
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Employee Document List</a></li>
								</ul>
							</li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<i class="ti ti-file"></i><span>Documents</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li class="submenu">
								<a href="javascript:void(0);">Upload Documents <span class="menu-arrow"></span></a>
								<ul>
									<li><a href="<%: ResolveUrl("~/AdminFileUpload.aspx") %>">Upload Document</a></li>
									<li><a href="<%: ResolveUrl("~/uploadeddocument.aspx") %>">Document List</a></li>
								</ul>
							</li>

							<li class="submenu">
								<a href="javascript:void(0);">Generate Letter <span class="menu-arrow"></span></a>
								<ul>
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Generate Offer Letter</a></li>
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Generate Resignation Letter</a></li>
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Generated Letters List</a></li>
								</ul>
							</li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<i class="ti ti-box"></i><span>Projects</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a href="<%: ResolveUrl("~/Projects.aspx") %>">Projects</a></li>
							<li><a href="<%: ResolveUrl("~/Tasks.aspx") %>">Tasks</a></li>
							<li><a href="<%: ResolveUrl("~/TaskBoard.aspx") %>">Task Board</a></li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<i class="ti ti-user-star "></i><span>Reports</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Employee Report</a></li>
							<li><a href="<%: ResolveUrl("~/AdminAttendance.aspx") %>">Attendance Report</a></li>
							<li><a href="<%: dashboard %>#leave">Leave Report</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">PaySlip Report</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Project Report</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Task Report</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Daily Report</a></li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<span><i class="ti ti-file-time"></i>Attendance</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li class="submenu">
								<a href="javascript:void(0);">Leaves<span class="menu-arrow"></span></a>
								<ul>
									<li><a href="<%: ResolveUrl("~/AdminAddLeaveType.aspx") %>">Add Leave Type</a></li>
									<li><a href="<%: ResolveUrl("~/AdminAddLeavesDeptwise.aspx") %>">Add Leave</a></li>
									<li><a href="<%: ResolveUrl("~/AdminDepartmentLeaveDetails.aspx") %>">Department Leave Details</a></li>
									<li><a href="<%: ResolveUrl("~/AdminManageLeaveSettings.aspx") %>">Leave Setting</a></li>
								</ul>
							</li>
							<li><a href="<%: ResolveUrl("~/AdminAttendance.aspx") %>">Attendance (Admin)</a></li>
							<li><a href="<%: ResolveUrl("~/AdminTimesheet.aspx") %>">Timesheet</a></li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<span><i class="ti ti-cash"></i>Payroll</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a href="<%: ResolveUrl("~/AdminAddEmployeeSalary.aspx") %>">Add Employee Salary</a></li>
							<li><a href="<%: ResolveUrl("~/AdminMasterPayroll.aspx") %>">Master Payroll</a></li>
							<li><a href="<%: ResolveUrl("~/AdminEmployeeSalaryList.aspx") %>">Employee Salary List</a></li>
							<li><a href="<%: ResolveUrl("~/AdminGeneratePayslips.aspx") %>">Generate Payslip Monthly</a></li>
							<li><a href="<%: ResolveUrl("~/AdminTransactionHistory.aspx") %>">Transaction History</a></li>
						</ul>
					</li>

					<li><a href="<%: ResolveUrl("~/PromotionList.aspx") %>"><span><i class="ti ti-speakerphone"></i>Promotion</span></a></li>
					<li><a href="<%: ResolveUrl("~/ResignationList.aspx") %>"><span><i class="ti ti-external-link"></i>Resignation</span></a></li>
					<li><a href="<%: ResolveUrl("~/TerminationList.aspx") %>"><span><i class="ti ti-circle-x"></i>Termination</span></a></li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<i class="ti ti-headset"></i><span>Help &amp; Supports</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Knowledge Base</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Activities</a></li>
						</ul>
					</li>
                <% } else if (page.SidebarRole == "Manager") { %>
                    <li><a href="<%: dashboard %>"><i class="ti ti-smart-home"></i><span>Dashboard</span></a></li>
                    <li class="submenu">
						<a href="javascript:void(0);">
							<i class="ti ti-box"></i><span>Projects</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a href="<%: dashboard %>#projects">Project</a></li>
							<li><a href="<%: dashboard %>#tasks">Task</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">TaskBoard</a></li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<span><i class="ti ti-file-time"></i>Leave</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li class="submenu">
								<a href="javascript:void(0);">Leaves<span class="menu-arrow"></span></a>
								<ul>
									<li><a href="<%: ResolveUrl("~/ViewLeaveRequests.aspx") %>">Leave Approval</a></li>
									<li><a href="<%: ResolveUrl("~/ManagerTimesheet.aspx") %>">Timesheet Approval</a></li>
									<li><a href="<%: ResolveUrl("~/LeaveAllocation.aspx") %>">Leave Allocation</a></li>
								</ul>
							</li>
						</ul>
					</li>
                <% } else { %>
                    <li class="submenu">
						<a href="javascript:void(0);" >
							<i class="ti ti-smart-home"></i><span>Dashboard</span>
							<span class="badge badge-danger fs-10 fw-medium text-white p-1">Hot</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a href="<%: dashboard %>">Employee Dashboard</a></li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<i class="ti ti-users"></i><span>Employees</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a href="<%: dashboard %>#my-profile">User Profile</a></li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<span><i class="ti ti-file-time"></i>Attendance</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li class="submenu">
								<a href="javascript:void(0);">Leaves<span class="menu-arrow"></span></a>
								<ul>
									<li><a href="<%: ResolveUrl("~/EmployeeLeaveApply.aspx") %>">Apply Leave</a></li>
									<li><a href="<%: ResolveUrl("~/EmployeeViewMyLeaveRequests.aspx") %>">Leave Details</a></li>
								</ul>
							</li>
							<li><a href="<%: ResolveUrl("~/AttendanceEmployee.aspx") %>#attendance-sheet">Attendance (Employee)</a></li>
							<li><a href="<%: ResolveUrl("~/EmployeeTimeSheet.aspx") %>">Timesheet</a></li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<span><i class="ti ti-cash"></i>Payroll</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a href="<%: ResolveUrl("~/EmployeePayslip.aspx") %>">Payslip</a></li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<i class=" ti ti-users "></i><span>Calender</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a href="<%: ResolveUrl("~/EVENTS1.aspx") %>">Events</a></li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<i class=" ti ti-users "></i><span>Performance</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Performance Review</a></li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<i class="ti ti-file"></i><span>Documents</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Company Letters</a></li>
							<li><a href="<%: ResolveUrl("~/Empuploadeddoc.aspx") %>">My Document</a></li>
							<li><a href="<%: ResolveUrl("~/EmpFileupload1.aspx") %>">Upload Document</a></li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<i class="ti ti-headset"></i><span>Help &amp; Supports</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Knowledge Base</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Activities</a></li>
						</ul>
					</li>
                <% } %>
                <li class="submenu">
                    <a href="javascript:void(0);">
                        <i class="ti ti-ticket"></i><span>Tickets</span>
                        <span class="menu-arrow"></span>
                    </a>
                    <ul>
                        <li><a href="<%: ResolveUrl("~/" + ticketRole + "Tickets.aspx") %>">Tickets</a></li>
                        <li><a href="<%: ResolveUrl("~/" + ticketRole + "TicketDetails.aspx") %>">Ticket Details</a></li>
                    </ul>
                </li>
                <% if (page.SignedInProfile != null) { %>
                    <li><button type="submit" form="HrmsLogoutForm" class="btn btn text-danger"><i class="ti ti-power"></i> Logout</button></li>
                <% } %>
            </ul>
        </nav>
    </div>
</div>