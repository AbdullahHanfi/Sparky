namespace Bongo.Models;

using System;
using ModelValidations;
using NUnit.Framework;

[TestFixture]
public class MyDateInFutureAttributeTests {
    

    [Test]
    [TestCase(-2)]
    [TestCase(-5)]
    [TestCase(-1000000000)]
    [TestCase(null)]
    public void DateInFuture_IsValid_ShouldReturn_False(int seconds) {
        //arrange
        DateInFutureAttribute attribute =new();
        var testCase = DateTime.Now.AddSeconds(seconds);

        //act
        var result=attribute.IsValid(testCase);

        //assert
        Assert.False(result);
        Assert.AreEqual(attribute.ErrorMessage,"Date must be in the future");    
    }
    
    [Test]
    [TestCase(2)]
    [TestCase(5)]
    [TestCase(1000000000)]
    public void DateInFuture_IsValid_ShouldReturn_True(int seconds) {
        //arrange
        DateInFutureAttribute attribute =new();
        var testCase = DateTime.Now.AddSeconds(seconds);

        //act
        var result=attribute.IsValid(testCase);
        
        //assert
        Assert.True(result);
        Assert.AreEqual(true,result);
    }
}