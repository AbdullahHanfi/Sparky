namespace Bongo.Core;

using System;
using System.Collections.Generic;
using System.Linq;
using DataAccess.Repository.IRepository;
using Models.Model;
using Models.Model.VM;
using Moq;
using NUnit.Framework;
using Services;

[TestFixture]
public class StudyRoomBookingServiceTests {
    private StudyRoomBooking _studyRoomBookingOne;
    private StudyRoom _studyRoomOne;
    [SetUp]
    public void Setup() {
        _studyRoomOne = new StudyRoom
        {
            Id = 1,
            RoomNumber = "2",
            RoomName = "room 2"
        };
        _studyRoomBookingOne = new()
        {
            FirstName = "Abdullah",
            LastName = "Sayed",
            Email = "abd.allh@gmail.com",
            Date = DateTime.Now.AddDays(1),
        };
    }
    [Test]
    public void GetAllBooking_Should_Return_OneObject() {
        //arrange
        IEnumerable<StudyRoomBooking> expectedResult = new[] { _studyRoomBookingOne };
        var mockStudyRoomRepo = new Mock<IStudyRoomRepository>();

        var mockStudyRoomBookingRepo = new Mock<IStudyRoomBookingRepository>();
        mockStudyRoomBookingRepo.Setup(e => e.GetAll(null)).Returns(expectedResult);

        var studyRoomBookingService = new StudyRoomBookingService(mockStudyRoomBookingRepo.Object, mockStudyRoomRepo.Object);


        //act
        var returnValue = studyRoomBookingService.GetAllBooking();

        //assert
        Assert.That(returnValue, Is.EqualTo(expectedResult));
        Assert.That(returnValue.Count(), Is.EqualTo(1));
        mockStudyRoomBookingRepo.Verify(e => e.GetAll(null), Times.Once);
    }
    [Test]
    public void BookStudyRoom_Should_Throw_ArgumentNull() {
        //arrange
        var mockStudyRoomRepo = new Mock<IStudyRoomRepository>();
        var mockStudyRoomBookingRepo = new Mock<IStudyRoomBookingRepository>();
        var studyRoomBookingService = new StudyRoomBookingService(mockStudyRoomBookingRepo.Object, mockStudyRoomRepo.Object);

        //assert 
        Assert.Throws<ArgumentNullException>(() => { studyRoomBookingService.BookStudyRoom(null); });
    }

    [Test]
    public void BookStudyRoom_Should_NoRoomAvailable() {
        //arrange
        var mockStudyRoomRepo = new Mock<IStudyRoomRepository>();
        mockStudyRoomRepo.Setup(e => e.GetAll()).Returns([]);

        var mockStudyRoomBookingRepo = new Mock<IStudyRoomBookingRepository>();
        mockStudyRoomBookingRepo.Setup(e => e.GetAll(It.IsAny<DateTime>())).Returns([]);

        var studyRoomBookingService = new StudyRoomBookingService(mockStudyRoomBookingRepo.Object, mockStudyRoomRepo.Object);

        //act
        var returnValue = studyRoomBookingService.BookStudyRoom(_studyRoomBookingOne);

        //assert 
        Assert.That(returnValue.Code, Is.EqualTo(StudyRoomBookingCode.NoRoomAvailable));
        mockStudyRoomRepo.Verify(e => e.GetAll(), Times.Once);
        mockStudyRoomBookingRepo.Verify(e => e.GetAll(It.IsAny<DateTime>()), Times.Once);
    }
    [Test]
    public void BookStudyRoom_Should_Success() {
        //arrange
        var mockStudyRoomRepo = new Mock<IStudyRoomRepository>();
        mockStudyRoomRepo.Setup(e => e.GetAll()).Returns([_studyRoomOne]);

        var mockStudyRoomBookingRepo = new Mock<IStudyRoomBookingRepository>();
        mockStudyRoomBookingRepo.Setup(e => e.GetAll(It.IsAny<DateTime>())).Returns([]);
        mockStudyRoomBookingRepo.Setup(e => e.Book(It.IsAny<StudyRoomBooking>()))
            .Callback((StudyRoomBooking e) => {
                e.BookingId = 1;
            });

        var studyRoomBookingService = new StudyRoomBookingService(mockStudyRoomBookingRepo.Object, mockStudyRoomRepo.Object);

        //act
        var returnValue = studyRoomBookingService.BookStudyRoom(_studyRoomBookingOne);

        //assert 
        Assert.That(returnValue.Code, Is.EqualTo(StudyRoomBookingCode.Success));
        Assert.That(returnValue.BookingId, Is.EqualTo(1));
        mockStudyRoomRepo.Verify(e => e.GetAll(), Times.Once);
        mockStudyRoomBookingRepo.Verify(e => e.GetAll(It.IsAny<DateTime>()), Times.Once);
        mockStudyRoomBookingRepo.Verify(e => e.Book(It.IsAny<StudyRoomBooking>()), Times.Once);
    }
}