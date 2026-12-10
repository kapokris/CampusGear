using CampusGear.Web.Areas.Identity.Pages.Account;
using CampusGear.Web.Models;
using CampusGear.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace CampusGear.Web.Tests
{
    // Tests the register page: the login is deleted again when the API call fails.
    [TestClass]
    public class RegisterModelTests
    {
        private Mock<UserManager<IdentityUser>> _userManager = null!;
        private Mock<SignInManager<IdentityUser>> _signInManager = null!;
        private Mock<IUserApiService> _userApi = null!;
        private RegisterModel _model = null!;

        [TestInitialize]
        public void Setup()
        {
            // UserManager and SignInManager need constructor arguments, the mocks just pass nulls / empty mocks
            var store = new Mock<IUserStore<IdentityUser>>();

            _userManager = new Mock<UserManager<IdentityUser>>(
                store.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            _signInManager = new Mock<SignInManager<IdentityUser>>(
                _userManager.Object,
                Mock.Of<IHttpContextAccessor>(),
                Mock.Of<IUserClaimsPrincipalFactory<IdentityUser>>(),
                Mock.Of<IOptions<IdentityOptions>>(),
                Mock.Of<ILogger<SignInManager<IdentityUser>>>(),
                Mock.Of<IAuthenticationSchemeProvider>(),
                Mock.Of<IUserConfirmation<IdentityUser>>());

            _userApi = new Mock<IUserApiService>();

            _model = new RegisterModel(_userManager.Object, _signInManager.Object, _userApi.Object);

            // A page model needs a PageContext in a test (ModelState lives there)
            var actionContext = new ActionContext(
                new DefaultHttpContext(), new RouteData(), new PageActionDescriptor());
            _model.PageContext = new PageContext(actionContext);

            _model.Input = new RegisterModel.InputModel
            {
                FirstName = "Sam",
                LastName = "Lee",
                StudentNumber = "991000001",
                Email = "sam@campus.ca",
                Password = "Campus123!",
                ConfirmPassword = "Campus123!"
            };

            _userManager.Setup(u => u.CreateAsync(It.IsAny<IdentityUser>(), It.IsAny<string>()))
                        .ReturnsAsync(IdentityResult.Success);
            _userManager.Setup(u => u.AddToRoleAsync(It.IsAny<IdentityUser>(), "Student"))
                        .ReturnsAsync(IdentityResult.Success);
            _userManager.Setup(u => u.DeleteAsync(It.IsAny<IdentityUser>()))
                        .ReturnsAsync(IdentityResult.Success);
        }

        [TestMethod]
        public async Task Register_WhenApiCallFails_DeletesTheLoginAndStaysOnPage()
        {
            // Arrange
            _userApi.Setup(a => a.CreateUserAsync(It.IsAny<UserCreateDto>()))
                    .ReturnsAsync(BookingApiResult.Fail("A student with this email already exists."));

            // Act
            var result = await _model.OnPostAsync();

            // Assert
            Assert.IsInstanceOfType<PageResult>(result);
            Assert.IsFalse(_model.ModelState.IsValid);
            _userManager.Verify(u => u.DeleteAsync(It.IsAny<IdentityUser>()), Times.Once);
        }

        [TestMethod]
        public async Task Register_WhenEverythingWorks_SignsInAndRedirects()
        {
            // Arrange
            _userApi.Setup(a => a.CreateUserAsync(It.IsAny<UserCreateDto>()))
                    .ReturnsAsync(BookingApiResult.Ok());
            _signInManager.Setup(s => s.SignInAsync(It.IsAny<IdentityUser>(), It.IsAny<bool>(), It.IsAny<string?>()))
                          .Returns(Task.CompletedTask);

            // Act
            var result = await _model.OnPostAsync();

            // Assert
            Assert.IsInstanceOfType<LocalRedirectResult>(result);
            _userManager.Verify(u => u.DeleteAsync(It.IsAny<IdentityUser>()), Times.Never);
            _userApi.Verify(a => a.CreateUserAsync(It.Is<UserCreateDto>(
                d => d.Email == "sam@campus.ca" && d.StudentNumber == "991000001")), Times.Once);
        }
    }
}
