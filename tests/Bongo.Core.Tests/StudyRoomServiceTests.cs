namespace Bongo.Core;

using System.Collections.Generic;
using System.Linq;
using DataAccess.Repository.IRepository;
using Models.Model;
using Moq;
using NUnit.Framework;
using Services;

[TestFixture]
public class StudyRoomServiceTests {
    private StudyRoom _studyRoomOne;
    private StudyRoom _studyRoomTwo;
    [SetUp]
    public void Setup() {
        _studyRoomOne = new StudyRoom
        {
            Id = 1,
            RoomNumber = "2",
            RoomName = "room 2"
        };
        _studyRoomTwo = new StudyRoom
        {
            Id = 2,
            RoomNumber = "3",
            RoomName = "room 3"
        };
    }

    [Test]
    public void GetALl_StudyRoom_Should_Return_OneObject() {
        //arrange
        IEnumerable<StudyRoom> expectedResult = new[] { _studyRoomOne };
        var mock = new Mock<IStudyRoomRepository>();
        mock.Setup(e => e.GetAll()).Returns(expectedResult);
        var studyRoomService = new StudyRoomService(mock.Object);


        //act
        var returnValue = studyRoomService.GetAll();

        //assert
        Assert.That(returnValue, Is.EqualTo(expectedResult));
        Assert.That(returnValue.Count(), Is.EqualTo(1));
        mock.Verify(e => e.GetAll(), Times.Once);
    }
    
    [Test]
    public void GetALl_StudyRoom_Should_Return_TwoObject() {
        //arrange
        IEnumerable<StudyRoom> expectedResult = new[] { _studyRoomOne,_studyRoomTwo };
        var mock = new Mock<IStudyRoomRepository>();
        mock.Setup(e => e.GetAll()).Returns(expectedResult);
        var studyRoomService = new StudyRoomService(mock.Object);


        //act
        var returnValue = studyRoomService.GetAll();

        //assert
        Assert.That(returnValue, Is.EquivalentTo(expectedResult));
        Assert.That(returnValue.Count(), Is.EqualTo(2));
        mock.Verify(e => e.GetAll(), Times.Once);
    }
}