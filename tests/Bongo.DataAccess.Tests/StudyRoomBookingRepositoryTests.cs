namespace Bongo.DataAccess;

using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Models.Model;
using NUnit.Framework;
using Repository;

[TestFixture]
public class MyStudyRoomBookingRepositoryTests {
    private StudyRoomBooking studyRoomBooking_One;
    private StudyRoomBooking studyRoomBooking_Two;

    public MyStudyRoomBookingRepositoryTests() {
        studyRoomBooking_One = new StudyRoomBooking()
        {
            FirstName = "Ben1",
            LastName = "Spark1",
            Date = new DateTime(2023, 1, 1),
            Email = "ben1@gmail.coom",
            BookingId = 11,
            StudyRoomId = 1
        };

        studyRoomBooking_Two = new StudyRoomBooking
        {
            FirstName = "Ben2",
            LastName = "Spark2",
            Date = new DateTime(2023, 2, 2),
            Email = "ben2@gmail.coom",
            BookingId = 22,
            StudyRoomId = 2
        };
    }
    [Test]
    public void Book_ShouldAdd2Item_ToDataBase() {
        //Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("Bongo" + Guid.NewGuid().ToString())
            .Options;
        var context = new ApplicationDbContext(options);
        StudyRoomBookingRepository bookingRepository = new(context);

        // Act
        bookingRepository.Book(studyRoomBooking_One);

        //Assert
        using (var testContext = new ApplicationDbContext(options)){
            Assert.That(testContext.StudyRoomBookings.Count(), Is.EqualTo(1));
            var bookFromDB = testContext.StudyRoomBookings.FirstOrDefault();
            Assert.That(bookFromDB.FirstName, Is.EqualTo(studyRoomBooking_One.FirstName));
            Assert.That(bookFromDB.LastName, Is.EqualTo(studyRoomBooking_One.LastName));
            Assert.That(bookFromDB.BookingId, Is.EqualTo(studyRoomBooking_One.BookingId));
            Assert.That(bookFromDB.StudyRoomId, Is.EqualTo(studyRoomBooking_One.StudyRoomId));
            Assert.That(bookFromDB.Email, Is.EqualTo(studyRoomBooking_One.Email));
            Assert.That(bookFromDB.Date.ToString(), Is.EqualTo(studyRoomBooking_One.Date.ToString()));
        }
    }
    [Test]
    public void GetAll_ShouldReturn_OneItem_FormDataBase() {
        //arrange
        var option = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("Bongo" + Guid.NewGuid().ToString())
            .Options;
        using var context = new ApplicationDbContext(option);
        context.StudyRoomBookings.Add(studyRoomBooking_Two);
        StudyRoomBookingRepository bookingRepository = new(context);

        //act
        var result = bookingRepository.GetAll(studyRoomBooking_Two.Date);

        //assert
        using var testContext = new ApplicationDbContext(option);
        Assert.That(testContext.StudyRoomBookings.ToList(), Is.EquivalentTo(result.ToList()));
    }

    [Test]
    public void GetAll_ShouldReturn_TwoItem_FormDataBase() {
        //arrange
        var option = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("Bongo" + Guid.NewGuid().ToString())
            .Options;
        using var context = new ApplicationDbContext(option);
        context.StudyRoomBookings.Add(studyRoomBooking_One);
        context.StudyRoomBookings.Add(studyRoomBooking_Two);
        StudyRoomBookingRepository bookingRepository = new(context);

        //act
        var result = bookingRepository.GetAll(default).OrderByDescending(e => e.BookingId).ToList();

        //assert
        using var testContext = new ApplicationDbContext(option);
        var testCase = testContext.StudyRoomBookings.OrderByDescending(e => e.BookingId).ToList();
        Assert.That(testCase, Is.EquivalentTo(result));
    }
}