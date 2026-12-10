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
    public class MaintenanceControllerTests
    {
        private MaintenanceController _controller = null!;
        private Mock<IMaintenanceApiService> _mockService = null!;

        [TestInitialize]
        public void Setup()
        {
            _mockService = new Mock<IMaintenanceApiService>();

            _controller = new MaintenanceController(_mockService.Object);

            // Create, Complete and Delete write to TempData, so the controller needs one in a test
            _controller.TempData = new TempDataDictionary(
                new DefaultHttpContext(), Mock.Of<ITempDataProvider>());
        }

        [TestMethod]
        public async Task Index_WhenCalled_ReturnsViewWithRecords()
        {
            // Arrange
            var records = new List<MaintenanceRecordDto>
            {
                new MaintenanceRecordDto { MaintenanceRecordId = 1, EquipmentName = "Dell Latitude 5440", Description = "Cracked screen" },
                new MaintenanceRecordDto { MaintenanceRecordId = 2, EquipmentName = "Canon EOS R50", Description = "Sticky shutter" }
            };

            _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(records);

            // Act
            var viewResult = await _controller.Index() as ViewResult;

            // Assert
            Assert.IsNotNull(viewResult);
            var model = viewResult.Model as List<MaintenanceRecordDto>;
            Assert.IsNotNull(model);
            Assert.AreEqual(2, model.Count);
        }

        [TestMethod]
        public async Task Create_ValidForm_RedirectsToIndex()
        {
            // Arrange
            _mockService.Setup(s => s.CreateAsync(1, "Cracked screen"))
                        .ReturnsAsync(BookingApiResult.Ok());

            var vm = new MaintenanceFormViewModel { EquipmentId = 1, Description = "Cracked screen" };

            // Act
            var result = await _controller.Create(vm) as RedirectToActionResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.ActionName);
        }

        [TestMethod]
        public async Task Create_ApiFailure_ReturnsViewWithError()
        {
            // Arrange
            _mockService.Setup(s => s.CreateAsync(1, "Cracked screen"))
                        .ReturnsAsync(BookingApiResult.Fail("This item is already in maintenance."));
            _mockService.Setup(s => s.GetEquipmentAsync())
                        .ReturnsAsync(new List<EquipmentDto>());

            var vm = new MaintenanceFormViewModel { EquipmentId = 1, Description = "Cracked screen" };

            // Act
            var result = await _controller.Create(vm);

            // Assert
            Assert.IsInstanceOfType<ViewResult>(result);
            Assert.IsFalse(_controller.ModelState.IsValid);
        }

        [TestMethod]
        public async Task Complete_NotFound_ReturnsNotFound()
        {
            // Arrange
            _mockService.Setup(s => s.CompleteAsync(99))
                        .ReturnsAsync(BookingApiResult.NotFound());

            // Act
            var result = await _controller.Complete(99);

            // Assert
            Assert.IsInstanceOfType<NotFoundResult>(result);
        }

        [TestMethod]
        public async Task Complete_ValidId_RedirectsToIndex()
        {
            // Arrange
            _mockService.Setup(s => s.CompleteAsync(1))
                        .ReturnsAsync(BookingApiResult.Ok());

            // Act
            var result = await _controller.Complete(1) as RedirectToActionResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.ActionName);
        }
    }
}
