using CampusGear.Web.Controllers;
using CampusGear.Web.Models;
using CampusGear.Web.Services;
using CampusGear.Web.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;

namespace CampusGear.Web.Tests
{
    [TestClass]
    public class StaffControllerTests
    {
        private StaffController _controller = null!;
        private Mock<IStaffBookingService> _mockService = null!;

        [TestInitialize]
        public void Setup()
        {
            _mockService = new Mock<IStaffBookingService>();

            _controller = new StaffController(_mockService.Object);

            // Approve and MarkReturned write to TempData, so the controller needs one in a test
            _controller.TempData = new TempDataDictionary(
                new DefaultHttpContext(), Mock.Of<ITempDataProvider>());
        }

        private static List<StaffBookingDto> GetSampleBookings()
        {
            return new List<StaffBookingDto>
            {
                new StaffBookingDto { BookingId = 1, EquipmentName = "Dell Latitude 5440", Status = "Pending" },
                new StaffBookingDto { BookingId = 2, EquipmentName = "Canon EOS R50", Status = "Pending" }
            };
        }

        [TestMethod]
        public async Task Index_WhenCalled_ReturnsViewWithPendingAndApprovedBookings()
        {
            // Arrange
            _mockService.Setup(s => s.GetByStatusAsync("Pending"))
                        .ReturnsAsync(GetSampleBookings());
            _mockService.Setup(s => s.GetByStatusAsync("Approved"))
                        .ReturnsAsync(new List<StaffBookingDto>());

            // Act
            var viewResult = await _controller.Index() as ViewResult;

            // Assert
            Assert.IsNotNull(viewResult);
            var model = viewResult.Model as StaffDashboardViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(2, model.PendingBookings.Count);
            Assert.AreEqual(0, model.ApprovedBookings.Count);
        }

        [TestMethod]
        public async Task Approve_ValidId_RedirectsToIndex()
        {
            // Arrange
            _mockService.Setup(s => s.ApproveAsync(1))
                        .ReturnsAsync(BookingApiResult.Ok());

            // Act
            var result = await _controller.Approve(1);

            // Assert
            var redirect = result as RedirectToActionResult;
            Assert.IsNotNull(redirect);
            Assert.AreEqual("Index", redirect.ActionName);
            _mockService.Verify(s => s.ApproveAsync(1), Times.Once);
        }

        [TestMethod]
        public async Task Approve_BookingNotFound_ReturnsNotFound()
        {
            // Arrange: fake the API answering 404
            _mockService.Setup(s => s.ApproveAsync(999))
                        .ReturnsAsync(BookingApiResult.NotFound());

            // Act
            var result = await _controller.Approve(999);

            // Assert
            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod]
        public async Task Approve_ApiRejects_ShowsErrorMessage()
        {
            // Arrange: fake the API answering 400
            _mockService.Setup(s => s.ApproveAsync(3))
                        .ReturnsAsync(BookingApiResult.Fail("Only pending bookings can be approved."));

            // Act
            var result = await _controller.Approve(3);

            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));
            Assert.AreEqual("Only pending bookings can be approved.", _controller.TempData["Error"]);
        }

        [TestMethod]
        public async Task MarkReturned_ValidId_RedirectsToIndex()
        {
            // Arrange
            _mockService.Setup(s => s.ReturnAsync(2))
                        .ReturnsAsync(BookingApiResult.Ok());

            // Act
            var result = await _controller.MarkReturned(2);

            // Assert
            var redirect = result as RedirectToActionResult;
            Assert.IsNotNull(redirect);
            Assert.AreEqual("Index", redirect.ActionName);
            _mockService.Verify(s => s.ReturnAsync(2), Times.Once);
        }
    }
}
