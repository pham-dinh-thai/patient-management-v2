using System;
using QuanLyBenhNhan.App.Common;

namespace QuanLyBenhNhan.Tests;

public class StringValidatorTests
{
    [Fact]
    public void NotNullOrEmpty_WithNull_Throws()
    {
        Assert.Throws<ArgumentException>(() => StringValidator.NotNullOrEmpty(null!));
    }

    [Fact]
    public void NotNullOrEmpty_WithEmpty_Throws()
    {
        Assert.Throws<ArgumentException>(() => StringValidator.NotNullOrEmpty(string.Empty));
    }

    [Fact]
    public void NotNullOrEmpty_WithText_DoesNotThrow()
    {
        StringValidator.NotNullOrEmpty("abc");
    }

    [Fact]
    public void MaxLength_WhenExceeded_Throws()
    {
        Assert.Throws<ArgumentException>(() => StringValidator.MaxLength("12345", 4));
    }

    [Fact]
    public void MaxLength_WhenEqual_DoesNotThrow()
    {
        StringValidator.MaxLength("1234", 4);
    }

    [Fact]
    public void MinLength_WhenTooShort_Throws()
    {
        Assert.Throws<ArgumentException>(() => StringValidator.MinLength("123", 4));
    }

    [Fact]
    public void MinLength_WhenEqual_DoesNotThrow()
    {
        StringValidator.MinLength("1234", 4);
    }
}
