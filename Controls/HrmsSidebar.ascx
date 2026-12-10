<%@ Control Language="C#" %>
<%
    var page = (HRMS_Main.Controllers.DashboardPage)Page;
    var dashboard = page.DashboardUrl;
%>
<div class="sidebar" id="sidebar">
    <div class="sidebar-logo">
        <a href="<%: dashboard %>" class="logo logo-normal"><img src="html/template/assets/img/logo.svg" alt="HRMS"></a>
        <a href="<%: dashboard %>" class="logo-small"><img src="html/template/assets/img/logo-small.svg" alt="HRMS"></a>
        <a href="<%: dashboard %>" class="dark-logo"><img src="html/template/assets/img/logo-white.svg" alt="HRMS"></a>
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
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Organisation List</a></li>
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

					<li class="submenu">
						<a href="javascript:void(0);">
							<i class="ti ti-users"></i><span>Events</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Add  Event</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Add Master Event</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Event List</a></li>

						</ul>
					</li>

					</li>
					<li class="submenu">
						<a href="javascript:void(0);">
							<i class="ti ti-edit"></i><span>Training</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Training List</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS"> Trainers</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Training Type</a></li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<i class="ti ti-file"></i><span>Performance & Goal</span>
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
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Upload Document</a></li>
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Document List</a></li>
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
								<li><a href="<%: dashboard %>#projects">Project</a></li>
								<li><a href="<%: dashboard %>#tasks">Task</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">TaskBoard</a></li>
							</ul>
						</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<i class="ti ti-user-star "></i><span>Reports</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Employee Report</a></li>
							<li><a href="<%: dashboard %>#attendance">Attendance Report</a></li>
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
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Add Leave Type</a></li>
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Add Leave</a></li>
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Department Leave Deatils</a></li>
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Leave Setting</a></li>
								</ul>
							</li>

							<li><a href="<%: dashboard %>#attendance">Attendance (Admin)</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Timesheet</a></li>
							
						</ul>
					</li>
					<li class="submenu">
						<a href="javascript:void(0);">
							<span><i class="ti ti-cash"></i>Payroll</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Add Employee Salary</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Master Payroll</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Employee Salary List</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Generate Payslip Monthly</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Transaction History</a></li>
						</ul>
					</li>

					<li ><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS"><span><i class="ti ti-speakerphone"></i>Promotion</span></a></li>
					<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS"><span><i class="ti ti-external-link"></i>Resignation</span></a></li>
					<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS"><span><i class="ti ti-circle-x"></i>Termination</span></a></li>



					<li class="submenu">
						<a href="javascript:void(0);">
							<i class="ti ti-headset"></i><span>Help & Supports</span>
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
									<li><a href="<%: dashboard %>#leave">Leave Approval</a></li>
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Timesheet Approval</a></li>
									<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Leave Allocation</a></li>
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
									
									<li><a href="<%: dashboard %>#leave">Apply Leave</a></li>
									<li><a href="<%: dashboard %>#leave-details">Leave Details</a></li>
								</ul>
							</li>
							<li><a href="<%: dashboard %>#attendance">Attendance (Employee)</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Timesheet</a></li>
							
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<span><i class="ti ti-cash"></i>Payroll</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Payslip</a></li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<i class=" ti ti-users "></i><span>Calender</span>
							<span class="menu-arrow"></span>
						</a>
						<ul>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Events</a></li>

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
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">My Document</a></li>
							<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Upload Document</a></li>
						</ul>
					</li>

					<li class="submenu">
						<a href="javascript:void(0);">
							<i class="ti ti-headset"></i><span>Help & Supports</span>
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
					<span><i class="ti ti-cash"></i>Tickets</span>
					<span class="menu-arrow"></span>
				</a>
				<ul>
					<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Tickets</a></li>
					<li><a aria-disabled="true" class="text-muted" title="This page is unavailable in HRMS">Ticket Details</a></li>
				</ul>
			</li>
                <% if (page.SignedInProfile != null) { %>
                    <li><button type="button" class="btn btn text-danger" onclick="document.getElementById('DashboardLogout').click()"><i class="ti ti-power"></i> Logout</button></li>
                <% } %>
            </ul>
        </nav>
    </div>
</div>
