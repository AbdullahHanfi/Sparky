namespace Bongo.Web;

using System;
using Controllers;
using Core.Services.IServices;
using Microsoft.AspNetCore.Mvc;
using Models.Model;
using Models.Model.VM;
using Moq;
using NUnit.Framework;

[TestFixture]
public class RoomBookingControllerTests {
    private RoomBookingController _roomBookingController;
    private Mock<IStudyRoomBookingService> _studyRoomBookingService;
    private StudyRoomBooking _studyRoomBooking;
    [SetUp]
    public void SetUp() {
        _studyRoomBooking = new()
        {
            FirstName = "abdullah",
            LastName = "sayed",
            Email = "abd.allh@gmail.com",
            Date = DateTime.Now.AddDays(1)
        };
    }

    [Test]
    public void IndexAction_Call_GetAllBooking_Once() {
        // Arrange
        _studyRoomBookingService = new();
        _roomBookingController = new RoomBookingController(_studyRoomBookingService.Object);

        //act
        _roomBookingController.Index();

        // Assert
        _studyRoomBookingService.Verify(x => x.GetAllBooking(), Times.Once);
    }
    [Test]
    public void BookAction_Return_BookPage_WithModelErrors() {
        // Arrange
        _studyRoomBookingService = new();
        _roomBookingController = new RoomBookingController(_studyRoomBookingService.Object);
        _roomBookingController.ModelState.AddModelError("FirstName", "FirstName is required");

        //act
        var result = _roomBookingController.Book(new StudyRoomBooking());

        // Assert
        var viewResult = result as ViewResult;
        Assert.IsInstanceOf<ViewResult>(result);
        Assert.IsNotNull(viewResult);
        Assert.AreEqual(nameof(_roomBookingController.Book), viewResult.ViewName);
    }
    [Test]
    public void BookAction_Return_BookingConfirmationPage_With_Success() {
        // Arrange
        var expectedModel = new StudyRoomBookingResult
        {
            FirstName = _studyRoomBooking.FirstName,
            LastName = _studyRoomBooking.LastName,
            Email = _studyRoomBooking.Email,
            Date = _studyRoomBooking.Date,
            Code = StudyRoomBookingCode.Success,
            BookingId = 1
        };
        _studyRoomBookingService = new();
        _studyRoomBookingService.Setup(e => e.BookStudyRoom(It.IsAny<StudyRoomBooking>()))
            .Returns(expectedModel);

        _roomBookingController = new RoomBookingController(_studyRoomBookingService.Object);
        
        //act
        var result = _roomBookingController.Book(_studyRoomBooking);

        // Assert
        Assert.IsInstanceOf<RedirectToActionResult>(result);
        var viewResult = result as RedirectToActionResult;
        Assert.IsNotNull(viewResult);

        var viewModel = new StudyRoomBookingResult
        {
            FirstName = viewResult.RouteValues["firstName"] as string,
            LastName = viewResult.RouteValues["lastName"] as string,
            Email = viewResult.RouteValues["email"] as string,
            Date = (DateTime)viewResult.RouteValues["date"],
            Code = (StudyRoomBookingCode)viewResult.RouteValues["code"],
            BookingId = (int)viewResult.RouteValues["bookingId"] 
        };
        Assert.IsNotNull(viewModel);

        Assert.AreEqual(nameof(_roomBookingController.BookingConfirmation), viewResult.ActionName);
        Assert.AreEqual(expectedModel.BookingId, viewModel.BookingId);
        Assert.AreEqual(expectedModel.FirstName, viewModel.FirstName);
        Assert.AreEqual(expectedModel.LastName, viewModel.LastName);
        Assert.AreEqual(expectedModel.Email, viewModel.Email);
        Assert.AreEqual(expectedModel.Date, viewModel.Date);
        Assert.AreEqual(expectedModel.Code, viewModel.Code);
        _studyRoomBookingService.Verify(e => e.BookStudyRoom(It.IsAny<StudyRoomBooking>()), Times.Once);
    }
    [Test]
    public void BookPage_Return_BookingPage_NoRoomAvailable() {
        // Arrange
        var expectedModel = new StudyRoomBookingResult
        {
            FirstName = _studyRoomBooking.FirstName,
            LastName = _studyRoomBooking.LastName,
            Email = _studyRoomBooking.Email,
            Date = _studyRoomBooking.Date,
            Code = StudyRoomBookingCode.NoRoomAvailable,
            BookingId = 0
        };
        _studyRoomBookingService = new();
        _studyRoomBookingService.Setup(e => e.BookStudyRoom(It.IsAny<StudyRoomBooking>()))
            .Returns(expectedModel);

        _roomBookingController = new RoomBookingController(_studyRoomBookingService.Object);
        
        //act
        var result = _roomBookingController.Book(_studyRoomBooking);

        // Assert
        Assert.IsInstanceOf<ViewResult>(result);
        var viewResult = result as ViewResult;
        Assert.IsNotNull(viewResult);
        
        Assert.AreEqual(nameof(_roomBookingController.Book), viewResult.ViewName);
        _studyRoomBookingService.Verify(e => e.BookStudyRoom(It.IsAny<StudyRoomBooking>()), Times.Once);
    }
}