using FluentAssertions;
using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace HomeExercise.Tasks.NumberValidator;

[TestFixture]
public class NumberValidatorTests
{
    [TestCase(-1, 2, false, TestName = "Precision < 0.")]
    [TestCase(0, 1, true, TestName = "Precision = 0.")]
    [TestCase(1, -1, false, TestName = "Scale < 0.")]
    [TestCase(2, 2, true, TestName = "Precision = scale.")]
    [TestCase(2, 3, false, TestName = "Scale > precision.")]
    public void Constructor_WithInvalidParameters_ThrowsArgumentException(int precision, int scale, bool onlyPositive)
    {
        Assert.Throws<ArgumentException>(() => new NumberValidator(precision, scale, onlyPositive));
    }
    
    [TestCase(1, 0, true, TestName = "Минимальные precision = 1 и scale = 0.")]
    [TestCase(3, 1, false, TestName = "Precision > scale, разрешены отрицательные.")]
    [TestCase(2, 0, true, TestName = "Только целые числа, scale = 0.")]
    [TestCase(3, 2, true, TestName = "Scale = precision - 1, максимальная дробная часть.")]
    public void Constructor_WithValidParameters_DoesNotThrowException(int precision, int scale, bool onlyPositive)
    {
        Assert.DoesNotThrow(() => new NumberValidator(precision, scale, onlyPositive));
    }
    
    [TestCase(3, 2, true, "1.23", TestName = "Дробная часть = scale.")]
    [TestCase(3, 2, true, "1.2", TestName = "Дробная часть < scale.")]
    [TestCase(1, 0, true, "1", TestName = "Количество цифр в дробной части = 0, scale = 0.")]
    public void IsValidNumber_ScaleValidation_ValidCases_ReturnsTrue(
        int precision, 
        int scale, 
        bool onlyPositive, 
        string number)
    {
        var validator = new NumberValidator(precision, scale, onlyPositive);
        validator.IsValidNumber(number).Should().BeTrue();
    }

    [TestCase(17, 2, true, "0.000", TestName = "Количество цифр в дробной части > scale.")]
    public void IsValidNumber_ScaleValidation_InvalidCases_ReturnsFalse(
        int precision, 
        int scale, 
        bool onlyPositive, 
        string number)
    {
        var validator = new NumberValidator(precision, scale, onlyPositive);
        validator.IsValidNumber(number).Should().BeFalse();
    }

    [TestCase(1, 0, false, "0", TestName = "Precision = 1, 1 цифра в числе.")]
    [TestCase(17, 2, true, "0.0", TestName = "Цифр в числе < precision.")]
    [TestCase(3, 1, true, "+1.2", TestName = "Количество цифр с учетом знака = precision.")]
    [TestCase(2, 0, false, "00", TestName = "Целое число с нулевыми префиксами.")]
    [TestCase(3, 1, false, "00.1", TestName = "Дробное число с нулевыми префиксами.")]
    public void IsValidNumber_PrecisionValidation_ValidCases_ReturnsTrue(
        int precision, 
        int scale, 
        bool onlyPositive, 
        string number)
    {
        var validator = new NumberValidator(precision, scale, onlyPositive);
        validator.IsValidNumber(number).Should().BeTrue();
    }

    [TestCase(1, 0, false, "00", TestName = "Целых цифр > precision.")]
    [TestCase(3, 2, true, "00.00", TestName = "Цифр с дробной частью > precision.")]
    [TestCase(3, 2, true, "+0.00", TestName = "Цифр с учетом знака > precision.")]
    public void IsValidNumber_PrecisionValidation_InvalidCases_ReturnsFalse(
        int precision, 
        int scale, 
        bool onlyPositive, 
        string number)
    {
        var validator = new NumberValidator(precision, scale, onlyPositive);
        validator.IsValidNumber(number).Should().BeFalse();
    }

    [TestCase(3, 2, true, "1.2", TestName = "OnlyPositive = true, число положительное, без знака +.")]
    [TestCase(2, 0, true, "0", TestName = "OnlyPositive = true, число ноль.")]
    [TestCase(3, 0, true, "+1", TestName = "OnlyPositive = true, число со знаком +.")]
    [TestCase(3, 2, false, "-1.2", TestName = "OnlyPositive = false, отрицательное число допустимо.")]
    public void IsValidNumber_OnlyPositiveValidation_ValidCases_ReturnsTrue(
        int precision, 
        int scale, 
        bool onlyPositive, 
        string number)
    {
        var validator = new NumberValidator(precision, scale, onlyPositive);
        validator.IsValidNumber(number).Should().BeTrue();
    }

    [TestCase(5, 3, true, "-1.23", TestName = "OnlyPositive = true, число отрицательное.")]
    public void IsValidNumber_OnlyPositiveValidation_InvalidCases_ReturnsFalse(
        int precision, 
        int scale, 
        bool onlyPositive, 
        string number)
    {
        var validator = new NumberValidator(precision, scale, onlyPositive);
        validator.IsValidNumber(number).Should().BeFalse();
    }

    [TestCase(4, 2, false, "1.2", TestName = "Число с разделителем - точкой.")]
    [TestCase(4, 2, false, "1,2", TestName = "Число с разделителем - запятой.")]
    public void IsValidNumber_FormatAndSpecialCases_ValidCases_ReturnsTrue(
        int precision, 
        int scale, 
        bool onlyPositive, 
        string number)
    {
        var validator = new NumberValidator(precision, scale, onlyPositive);
        validator.IsValidNumber(number).Should().BeTrue();
    }

    [TestCase(3, 0, false, "+-1", TestName = "Двойной знак: +-.")]
    [TestCase(3, 0, false, "-+1", TestName = "Двойной знак: -+.")]
    [TestCase(4, 0, false, "++1", TestName = "Двойной плюс.")]
    [TestCase(4, 0, false, "--1", TestName = "Двойной минус.")]
    [TestCase(3, 1, false, "a1.2", TestName = "Недопустимый символ в начале.")]
    [TestCase(3, 2, false, ".", TestName = "Только разделитель-точка.")]
    [TestCase(3, 2, false, ",", TestName = "Только разделитель-запятая.")]
    [TestCase(1, 0, false, "", TestName = "Пустая строка.")]
    [TestCase(1, 0, false, null, TestName = "Null строка.")]
    [TestCase(4, 2, true, "1.2.3", TestName = "Несколько разделителей.")]
    [TestCase(3, 2, true, "a.sd", TestName = "Строка, не состоящая из цифр.")]
    public void IsValidNumber_FormatAndSpecialCases_InvalidCases_ReturnsFalse(
        int precision, 
        int scale, 
        bool onlyPositive, 
        string number)
    {
        var validator = new NumberValidator(precision, scale, onlyPositive);
        validator.IsValidNumber(number).Should().BeFalse();
    }
}