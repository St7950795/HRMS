<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="HRMS_Main.Login" Async="true" %>
<!DOCTYPE html>
<html lang="en">

<head>
	<meta charset="utf-8">
	<meta name="viewport" content="width=device-width, initial-scale=1.0, user-scalable=0">
	<meta name="description" content="Smarthr - Bootstrap Admin Template">
	<meta name="keywords" content="admin, estimates, bootstrap, business, html5, responsive, Projects">
	<meta name="author" content="Dreams technologies - Bootstrap Admin Template">
	<meta name="robots" content="noindex, nofollow">
	<title>Sign In</title>

	<!-- Favicon -->
	<link rel="shortcut icon" type="image/x-icon" href="template/assets/img/favicon.png">

	<!-- Apple Touch Icon -->
	<link rel="apple-touch-icon" sizes="180x180" href="template/assets/img/apple-touch-icon.png">

	<!-- Bootstrap CSS -->
	<link rel="stylesheet" href="template/assets/css/bootstrap.min.css">

	<!-- Feather CSS -->
	<link rel="stylesheet" href="template/assets/plugins/icons/feather/feather.css">

	<!-- Tabler Icon CSS -->
	<link rel="stylesheet" href="template/assets/plugins/tabler-icons/tabler-icons.css">

	<!-- Fontawesome CSS -->
	<link rel="stylesheet" href="template/assets/plugins/fontawesome/css/fontawesome.min.css">
	<link rel="stylesheet" href="template/assets/plugins/fontawesome/css/all.min.css">

	<!-- Main CSS -->
	<link rel="stylesheet" href="template/assets/css/style.css">

	<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@4.0.0/dist/css/bootstrap.min.css" integrity="sha384-Gn5384xqQ1aoWXA+058RXPxPg6fy4IWvTNh0E263XmFcJlSAwiGgFAW/dAiS6JXm" crossorigin="anonymous">
</head>

<body class="bg-white">

	<div id="global-loader" style="display: none;">
		<div class="page-loader"></div>
	</div>

	<!-- Main Wrapper -->
	<div class="main-wrapper">

		<div class="container-fuild">
			<div class="w-100 overflow-hidden position-relative flex-wrap d-block vh-100">
				<div class="row">
					<div class="col-lg-5">
						<div class="d-lg-flex align-items-center justify-content-center d-none flex-wrap vh-100 bg-primary-transparent">
							<div>
								<img src="template/assets/img/bg/authentication-bg-03.svg" alt="Img">
							</div>
						</div>
					</div>
					<div class="col-lg-7 col-md-12 col-sm-12">
						<div class="row justify-content-center align-items-center vh-100 overflow-auto flex-wrap">
							<div class="col-md-7 mx-auto vh-100">
								<% if (!string.IsNullOrEmpty(LoginDestination)) { %>
									<div class="text-center p-4">
										<a id="dashboardLink" href="<%: LoginDestination %>" class="btn btn-primary">Continue to dashboard</a>
									</div>
									<script>
										window.location.replace(document.getElementById("dashboardLink").href);
									</script>
								<% } else { %>
								<form id="LoginForm" runat="server" action="login.aspx" defaultbutton="SignInButton" class="vh-100">
<asp:HiddenField ID="LoginToken" runat="server" />
									<div class="vh-100 d-flex flex-column justify-content-between p-4 pb-0">
										<div class=" mx-auto mb-5 text-center">
											<img src="<%: LoginLogo %>" height="200" width="200"
												class="img-fluid" alt="Logo">
										</div>
										<div class="">
											<div class="text-center mb-3">
												<h2 class="mb-2">Sign In</h2>
											<% if (!String.IsNullOrEmpty(LoginError)) { %>
												<p class="text-danger" role="alert"><%: LoginError %></p>
											<% } %>
												<p class="mb-0">Please enter your details to sign in</p>
											</div>
											<div class="mb-3">
												<label for="EmailAddress" class="form-label">Email Address</label>
												<div class="input-group">
													<asp:TextBox ID="EmailAddress" runat="server" ClientIDMode="Static" TextMode="Email" autocomplete="username" MaxLength="256" required="required" placeholder="Enter Email ID" CssClass="form-control border-end-0" />
													<span class="input-group-text border-start-0">
														<i class="ti ti-mail"></i>
													</span>
												</div>
											</div>
											<div class="mb-3">
												<label for="Password" class="form-label">Password</label>
												<div class="pass-group">
													<asp:TextBox ID="Password" runat="server" ClientIDMode="Static" TextMode="Password" ValidateRequestMode="Disabled" autocomplete="current-password" MaxLength="1024" required="required" placeholder="Enter Password" CssClass="pass-input form-control" />
													<span class="ti toggle-password ti-eye-off"></span>
												</div>
											</div>
											<div class="d-flex align-items-center justify-content-between mb-3">
												<div class="d-flex align-items-center">
													<div class="form-check form-check-md mb-0">
														<asp:CheckBox ID="RememberMe" runat="server" ClientIDMode="Static" />
														<label for="RememberMe" class="form-check-label mt-0">Remember Me</label>
													</div>
												</div>
												<div class="text-end">
													<a href="template/forgot-password-2.html" class="link-danger">Forgot Password?</a>
												</div>
											</div>
											<div class="mb-3">
												<asp:Button ID="SignInButton" runat="server" Text="Sign In" CssClass="btn btn-primary w-100" OnClick="SignIn_Click" />
											</div>
											<div class="login-or">
												<span class="span-or">Or</span>
											</div>
											<div class="mt-2">
												<div class="d-flex align-items-center justify-content-center flex-wrap">
													<asp:HyperLink ID="GoogleSignInLink" runat="server" NavigateUrl="~/login.aspx?provider=google" CssClass="br-10 p-2 btn btn-outline-light border d-flex align-items-center justify-content-center">
														<img class="img-fluid m-1" src="template/assets/img/icons/google-logo.svg" alt="">
														<span>Sign in with Google</span>
													</asp:HyperLink>
												</div>
											</div>
										</div>
										<div class="mt-5 pb-4 text-center">
											<p class="mb-0 text-gray-9">Copyright &copy; 2025 - <%: OrganizationName %></p>
										</div>
									</div>
								</form>
								<% } %>
							</div>

						</div>
					</div>
				</div>
			</div>
		</div>
	</div>
	<!-- /Main Wrapper -->

	<!-- jQuery -->
	<script src="template/assets/js/jquery-3.7.1.min.js"></script>

	<!-- Bootstrap Core JS -->
	<script src="template/assets/js/bootstrap.bundle.min.js"></script>

	<!-- Feather Icon JS -->
	<script src="template/assets/js/feather.min.js"></script>

	<!-- Custom JS -->
	<script src="template/assets/js/script.js"></script>

</body>

</html>